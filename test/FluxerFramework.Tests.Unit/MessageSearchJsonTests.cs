using System;
using System.IO;
using System.Text;
using System.Text.Json;
using FluxerFramework.Net.Rest;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class MessageSearchJsonTests
{
    [Fact]
    public void SearchSerializesNativeContextAndArraysWithoutQueryStringEscaping()
    {
        var args = new SearchGuildMessages
        {
            Content = "日本語 & \"quoted\"",
            ChannelIds = new ulong[] { 10, 20 },
            AuthorIds = new ulong[] { 30 },
            UserMentionIds = new ulong[] { 40 },
            AuthorFilterUsers = true,
            AuthorFilterBots = true,
            EveryoneMention = false,
            IsPinned = false,
            MinMessageId = 50,
            MaxMessageId = 60,
            SortAlgorithm = SortAlgorithm.Relevance,
            SortDirection = SortDirection.Ascending,
            IncludeNsfw = true
        };
        using var document = JsonDocument.Parse(FluxerMessageSearchJson.Serialize(400, args, 2));
        var body = document.RootElement;
        Assert.Equal("400", body.GetProperty("context_guild_id").GetString());
        Assert.Equal(25, body.GetProperty("hits_per_page").GetInt32());
        Assert.Equal(2, body.GetProperty("page").GetInt32());
        Assert.Equal(args.Content.Value, body.GetProperty("content").GetString());
        Assert.Equal("20", body.GetProperty("channel_ids")[1].GetString());
        Assert.Equal("30", body.GetProperty("author_id")[0].GetString());
        Assert.Equal("40", body.GetProperty("mentions")[0].GetString());
        Assert.Equal("bot", body.GetProperty("author_type")[1].GetString());
        Assert.Equal("50", body.GetProperty("min_id").GetString());
        Assert.Equal("60", body.GetProperty("max_id").GetString());
        Assert.False(body.GetProperty("mention_everyone").GetBoolean());
        Assert.False(body.GetProperty("pinned").GetBoolean());
        Assert.Equal("relevance", body.GetProperty("sort_by").GetString());
        Assert.Equal("asc", body.GetProperty("sort_order").GetString());
        Assert.True(body.GetProperty("include_nsfw").GetBoolean());
        Assert.False(body.TryGetProperty("offset", out _));
        Assert.False(body.TryGetProperty("limit", out _));
    }

    [Fact]
    public void DefaultsOmitUnspecifiedFilters()
    {
        using var document = JsonDocument.Parse(FluxerMessageSearchJson.Serialize(400, new SearchGuildMessages(), 1));
        Assert.False(document.RootElement.TryGetProperty("content", out _));
        Assert.False(document.RootElement.TryGetProperty("author_type", out _));
        Assert.False(document.RootElement.TryGetProperty("pinned", out _));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void UnsupportedFiltersAreRejected(int filter)
    {
        var args = new SearchGuildMessages();
        switch (filter)
        {
            case 0: args.Slop = 0; break;
            case 1: args.RoleMentionIds = new ulong[] { 10 }; break;
            case 2: args.RepliedToUserIds = new ulong[] { 10 }; break;
            case 3: args.RepliedToMessageIds = new ulong[] { 10 }; break;
        }
        Assert.Throws<NotSupportedException>(() => FluxerMessageSearchJson.Serialize(400, args, 1));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(26, 0)]
    [InlineData(25, -1)]
    [InlineData(25, 9976)]
    public void InvalidWindowsAreRejected(int limit, int offset)
        => Assert.Throws<ArgumentOutOfRangeException>(() => FluxerMessageSearchJson.Serialize(400,
            new SearchGuildMessages { Limit = limit, Offset = offset }, 1));

    [Fact]
    public void NativeFlatResponsePreservesTotalAndMessages()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("""{"messages":[{"id":"10"}],"channels":[],"total":123,"hits_per_page":25,"page":1}"""));
        var result = FluxerMessageSearchJson.Deserialize(stream);
        Assert.Equal(123, result.Total);
        Assert.Equal("10", result.Messages[0].GetProperty("id").GetString());
        Assert.Equal(JsonValueKind.Array, result.Channels.ValueKind);
        Assert.False(result.Indexing);
    }

    [Fact]
    public void NativeIndexingIsDistinctFromEmptyResults()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("""{"indexing":true}"""));
        var result = FluxerMessageSearchJson.Deserialize(stream);
        Assert.True(result.Indexing);
        Assert.Equal(JsonValueKind.Undefined, result.Messages.ValueKind);
    }
}
