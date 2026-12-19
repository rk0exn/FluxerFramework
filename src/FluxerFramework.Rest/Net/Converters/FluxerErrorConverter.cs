using FluxerFramework.API;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace FluxerFramework.Net.Converters
{
    internal class DiscordErrorConverter : JsonConverter
    {
        public static DiscordErrorConverter Instance
            => new DiscordErrorConverter();

        public override bool CanConvert(Type objectType) => objectType == typeof(API.DiscordError);

        public override bool CanRead => true;
        public override bool CanWrite => false;

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var obj = JObject.Load(reader);
            var err = new API.DiscordError();
            var code = obj.GetValue("code", StringComparison.OrdinalIgnoreCase);
            if (code?.Type == JTokenType.String)
                err.FluxerCode = (string)code;
            else if (code != null && (code.Type != JTokenType.Null || serializer.NullValueHandling != NullValueHandling.Ignore))
            {
                if (code.Type != JTokenType.Integer ||
                    !int.TryParse(code.ToString(Formatting.None), NumberStyles.AllowLeadingSign,
                        CultureInfo.InvariantCulture, out var numericCode))
                    throw new JsonSerializationException("An error code must be a string or a 32-bit integer.");
                err.Code = (DiscordErrorCode)numericCode;
            }
            err.Message = ReadString(obj.GetValue("message", StringComparison.OrdinalIgnoreCase));
            // This model property was also populated by the legacy serializer.
            // Preserve an explicitly supplied value without reflection.
            var fluxerCode = obj.GetValue(nameof(API.DiscordError.FluxerCode), StringComparison.OrdinalIgnoreCase);
            if (fluxerCode != null && (fluxerCode.Type != JTokenType.Null || serializer.NullValueHandling != NullValueHandling.Ignore))
                err.FluxerCode = ReadString(fluxerCode);

            if (serializer.MissingMemberHandling == MissingMemberHandling.Error)
                foreach (var property in obj.Properties())
                    if (!IsKnownProperty(property.Name))
                        throw new JsonSerializationException($"Unknown error property '{property.Name}'.");

            var result = obj.GetValue("errors", StringComparison.OrdinalIgnoreCase);
            if (result is JArray entries)
            {
                var details = new List<ErrorDetails>(entries.Count);
                foreach (var entry in entries)
                {
                    if (entry is not JObject item)
                        throw new JsonSerializationException("An error detail must be an object.");
                    details.Add(new ErrorDetails
                    {
                        Name = ReadString(item["path"]) ?? "root",
                        Errors = new[] { new API.Error { Code = ReadString(item["code"]), Message = ReadString(item["message"]) } }
                    });
                }
                err.Errors = details.ToArray();
            }
            else if (result is JObject nested)
                err.Errors = ReadErrors(nested).ToArray();

            return err;
        }

        private static bool IsKnownProperty(string name)
            => name.Equals("code", StringComparison.OrdinalIgnoreCase) ||
               name.Equals("message", StringComparison.OrdinalIgnoreCase) ||
               name.Equals("errors", StringComparison.OrdinalIgnoreCase) ||
               name.Equals(nameof(API.DiscordError.FluxerCode), StringComparison.OrdinalIgnoreCase);

        private static string ReadString(JToken token)
        {
            if (token == null || token.Type is JTokenType.Null or JTokenType.Undefined)
                return null;
            if (token is not JValue)
                throw new JsonSerializationException("An error string must be a primitive value.");
            return (string)token;
        }

        private static Error[] ReadErrorArray(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null)
                return null;
            if (token is not JArray array)
                throw new JsonSerializationException("A nested _errors value must be an array.");
            var errors = new Error[array.Count];
            for (int i = 0; i < array.Count; i++)
            {
                if (array[i].Type == JTokenType.Null)
                    continue;
                if (array[i] is not JObject value)
                    throw new JsonSerializationException("A nested error must be an object or null.");
                errors[i] = new Error
                {
                    Code = ReadString(value.GetValue("code", StringComparison.OrdinalIgnoreCase)),
                    Message = ReadString(value.GetValue("message", StringComparison.OrdinalIgnoreCase))
                };
            }
            return errors;
        }

        private static List<ErrorDetails> ReadErrors(JObject obj, string path = "")
        {
            List<ErrorDetails> errs = new List<ErrorDetails>();
            var props = obj.Properties();
            foreach (var prop in props)
            {
                if (prop.Name == "_errors" && path == "") // root level error
                {
                    errs.Add(new ErrorDetails()
                    {
                        Name = Optional<string>.Unspecified,
                        Errors = ReadErrorArray(prop.Value)
                    });
                }
                else if (prop.Name == "_errors") // path errors (not root level)
                {
                    errs.Add(new ErrorDetails()
                    {
                        Name = path,
                        Errors = ReadErrorArray(prop.Value)
                    });
                }
                else if (int.TryParse(prop.Name, out var i)) // array value
                {
                    if (prop.Value is not JObject nested)
                        throw new JsonSerializationException("An indexed error must be an object.");
                    errs.AddRange(ReadErrors(nested, path + $"[{i}]"));
                }
                else // property name
                {
                    if (prop.Value is not JObject nested || prop.Name.Length == 0)
                        throw new JsonSerializationException("A named error must be a nonempty object property.");
                    errs.AddRange(ReadErrors(nested, path + $"{(path != "" ? "." : "")}{prop.Name[0].ToString().ToUpper() + new string(prop.Name.Skip(1).ToArray())}"));
                }
            }

            return errs;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => throw new NotImplementedException();
    }
}
