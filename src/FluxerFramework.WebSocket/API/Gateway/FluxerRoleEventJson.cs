using FluxerFramework.Net.Rest;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.API.Gateway
{
    // Role event wrappers use a fixed shape. An unknown or complex role falls
    // back to the original Gateway deserializer without discarding fields.
    internal static class FluxerRoleEventJson
    {
        public static bool TryDeserialize(string type, JsonElement element, out object result)
        {
            result = null;
            WireRoleEvent data;
            try { data = JsonSerializer.Deserialize(element, FluxerRoleEventJsonContext.Default.WireRoleEvent); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 }) return false;
            ulong guildId = 0;
            if (Set(data.GuildId) && !TryId(data.GuildId, out guildId)) return false;
            if (type == "GUILD_ROLE_DELETE")
            {
                // The role field is not part of this event's legacy model.
                if (Set(data.Role)) return false;
                ulong roleId = 0;
                if (Set(data.RoleId) && !TryId(data.RoleId, out roleId)) return false;
                result = new GuildRoleDeleteEvent { GuildId = guildId, RoleId = roleId };
                return true;
            }
            if (type != "GUILD_ROLE_CREATE" && type != "GUILD_ROLE_UPDATE") return false;
            if (Set(data.RoleId)) return false;
            API.Role role = null;
            if (Set(data.Role) && data.Role.ValueKind != JsonValueKind.Null &&
                !FluxerRoleJson.TryDeserialize(data.Role, out role)) return false;
            result = type == "GUILD_ROLE_CREATE"
                ? new GuildRoleCreateEvent { GuildId = guildId, Role = role }
                : new GuildRoleUpdateEvent { GuildId = guildId, Role = role };
            return true;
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

    internal sealed class WireRoleEvent
    {
        [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
        [JsonPropertyName("role_id")] public JsonElement RoleId { get; set; }
        [JsonPropertyName("role")] public JsonElement Role { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireRoleEvent), TypeInfoPropertyName = "WireRoleEvent")]
    internal partial class FluxerRoleEventJsonContext : JsonSerializerContext { }
}
