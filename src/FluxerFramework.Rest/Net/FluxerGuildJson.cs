using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest
{
    // Conservative subset: unfamiliar fields or nested objects fall back to
    // the original serializer rather than discarding live guild data.
    internal static class FluxerGuildJson
    {
        public static bool TryDeserialize(JsonElement element, out API.Guild guild)
        {
            guild = null;
            WireGuild data;
            try { data = JsonSerializer.Deserialize(element, FluxerGuildJsonContext.Default.WireGuild); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 }) return false;
            var result = new API.Guild();
            if (Set(data.Id)) { if (!TryId(data.Id, out var value)) return false; result.Id = value; }
            if (Set(data.OwnerId)) { if (!TryId(data.OwnerId, out var value)) return false; result.OwnerId = value; }
            if (Set(data.Name)) { if (!TryString(data.Name, out var value)) return false; result.Name = value; }
            if (Set(data.Icon)) { if (!TryString(data.Icon, out var value)) return false; result.Icon = value; }
            if (Set(data.Splash)) { if (!TryString(data.Splash, out var value)) return false; result.Splash = value; }
            if (Set(data.DiscoverySplash)) { if (!TryString(data.DiscoverySplash, out var value)) return false; result.DiscoverySplash = value; }
            if (Set(data.Region)) { if (!TryString(data.Region, out var value)) return false; result.Region = value; }
            if (Set(data.AfkChannelId) && data.AfkChannelId.ValueKind != JsonValueKind.Null)
            { if (!TryId(data.AfkChannelId, out var value)) return false; result.AFKChannelId = value; }
            if (Set(data.AfkTimeout)) { if (!TryInt(data.AfkTimeout, out var value)) return false; result.AFKTimeout = value; }
            if (Set(data.Roles))
            {
                if (data.Roles.ValueKind != JsonValueKind.Array) return false;
                var roles = new List<API.Role>();
                foreach (var item in data.Roles.EnumerateArray())
                {
                    if (!FluxerRoleJson.TryDeserialize(item, out var role)) return false;
                    roles.Add(role);
                }
                result.Roles = roles.ToArray();
            }
            if (Set(data.Emojis))
            {
                if (!FluxerArrayJson.TryEmojis(data.Emojis, out var emojis)) return false;
                result.Emojis = emojis;
            }
            if (Set(data.Stickers))
            {
                if (!FluxerArrayJson.TryStickers(data.Stickers, out var stickers)) return false;
                result.Stickers = stickers;
            }
            if (Set(data.VoiceStates))
            {
                if (EmptyArray(data.VoiceStates)) result.VoiceStates = Array.Empty<API.VoiceState>();
                else return false;
            }
            if (Set(data.Features))
            {
                if (data.Features.ValueKind != JsonValueKind.Array) return false;
                var recognized = GuildFeature.None;
                var experimental = new List<string>();
                foreach (var item in data.Features.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.String) return false;
                    var feature = item.GetString();
                    if (Enum.TryParse<GuildFeature>(string.Concat(feature.Split('_')), true, out var value)) recognized |= value;
                    else experimental.Add(feature);
                }
                result.Features = new GuildFeatures(recognized, experimental.ToArray());
            }
            guild = result;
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

    internal sealed class WireGuild
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("name")] public JsonElement Name { get; set; }
        [JsonPropertyName("icon")] public JsonElement Icon { get; set; }
        [JsonPropertyName("splash")] public JsonElement Splash { get; set; }
        [JsonPropertyName("discovery_splash")] public JsonElement DiscoverySplash { get; set; }
        [JsonPropertyName("owner_id")] public JsonElement OwnerId { get; set; }
        [JsonPropertyName("region")] public JsonElement Region { get; set; }
        [JsonPropertyName("afk_channel_id")] public JsonElement AfkChannelId { get; set; }
        [JsonPropertyName("afk_timeout")] public JsonElement AfkTimeout { get; set; }
        [JsonPropertyName("roles")] public JsonElement Roles { get; set; }
        [JsonPropertyName("emojis")] public JsonElement Emojis { get; set; }
        [JsonPropertyName("stickers")] public JsonElement Stickers { get; set; }
        [JsonPropertyName("features")] public JsonElement Features { get; set; }
        [JsonPropertyName("voice_states")] public JsonElement VoiceStates { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireGuild), TypeInfoPropertyName = "WireGuild")]
    internal partial class FluxerGuildJsonContext : JsonSerializerContext
    {
    }
}
