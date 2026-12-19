using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest
{
    // The common scalar user response is a fixed shape. Complex profile objects
    // and unconventional scalar encodings fall back to the existing serializer.
    internal static class FluxerUserJson
    {
        public static bool TryDeserialize(Stream stream, out API.User user)
        {
            WireUser data;
            try { data = JsonSerializer.Deserialize(stream, FluxerUserJsonContext.Default.WireUser); }
            catch (JsonException) { user = null; return false; }
            return TryMap(data, out user);
        }

        public static bool TryDeserialize(JsonElement element, out API.User user)
        {
            WireUser data;
            try { data = JsonSerializer.Deserialize(element, FluxerUserJsonContext.Default.WireUser); }
            catch (JsonException) { user = null; return false; }
            return TryMap(data, out user);
        }

        private static bool TryMap(WireUser data, out API.User user)
        {
            user = null;
            if (data == null) return true;
            if (data.Extra is { Count: > 0 }) return false;

            var result = new API.User();
            if (Specified(data.Id))
            {
                if (!TryId(data.Id, out var id)) return false;
                result.Id = id;
            }
            if (Specified(data.Username)) { if (!TryString(data.Username, out var value)) return false; result.Username = value; }
            if (Specified(data.Discriminator)) { if (!TryString(data.Discriminator, out var value)) return false; result.Discriminator = value; }
            if (Specified(data.Avatar)) { if (!TryString(data.Avatar, out var value)) return false; result.Avatar = value; }
            if (Specified(data.Banner)) { if (!TryString(data.Banner, out var value)) return false; result.Banner = value; }
            if (Specified(data.GlobalName)) { if (!TryString(data.GlobalName, out var value)) return false; result.GlobalName = value; }
            if (Specified(data.Email)) { if (!TryString(data.Email, out var value)) return false; result.Email = value; }
            if (Specified(data.Locale)) { if (!TryString(data.Locale, out var value)) return false; result.Locale = value; }
            if (Specified(data.Bot)) { if (!TryBool(data.Bot, out var value)) return false; result.Bot = value; }
            if (Specified(data.Verified)) { if (!TryBool(data.Verified, out var value)) return false; result.Verified = value; }
            if (Specified(data.MfaEnabled)) { if (!TryBool(data.MfaEnabled, out var value)) return false; result.MfaEnabled = value; }
            if (Specified(data.Flags)) { if (data.Flags.ValueKind != JsonValueKind.Number || !data.Flags.TryGetInt32(out var value)) return false; result.Flags = (UserProperties)value; }
            if (Specified(data.PublicFlags)) { if (data.PublicFlags.ValueKind != JsonValueKind.Number || !data.PublicFlags.TryGetInt32(out var value)) return false; result.PublicFlags = (UserProperties)value; }
            if (Specified(data.PremiumType)) { if (data.PremiumType.ValueKind != JsonValueKind.Number || !data.PremiumType.TryGetInt32(out var value)) return false; result.PremiumType = (PremiumType)value; }
            if (Specified(data.AccentColor))
            {
                if (data.AccentColor.ValueKind == JsonValueKind.Null) result.AccentColor = (uint?)null;
                else if (data.AccentColor.ValueKind == JsonValueKind.Number && data.AccentColor.TryGetUInt32(out var value)) result.AccentColor = (uint?)value;
                else return false;
            }
            if (Specified(data.BannerColor))
            {
                if (data.BannerColor.ValueKind == JsonValueKind.Null) result.BannerColor = (Color?)null;
                else if (data.BannerColor.ValueKind == JsonValueKind.Number && data.BannerColor.TryGetUInt32(out var numericColor) && numericColor <= Color.MaxDecimalValue)
                    result.BannerColor = (Color?)new Color(numericColor);
                else if (data.BannerColor.ValueKind == JsonValueKind.String &&
                    uint.TryParse(data.BannerColor.GetString()?.TrimStart('#'), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value) && value <= Color.MaxDecimalValue)
                    result.BannerColor = (Color?)new Color(value);
                else return false;
            }
            if (Specified(data.AvatarDecoration))
            {
                if (data.AvatarDecoration.ValueKind != JsonValueKind.Null) return false;
                result.AvatarDecoration = (API.AvatarDecorationData)null;
            }
            if (Specified(data.PrimaryGuild))
            {
                if (data.PrimaryGuild.ValueKind != JsonValueKind.Null) return false;
                result.PrimaryGuild = (API.PrimaryGuild)null;
            }
            user = result;
            return true;
        }

        private static bool Specified(JsonElement element) => element.ValueKind != JsonValueKind.Undefined;
        private static bool TryString(JsonElement element, out string value)
        {
            if (element.ValueKind == JsonValueKind.String) { value = element.GetString(); return true; }
            value = null;
            return element.ValueKind == JsonValueKind.Null;
        }
        private static bool TryBool(JsonElement element, out bool value)
        {
            value = element.ValueKind == JsonValueKind.True;
            return element.ValueKind == JsonValueKind.True || element.ValueKind == JsonValueKind.False;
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

    internal sealed class WireUser
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("username")] public JsonElement Username { get; set; }
        [JsonPropertyName("discriminator")] public JsonElement Discriminator { get; set; }
        [JsonPropertyName("bot")] public JsonElement Bot { get; set; }
        [JsonPropertyName("avatar")] public JsonElement Avatar { get; set; }
        // These documented Fluxer fields are not present in Discord.NET's user model.
        // The legacy deserializer ignores them too; keeping them out of Extra
        // lets otherwise representable partial users use generated metadata.
        [JsonPropertyName("avatar_color")] public JsonElement AvatarColor { get; set; }
        [JsonPropertyName("system")] public JsonElement System { get; set; }
        [JsonPropertyName("mention_flags")] public JsonElement MentionFlags { get; set; }
        [JsonPropertyName("banner")] public JsonElement Banner { get; set; }
        [JsonPropertyName("banner_color")] public JsonElement BannerColor { get; set; }
        [JsonPropertyName("accent_color")] public JsonElement AccentColor { get; set; }
        [JsonPropertyName("global_name")] public JsonElement GlobalName { get; set; }
        [JsonPropertyName("avatar_decoration_data")] public JsonElement AvatarDecoration { get; set; }
        [JsonPropertyName("primary_guild")] public JsonElement PrimaryGuild { get; set; }
        [JsonPropertyName("verified")] public JsonElement Verified { get; set; }
        [JsonPropertyName("email")] public JsonElement Email { get; set; }
        [JsonPropertyName("mfa_enabled")] public JsonElement MfaEnabled { get; set; }
        [JsonPropertyName("flags")] public JsonElement Flags { get; set; }
        [JsonPropertyName("premium_type")] public JsonElement PremiumType { get; set; }
        [JsonPropertyName("locale")] public JsonElement Locale { get; set; }
        [JsonPropertyName("public_flags")] public JsonElement PublicFlags { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireUser), TypeInfoPropertyName = "WireUser")]
    internal partial class FluxerUserJsonContext : JsonSerializerContext
    {
    }
}
