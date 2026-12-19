using System;
using System.Linq;
using System.Text.Json;
using FluxerFramework.API;
using FluxerFramework.API.Gateway;
using FluxerFramework.Net.Converters;
using FluxerFramework.Net.Rest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class GeneratedChannelOverwriteJsonTests
{
    private static readonly JsonSerializerSettings Legacy = new() { ContractResolver = new DiscordContractResolver() };

    [Fact]
    public void RealisticChannelRetainsRoleAndUserOverwritesAcrossJsonPaths()
    {
        const string json = """
            {"id":"12","guild_id":"11","type":0,"name":"general","position":0,"nsfw":false,
             "nsfw_override":null,"content_warning_level":0,"content_warning_text":null,
             "moderators_see_anonymous_votes":false,
             "permission_overwrites":[
               {"id":"14","type":0,"allow":"2048","deny":"0"},
               {"id":14,"type":1,"allow":0,"deny":"18446744073709551615"}]}
            """;
        using var document = JsonDocument.Parse(json);
        Assert.True(FluxerChannelJson.TryDeserialize(document.RootElement, out var generated));
        var legacy = JsonConvert.DeserializeObject<Channel>(json, Legacy)!;
        Assert.False(generated.ModeratorsSeeAnonymousVotes.Value);
        Assert.Equal(legacy.ModeratorsSeeAnonymousVotes.Value, generated.ModeratorsSeeAnonymousVotes.Value);
        var actual = generated.PermissionOverwrites.Value;
        var expected = legacy.PermissionOverwrites.Value;
        Assert.Equal(2, actual.Length);
        Assert.Equal(expected.Select(x => (x.TargetId, x.TargetType, x.Allow, x.Deny)),
            actual.Select(x => (x.TargetId, x.TargetType, x.Allow, x.Deny)));
        Assert.Equal((14UL, PermissionTarget.Role, "2048", "0"),
            (actual[0].TargetId, actual[0].TargetType, actual[0].Allow, actual[0].Deny));
        Assert.Equal((14UL, PermissionTarget.User, "0", ulong.MaxValue.ToString()),
            (actual[1].TargetId, actual[1].TargetType, actual[1].Allow, actual[1].Deny));

        var frame = FluxerGatewayJson.DeserializeFrame("{\"op\":0,\"t\":\"CHANNEL_UPDATE\",\"d\":" + json + "}");
        Assert.Equal(2, Assert.IsType<Channel>(frame.Payload).PermissionOverwrites.Value.Length);
    }

    [Fact]
    public void EmptyAndAbsentOverwriteCollectionsKeepOptionalPresence()
    {
        using var empty = JsonDocument.Parse("""{"id":"12","permission_overwrites":[]}""");
        using var absent = JsonDocument.Parse("""{"id":"12"}""");
        Assert.True(FluxerChannelJson.TryDeserialize(empty.RootElement, out var emptyChannel));
        Assert.True(emptyChannel.PermissionOverwrites.IsSpecified);
        Assert.Empty(emptyChannel.PermissionOverwrites.Value);
        Assert.True(FluxerChannelJson.TryDeserialize(absent.RootElement, out var absentChannel));
        Assert.False(absentChannel.PermissionOverwrites.IsSpecified);
        Assert.False(absentChannel.ModeratorsSeeAnonymousVotes.IsSpecified);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("1")]
    [InlineData("{}")]
    public void InvalidPollSettingsKeepOriginalJson(string value)
    {
        using var document = JsonDocument.Parse($$"""{"id":"12","moderators_see_anonymous_votes":{{value}}}""");
        Assert.False(FluxerChannelJson.TryDeserialize(document.RootElement, out _));
    }

    [Theory]
    [InlineData("""[{"id":"14"}]""")]
    [InlineData("""[{"id":"14","type":2,"allow":"0","deny":"0"}]""")]
    [InlineData("""[{"id":"14","type":0,"allow":"18446744073709551616","deny":"0"}]""")]
    [InlineData("""[{"id":"14","type":0,"allow":"0","deny":"0","future":true}]""")]
    [InlineData("""[null]""")]
    [InlineData("null")]
    public void UnknownOrInvalidOverwritesKeepOriginalJson(string overwriteJson)
    {
        var json = "{\"id\":\"12\",\"permission_overwrites\":" + overwriteJson + "}";
        using var document = JsonDocument.Parse(json);
        Assert.False(FluxerChannelJson.TryDeserialize(document.RootElement, out _));
        var frame = FluxerGatewayJson.DeserializeFrame("{\"op\":0,\"t\":\"CHANNEL_UPDATE\",\"d\":" + json + "}");
        Assert.True(JToken.DeepEquals(JToken.Parse(json), Assert.IsType<JObject>(frame.Payload)));
    }
}
