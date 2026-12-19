using FluxerFramework.Net.Rest;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.API.Gateway
{
    // Bot READY normally contains unavailable guild stubs. Preserve those
    // directly; a richer guild/channel/profile uses the existing fallback.
    internal static class FluxerReadyJson
    {
        public static bool TryDeserialize(JsonElement element, out ReadyEvent ready)
        {
            ready = null;
            WireReady data;
            try { data = JsonSerializer.Deserialize(element, FluxerReadyJsonContext.Default.WireReady); }
            catch (JsonException) { return false; }
            if (data == null) return false;
            var result = new ReadyEvent();
            if (Set(data.Version)) { if (!TryInt(data.Version, out var value)) return false; result.Version = value; }
            if (Set(data.SessionId)) { if (!TryString(data.SessionId, out var value)) return false; result.SessionId = value; }
            if (Set(data.ResumeGatewayUrl)) { if (!TryString(data.ResumeGatewayUrl, out var value)) return false; result.ResumeGatewayUrl = value; }
            if (Set(data.User))
            {
                if (!FluxerUserJson.TryDeserialize(data.User, out var user)) return false;
                result.User = user;
            }
            if (Set(data.Guilds))
            {
                if (data.Guilds.ValueKind != JsonValueKind.Array) return false;
                var guilds = new List<ExtendedGuild>();
                foreach (var item in data.Guilds.EnumerateArray())
                {
                    if (!TryGuildStub(item, out var guild)) return false;
                    guilds.Add(guild);
                }
                result.Guilds = guilds.ToArray();
            }
            if (Set(data.PrivateChannels))
            {
                if (!FluxerArrayJson.TryChannels(data.PrivateChannels, out var privateChannels)) return false;
                result.PrivateChannels = privateChannels;
            }
            if (Set(data.Relationships)) { if (!EmptyArray(data.Relationships)) return false; result.Relationships = Array.Empty<API.Relationship>(); }
            if (Set(data.ReadState)) { if (!EmptyArray(data.ReadState)) return false; result.ReadStates = Array.Empty<ReadyEvent.ReadState>(); }
            if (Set(data.Application))
            {
                if (data.Application.ValueKind == JsonValueKind.Null) result.Application = null;
                else if (TryApplication(data.Application, out var application)) result.Application = application;
                else return false;
            }
            ready = result;
            return true;
        }

        private static bool TryGuildStub(JsonElement element, out ExtendedGuild guild)
        {
            guild = null;
            WireReadyGuild data;
            try { data = JsonSerializer.Deserialize(element, FluxerReadyJsonContext.Default.WireReadyGuild); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 }) return false;
            var result = new ExtendedGuild();
            if (Set(data.Id)) { if (!TryId(data.Id, out var value)) return false; result.Id = value; }
            if (Set(data.Unavailable))
            {
                if (data.Unavailable.ValueKind == JsonValueKind.Null) result.Unavailable = null;
                else if (TryBool(data.Unavailable, out var value)) result.Unavailable = value;
                else return false;
            }
            guild = result;
            return true;
        }

        private static bool TryApplication(JsonElement element, out PartialApplication application)
        {
            application = null;
            WireReadyApplication data;
            try { data = JsonSerializer.Deserialize(element, FluxerReadyJsonContext.Default.WireReadyApplication); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 }) return false;
            var result = new PartialApplication();
            if (Set(data.Id)) { if (!TryId(data.Id, out var value)) return false; result.Id = value; }
            if (Set(data.Flags)) { if (!TryInt(data.Flags, out var value)) return false; result.Flags = (ApplicationFlags)value; }
            application = result;
            return true;
        }

        private static bool Set(JsonElement value) => value.ValueKind != JsonValueKind.Undefined;
        private static bool EmptyArray(JsonElement value) => value.ValueKind == JsonValueKind.Array && value.GetArrayLength() == 0;
        private static bool TryString(JsonElement element, out string value)
        {
            if (element.ValueKind == JsonValueKind.String) { value = element.GetString(); return true; }
            value = null;
            return element.ValueKind == JsonValueKind.Null;
        }
        private static bool TryBool(JsonElement element, out bool value)
        {
            value = element.ValueKind == JsonValueKind.True;
            return element.ValueKind is JsonValueKind.True or JsonValueKind.False;
        }
        private static bool TryInt(JsonElement element, out int value)
        {
            if (element.ValueKind == JsonValueKind.Number) return element.TryGetInt32(out value);
            value = 0;
            return false;
        }
        private static bool TryId(JsonElement element, out ulong value)
        {
            if (element.ValueKind == JsonValueKind.String)
                return ulong.TryParse(element.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out value);
            if (element.ValueKind == JsonValueKind.Number) return element.TryGetUInt64(out value);
            value = 0;
            return false;
        }
    }

    internal sealed class WireReady
    {
        [JsonPropertyName("v")] public JsonElement Version { get; set; }
        [JsonPropertyName("user")] public JsonElement User { get; set; }
        [JsonPropertyName("session_id")] public JsonElement SessionId { get; set; }
        [JsonPropertyName("resume_gateway_url")] public JsonElement ResumeGatewayUrl { get; set; }
        [JsonPropertyName("read_state")] public JsonElement ReadState { get; set; }
        [JsonPropertyName("guilds")] public JsonElement Guilds { get; set; }
        [JsonPropertyName("private_channels")] public JsonElement PrivateChannels { get; set; }
        [JsonPropertyName("relationships")] public JsonElement Relationships { get; set; }
        [JsonPropertyName("application")] public JsonElement Application { get; set; }
    }

    internal sealed class WireReadyGuild
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("unavailable")] public JsonElement Unavailable { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    internal sealed class WireReadyApplication
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("flags")] public JsonElement Flags { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireReady), TypeInfoPropertyName = "WireReady")]
    [JsonSerializable(typeof(WireReadyGuild), TypeInfoPropertyName = "WireReadyGuild")]
    [JsonSerializable(typeof(WireReadyApplication), TypeInfoPropertyName = "WireReadyApplication")]
    internal partial class FluxerReadyJsonContext : JsonSerializerContext
    {
    }
}
