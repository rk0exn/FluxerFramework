using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest
{
    // Only a closed scalar shape is handled here. A richer role falls back to
    // the existing converter with its original JSON intact.
    internal static class FluxerRoleJson
    {
        public static bool TryDeserialize(JsonElement element, out API.Role role)
        {
            role = null;
            WireRole data;
            try { data = JsonSerializer.Deserialize(element, FluxerRoleJsonContext.Default.WireRole); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 } || Set(data.Colors)) return false;

            var result = new API.Role();
            if (Set(data.Id)) { if (!TryId(data.Id, out var value)) return false; result.Id = value; }
            if (Set(data.Name)) { if (!TryString(data.Name, out var value)) return false; result.Name = value; }
            if (Set(data.Icon)) { if (!TryString(data.Icon, out var value)) return false; result.Icon = value; }
            if (Set(data.Emoji)) { if (!TryString(data.Emoji, out var value)) return false; result.Emoji = value; }
            if (Set(data.Permissions)) { if (!TryString(data.Permissions, out var value)) return false; result.Permissions = value; }
            if (Set(data.Color))
            {
                if (data.Color.ValueKind != JsonValueKind.Number || !data.Color.TryGetUInt32(out var value)) return false;
                result.Color = value;
            }
            if (Set(data.Position)) { if (!TryInt(data.Position, out var value)) return false; result.Position = value; }
            if (Set(data.Flags)) { if (!TryInt(data.Flags, out var value)) return false; result.Flags = (RoleFlags)value; }
            if (Set(data.Hoist)) { if (!TryBool(data.Hoist, out var value)) return false; result.Hoist = value; }
            if (Set(data.Managed)) { if (!TryBool(data.Managed, out var value)) return false; result.Managed = value; }
            if (Set(data.Mentionable)) { if (!TryBool(data.Mentionable, out var value)) return false; result.Mentionable = value; }
            if (Set(data.Tags))
            {
                if (data.Tags.ValueKind != JsonValueKind.Null) return false;
                result.Tags = (API.RoleTags)null;
            }
            role = result;
            return true;
        }

        private static bool Set(JsonElement value) => value.ValueKind != JsonValueKind.Undefined;
        private static bool TryString(JsonElement value, out string result)
        {
            if (value.ValueKind == JsonValueKind.String) { result = value.GetString(); return true; }
            result = null;
            return value.ValueKind == JsonValueKind.Null;
        }
        private static bool TryBool(JsonElement value, out bool result)
        {
            result = value.ValueKind == JsonValueKind.True;
            return value.ValueKind is JsonValueKind.True or JsonValueKind.False;
        }
        private static bool TryInt(JsonElement value, out int result)
        {
            if (value.ValueKind == JsonValueKind.Number) return value.TryGetInt32(out result);
            result = 0;
            return false;
        }
        private static bool TryId(JsonElement value, out ulong result)
        {
            if (value.ValueKind == JsonValueKind.String)
                return ulong.TryParse(value.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out result);
            if (value.ValueKind == JsonValueKind.Number) return value.TryGetUInt64(out result);
            result = 0;
            return false;
        }
    }

    internal sealed class WireRole
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("name")] public JsonElement Name { get; set; }
        [JsonPropertyName("icon")] public JsonElement Icon { get; set; }
        [JsonPropertyName("unicode_emoji")] public JsonElement Emoji { get; set; }
        [JsonPropertyName("color")] public JsonElement Color { get; set; }
        [JsonPropertyName("colors")] public JsonElement Colors { get; set; }
        [JsonPropertyName("hoist")] public JsonElement Hoist { get; set; }
        [JsonPropertyName("mentionable")] public JsonElement Mentionable { get; set; }
        [JsonPropertyName("position")] public JsonElement Position { get; set; }
        // The Discord-compatible model does not currently expose the Fluxer member-list position.
        [JsonPropertyName("hoist_position")] public JsonElement HoistPosition { get; set; }
        [JsonPropertyName("permissions")] public JsonElement Permissions { get; set; }
        [JsonPropertyName("managed")] public JsonElement Managed { get; set; }
        [JsonPropertyName("tags")] public JsonElement Tags { get; set; }
        [JsonPropertyName("flags")] public JsonElement Flags { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireRole), TypeInfoPropertyName = "WireRole")]
    internal partial class FluxerRoleJsonContext : JsonSerializerContext { }
}
