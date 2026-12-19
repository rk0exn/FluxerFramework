using System;
using System.IO;
using System.Text;
using System.Text.Json;
using FluxerFramework.Net.Rest;
using FluxerFramework.Rest;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class MemberSearchJsonTests
{
    [Fact]
    public void DefaultSearchUsesFluxerDefaults()
    {
        Assert.Equal("{}", FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2()));
    }

    [Theory]
    [InlineData(MemberSearchV2SortType.MemberSinceNewestFirst, "desc")]
    [InlineData(MemberSearchV2SortType.MemberSinceOldestFirst, "asc")]
    public void JoinDateSortUsesNativeNames(MemberSearchV2SortType sort, string order)
    {
        using var json = JsonDocument.Parse(FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2 { Sort = sort }));
        Assert.Equal("joinedAt", json.RootElement.GetProperty("sort_by").GetString());
        Assert.Equal(order, json.RootElement.GetProperty("sort_order").GetString());
    }

    [Fact]
    public void AndRolesAndSingleTextQueryAreTranslated()
    {
        var filter = new MemberSearchFilter
        {
            RoleIds = new MemberSearchSnowflakeQuery { AndQuery = new ulong[] { 10, 20 } },
            Usernames = new MemberSearchStringQuery { OrQuery = new[] { "ada" } }
        };
        using var json = JsonDocument.Parse(FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2 { Limit = 40, AndQuery = filter.ToModel() }));
        Assert.Equal("10", json.RootElement.GetProperty("role_ids")[0].GetString());
        Assert.Equal("20", json.RootElement.GetProperty("role_ids")[1].GetString());
        Assert.Equal("ada", json.RootElement.GetProperty("query").GetString());
        Assert.Equal(40, json.RootElement.GetProperty("limit").GetInt32());
        Assert.False(json.RootElement.TryGetProperty("and_query", out _));
    }

    [Theory]
    [InlineData(1501, 3999, 2, 3)]
    [InlineData(-3999, -1501, -3, -2)]
    [InlineData(2000, 3000, 2, 3)]
    public void DateRangeConvertsInclusiveMillisecondsToSeconds(long start, long end, long expectedStart, long expectedEnd)
    {
        var filter = new MemberSearchFilter
        {
            GuildJoinedAt = new MemberSearchIntQuery { Range = new MemberSearchV2Range { GreaterThanOrEqual = start, LessThanOrEqual = end } }
        };
        using var json = JsonDocument.Parse(FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2 { AndQuery = filter.ToModel() }));
        Assert.Equal(expectedStart, json.RootElement.GetProperty("joined_at_gte").GetInt64());
        Assert.Equal(expectedEnd, json.RootElement.GetProperty("joined_at_lte").GetInt64());
    }

    [Theory]
    [InlineData(JoinSourceType.GuildCreator, 0)]
    [InlineData(JoinSourceType.InviteCode, 1)]
    [InlineData(JoinSourceType.VanityUrl, 2)]
    [InlineData(JoinSourceType.BotInvite, 3)]
    [InlineData(JoinSourceType.AdminForceAdd, 4)]
    [InlineData(JoinSourceType.ServerDiscovery, 6)]
    public void JoinSourceValuesMapByMeaning(JoinSourceType source, int expectedWireValue)
    {
        var filter = new MemberSearchFilter
        {
            JoinSourceType = new MemberSearchIntQuery { OrQuery = new[] { (int)source } }
        };
        using var json = JsonDocument.Parse(FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2 { AndQuery = filter.ToModel() }));
        Assert.Equal(expectedWireValue, json.RootElement.GetProperty("join_source_type")[0].GetInt32());

        using var stream = ResponseStream(expectedWireValue);
        Assert.Equal(source, Assert.Single(FluxerMemberSearchJson.Deserialize(stream).Members).JoinSourceType);
    }

    [Fact]
    public void FlatResponseMapsMemberAndIndexingState()
    {
        using var stream = ResponseStream(3);
        var result = FluxerMemberSearchJson.Deserialize(stream);
        var match = Assert.Single(result.Members);
        Assert.Equal(10UL, result.GuildId);
        Assert.Equal(20UL, match.Member.User.Id);
        Assert.Equal("ada", match.Member.User.Username.Value);
        Assert.Equal("Ada", match.Member.User.GlobalName.Value);
        Assert.True(match.Member.User.Bot.Value);
        Assert.Null(match.Member.Nick.Value);
        Assert.Equal(new ulong[] { 30 }, match.Member.Roles.Value);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1755158400), match.Member.JoinedAt.Value);
        Assert.Equal("code", match.InviteCode);
        Assert.Equal(40UL, match.InviterId);
        Assert.True(result.Indexing);
        Assert.Equal(1, result.PageResultCount);
        Assert.Equal(50, result.TotalResultCount);
    }

    [Fact]
    public void UnknownNativeJoinSourceRemainsUnknown()
    {
        using var stream = ResponseStream(999);
        Assert.Equal(JoinSourceType.Unknown, Assert.Single(FluxerMemberSearchJson.Deserialize(stream).Members).JoinSourceType);
    }

    [Fact]
    public void UnsupportedPredicatesFailBeforeSending()
    {
        Assert.Throws<NotSupportedException>(() => FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2
        {
            After = new API.Rest.MemberSearchPaginationFilter { UserId = 10, GuildJoinedAt = 1000 }
        }));
        Assert.Throws<NotSupportedException>(() => FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2
        {
            Sort = MemberSearchV2SortType.JoinedDiscordNewestFirst
        }));
        Assert.Throws<NotSupportedException>(() => SerializeFilter(new MemberSearchFilter { IsPending = false }));
        Assert.Throws<NotSupportedException>(() => SerializeFilter(new MemberSearchFilter { SafetySignals = new MemberSearchV2SafetySignalsProperties() }));
        Assert.Throws<NotSupportedException>(() => SerializeFilter(new MemberSearchFilter
        {
            RoleIds = new MemberSearchSnowflakeQuery { OrQuery = new ulong[] { 10, 20 } }
        }));
        Assert.Throws<NotSupportedException>(() => SerializeFilter(new MemberSearchFilter
        {
            Usernames = new MemberSearchStringQuery { OrQuery = new[] { "ada", "grace" } }
        }));
        Assert.Throws<NotSupportedException>(() => FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2
        {
            OrQuery = new MemberSearchFilter { Usernames = new MemberSearchStringQuery { OrQuery = new[] { "ada" } } }.ToModel()
        }));
        Assert.Throws<NotSupportedException>(() => SerializeFilter(new MemberSearchFilter
        {
            JoinSourceType = new MemberSearchIntQuery { OrQuery = new[] { (int)JoinSourceType.Integration } }
        }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1001)]
    public void InvalidLimitFailsBeforeSending(int limit)
        => Assert.Throws<ArgumentOutOfRangeException>(() => FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2 { Limit = limit }));

    [Fact]
    public void OriginalDefaultLimitIsSplitIntoNativePages()
    {
        using var json = JsonDocument.Parse(FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2 { Limit = 1000 }, offset: 100));
        Assert.Equal(100, json.RootElement.GetProperty("limit").GetInt32());
        Assert.Equal(100, json.RootElement.GetProperty("offset").GetInt32());
    }

    private static string SerializeFilter(MemberSearchFilter filter)
        => FluxerMemberSearchJson.Serialize(new API.Rest.SearchGuildMembersParamsV2 { AndQuery = filter.ToModel() });

    private static MemoryStream ResponseStream(int source)
        => new(Encoding.UTF8.GetBytes($$$"""
            {"guild_id":"10","members":[{"user_id":"20","username":"ada","discriminator":"0042","global_name":"Ada","nickname":null,"role_ids":["30"],"joined_at":1755158400,"is_bot":true,"supplemental":{"join_source_type":{{{source}}},"source_invite_code":"code","inviter_id":"40"}}],"page_result_count":1,"total_result_count":50,"indexing":true}
            """));
}
