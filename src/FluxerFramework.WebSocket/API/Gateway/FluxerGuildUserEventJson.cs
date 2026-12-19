using FluxerFramework.Net.Rest;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.API.Gateway;

// These member, ban and group-recipient envelopes have closed shapes. Unknown
// fields and rich profiles retain the original JSON for the legacy serializer.
internal static class FluxerGuildUserEventJson
{
    internal static bool TryDeserialize(string type, JsonElement element, out object result)
    {
        result = null;
        WireGuildUserEvent data;
        try { data = JsonSerializer.Deserialize(element, FluxerGuildUserEventJsonContext.Default.WireGuildUserEvent); }
        catch (JsonException) { return false; }
        if (data == null || data.Extra is { Count: > 0 }) return false;

        if (type == "GUILD_MEMBERS_CHUNK")
        {
            if (Set(data.User) || Set(data.ChannelId) || !TryId(data.GuildId, out var guildId) ||
                !TryMembers(data.Members, out var members) ||
                !TryOptionalInt(data.ChunkIndex, out var chunkIndex) ||
                !TryOptionalInt(data.ChunkCount, out var chunkCount))
                return false;
            result = new GuildMembersChunkEvent
            {
                GuildId = guildId,
                Members = members,
                ChunkIndex = chunkIndex,
                ChunkCount = chunkCount
            };
            return true;
        }

        if (Set(data.Members) || Set(data.ChunkIndex) || Set(data.ChunkCount) ||
            !TryUser(data.User, out var user))
            return false;

        switch (type)
        {
            case "GUILD_MEMBER_REMOVE":
            case "GUILD_BAN_ADD":
            case "GUILD_BAN_REMOVE":
                if (Set(data.ChannelId) || !TryId(data.GuildId, out var guildId)) return false;
                result = type == "GUILD_MEMBER_REMOVE"
                    ? new GuildMemberRemoveEvent { GuildId = guildId, User = user }
                    : new GuildBanEvent { GuildId = guildId, User = user };
                return true;
            case "CHANNEL_RECIPIENT_ADD":
            case "CHANNEL_RECIPIENT_REMOVE":
                if (Set(data.GuildId) || !TryId(data.ChannelId, out var channelId)) return false;
                result = new RecipientEvent { ChannelId = channelId, User = user };
                return true;
            default:
                return false;
        }
    }

    private static bool TryMembers(JsonElement element, out GuildMember[] members)
    {
        members = null;
        if (element.ValueKind != JsonValueKind.Array) return false;
        foreach (var member in element.EnumerateArray())
        {
            if (member.ValueKind != JsonValueKind.Object ||
                !TryProperty(member, "user", out var user) || !HasUserId(user))
                return false;
            foreach (var property in member.EnumerateObject())
            {
                // The common member reader recognizes these Fluxer fields but
                // the SDK member model cannot represent their values.
                if (property.Name.Equals("accent_color", StringComparison.OrdinalIgnoreCase) ||
                    property.Name.Equals("profile_flags", StringComparison.OrdinalIgnoreCase) ||
                    property.Name.Equals("mention_flags", StringComparison.OrdinalIgnoreCase))
                    return false;
            }
        }
        return FluxerArrayJson.TryMembers(element, out members);
    }

    private static bool TryUser(JsonElement element, out User user)
    {
        user = null;
        return HasUserId(element) && FluxerUserJson.TryDeserialize(element, out user) && user != null;
    }

    private static bool HasUserId(JsonElement element)
        => element.ValueKind == JsonValueKind.Object && TryProperty(element, "id", out var id) && TryId(id, out _);

    private static bool TryProperty(JsonElement element, string name, out JsonElement value)
    {
        value = default;
        foreach (var property in element.EnumerateObject())
            if (property.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                value = property.Value;
        return Set(value);
    }

    private static bool TryOptionalInt(JsonElement element, out int? result)
    {
        result = null;
        if (element.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) return true;
        if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out var value)) return false;
        result = value;
        return true;
    }

    private static bool Set(JsonElement element) => element.ValueKind != JsonValueKind.Undefined;

    private static bool TryId(JsonElement element, out ulong result)
    {
        if (element.ValueKind == JsonValueKind.String)
            return ulong.TryParse(element.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out result);
        if (element.ValueKind == JsonValueKind.Number) return element.TryGetUInt64(out result);
        result = 0;
        return false;
    }
}

internal sealed class WireGuildUserEvent
{
    [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
    [JsonPropertyName("channel_id")] public JsonElement ChannelId { get; set; }
    [JsonPropertyName("user")] public JsonElement User { get; set; }
    [JsonPropertyName("members")] public JsonElement Members { get; set; }
    [JsonPropertyName("chunk_index")] public JsonElement ChunkIndex { get; set; }
    [JsonPropertyName("chunk_count")] public JsonElement ChunkCount { get; set; }
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
}

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(WireGuildUserEvent))]
internal partial class FluxerGuildUserEventJsonContext : JsonSerializerContext { }
