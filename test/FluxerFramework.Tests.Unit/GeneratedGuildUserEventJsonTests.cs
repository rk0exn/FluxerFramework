using System;
using System.Text.Json;
using FluxerFramework.API;
using FluxerFramework.API.Gateway;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class GeneratedGuildUserEventJsonTests
{
    [Theory]
    [InlineData("GUILD_MEMBER_REMOVE")]
    [InlineData("GUILD_BAN_ADD")]
    [InlineData("GUILD_BAN_REMOVE")]
    public void GuildEventsSupportDocumentedIdOnlyUser(string type)
    {
        var payload = Frame(type, """{"guild_id":"11","user":{"id":14}}""").Payload;
        var (guildId, user) = GuildUser(payload, type);
        Assert.Equal(11UL, guildId);
        Assert.Equal(14UL, user.Id);
        Assert.False(user.Username.IsSpecified);
        Assert.False(user.Avatar.IsSpecified);
    }

    [Theory]
    [InlineData("GUILD_MEMBER_REMOVE")]
    [InlineData("GUILD_BAN_ADD")]
    [InlineData("GUILD_BAN_REMOVE")]
    public void GuildEventsPreserveScalarUserValuesAndOptionalPresence(string type)
    {
        var (guildId, user) = GuildUser(Frame(type, """
            {"guild_id":11,"user":{"id":"14","username":"alice","avatar":null,"bot":false,"global_name":"Alice"}}
            """).Payload, type);
        Assert.Equal(11UL, guildId);
        Assert.Equal(14UL, user.Id);
        Assert.Equal("alice", user.Username.Value);
        Assert.True(user.Avatar.IsSpecified);
        Assert.Null(user.Avatar.Value);
        Assert.True(user.Bot.IsSpecified);
        Assert.False(user.Bot.Value);
        Assert.Equal("Alice", user.GlobalName.Value);
        Assert.False(user.Discriminator.IsSpecified);
    }

    [Theory]
    [InlineData("CHANNEL_RECIPIENT_ADD")]
    [InlineData("CHANNEL_RECIPIENT_REMOVE")]
    public void RecipientEventsPreservePartialUser(string type)
    {
        var data = Assert.IsType<RecipientEvent>(Frame(type,
            """{"channel_id":12,"user":{"id":"14","username":"alice","avatar":null}}""").Payload);
        Assert.Equal(12UL, data.ChannelId);
        Assert.Equal(14UL, data.User.Id);
        Assert.Equal("alice", data.User.Username.Value);
        Assert.True(data.User.Avatar.IsSpecified);
        Assert.Null(data.User.Avatar.Value);
        Assert.False(data.User.GlobalName.IsSpecified);
    }

    [Fact]
    public void ChunkPreservesMembersFlagsTimestampsAndNullableValues()
    {
        var data = Assert.IsType<GuildMembersChunkEvent>(Frame("GUILD_MEMBERS_CHUNK", """
            {"guild_id":"11","chunk_index":1,"chunk_count":3,"members":[
              {"user":{"id":"14","username":"alice"},"nick":null,"avatar":"avatar","banner":null,
               "roles":["16",17],"joined_at":"2026-01-01T12:34:56+09:00","premium_since":null,
               "communication_disabled_until":"2026-12-01T00:00:00Z","mute":false,"deaf":true,"pending":false,"flags":1},
              {"user":{"id":15}}]}
            """).Payload);
        Assert.Equal(11UL, data.GuildId);
        Assert.Equal(1, data.ChunkIndex);
        Assert.Equal(3, data.ChunkCount);
        Assert.Equal(2, data.Members.Length);
        var member = data.Members[0];
        Assert.Equal(14UL, member.User.Id);
        Assert.Equal("alice", member.User.Username.Value);
        Assert.True(member.Nick.IsSpecified);
        Assert.Null(member.Nick.Value);
        Assert.Equal("avatar", member.Avatar.Value);
        Assert.True(member.Banner.IsSpecified);
        Assert.Null(member.Banner.Value);
        Assert.Equal(new ulong[] { 16, 17 }, member.Roles.Value);
        Assert.Equal(DateTimeOffset.Parse("2026-01-01T12:34:56+09:00"), member.JoinedAt.Value);
        Assert.True(member.PremiumSince.IsSpecified);
        Assert.Null(member.PremiumSince.Value);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T00:00:00Z"), member.TimedOutUntil.Value);
        Assert.True(member.Mute.IsSpecified);
        Assert.False(member.Mute.Value);
        Assert.True(member.Deaf.Value);
        Assert.False(member.Pending.Value);
        Assert.Equal((GuildUserFlags)1, member.Flags);
        Assert.Equal(15UL, data.Members[1].User.Id);
        Assert.False(data.Members[1].Roles.IsSpecified);
        Assert.False(data.Members[1].JoinedAt.IsSpecified);
    }

    [Theory]
    [InlineData("""{"guild_id":"11","members":[]}""")]
    [InlineData("""{"guild_id":"11","members":[],"chunk_index":null,"chunk_count":null}""")]
    public void EmptyChunkKeepsNullableMetadata(string json)
    {
        var data = Assert.IsType<GuildMembersChunkEvent>(Frame("GUILD_MEMBERS_CHUNK", json).Payload);
        Assert.Equal(11UL, data.GuildId);
        Assert.Empty(data.Members);
        Assert.Null(data.ChunkIndex);
        Assert.Null(data.ChunkCount);
    }

    [Fact]
    public void SnowflakesRetainFullUnsignedRange()
    {
        var data = Assert.IsType<RecipientEvent>(Frame("CHANNEL_RECIPIENT_ADD",
            """{"channel_id":18446744073709551615,"user":{"id":"18446744073709551615"}}""").Payload);
        Assert.Equal(ulong.MaxValue, data.ChannelId);
        Assert.Equal(ulong.MaxValue, data.User.Id);
    }

    [Theory]
    [InlineData("GUILD_MEMBER_REMOVE", """{"guild_id":"11","user":{"id":"14"},"future":null}""")]
    [InlineData("GUILD_BAN_ADD", """{"guild_id":"11","user":{"id":"14","future_profile":{"nested":[1,2]}}}""")]
    [InlineData("GUILD_BAN_REMOVE", """{"guild_id":"11","user":{"id":"14","primary_guild":{"identity_guild_id":"20"}}}""")]
    [InlineData("CHANNEL_RECIPIENT_ADD", """{"channel_id":"12","user":{"id":"14","avatar_decoration_data":{"asset":"hash"}}}""")]
    [InlineData("CHANNEL_RECIPIENT_REMOVE", """{"channel_id":"12","user":{"id":"14"},"guild_id":null}""")]
    [InlineData("GUILD_MEMBER_REMOVE", """{"guild_id":"11","user":{"id":"14"},"channel_id":"12"}""")]
    [InlineData("GUILD_BAN_ADD", """{"guild_id":"11","user":{"id":"14"},"members":[]}""")]
    [InlineData("GUILD_BAN_REMOVE", """{"guild_id":"11","user":{"id":"14"},"chunk_count":null}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[],"presences":[]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[],"nonce":"request"}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":{"id":"14"},"future_member":{"nested":1}}]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":{"id":"14","future_profile":[1,2]}}]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":{"id":"14"},"accent_color":null}]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":{"id":"14"},"profile_flags":0}]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":{"id":"14"},"mention_flags":0}]}""")]
    public void RichOrUnmodeledPayloadsKeepEntireOriginalJson(string type, string json)
        => Assert.True(JToken.DeepEquals(JToken.Parse(json), Assert.IsType<JObject>(Frame(type, json).Payload)));

    [Theory]
    [InlineData("GUILD_MEMBER_REMOVE", """{"guild_id":-1,"user":{"id":"14"}}""")]
    [InlineData("GUILD_BAN_ADD", """{"guild_id":null,"user":{"id":"14"}}""")]
    [InlineData("GUILD_BAN_REMOVE", """{"guild_id":"11","user":null}""")]
    [InlineData("CHANNEL_RECIPIENT_ADD", """{"user":{"id":"14"}}""")]
    [InlineData("CHANNEL_RECIPIENT_REMOVE", """{"channel_id":"12","user":{"username":"alice"}}""")]
    [InlineData("GUILD_MEMBER_REMOVE", """{"guild_id":"11","user":{"id":"invalid"}}""")]
    [InlineData("GUILD_BAN_ADD", """{"guild_id":"11","user":{"id":1.5}}""")]
    [InlineData("CHANNEL_RECIPIENT_REMOVE", """{"channel_id":"12","user":[]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":null}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11"}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[null]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":null}]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":{"username":"alice"}}]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":{"id":"invalid"}}]}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[],"chunk_index":2147483648}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[],"chunk_count":"1"}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[],"chunk_count":1.5}""")]
    [InlineData("GUILD_MEMBERS_CHUNK", """{"guild_id":"11","members":[{"user":{"id":"14"},"roles":null}]}""")]
    public void MalformedRequiredOrNestedDataKeepsEntireOriginalJson(string type, string json)
        => Assert.True(JToken.DeepEquals(JToken.Parse(json), Assert.IsType<JObject>(Frame(type, json).Payload)));

    [Fact]
    public void UnrelatedDispatchIsNotAcceptedByProfile()
    {
        using var document = JsonDocument.Parse("""{"guild_id":"11","user":{"id":"14"}}""");
        Assert.False(FluxerGuildUserEventJson.TryDeserialize("GUILD_MEMBER_ADD", document.RootElement, out var result));
        Assert.Null(result);
    }

    private static (ulong GuildId, API.User User) GuildUser(object payload, string type)
    {
        if (type == "GUILD_MEMBER_REMOVE")
        {
            var data = Assert.IsType<GuildMemberRemoveEvent>(payload);
            return (data.GuildId, data.User);
        }
        var ban = Assert.IsType<GuildBanEvent>(payload);
        return (ban.GuildId, ban.User);
    }

    private static SocketFrame Frame(string type, string data)
        => FluxerGatewayJson.DeserializeFrame("{\"op\":0,\"s\":4,\"t\":\"" + type + "\",\"d\":" + data + "}");
}
