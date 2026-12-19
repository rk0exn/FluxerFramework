using System.Text.Json;
using FluxerFramework.API;
using FluxerFramework.API.Gateway;
using FluxerFramework.Net.Rest;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class GeneratedPrivateChannelJsonTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void ScalarRecipientProfilesRetainValuesAndOptionalPresence(int type)
    {
        string json = "{\"id\":\"201\",\"type\":" + type + """
            ,"recipients":[{"id":"101","username":"alice","discriminator":"0001","avatar":null},
                            {"id":102,"username":"bob","global_name":"Bob","bot":false}]}
            """;
        using var document = JsonDocument.Parse(json);
        Assert.True(FluxerChannelJson.TryDeserialize(document.RootElement, out var channel));
        Assert.Equal(201UL, channel.Id);
        Assert.Equal((ChannelType)type, channel.Type);
        Assert.True(channel.Recipients.IsSpecified);
        Assert.Equal(2, channel.Recipients.Value.Length);
        var first = channel.Recipients.Value[0];
        Assert.Equal(101UL, first.Id);
        Assert.Equal("alice", first.Username.Value);
        Assert.Equal("0001", first.Discriminator.Value);
        Assert.True(first.Avatar.IsSpecified);
        Assert.Null(first.Avatar.Value);
        Assert.False(first.GlobalName.IsSpecified);
        var second = channel.Recipients.Value[1];
        Assert.Equal(102UL, second.Id);
        Assert.Equal("Bob", second.GlobalName.Value);
        Assert.True(second.Bot.IsSpecified);
        Assert.False(second.Bot.Value);
    }

    [Fact]
    public void EmptyAndOmittedRecipientCollectionsKeepTheirDistinction()
    {
        using var omitted = JsonDocument.Parse("""{"id":"201","type":1}""");
        Assert.True(FluxerChannelJson.TryDeserialize(omitted.RootElement, out var omittedChannel));
        Assert.False(omittedChannel.Recipients.IsSpecified);
        using var empty = JsonDocument.Parse("""{"id":"201","type":1,"recipients":[]}""");
        Assert.True(FluxerChannelJson.TryDeserialize(empty.RootElement, out var emptyChannel));
        Assert.True(emptyChannel.Recipients.IsSpecified);
        Assert.Empty(emptyChannel.Recipients.Value);
    }

    [Fact]
    public void ReadyUsesTypedPrivateChannelsWithCompleteRecipientData()
    {
        var frame = ReadyFrame("""
            [{"id":"201","type":1,"last_message_id":"301","recipients":[{"id":"101","username":"alice"}]}]
            """);
        var ready = Assert.IsType<ReadyEvent>(frame.Payload);
        var channel = Assert.Single(ready.PrivateChannels);
        Assert.Equal(201UL, channel.Id);
        Assert.Equal(301UL, channel.LastMessageId.Value);
        var recipient = Assert.Single(channel.Recipients.Value);
        Assert.Equal(101UL, recipient.Id);
        Assert.Equal("alice", recipient.Username.Value);
    }

    [Fact]
    public void ReadyPreservesAnEmptyPrivateChannelArray()
        => Assert.Empty(Assert.IsType<ReadyEvent>(ReadyFrame("[]").Payload).PrivateChannels);

    [Theory]
    [InlineData("""[{"id":"201","type":1,"recipients":[{"id":"101","future_profile":{"nested":1}}]}]""")]
    [InlineData("""[{"id":"201","type":1,"recipients":[{"id":"101"},{"id":"102","primary_guild":{"identity_guild_id":"10"}}]}]""")]
    [InlineData("""[{"id":"201","type":1,"recipients":[{"id":"101"}],"future_channel":null}]""")]
    [InlineData("""[{"id":"201","type":1,"recipients":[{"id":"invalid"}]}]""")]
    [InlineData("""[{"id":"201","type":1,"recipients":[null]}]""")]
    [InlineData("""[{"id":"201","type":1,"recipients":null}]""")]
    public void AnyUnknownOrRichNestedShapeKeepsTheEntireReadyFallback(string channels)
    {
        var frame = ReadyFrame(channels);
        var original = JObject.Parse("{\"user\":{\"id\":\"100\",\"username\":\"bot\"},\"session_id\":\"session\",\"guilds\":[],\"private_channels\":" + channels + "}");
        Assert.True(JToken.DeepEquals(original, Assert.IsType<JObject>(frame.Payload)));
    }

    [Fact]
    public void UnknownCurrentUserFieldsAlsoRetainFallback()
    {
        const string data = """{"user":{"id":"100","username":"bot","future_user":[1,2]},"guilds":[],"private_channels":[]}""";
        var frame = FluxerGatewayJson.DeserializeFrame("{\"op\":0,\"t\":\"READY\",\"d\":" + data + "}");
        Assert.True(JToken.DeepEquals(JToken.Parse(data), Assert.IsType<JObject>(frame.Payload)));
    }

    private static SocketFrame ReadyFrame(string channels)
        => FluxerGatewayJson.DeserializeFrame("{\"op\":0,\"t\":\"READY\",\"d\":{\"user\":{\"id\":\"100\",\"username\":\"bot\"},\"session_id\":\"session\",\"guilds\":[],\"private_channels\":" + channels + "}}");
}
