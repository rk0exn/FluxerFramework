using System;
using FluxerFramework.API;
using FluxerFramework.API.Gateway;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class GeneratedVoiceEventJsonTests
{
    [Fact]
    public void VoiceStatePreservesDocumentedFieldsAndMember()
    {
        var state = Assert.IsType<VoiceState>(Frame("VOICE_STATE_UPDATE", """
            {"guild_id":"11","channel_id":12,"user_id":"14","session_id":"session","connection_id":"connection",
             "member":{"user":{"id":"14","username":"alice","avatar_color":null,"system":false,"mention_flags":2},"nick":null,"roles":["16"]},
             "mute":true,"deaf":false,"self_mute":false,"self_deaf":true,"self_video":true,"self_stream":true,
             "suppress":true,"request_to_speak_timestamp":"2026-01-01T12:34:56+09:00",
             "is_mobile":false,"viewer_stream_keys":[],"e2ee_capable":true,"p2p":false,"version":42}
            """).Payload);
        Assert.Equal(11UL, state.GuildId);
        Assert.Equal(12UL, state.ChannelId);
        Assert.Equal(14UL, state.UserId);
        Assert.Equal("session", state.SessionId);
        Assert.Equal("connection", state.ConnectionId);
        Assert.Equal("alice", state.Member.Value.User.Username.Value);
        Assert.True(state.Member.Value.Nick.IsSpecified);
        Assert.Null(state.Member.Value.Nick.Value);
        Assert.Equal(new ulong[] { 16 }, state.Member.Value.Roles.Value);
        Assert.True(state.Mute);
        Assert.False(state.Deaf);
        Assert.False(state.SelfMute);
        Assert.True(state.SelfDeaf && state.SelfVideo && state.SelfStream && state.Suppress);
        Assert.Equal(DateTimeOffset.Parse("2026-01-01T12:34:56+09:00"), state.RequestToSpeakTimestamp.Value);
    }

    [Fact]
    public void PrivateVoiceLeaveKeepsNullAndOptionalPresence()
    {
        var state = Assert.IsType<VoiceState>(Frame("VOICE_STATE_UPDATE", """
            {"guild_id":null,"channel_id":null,"user_id":18446744073709551615,
             "connection_id":"connection","member":null,"request_to_speak_timestamp":null}
            """).Payload);
        Assert.Null(state.GuildId);
        Assert.Null(state.ChannelId);
        Assert.Equal(ulong.MaxValue, state.UserId);
        Assert.True(state.Member.IsSpecified);
        Assert.Null(state.Member.Value);
        Assert.True(state.RequestToSpeakTimestamp.IsSpecified);
        Assert.Null(state.RequestToSpeakTimestamp.Value);
        Assert.False(state.SelfMute);

        var sparse = Assert.IsType<VoiceState>(Frame("VOICE_STATE_UPDATE", """{"user_id":"1"}""").Payload);
        Assert.False(sparse.Member.IsSpecified);
        Assert.False(sparse.RequestToSpeakTimestamp.IsSpecified);
    }

    [Fact]
    public void VoiceGrantRetainsConnectionAndEncryptionData()
    {
        var grant = Assert.IsType<VoiceServerUpdateEvent>(Frame("VOICE_SERVER_UPDATE", """
            {"guild_id":"11","channel_id":12,"connection_id":"connection","token":"fixture-token",
             "endpoint":"wss://example.invalid","e2ee_key":"fixture-key","room":"room","shard":null}
            """).Payload);
        Assert.Equal(11UL, grant.GuildId);
        Assert.Equal(12UL, grant.ChannelId);
        Assert.Equal("connection", grant.ConnectionId);
        Assert.Equal("wss://example.invalid", grant.Endpoint);
        Assert.Equal("fixture-token", grant.Token);
        Assert.Equal("fixture-key", grant.E2eeKey);
        Assert.False(grant.PeerToPeer);
        Assert.Equal("room", grant.Room);
        Assert.Null(grant.Shard);

        var p2p = Assert.IsType<VoiceServerUpdateEvent>(Frame("VOICE_SERVER_UPDATE", """
            {"channel_id":"12","connection_id":"connection","p2p":true,"ice_servers":[{"urls":["stun:example.invalid"]}]}
            """).Payload);
        Assert.Equal(0UL, p2p.GuildId);
        Assert.True(p2p.PeerToPeer);
        Assert.Null(p2p.Token);
    }

    [Fact]
    public void VoiceStatusPreservesNullableStatus()
    {
        var status = Assert.IsType<VoiceChannelStatusUpdateEvent>(Frame("VOICE_CHANNEL_STATUS_UPDATE",
            """{"id":"12","guild_id":11,"status":null}""").Payload);
        Assert.Equal(12UL, status.Id);
        Assert.Equal(11UL, status.GuildId);
        Assert.Null(status.Status);
    }

    [Theory]
    [InlineData("VOICE_STATE_UPDATE", """{"user_id":"1","future":{"value":2}}""")]
    [InlineData("VOICE_STATE_UPDATE", """{"user_id":"1","member":{"user":{"id":"1"},"future_member":true}}""")]
    [InlineData("VOICE_STATE_UPDATE", """{"user_id":"1","self_mute":"true"}""")]
    [InlineData("VOICE_STATE_UPDATE", """{"user_id":"bad"}""")]
    [InlineData("VOICE_SERVER_UPDATE", """{"channel_id":"1","token":"fixture-token","future":42}""")]
    [InlineData("VOICE_CHANNEL_STATUS_UPDATE", """{"id":"1","status":42}""")]
    public void UnsupportedShapesKeepTheOriginalJson(string type, string json)
    {
        var payload = Assert.IsType<JObject>(Frame(type, json).Payload);
        Assert.True(JToken.DeepEquals(JToken.Parse(json), payload));
    }

    private static SocketFrame Frame(string type, string data)
        => FluxerGatewayJson.DeserializeFrame("{\"op\":0,\"s\":4,\"t\":\"" + type + "\",\"d\":" + data + "}");
}
