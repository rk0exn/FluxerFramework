using System;
using FluxerFramework.API;
using FluxerFramework.API.Gateway;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class GeneratedGatewayActivityJsonTests
{
    [Theory]
    [InlineData("MESSAGE_REACTION_ADD")]
    [InlineData("MESSAGE_REACTION_REMOVE")]
    public void GuildReactionPreservesMemberAndOmittedAnimation(string type)
    {
        var frame = Frame(type, """
            {"channel_id":"12","guild_id":11,"message_id":"13","user_id":14,
             "emoji":{"id":"15","name":"wave"},
             "member":{"user":{"id":"14","username":"alice"},"nick":null,"roles":["16"],"joined_at":"2026-01-01T00:00:00Z"}}
            """);
        var data = Assert.IsType<API.Gateway.Reaction>(frame.Payload);
        Assert.Equal(12UL, data.ChannelId);
        Assert.Equal(11UL, data.GuildId.Value);
        Assert.Equal(13UL, data.MessageId);
        Assert.Equal(14UL, data.UserId);
        Assert.Equal(15UL, data.Emoji.Id);
        Assert.Equal("wave", data.Emoji.Name);
        Assert.False(data.Emoji.Animated.IsSpecified);
        Assert.False(data.IsBurst);
        Assert.False(data.BurstColors.IsSpecified);
        Assert.Equal(ReactionType.Normal, data.Type);
        var member = data.Member.Value;
        Assert.Equal(14UL, member.User.Id);
        Assert.Equal("alice", member.User.Username.Value);
        Assert.True(member.Nick.IsSpecified);
        Assert.Null(member.Nick.Value);
        Assert.Equal(new ulong[] { 16 }, member.Roles.Value);
        Assert.Equal(DateTimeOffset.Parse("2026-01-01T00:00:00Z"), member.JoinedAt.Value);
    }

    [Theory]
    [InlineData("MESSAGE_REACTION_ADD")]
    [InlineData("MESSAGE_REACTION_REMOVE")]
    public void PrivateUnicodeReactionDoesNotInventGuildOrMember(string type)
    {
        var data = Assert.IsType<API.Gateway.Reaction>(Frame(type,
            """{"channel_id":"12","message_id":"13","user_id":"14","emoji":{"id":null,"name":"👍"}}""").Payload);
        Assert.False(data.GuildId.IsSpecified);
        Assert.False(data.Member.IsSpecified);
        Assert.Null(data.Emoji.Id);
        Assert.Equal("👍", data.Emoji.Name);
    }

    [Fact]
    public void ReactionClearModelsRetainKnownFields()
    {
        var all = Assert.IsType<RemoveAllReactionsEvent>(Frame("MESSAGE_REACTION_REMOVE_ALL",
            """{"channel_id":"12","message_id":"13","guild_id":"11"}""").Payload);
        Assert.Equal(12UL, all.ChannelId);
        Assert.Equal(13UL, all.MessageId);
        Assert.Equal(11UL, all.GuildId.Value);

        var emoji = Assert.IsType<RemoveAllReactionsForEmoteEvent>(Frame("MESSAGE_REACTION_REMOVE_EMOJI",
            """{"channel_id":12,"message_id":13,"emoji":{"id":15,"name":"wave","animated":true}}""").Payload);
        Assert.Equal(12UL, emoji.ChannelId);
        Assert.Equal(13UL, emoji.MessageId);
        Assert.False(emoji.GuildId.IsSpecified);
        Assert.Equal(15UL, emoji.Emoji.Id);
        Assert.True(emoji.Emoji.Animated.Value);
    }

    [Fact]
    public void TypingPreservesTimestampAndMember()
    {
        var data = Assert.IsType<TypingStartEvent>(Frame("TYPING_START", """
            {"channel_id":"12","guild_id":"11","user_id":"14","timestamp":1793491200,
             "member":{"user":{"id":"14","username":"alice"},"roles":[],"mute":false}}
            """).Payload);
        Assert.Equal(12UL, data.ChannelId);
        Assert.Equal(11UL, data.GuildId.Value);
        Assert.Equal(14UL, data.UserId);
        Assert.Equal(1793491200, data.Timestamp);
        Assert.Equal("alice", data.Member.Value.User.Username.Value);
        Assert.True(data.Member.Value.Mute.IsSpecified);
        Assert.False(data.Member.Value.Mute.Value);
    }

    [Theory]
    [InlineData("MESSAGE_REACTION_ADD", """{"channel_id":"12","message_id":"13","user_id":"14","emoji":{"name":"👍"},"session_id":"session"}""")]
    [InlineData("MESSAGE_REACTION_ADD", """{"channel_id":"12","message_id":"13","user_id":"14","emoji":{"name":"👍"},"burst":true,"burst_colors":["#123456"]}""")]
    [InlineData("MESSAGE_REACTION_REMOVE", """{"channel_id":"12","message_id":"13","user_id":"14","emoji":{"name":"👍","future_emoji":{"value":1}}}""")]
    [InlineData("MESSAGE_REACTION_REMOVE", """{"channel_id":"12","message_id":"13","user_id":"14","emoji":{"name":"👍"},"member":{"user":{"id":"14"},"future_member":[1,2]}}""")]
    [InlineData("MESSAGE_REACTION_REMOVE_ALL", """{"channel_id":"12","message_id":"13","unknown":[1,2]}""")]
    [InlineData("MESSAGE_REACTION_REMOVE_EMOJI", """{"channel_id":"12","message_id":"13","emoji":{"name":"👍"},"member":{"user":{"id":"14"}}}""")]
    [InlineData("TYPING_START", """{"channel_id":"12","user_id":"14","timestamp":1793491200,"future":null}""")]
    public void RichOrUnrepresentablePayloadsKeepOriginalFallback(string type, string json)
    {
        var payload = Assert.IsType<JObject>(Frame(type, json).Payload);
        Assert.True(JToken.DeepEquals(JToken.Parse(json), payload));
    }

    [Theory]
    [InlineData("MESSAGE_REACTION_ADD", """{"channel_id":"bad","message_id":"13","user_id":"14","emoji":{"name":"👍"}}""")]
    [InlineData("MESSAGE_REACTION_REMOVE", """{"channel_id":"12","message_id":"13","emoji":{"name":"👍"}}""")]
    [InlineData("MESSAGE_REACTION_REMOVE_ALL", """{"channel_id":"12","message_id":null}""")]
    [InlineData("MESSAGE_REACTION_REMOVE_EMOJI", """{"channel_id":"12","message_id":"13","emoji":null}""")]
    [InlineData("TYPING_START", """{"channel_id":"12","user_id":"14","timestamp":2147483648}""")]
    [InlineData("TYPING_START", """{"channel_id":"12","user_id":"14","timestamp":1.5}""")]
    [InlineData("TYPING_START", """{"channel_id":"12","user_id":"14","timestamp":1793491200,"member":null}""")]
    public void InvalidKnownShapesUseFallback(string type, string json)
        => Assert.IsType<JObject>(Frame(type, json).Payload);

    private static SocketFrame Frame(string type, string data)
        => FluxerGatewayJson.DeserializeFrame("{\"op\":0,\"s\":4,\"t\":\"" + type + "\",\"d\":" + data + "}");
}
