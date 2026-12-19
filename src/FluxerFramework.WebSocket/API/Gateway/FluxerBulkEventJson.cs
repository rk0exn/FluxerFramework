using FluxerFramework.Net.Rest;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.API.Gateway
{
    // Bulk event wrappers and their fixed-shape items can avoid dynamic
    // deserialization. Any unhandled element falls back with the original JSON.
    internal static class FluxerBulkEventJson
    {
        public static bool TryDeserialize(string type, JsonElement element, out object result)
        {
            result = null;
            WireBulkEvent data;
            try { data = JsonSerializer.Deserialize(element, FluxerBulkEventJsonContext.Default.WireBulkEvent); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 }) return false;

            ulong guildId = 0;
            if (Set(data.GuildId) && !TryId(data.GuildId, out guildId)) return false;
            switch (type)
            {
                case "CHANNEL_UPDATE_BULK":
                {
                    if (Set(data.Roles)) return false;
                    API.Channel[] channels = null;
                    if (Set(data.Channels) && data.Channels.ValueKind != JsonValueKind.Null &&
                        !FluxerArrayJson.TryChannels(data.Channels, out channels)) return false;
                    result = new ChannelBulkUpdateEvent { GuildId = guildId, Channels = channels };
                    return true;
                }
                case "GUILD_ROLE_UPDATE_BULK":
                {
                    if (Set(data.Channels)) return false;
                    API.Role[] roles = null;
                    if (Set(data.Roles) && data.Roles.ValueKind != JsonValueKind.Null &&
                        !FluxerArrayJson.TryRoles(data.Roles, out roles)) return false;
                    result = new GuildRoleBulkUpdateEvent { GuildId = guildId, Roles = roles };
                    return true;
                }
                default:
                    return false;
            }
        }

        private static bool Set(JsonElement value) => value.ValueKind != JsonValueKind.Undefined;

        private static bool TryId(JsonElement value, out ulong result)
        {
            if (value.ValueKind == JsonValueKind.String)
                return ulong.TryParse(value.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out result);
            if (value.ValueKind == JsonValueKind.Number) return value.TryGetUInt64(out result);
            result = 0;
            return false;
        }
    }

    internal sealed class WireBulkEvent
    {
        [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
        [JsonPropertyName("channels")] public JsonElement Channels { get; set; }
        [JsonPropertyName("roles")] public JsonElement Roles { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireBulkEvent), TypeInfoPropertyName = "WireBulkEvent")]
    internal partial class FluxerBulkEventJsonContext : JsonSerializerContext { }
}
