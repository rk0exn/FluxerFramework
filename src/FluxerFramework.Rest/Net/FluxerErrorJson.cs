using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest
{
    // Fluxer's common error body has a fixed shape. Legacy nested errors and
    // unusual values are left to the existing converter using the same bytes.
    internal static class FluxerErrorJson
    {
        public static bool TryDeserialize(Stream stream, out API.DiscordError error)
        {
            error = null;
            WireFluxerError data;
            try { data = JsonSerializer.Deserialize(stream, FluxerErrorJsonContext.Default.WireFluxerError); }
            catch (JsonException) { return false; }
            if (data == null) return false;
            var result = new API.DiscordError();
            if (Set(data.Code))
            {
                if (data.Code.ValueKind == JsonValueKind.String) result.FluxerCode = data.Code.GetString();
                else if (data.Code.ValueKind == JsonValueKind.Number && data.Code.TryGetInt32(out var numeric)) result.Code = (DiscordErrorCode)numeric;
                else return false;
            }
            if (Set(data.Message))
            {
                if (!TryString(data.Message, out var message)) return false;
                result.Message = message;
            }
            if (Set(data.Errors))
            {
                if (data.Errors.ValueKind != JsonValueKind.Array) return false;
                var details = new List<API.ErrorDetails>();
                foreach (var entry in data.Errors.EnumerateArray())
                {
                    if (entry.ValueKind != JsonValueKind.Object) continue;
                    WireFluxerErrorDetail detail;
                    try { detail = JsonSerializer.Deserialize(entry, FluxerErrorDetailJsonContext.Default.WireFluxerErrorDetail); }
                    catch (JsonException) { return false; }
                    if (detail == null || !TryString(detail.Path, out var path) ||
                        !TryString(detail.Code, out var code) || !TryString(detail.Message, out var message)) return false;
                    details.Add(new API.ErrorDetails
                    {
                        Name = path ?? "root",
                        Errors = new[] { new API.Error { Code = code, Message = message } }
                    });
                }
                result.Errors = details.ToArray();
            }
            error = result;
            return true;
        }

        private static bool Set(JsonElement value) => value.ValueKind != JsonValueKind.Undefined;
        private static bool TryString(JsonElement value, out string result)
        {
            if (value.ValueKind == JsonValueKind.String) { result = value.GetString(); return true; }
            result = null;
            return value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined;
        }
    }

    internal sealed class WireFluxerError
    {
        [JsonPropertyName("code")] public JsonElement Code { get; set; }
        [JsonPropertyName("message")] public JsonElement Message { get; set; }
        [JsonPropertyName("errors")] public JsonElement Errors { get; set; }
    }

    internal sealed class WireFluxerErrorDetail
    {
        [JsonPropertyName("path")] public JsonElement Path { get; set; }
        [JsonPropertyName("code")] public JsonElement Code { get; set; }
        [JsonPropertyName("message")] public JsonElement Message { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireFluxerError), TypeInfoPropertyName = "WireFluxerError")]
    internal partial class FluxerErrorJsonContext : JsonSerializerContext { }

    [JsonSerializable(typeof(WireFluxerErrorDetail), TypeInfoPropertyName = "WireFluxerErrorDetail")]
    internal partial class FluxerErrorDetailJsonContext : JsonSerializerContext { }
}
