using FluxerFramework.Net.Rest;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.API.Gateway;

// Reaction and typing dispatches have fixed envelopes. A new field, a rich
// member/emoji, or a legacy burst-reaction extension retains the original JSON
// fallback instead of partially deserializing the event.
internal static class FluxerGatewayActivityJson
{
    internal static bool TryDeserialize(string type, JsonElement element, out object result)
    {
        result = null;
        WireGatewayActivity data;
        try { data = JsonSerializer.Deserialize(element, FluxerGatewayActivityJsonContext.Default.WireGatewayActivity); }
        catch (JsonException) { return false; }
        if (data == null || data.Extra is { Count: > 0 } ||
            !TryId(data.ChannelId, out var channelId) ||
            !TryGuildId(data.GuildId, out var guildId))
            return false;

        switch (type)
        {
            case "MESSAGE_REACTION_ADD":
            case "MESSAGE_REACTION_REMOVE":
                if (Set(data.Timestamp) || !TryId(data.UserId, out var reactingUserId) ||
                    !TryId(data.MessageId, out var reactionMessageId) ||
                    !TryEmoji(data.Emoji, out var reactionEmoji) ||
                    !TryMember(data.Member, out var reactionMember))
                    return false;
                result = new Reaction
                {
                    ChannelId = channelId,
                    GuildId = guildId,
                    UserId = reactingUserId,
                    MessageId = reactionMessageId,
                    Emoji = reactionEmoji,
                    Member = reactionMember
                };
                return true;

            case "MESSAGE_REACTION_REMOVE_ALL":
                if (Set(data.UserId) || Set(data.Emoji) || Set(data.Member) || Set(data.Timestamp) ||
                    !TryId(data.MessageId, out var clearedMessageId))
                    return false;
                result = new RemoveAllReactionsEvent
                {
                    ChannelId = channelId,
                    GuildId = guildId,
                    MessageId = clearedMessageId
                };
                return true;

            case "MESSAGE_REACTION_REMOVE_EMOJI":
                if (Set(data.UserId) || Set(data.Member) || Set(data.Timestamp) ||
                    !TryId(data.MessageId, out var clearedEmojiMessageId) ||
                    !TryEmoji(data.Emoji, out var clearedEmoji))
                    return false;
                result = new RemoveAllReactionsForEmoteEvent
                {
                    ChannelId = channelId,
                    GuildId = guildId,
                    MessageId = clearedEmojiMessageId,
                    Emoji = clearedEmoji
                };
                return true;

            case "TYPING_START":
                if (Set(data.MessageId) || Set(data.Emoji) ||
                    !TryId(data.UserId, out var typingUserId) ||
                    data.Timestamp.ValueKind != JsonValueKind.Number || !data.Timestamp.TryGetInt32(out var timestamp) ||
                    !TryMember(data.Member, out var typingMember))
                    return false;
                result = new TypingStartEvent
                {
                    ChannelId = channelId,
                    GuildId = guildId,
                    UserId = typingUserId,
                    Timestamp = timestamp,
                    Member = typingMember
                };
                return true;
            default:
                return false;
        }
    }

    private static bool TryEmoji(JsonElement element, out API.Emoji emoji)
    {
        emoji = null;
        return element.ValueKind == JsonValueKind.Object &&
            FluxerGuildEntityJson.TryEmoji(element, out emoji);
    }

    private static bool TryMember(JsonElement element, out Optional<GuildMember> member)
    {
        member = default;
        if (!Set(element)) return true;
        if (element.ValueKind != JsonValueKind.Object || !FluxerGuildEntityJson.TryMember(element, out var value))
            return false;
        member = value;
        return true;
    }

    private static bool TryGuildId(JsonElement element, out Optional<ulong> guildId)
    {
        guildId = default;
        if (!Set(element)) return true;
        if (!TryId(element, out var value)) return false;
        guildId = value;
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
}

internal sealed class WireGatewayActivity
{
    [JsonPropertyName("channel_id")] public JsonElement ChannelId { get; set; }
    [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
    [JsonPropertyName("user_id")] public JsonElement UserId { get; set; }
    [JsonPropertyName("message_id")] public JsonElement MessageId { get; set; }
    [JsonPropertyName("emoji")] public JsonElement Emoji { get; set; }
    [JsonPropertyName("member")] public JsonElement Member { get; set; }
    [JsonPropertyName("timestamp")] public JsonElement Timestamp { get; set; }
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
}

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(WireGatewayActivity))]
internal partial class FluxerGatewayActivityJsonContext : JsonSerializerContext { }
