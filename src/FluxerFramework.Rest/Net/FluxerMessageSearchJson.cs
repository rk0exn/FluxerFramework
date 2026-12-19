using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest;

// Keep the original offset-based public API while speaking Fluxer's page-based API.
internal static class FluxerMessageSearchJson
{
    internal const int PageSize = 25;

    internal static string Serialize(ulong guildId, SearchGuildMessages args, int page)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentOutOfRangeException.ThrowIfZero(guildId);
        int limit = args.Limit.GetValueOrDefault(PageSize);
        int offset = args.Offset.GetValueOrDefault(0);
        if (limit < 0 || limit > PageSize)
            throw new ArgumentOutOfRangeException(nameof(args.Limit), "Message-search limits must be between 0 and 25.");
        if (offset < 0 || offset > DiscordConfig.MaxGuildMessageSearchOffset)
            throw new ArgumentOutOfRangeException(nameof(args.Offset), "Message-search offsets must be between 0 and 9975.");
        if (page < 1 || page > 400)
            throw new ArgumentOutOfRangeException(nameof(page));
        if (args.Slop.IsSpecified || args.RoleMentionIds.IsSpecified ||
            args.RepliedToUserIds.IsSpecified || args.RepliedToMessageIds.IsSpecified)
            throw new NotSupportedException("Slop, role-mention, and reply filters cannot be represented by Fluxer's message-search API.");
        if (args.Content.IsSpecified && (string.IsNullOrEmpty(args.Content.Value) || args.Content.Value.Length > 1024))
            throw new ArgumentException("A message-search query must contain between 1 and 1024 characters.", nameof(args.Content));

        var authorTypes = new List<string>();
        if (args.AuthorFilterUsers.GetValueOrDefault(false)) authorTypes.Add("user");
        if (args.AuthorFilterBots.GetValueOrDefault(false)) authorTypes.Add("bot");
        if (args.AuthorFilterWebhooks.GetValueOrDefault(false)) authorTypes.Add("webhook");
        var request = new WireMessageSearchRequest
        {
            GuildId = guildId.ToString(CultureInfo.InvariantCulture),
            Page = page,
            HitsPerPage = PageSize,
            Content = args.Content.IsSpecified ? args.Content.Value : null,
            ChannelIds = Ids(args.ChannelIds, 500, nameof(args.ChannelIds)),
            AuthorIds = Ids(args.AuthorIds, 100, nameof(args.AuthorIds)),
            Mentions = Ids(args.UserMentionIds, 100, nameof(args.UserMentionIds)),
            AuthorTypes = authorTypes.Count == 0 ? null : authorTypes.ToArray(),
            MinId = args.MinMessageId.IsSpecified ? args.MinMessageId.Value.ToString(CultureInfo.InvariantCulture) : null,
            MaxId = args.MaxMessageId.IsSpecified ? args.MaxMessageId.Value.ToString(CultureInfo.InvariantCulture) : null,
            MentionEveryone = args.EveryoneMention.IsSpecified ? args.EveryoneMention.Value : null,
            Pinned = args.IsPinned.IsSpecified ? args.IsPinned.Value : null,
            IncludeNsfw = args.IncludeNsfw.IsSpecified ? args.IncludeNsfw.Value : null,
            SortBy = args.SortAlgorithm.IsSpecified ? args.SortAlgorithm.Value switch
            {
                SortAlgorithm.Timestamp => "timestamp",
                SortAlgorithm.Relevance => "relevance",
                _ => throw new ArgumentOutOfRangeException(nameof(args.SortAlgorithm))
            } : null,
            SortOrder = args.SortDirection.IsSpecified ? args.SortDirection.Value switch
            {
                SortDirection.Ascending => "asc",
                SortDirection.Descending => "desc",
                _ => throw new ArgumentOutOfRangeException(nameof(args.SortDirection))
            } : null
        };
        return JsonSerializer.Serialize(request, FluxerMessageSearchJsonContext.Default.WireMessageSearchRequest);
    }

    internal static WireMessageSearchResponse Deserialize(Stream stream)
        => JsonSerializer.Deserialize(stream, FluxerMessageSearchJsonContext.Default.WireMessageSearchResponse)
           ?? throw new JsonException("Fluxer returned an empty message-search response.");

    private static string[] Ids(Optional<IEnumerable<ulong>> value, int maximum, string name)
    {
        if (!value.IsSpecified) return null;
        if (value.Value == null) throw new ArgumentNullException(name);
        var ids = value.Value.ToArray();
        if (ids.Length > maximum || ids.Any(id => id == 0))
            throw new ArgumentException($"{name} must contain at most {maximum} nonzero IDs.", name);
        return ids.Select(id => id.ToString(CultureInfo.InvariantCulture)).ToArray();
    }
}

internal sealed class WireMessageSearchRequest
{
    [JsonPropertyName("context_guild_id")] public string GuildId { get; set; }
    [JsonPropertyName("hits_per_page")] public int HitsPerPage { get; set; }
    [JsonPropertyName("page")] public int Page { get; set; }
    [JsonPropertyName("content")] public string Content { get; set; }
    [JsonPropertyName("channel_ids")] public string[] ChannelIds { get; set; }
    [JsonPropertyName("author_id")] public string[] AuthorIds { get; set; }
    [JsonPropertyName("author_type")] public string[] AuthorTypes { get; set; }
    [JsonPropertyName("mentions")] public string[] Mentions { get; set; }
    [JsonPropertyName("min_id")] public string MinId { get; set; }
    [JsonPropertyName("max_id")] public string MaxId { get; set; }
    [JsonPropertyName("mention_everyone")] public bool? MentionEveryone { get; set; }
    [JsonPropertyName("pinned")] public bool? Pinned { get; set; }
    [JsonPropertyName("include_nsfw")] public bool? IncludeNsfw { get; set; }
    [JsonPropertyName("sort_by")] public string SortBy { get; set; }
    [JsonPropertyName("sort_order")] public string SortOrder { get; set; }
}

internal sealed class WireMessageSearchResponse
{
    [JsonPropertyName("messages")] public JsonElement Messages { get; set; }
    [JsonPropertyName("channels")] public JsonElement Channels { get; set; }
    [JsonPropertyName("threads")] public JsonElement Threads { get; set; }
    [JsonPropertyName("members")] public JsonElement Members { get; set; }
    [JsonPropertyName("total")] public int Total { get; set; }
    [JsonPropertyName("indexing")] public bool Indexing { get; set; }
}

[JsonSourceGenerationOptions(DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(WireMessageSearchRequest))]
[JsonSerializable(typeof(WireMessageSearchResponse))]
internal partial class FluxerMessageSearchJsonContext : JsonSerializerContext
{
}
