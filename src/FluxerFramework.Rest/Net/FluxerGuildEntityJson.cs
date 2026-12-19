using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest;

internal static class FluxerGuildEntityJson
{
    public static bool TrySticker(JsonElement element, out API.Sticker sticker)
    {
        sticker = null;
        WireSticker data;
        try { data = JsonSerializer.Deserialize(element, FluxerGuildEntityJsonContext.Default.WireSticker); }
        catch (JsonException) { return false; }
        if (data == null || data.Extra is { Count: > 0 } || !TryId(data.Id, out var id)) return false;

        var result = new API.Sticker
        {
            Id = id,
            Name = data.Name,
            Description = data.Description,
            Tags = data.Tags,
            Type = data.Type.HasValue ? (StickerType)data.Type.Value : StickerType.Guild,
            FormatType = data.Animated.HasValue
                ? (data.Animated.Value ? StickerFormatType.Gif : StickerFormatType.Png)
                : (StickerFormatType)data.FormatType.GetValueOrDefault(),
            Available = data.Available,
            SortValue = data.SortValue
        };

        if (Set(data.PackId)) { if (!TryId(data.PackId, out var value)) return false; result.PackId = value; }
        if (Set(data.GuildId)) { if (!TryId(data.GuildId, out var value)) return false; result.GuildId = value; }
        if (data.User.ValueKind == JsonValueKind.Null)
            result.User = (API.User)null;
        else if (Set(data.User))
        {
            if (!FluxerUserJson.TryDeserialize(data.User, out var user)) return false;
            result.User = user;
        }

        sticker = result;
        return true;
    }

    public static bool TryEmoji(JsonElement element, out API.Emoji emoji)
    {
        emoji = null;
        WireEmoji data;
        try { data = JsonSerializer.Deserialize(element, FluxerGuildEntityJsonContext.Default.WireEmoji); }
        catch (JsonException) { return false; }
        if (data == null || data.Extra is { Count: > 0 }) return false;

        var result = new API.Emoji { Name = data.Name };
        if (data.Id.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null))
        {
            if (!TryId(data.Id, out var id)) return false;
            result.Id = id;
        }
        if (Set(data.Animated)) { if (!TryBool(data.Animated, out var value)) return false; result.Animated = value; }
        if (Set(data.Roles)) { if (!TryIds(data.Roles, out var value)) return false; result.Roles = value; }
        if (Set(data.RequireColons)) { if (!TryBool(data.RequireColons, out var value)) return false; result.RequireColons = value; }
        if (Set(data.Managed)) { if (!TryBool(data.Managed, out var value)) return false; result.Managed = value; }
        if (Set(data.Available)) { if (!TryBool(data.Available, out var value)) return false; result.IsAvailable = value; }
        if (Set(data.User))
        {
            if (!FluxerUserJson.TryDeserialize(data.User, out var user)) return false;
            result.User = user;
        }

        emoji = result;
        return true;
    }

    public static bool TryMember(JsonElement element, out API.GuildMember member)
    {
        member = null;
        WireGuildMember data;
        try { data = JsonSerializer.Deserialize(element, FluxerGuildEntityJsonContext.Default.WireGuildMember); }
        catch (JsonException) { return false; }
        if (data == null || data.Extra is { Count: > 0 }) return false;

        var result = new API.GuildMember { Flags = (GuildUserFlags)data.Flags };
        if (Set(data.User))
        {
            if (!FluxerUserJson.TryDeserialize(data.User, out var user)) return false;
            result.User = user;
        }
        if (Set(data.Nick)) { if (!TryString(data.Nick, out var value)) return false; result.Nick = value; }
        if (Set(data.Avatar)) { if (!TryString(data.Avatar, out var value)) return false; result.Avatar = value; }
        if (Set(data.Banner)) { if (!TryString(data.Banner, out var value)) return false; result.Banner = value; }
        if (Set(data.Roles)) { if (!TryIds(data.Roles, out var value)) return false; result.Roles = value; }
        if (Set(data.JoinedAt)) { if (!TryTimestamp(data.JoinedAt, out var value)) return false; result.JoinedAt = value; }
        if (Set(data.PremiumSince)) { if (!TryTimestamp(data.PremiumSince, out var value)) return false; result.PremiumSince = value; }
        if (Set(data.TimedOutUntil)) { if (!TryTimestamp(data.TimedOutUntil, out var value)) return false; result.TimedOutUntil = value; }
        if (Set(data.Deaf)) { if (!TryBool(data.Deaf, out var value)) return false; result.Deaf = value; }
        if (Set(data.Mute)) { if (!TryBool(data.Mute, out var value)) return false; result.Mute = value; }
        if (Set(data.Pending)) { if (!TryBool(data.Pending, out var value)) return false; result.Pending = value; }

        member = result;
        return true;
    }

    private static bool Set(JsonElement value) => value.ValueKind != JsonValueKind.Undefined;

    private static bool TryId(JsonElement element, out ulong value)
    {
        if (element.ValueKind == JsonValueKind.String)
            return ulong.TryParse(element.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out value);
        if (element.ValueKind == JsonValueKind.Number) return element.TryGetUInt64(out value);
        value = 0;
        return false;
    }

    private static bool TryIds(JsonElement element, out ulong[] value)
    {
        value = null;
        if (element.ValueKind != JsonValueKind.Array) return false;
        var ids = new ulong[element.GetArrayLength()];
        int index = 0;
        foreach (var item in element.EnumerateArray())
        {
            if (!TryId(item, out ids[index])) return false;
            index++;
        }
        value = ids;
        return true;
    }

    private static bool TryTimestamp(JsonElement element, out DateTimeOffset? value)
    {
        value = null;
        if (element.ValueKind == JsonValueKind.Null) return true;
        if (element.ValueKind != JsonValueKind.String || !element.TryGetDateTimeOffset(out var timestamp)) return false;
        value = timestamp;
        return true;
    }

    private static bool TryString(JsonElement element, out string value)
    {
        value = element.ValueKind == JsonValueKind.String ? element.GetString() : null;
        return element.ValueKind is JsonValueKind.String or JsonValueKind.Null;
    }

    private static bool TryBool(JsonElement element, out bool value)
    {
        value = element.ValueKind == JsonValueKind.True;
        return element.ValueKind is JsonValueKind.True or JsonValueKind.False;
    }
}

internal sealed class WireSticker
{
    [JsonPropertyName("id")] public JsonElement Id { get; set; }
    [JsonPropertyName("pack_id")] public JsonElement PackId { get; set; }
    [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("description")] public string Description { get; set; }
    [JsonPropertyName("tags")] public string[] Tags { get; set; }
    [JsonPropertyName("type")] public int? Type { get; set; }
    [JsonPropertyName("format_type")] public int? FormatType { get; set; }
    [JsonPropertyName("animated")] public bool? Animated { get; set; }
    [JsonPropertyName("available")] public bool? Available { get; set; }
    [JsonPropertyName("sort_value")] public int? SortValue { get; set; }
    [JsonPropertyName("user")] public JsonElement User { get; set; }
    [JsonPropertyName("allow_cloning")] public bool? AllowCloning { get; set; }
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
}

internal sealed class WireEmoji
{
    [JsonPropertyName("id")] public JsonElement Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("animated")] public JsonElement Animated { get; set; }
    [JsonPropertyName("roles")] public JsonElement Roles { get; set; }
    [JsonPropertyName("require_colons")] public JsonElement RequireColons { get; set; }
    [JsonPropertyName("managed")] public JsonElement Managed { get; set; }
    [JsonPropertyName("available")] public JsonElement Available { get; set; }
    [JsonPropertyName("user")] public JsonElement User { get; set; }
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
}

internal sealed class WireGuildMember
{
    [JsonPropertyName("user")] public JsonElement User { get; set; }
    [JsonPropertyName("nick")] public JsonElement Nick { get; set; }
    [JsonPropertyName("avatar")] public JsonElement Avatar { get; set; }
    [JsonPropertyName("banner")] public JsonElement Banner { get; set; }
    [JsonPropertyName("roles")] public JsonElement Roles { get; set; }
    [JsonPropertyName("joined_at")] public JsonElement JoinedAt { get; set; }
    [JsonPropertyName("premium_since")] public JsonElement PremiumSince { get; set; }
    [JsonPropertyName("communication_disabled_until")] public JsonElement TimedOutUntil { get; set; }
    [JsonPropertyName("deaf")] public JsonElement Deaf { get; set; }
    [JsonPropertyName("mute")] public JsonElement Mute { get; set; }
    [JsonPropertyName("pending")] public JsonElement Pending { get; set; }
    [JsonPropertyName("flags")] public int Flags { get; set; }
    // The current SDK model does not expose these Fluxer profile fields.
    [JsonPropertyName("accent_color")] public JsonElement AccentColor { get; set; }
    [JsonPropertyName("profile_flags")] public JsonElement ProfileFlags { get; set; }
    [JsonPropertyName("mention_flags")] public JsonElement MentionFlags { get; set; }
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
}

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(WireEmoji))]
[JsonSerializable(typeof(WireGuildMember))]
[JsonSerializable(typeof(WireSticker))]
internal partial class FluxerGuildEntityJsonContext : JsonSerializerContext { }
