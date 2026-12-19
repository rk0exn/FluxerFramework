using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest
{
    // Restricted to a simple message schema; any additional field or non-empty
    // complex collection deliberately falls back to the original converter.
    internal static class FluxerIncomingMessageJson
    {
        public static bool TryDeserialize(JsonElement element, out API.Message message)
        {
            message = null;
            WireIncomingMessage data;
            try { data = JsonSerializer.Deserialize(element, FluxerIncomingMessageJsonContext.Default.WireIncomingMessage); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 }) return false;
            var result = new API.Message();
            if (Set(data.Id)) { if (!TryId(data.Id, out var value)) return false; result.Id = value; }
            if (Set(data.ChannelId)) { if (!TryId(data.ChannelId, out var value)) return false; result.ChannelId = value; }
            if (Set(data.GuildId)) { if (!TryId(data.GuildId, out var value)) return false; result.GuildId = value; }
            if (Set(data.WebhookId)) { if (!TryId(data.WebhookId, out var value)) return false; result.WebhookId = value; }
            if (Set(data.Type)) { if (!TryInt(data.Type, out var value)) return false; result.Type = (MessageType)value; }
            if (Set(data.Flags)) { if (!TryInt(data.Flags, out var value)) return false; result.Flags = (MessageFlags)value; }
            if (Set(data.Author))
            {
                if (!FluxerUserJson.TryDeserialize(data.Author, out var author)) return false;
                result.Author = author;
            }
            if (Set(data.Member))
            {
                if (!FluxerGuildEntityJson.TryMember(data.Member, out var member)) return false;
                result.Member = member;
            }
            if (Set(data.Content)) { if (!TryString(data.Content, out var value)) return false; result.Content = value; }
            if (Set(data.Timestamp))
            {
                if (data.Timestamp.ValueKind != JsonValueKind.String || !data.Timestamp.TryGetDateTimeOffset(out var value)) return false;
                result.Timestamp = value;
            }
            if (Set(data.EditedTimestamp))
            {
                if (data.EditedTimestamp.ValueKind == JsonValueKind.Null) result.EditedTimestamp = (DateTimeOffset?)null;
                else if (data.EditedTimestamp.ValueKind == JsonValueKind.String && data.EditedTimestamp.TryGetDateTimeOffset(out var value)) result.EditedTimestamp = (DateTimeOffset?)value;
                else return false;
            }
            if (Set(data.Tts)) { if (!TryBool(data.Tts, out var value)) return false; result.IsTextToSpeech = value; }
            if (Set(data.MentionEveryone)) { if (!TryBool(data.MentionEveryone, out var value)) return false; result.MentionEveryone = value; }
            if (Set(data.Pinned)) { if (!TryBool(data.Pinned, out var value)) return false; result.Pinned = value; }
            if (Set(data.Mentions))
            {
                if (!FluxerArrayJson.TryUsers(data.Mentions, out var users)) return false;
                result.UserMentions = users;
            }
            if (Set(data.Attachments)) { if (!EmptyArray(data.Attachments)) return false; result.Attachments = Array.Empty<API.Attachment>(); }
            if (Set(data.Embeds)) { if (!EmptyArray(data.Embeds)) return false; result.Embeds = Array.Empty<API.Embed>(); }
            if (Set(data.Components)) { if (!EmptyArray(data.Components)) return false; result.Components = Array.Empty<IMessageComponent>(); }
            if (Set(data.StickerItems) && Set(data.Stickers)) return false;
            var stickers = Set(data.Stickers) ? data.Stickers : data.StickerItems;
            if (Set(stickers))
            {
                if (!FluxerArrayJson.TryArray(stickers, TryStickerItem, out API.StickerItem[] items)) return false;
                result.StickerItems = items;
            }
            if (Set(data.Reactions))
            {
                if (!FluxerArrayJson.TryArray(data.Reactions, TryReaction, out API.Reaction[] reactions)) return false;
                result.Reactions = reactions;
            }
            if (Set(data.RoleMentions))
            {
                if (data.RoleMentions.ValueKind != JsonValueKind.Array) return false;
                var roles = new List<ulong>();
                foreach (var item in data.RoleMentions.EnumerateArray())
                {
                    if (!TryId(item, out var role)) return false;
                    roles.Add(role);
                }
                result.RoleMentions = roles.ToArray();
            }
            message = result;
            return true;
        }

        private static bool TryStickerItem(JsonElement element, out API.StickerItem sticker)
        {
            sticker = null;
            WireMessageSticker data;
            try { data = JsonSerializer.Deserialize(element, FluxerIncomingMessageJsonContext.Default.WireMessageSticker); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 } || !TryId(data.Id, out var id)) return false;
            var format = (StickerFormatType)data.FormatType;
            if (Set(data.Animated))
            {
                if (!TryBool(data.Animated, out var animated)) return false;
                format = animated ? StickerFormatType.Gif : StickerFormatType.Png;
            }
            sticker = new API.StickerItem { Id = id, Name = data.Name, FormatType = format };
            return true;
        }

        private static bool TryReaction(JsonElement element, out API.Reaction reaction)
        {
            reaction = null;
            WireMessageReaction data;
            try { data = JsonSerializer.Deserialize(element, FluxerIncomingMessageJsonContext.Default.WireMessageReaction); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 } || !Set(data.Emoji) ||
                !FluxerGuildEntityJson.TryEmoji(data.Emoji, out var emoji)) return false;
            reaction = new API.Reaction { Count = data.Count, Me = data.Me, Emoji = emoji };
            return true;
        }

        private static bool Set(JsonElement value) => value.ValueKind != JsonValueKind.Undefined;
        private static bool EmptyArray(JsonElement value) => value.ValueKind == JsonValueKind.Array && value.GetArrayLength() == 0;
        private static bool TryInt(JsonElement element, out int value)
        {
            if (element.ValueKind == JsonValueKind.Number) return element.TryGetInt32(out value);
            value = 0;
            return false;
        }
        private static bool TryBool(JsonElement element, out bool value)
        {
            value = element.ValueKind == JsonValueKind.True;
            return element.ValueKind is JsonValueKind.True or JsonValueKind.False;
        }
        private static bool TryString(JsonElement element, out string value)
        {
            if (element.ValueKind == JsonValueKind.String) { value = element.GetString(); return true; }
            value = null;
            return element.ValueKind == JsonValueKind.Null;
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

    internal sealed class WireIncomingMessage
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("type")] public JsonElement Type { get; set; }
        [JsonPropertyName("channel_id")] public JsonElement ChannelId { get; set; }
        [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
        [JsonPropertyName("webhook_id")] public JsonElement WebhookId { get; set; }
        [JsonPropertyName("author")] public JsonElement Author { get; set; }
        [JsonPropertyName("member")] public JsonElement Member { get; set; }
        [JsonPropertyName("content")] public JsonElement Content { get; set; }
        [JsonPropertyName("timestamp")] public JsonElement Timestamp { get; set; }
        [JsonPropertyName("edited_timestamp")] public JsonElement EditedTimestamp { get; set; }
        [JsonPropertyName("tts")] public JsonElement Tts { get; set; }
        [JsonPropertyName("mention_everyone")] public JsonElement MentionEveryone { get; set; }
        [JsonPropertyName("mentions")] public JsonElement Mentions { get; set; }
        [JsonPropertyName("mention_roles")] public JsonElement RoleMentions { get; set; }
        [JsonPropertyName("attachments")] public JsonElement Attachments { get; set; }
        [JsonPropertyName("embeds")] public JsonElement Embeds { get; set; }
        [JsonPropertyName("components")] public JsonElement Components { get; set; }
        [JsonPropertyName("stickers")] public JsonElement Stickers { get; set; }
        [JsonPropertyName("sticker_items")] public JsonElement StickerItems { get; set; }
        [JsonPropertyName("reactions")] public JsonElement Reactions { get; set; }
        [JsonPropertyName("pinned")] public JsonElement Pinned { get; set; }
        [JsonPropertyName("flags")] public JsonElement Flags { get; set; }
        // Neither field is currently exposed by the Discord-compatible model.
        [JsonPropertyName("nonce")] public JsonElement Nonce { get; set; }
        [JsonPropertyName("users")] public JsonElement ReferencedUsers { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    internal sealed class WireMessageSticker
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("format_type")] public int FormatType { get; set; }
        [JsonPropertyName("animated")] public JsonElement Animated { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    internal sealed class WireMessageReaction
    {
        [JsonPropertyName("count")] public int Count { get; set; }
        [JsonPropertyName("me")] public bool Me { get; set; }
        [JsonPropertyName("emoji")] public JsonElement Emoji { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireIncomingMessage), TypeInfoPropertyName = "WireIncomingMessage")]
    [JsonSerializable(typeof(WireMessageSticker))]
    [JsonSerializable(typeof(WireMessageReaction))]
    internal partial class FluxerIncomingMessageJsonContext : JsonSerializerContext
    {
    }
}
