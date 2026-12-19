using FluxerFramework;
using FluxerFramework.Rest;
using System.Text.Json;
using Xunit;

namespace FluxerMockTests;

public sealed partial class SearchInviteThreadCompatibilityTests
{
    [Fact]
    public async Task StageCreateReadModifyEndAndRefreshUseDocumentedRoutes()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var guild = await client.GetGuildAsync(400);
        var stage = await guild.CreateStageChannelAsync("stage-test");
        Assert.False(stage.IsLive);
        await stage.StartStageAsync("  Welcome  ");
        Assert.True(stage.IsLive);
        Assert.Equal(333UL, stage.InstanceId);
        Assert.Equal("Welcome", stage.StageTopic);
        Assert.Equal(StagePrivacyLevel.GuildOnly, stage.PrivacyLevel);
        Assert.True(stage.IsDiscoverableDisabled);
        var fresh = await guild.GetStageChannelAsync(222);
        Assert.True(fresh.IsLive);
        Assert.Equal("Welcome", fresh.StageTopic);
        await fresh.ModifyInstanceAsync(p => p.Topic = "  news ");
        Assert.True(fresh.IsLive);
        Assert.Equal("news", fresh.StageTopic);
        await stage.UpdateAsync();
        Assert.Equal("news", stage.StageTopic);
        await stage.StopStageAsync();
        await fresh.RefreshInstanceAsync();
        Assert.False(fresh.IsLive);
        Assert.Null(fresh.InstanceId);
        Assert.Null(fresh.StageTopic);
        Assert.Null(fresh.PrivacyLevel);
        Assert.Null(fresh.IsDiscoverableDisabled);
        var requests = server.Requests.Where(x => x.Path.Contains("stage-instances")).ToArray();
        Assert.Equal(new[] { "POST", "GET", "PATCH", "GET", "DELETE", "GET" }, requests.Select(r => r.Method));
        var features = requests[0].Features.Split(',', StringSplitOptions.TrimEntries);
        Assert.Contains("stage_channels", features);
        Assert.Contains("view_channel_members_permission", features);
        Assert.EndsWith("/stage-instances", requests[0].Path);
        Assert.All(requests.Skip(1), r => Assert.EndsWith("/stage-instances/222", r.Path));
        using var start = JsonDocument.Parse(requests[0].Body);
        Assert.Equal(2, start.RootElement.GetProperty("privacy_level").GetInt32());
        Assert.Equal("Welcome", start.RootElement.GetProperty("topic").GetString());
        using var channel = JsonDocument.Parse(server.Requests.Single(r => r.Method == "POST" && r.Path.EndsWith("/channels")).Body);
        Assert.Equal(13, channel.RootElement.GetProperty("type").GetInt32());
    }

    [Fact]
    public async Task DirectRestStageUsesGuildIdForSpeakingAndRejectsInvalidSettings()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var stage = Assert.IsType<RestStageChannel>(await client.GetChannelAsync(222));
        await Assert.ThrowsAsync<ArgumentException>(() => stage.StartStageAsync("  "));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => stage.StartStageAsync("test", StagePrivacyLevel.Public));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => stage.ModifyInstanceAsync(p => p.Topic = new string('x', 121)));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => stage.ModifyInstanceAsync(p => p.PrivacyLevel = StagePrivacyLevel.Public));
        Assert.DoesNotContain(server.Requests, r => r.Path.Contains("stage-instances"));
        await stage.RequestToSpeakAsync();
        await stage.BecomeSpeakerAsync();
        await stage.StopSpeakingAsync();
        await stage.ClearRequestToSpeakAsync();
        var updates = server.Requests.Where(x => x.Method == "PATCH").ToArray();
        Assert.Equal(4, updates.Length);
        using var cleared = JsonDocument.Parse(updates[3].Body);
        Assert.Equal(JsonValueKind.Null, cleared.RootElement.GetProperty("request_to_speak_timestamp").ValueKind);
        Assert.False(cleared.RootElement.TryGetProperty("suppress", out _));
        Assert.All(updates, x => Assert.EndsWith("/guilds/400/voice-states/@me", x.Path));
        Assert.Contains("request_to_speak_timestamp", updates[0].Body);
        Assert.Contains("\"suppress\":false", updates[1].Body);
        Assert.Contains("\"suppress\":true", updates[2].Body);
    }
}
