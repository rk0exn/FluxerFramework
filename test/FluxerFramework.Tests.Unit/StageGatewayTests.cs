using FluxerFramework.API.Gateway;
using FluxerFramework.WebSocket;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class StageGatewayTests
{
    [Fact]
    public void StageMaskOnlyGrantsStageApplicableVoicePermissions()
    {
        var stage = ChannelPermissions.Stage;
        Assert.True(stage.Connect && stage.RequestToSpeak && stage.ModerateStage);
        var excluded = (ulong)(ChannelPermission.Speak | ChannelPermission.UseVAD |
            ChannelPermission.PrioritySpeaker | ChannelPermission.DeafenMembers);
        Assert.Equal(0UL, stage.RawValue & excluded);
        Assert.Equal(ChannelPermissions.Voice.RawValue & excluded, ChannelPermissions.Category.RawValue & excluded);
    }

    [Fact]
    public async Task QueueReleasesSocketSlotAndOnlyMatchingRepliesCompleteAttempts()
    {
        var joins = new VoiceJoinCoordinator();
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var otherSent = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var stage = joins.JoinAsync(10, 20, () => Task.CompletedTask, stop.Token);
        var other = joins.JoinAsync(11, 21, () => { otherSent.SetResult(); return Task.CompletedTask; }, stop.Token);
        Assert.False(otherSent.Task.IsCompleted);
        Assert.False(joins.Respond(11, 20));
        Assert.False(joins.Respond(10, 21));
        Assert.False(joins.Respond(10, 20, -1));
        Assert.True(joins.Respond(10, 20, 60000));
        await otherSent.Task.WaitAsync(stop.Token);
        Assert.False(joins.Respond(10, 20));
        Assert.True(joins.Respond(11, 21));
        await other;
        Assert.False(joins.Refuse(new VoiceStateUpdateException("VOICE_CHANNEL_FULL", "full")));
        stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => stage);
    }

    [Fact]
    public async Task GuildSnapshotAndSubsequentStageEditsRetainTopicAndLiveState()
    {
        using var client = new TestClient();
        var stage = await InitializeAsync(client);
        Assert.Equal(30UL, stage.InstanceId);
        Assert.True(stage.IsLive);
        Assert.Equal("first", stage.StageTopic);
        Assert.Equal(new SocketStageCounts(100, 3, 2, true), stage.Counts);
        var history = new List<string>();
        client.StageUpdated += (before, after) =>
        {
            history.Add($"{before.StageTopic}:{after.StageTopic}:{before.IsLive}:{after.IsLive}");
            return Task.CompletedTask;
        };
        client.StageEnded += channel => { history.Add($"ended:{channel.IsLive}"); return Task.CompletedTask; };
        client.StageStarted += channel => { history.Add($"started:{channel.IsLive}"); return Task.CompletedTask; };
        client.StageCountsUpdated += (channel, counts) => { history.Add($"counts:{channel.Counts?.ListenerCount}:{counts.ListenerCount}"); return Task.CompletedTask; };
        const string instance = """{"guild_id":"10","channel_id":"20","id":"30","topic":"second","privacy_level":2,"discoverable_disabled":true}""";
        await DispatchAsync(client, "STAGE_INSTANCE_UPDATE", instance);
        Assert.Equal(StagePrivacyLevel.GuildOnly, stage.PrivacyLevel);
        Assert.True(stage.IsDiscoverableDisabled);
        await DispatchAsync(client, "STAGE_COUNTS_UPDATE", """{"guild_id":"10","channel_id":"20","listener_count":55,"speaker_count":1,"request_count":7,"video_enabled":false}""");
        Assert.Equal(new SocketStageCounts(55, 1, 7, false), stage.Counts);
        await DispatchAsync(client, "STAGE_INSTANCE_DELETE", instance);
        Assert.False(stage.IsLive);
        Assert.Null(stage.StageTopic);
        Assert.Null(stage.InstanceId);
        Assert.Null(stage.PrivacyLevel);
        Assert.Equal(55, stage.Counts?.ListenerCount);
        await DispatchAsync(client, "STAGE_INSTANCE_CREATE", instance);
        Assert.Equal(new[] { "first:second:True:True", "counts:55:55", "ended:False", "started:True" }, history);
    }

    [Fact]
    public async Task SnapshotResolvesNewSpeakersAndRejectsMismatchedMembers()
    {
        using var client = new TestClient();
        var stage = await InitializeAsync(client);
        await DispatchAsync(client, "STAGE_VOICE_STATES_SYNC", """
            {"guild_id":"10","channel_id":"20","voice_states":[
              {"channel_id":"20","user_id":"903","suppress":false,"member":{"user":{"id":"903","username":"speaker","discriminator":"0001"},"roles":[]}},
              {"channel_id":"20","user_id":"904","suppress":false,"member":{"user":{"id":"905","username":"wrong","discriminator":"0001"},"roles":[]}}]}
            """);
        Assert.Equal(903UL, Assert.Single(stage.Speakers).Id);
        Assert.Null(stage.Guild.GetUser(905));
        Assert.False(stage.CanPublishAudio);
        await Assert.ThrowsAsync<ArgumentNullException>(() => stage.MoveToSpeakerAsync(null));
        await Assert.ThrowsAsync<ArgumentNullException>(() => stage.RemoveFromSpeakerAsync(null));
    }

    [Fact]
    public async Task StageVoiceSyncPreservesSelfAndOtherChannelsAndTreatsAnInviteAsAudience()
    {
        using var client = new TestClient();
        var stage = await InitializeAsync(client);
        var other = stage.Guild.GetVoiceChannel(21);
        Assert.False(stage.IsSpeaker);
        Assert.Empty(stage.Speakers);
        var events = new List<string>();
        client.RequestToSpeak += (_, _) => { events.Add("hand"); return Task.CompletedTask; };
        client.SpeakerAdded += (_, _) => { events.Add("speaker"); return Task.CompletedTask; };
        client.SpeakerRemoved += (_, _) => { events.Add("left"); return Task.CompletedTask; };
        client.UserVoiceStateUpdated += (_, _, _) => { events.Add("voice"); return Task.CompletedTask; };
        await DispatchAsync(client, "VOICE_STATE_UPDATE", """{"guild_id":"10","channel_id":"20","user_id":"900","suppress":true,"request_to_speak_timestamp":"2026-12-15T10:00:00Z"}""");
        await DispatchAsync(client, "VOICE_STATE_UPDATE", """{"guild_id":"10","channel_id":"20","user_id":"900","suppress":false,"request_to_speak_timestamp":"2026-12-15T10:00:00Z"}""");
        Assert.False(stage.IsSpeaker);
        Assert.Empty(stage.Speakers);
        await DispatchAsync(client, "VOICE_STATE_UPDATE", """{"guild_id":"10","channel_id":"20","user_id":"900","suppress":false,"request_to_speak_timestamp":null}""");
        Assert.True(stage.IsSpeaker);
        await DispatchAsync(client, "STAGE_VOICE_STATES_SYNC", """{"guild_id":"10","channel_id":"20","voice_states":[{"channel_id":"20","user_id":"901","suppress":false},{"channel_id":"20","user_id":"900","suppress":true}]}""");
        Assert.Equal(2, stage.Speakers.Count);
        Assert.True(stage.IsSpeaker);
        await DispatchAsync(client, "STAGE_VOICE_STATES_SYNC", """{"guild_id":"10","channel_id":"20","voice_states":[{"channel_id":"21","user_id":"902"}]}""");
        Assert.Equal(2, stage.Speakers.Count);
        await DispatchAsync(client, "STAGE_VOICE_STATES_SYNC", """{"guild_id":"10","channel_id":"20","voice_states":[]}""");
        Assert.Equal(900UL, Assert.Single(stage.Speakers).Id);
        Assert.Equal(902UL, Assert.Single(other.ConnectedUsers).Id);
        await DispatchAsync(client, "VOICE_STATE_UPDATE", """{"guild_id":"10","channel_id":null,"user_id":"900"}""");
        Assert.False(stage.IsSpeaker);
        Assert.Equal(new[] { "hand", "voice", "voice", "speaker", "voice", "left", "voice" }, events);
    }

    private static async Task<SocketStageChannel> InitializeAsync(TestClient client)
    {
        await DispatchAsync(client, "GUILD_CREATE", """
            {"id":"10","properties":{"name":"guild","owner_id":"901","roles":[],"features":["STAGE_CHANNELS"]},
             "channels":[{"id":"20","type":13,"name":"stage"},{"id":"21","type":2,"name":"voice"}],
             "members":[{"user":{"id":"900","username":"self","discriminator":"0001"},"roles":[]},
                        {"user":{"id":"901","username":"guest","discriminator":"0001"},"roles":[]},
                        {"user":{"id":"902","username":"other","discriminator":"0001"},"roles":[]}],
             "voice_states":[{"user_id":"902","channel_id":"21","suppress":false}],
             "stage_instances":[{"guild_id":"10","channel_id":"20","id":"30","topic":"first","privacy_level":2,"discoverable_disabled":true}],
             "stage_counts":[{"channel_id":"20","listener_count":100,"speaker_count":3,"request_count":2,"video_enabled":true}]}
            """);
        var guild = client.GetGuild(10);
        await guild.SyncPromise.WaitAsync(TimeSpan.FromSeconds(5));
        return guild.GetStageChannel(20);
    }

    private static Task DispatchAsync(TestClient client, string type, string body)
        => Dispatch(client, GatewayOpCode.Dispatch, 2, type, JObject.Parse(body));

    private sealed class TestClient : DiscordSocketClient
    {
        public TestClient() => CurrentUser = SocketSelfUser.Create(this, State,
            new API.User { Id = 900, Username = "self", Discriminator = "0001" });
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ProcessMessageAsync")]
    private static extern Task Dispatch(DiscordSocketClient client, GatewayOpCode opcode, int? sequence, string type, object payload);
}
