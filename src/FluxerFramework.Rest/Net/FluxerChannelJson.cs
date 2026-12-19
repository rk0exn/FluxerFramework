using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest
{
    // Scalar fields, fixed recipient profiles and permission overwrites are
    // mapped. A rich/unknown nested shape retains the original JSON fallback.
    internal static class FluxerChannelJson
    {
        public static bool TryDeserialize(JsonElement element, out API.Channel channel)
        {
            channel = null;
            WireChannel data;
            try { data = JsonSerializer.Deserialize(element, FluxerChannelJsonContext.Default.WireChannel); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 }) return false;
            var result = new API.Channel();
            if (Set(data.Id)) { if (!TryId(data.Id, out var value)) return false; result.Id = value; }
            if (Set(data.Type)) { if (!TryInt(data.Type, out var value)) return false; result.Type = (ChannelType)value; }
            if (Set(data.LastMessageId) && data.LastMessageId.ValueKind != JsonValueKind.Null)
            { if (!TryId(data.LastMessageId, out var value)) return false; result.LastMessageId = value; }
            if (Set(data.ParentId) && data.ParentId.ValueKind != JsonValueKind.Null)
            { if (!TryId(data.ParentId, out var value)) return false; result.CategoryId = value; }
            if (Set(data.GuildId)) { if (!TryId(data.GuildId, out var value)) return false; result.GuildId = value; }
            if (Set(data.Name)) { if (!TryString(data.Name, out var value)) return false; result.Name = value; }
            if (Set(data.Topic)) { if (!TryString(data.Topic, out var value)) return false; result.Topic = value; }
            if (Set(data.LinkUrl)) { if (!TryString(data.LinkUrl, out var value)) return false; result.LinkUrl = value; }
            if (Set(data.Icon)) { if (!TryString(data.Icon, out var value)) return false; result.Icon = value; }
            if (Set(data.RtcRegion)) { if (!TryString(data.RtcRegion, out var value)) return false; result.RTCRegion = value; }
            if (Set(data.Status)) { if (!TryString(data.Status, out var value)) return false; result.Status = value; }
            if (Set(data.Position)) { if (!TryInt(data.Position, out var value)) return false; result.Position = value; }
            if (Set(data.RateLimit)) { if (!TryInt(data.RateLimit, out var value)) return false; result.SlowMode = value; }
            if (Set(data.Bitrate)) { if (!TryInt(data.Bitrate, out var value)) return false; result.Bitrate = value; }
            if (Set(data.UserLimit)) { if (!TryInt(data.UserLimit, out var value)) return false; result.UserLimit = value; }
            if (Set(data.VideoQualityMode)) { if (!TryInt(data.VideoQualityMode, out var value)) return false; result.VideoQualityMode = (VideoQualityMode)value; }
            if (Set(data.OwnerId)) { if (!TryId(data.OwnerId, out var value)) return false; result.OwnerId = value; }
            if (Set(data.MessageCount)) { if (!TryInt(data.MessageCount, out var value)) return false; result.MessageCount = value; }
            if (Set(data.MemberCount)) { if (!TryInt(data.MemberCount, out var value)) return false; result.MemberCount = value; }
            if (Set(data.AutoArchiveDuration)) { if (!TryInt(data.AutoArchiveDuration, out var value)) return false; result.AutoArchiveDuration = (ThreadArchiveDuration)value; }
            if (Set(data.ThreadRateLimit)) { if (!TryInt(data.ThreadRateLimit, out var value)) return false; result.ThreadRateLimitPerUser = value; }
            if (Set(data.ForumLayout)) { if (!TryInt(data.ForumLayout, out var value)) return false; result.DefaultForumLayout = (ForumLayout)value; }
            if (Set(data.SortOrder))
            {
                if (data.SortOrder.ValueKind == JsonValueKind.Null) result.DefaultSortOrder = (ForumSortOrder?)null;
                else if (TryInt(data.SortOrder, out var value)) result.DefaultSortOrder = (ForumSortOrder?)value;
                else return false;
            }
            if (Set(data.Flags)) { if (!TryInt(data.Flags, out var value)) return false; result.Flags = (ChannelFlags)value; }
            if (Set(data.Nsfw)) { if (!TryBool(data.Nsfw, out var value)) return false; result.Nsfw = value; }
            if (Set(data.ModeratorsSeeAnonymousVotes))
            {
                if (!TryBool(data.ModeratorsSeeAnonymousVotes, out var value)) return false;
                result.ModeratorsSeeAnonymousVotes = value;
            }
            if (Set(data.LastPinTimestamp))
            {
                if (data.LastPinTimestamp.ValueKind == JsonValueKind.Null) result.LastPinTimestamp = (DateTimeOffset?)null;
                else if (data.LastPinTimestamp.ValueKind == JsonValueKind.String && data.LastPinTimestamp.TryGetDateTimeOffset(out var value)) result.LastPinTimestamp = (DateTimeOffset?)value;
                else return false;
            }
            if (Set(data.PermissionOverwrites))
            {
                if (!TryOverwrites(data.PermissionOverwrites, out var overwrites)) return false;
                result.PermissionOverwrites = overwrites;
            }
            if (Set(data.Recipients))
            {
                if (!FluxerArrayJson.TryUsers(data.Recipients, out var recipients) ||
                    Array.Exists(recipients, static recipient => recipient == null)) return false;
                result.Recipients = recipients;
            }
            channel = result;
            return true;
        }

        private static bool Set(JsonElement value) => value.ValueKind != JsonValueKind.Undefined;
        private static bool TryOverwrites(JsonElement element, out API.Overwrite[] overwrites)
        {
            overwrites = null;
            if (element.ValueKind != JsonValueKind.Array) return false;
            WirePermissionOverwrite[] items;
            try { items = JsonSerializer.Deserialize(element, FluxerChannelJsonContext.Default.WirePermissionOverwriteArray); }
            catch (JsonException) { return false; }
            if (items == null) return false;
            var result = new API.Overwrite[items.Length];
            for (int i = 0; i < items.Length; i++)
            {
                var item = items[i];
                if (item == null || item.Extra is { Count: > 0 } || !TryId(item.Id, out var id) ||
                    !TryInt(item.Type, out var type) || type is not (0 or 1) ||
                    !TryPermissionBits(item.Allow, out var allow) || !TryPermissionBits(item.Deny, out var deny))
                    return false;
                result[i] = new API.Overwrite { TargetId = id, TargetType = (PermissionTarget)type, Allow = allow, Deny = deny };
            }
            overwrites = result;
            return true;
        }

        private static bool TryPermissionBits(JsonElement element, out string value)
        {
            value = null;
            if (element.ValueKind == JsonValueKind.String)
            {
                value = element.GetString();
                return ulong.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out _);
            }
            if (element.ValueKind == JsonValueKind.Number && element.TryGetUInt64(out var number))
            {
                value = number.ToString(CultureInfo.InvariantCulture);
                return true;
            }
            return false;
        }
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

    internal sealed class WireChannel
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("type")] public JsonElement Type { get; set; }
        [JsonPropertyName("last_message_id")] public JsonElement LastMessageId { get; set; }
        [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
        [JsonPropertyName("name")] public JsonElement Name { get; set; }
        [JsonPropertyName("position")] public JsonElement Position { get; set; }
        [JsonPropertyName("permission_overwrites")] public JsonElement PermissionOverwrites { get; set; }
        [JsonPropertyName("parent_id")] public JsonElement ParentId { get; set; }
        [JsonPropertyName("topic")] public JsonElement Topic { get; set; }
        [JsonPropertyName("url")] public JsonElement LinkUrl { get; set; }
        [JsonPropertyName("icon")] public JsonElement Icon { get; set; }
        [JsonPropertyName("rtc_region")] public JsonElement RtcRegion { get; set; }
        [JsonPropertyName("status")] public JsonElement Status { get; set; }
        [JsonPropertyName("bitrate")] public JsonElement Bitrate { get; set; }
        [JsonPropertyName("user_limit")] public JsonElement UserLimit { get; set; }
        [JsonPropertyName("video_quality_mode")] public JsonElement VideoQualityMode { get; set; }
        [JsonPropertyName("owner_id")] public JsonElement OwnerId { get; set; }
        [JsonPropertyName("message_count")] public JsonElement MessageCount { get; set; }
        [JsonPropertyName("member_count")] public JsonElement MemberCount { get; set; }
        [JsonPropertyName("default_auto_archive_duration")] public JsonElement AutoArchiveDuration { get; set; }
        [JsonPropertyName("default_thread_rate_limit_per_user")] public JsonElement ThreadRateLimit { get; set; }
        [JsonPropertyName("default_forum_layout")] public JsonElement ForumLayout { get; set; }
        [JsonPropertyName("default_sort_order")] public JsonElement SortOrder { get; set; }
        [JsonPropertyName("last_pin_timestamp")] public JsonElement LastPinTimestamp { get; set; }
        [JsonPropertyName("nsfw")] public JsonElement Nsfw { get; set; }
        [JsonPropertyName("moderators_see_anonymous_votes")] public JsonElement ModeratorsSeeAnonymousVotes { get; set; }
        // Fluxer fields not exposed by the existing Discord-compatible model.
        [JsonPropertyName("nsfw_override")] public JsonElement NsfwOverride { get; set; }
        [JsonPropertyName("content_warning_level")] public JsonElement ContentWarningLevel { get; set; }
        [JsonPropertyName("content_warning_text")] public JsonElement ContentWarningText { get; set; }
        [JsonPropertyName("voice_connection_limit")] public JsonElement VoiceConnectionLimit { get; set; }
        [JsonPropertyName("rtc_p2p")] public JsonElement RtcP2p { get; set; }
        [JsonPropertyName("rate_limit_per_user")] public JsonElement RateLimit { get; set; }
        [JsonPropertyName("recipients")] public JsonElement Recipients { get; set; }
        [JsonPropertyName("flags")] public JsonElement Flags { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    internal sealed class WirePermissionOverwrite
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        [JsonPropertyName("type")] public JsonElement Type { get; set; }
        [JsonPropertyName("allow")] public JsonElement Allow { get; set; }
        [JsonPropertyName("deny")] public JsonElement Deny { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireChannel), TypeInfoPropertyName = "WireChannel")]
    [JsonSerializable(typeof(WirePermissionOverwrite[]), TypeInfoPropertyName = "WirePermissionOverwriteArray")]
    internal partial class FluxerChannelJsonContext : JsonSerializerContext
    {
    }
}
