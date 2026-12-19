using FluxerFramework.API;
using FluxerFramework.API.Gateway;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FluxerFramework.Tests;

public class GeneratedBulkEventJsonTests
{
    [Fact]
    public void SimpleChannelAndRoleBulkEventsUseTypedPayloads()
    {
        var channels = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"CHANNEL_UPDATE_BULK","d":{"guild_id":"11","channels":[{"id":"12","type":0,"name":"general"}]}}""");
        var channelEvent = Assert.IsType<ChannelBulkUpdateEvent>(channels.Payload);
        Assert.Equal(11UL, channelEvent.GuildId);
        Assert.Equal(12UL, Assert.Single(channelEvent.Channels).Id);

        var roles = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"GUILD_ROLE_UPDATE_BULK","d":{"guild_id":"11","roles":[{"id":"13","name":"role","permissions":"8"}]}}""");
        var roleEvent = Assert.IsType<GuildRoleBulkUpdateEvent>(roles.Payload);
        Assert.Equal(11UL, roleEvent.GuildId);
        Assert.Equal(13UL, Assert.Single(roleEvent.Roles).Id);
    }

    [Fact]
    public void NullCollectionsArePreservedAndComplexPayloadsFallBack()
    {
        var empty = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"CHANNEL_UPDATE_BULK","d":{"guild_id":"11","channels":null}}""");
        Assert.Null(Assert.IsType<ChannelBulkUpdateEvent>(empty.Payload).Channels);

        var complex = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"GUILD_ROLE_UPDATE_BULK","d":{"guild_id":"11","roles":[{"id":"13","tags":{"bot_id":"14"}}]}}""");
        Assert.IsType<JObject>(complex.Payload);

        var invalid = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"CHANNEL_UPDATE_BULK","d":{"guild_id":"11","channels":[{"id":"not-a-snowflake"}]}}""");
        Assert.IsType<JObject>(invalid.Payload);
    }

    [Fact]
    public void DeletionEventsUseTypedValuesAndRejectUnknownShapes()
    {
        var guild = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"GUILD_DELETE","d":{"id":"11","unavailable":true,"unavailable_hidden":false}}""");
        var guildEvent = Assert.IsType<ExtendedGuild>(guild.Payload);
        Assert.Equal(11UL, guildEvent.Id);
        Assert.True(guildEvent.Unavailable);

        var messages = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"MESSAGE_DELETE_BULK","d":{"guild_id":"11","channel_id":"12","ids":["13","14"]}}""");
        var messageEvent = Assert.IsType<MessageDeleteBulkEvent>(messages.Payload);
        Assert.Equal(12UL, messageEvent.ChannelId);
        Assert.Equal(new ulong[] { 13, 14 }, messageEvent.Ids);

        var unknown = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"GUILD_DELETE","d":{"id":"11","unexpected":"value"}}""");
        Assert.IsType<JObject>(unknown.Payload);
        var invalid = FluxerGatewayJson.DeserializeFrame("""{"op":0,"t":"MESSAGE_DELETE_BULK","d":{"channel_id":"12","ids":["invalid"]}}""");
        Assert.IsType<JObject>(invalid.Payload);
    }
}
