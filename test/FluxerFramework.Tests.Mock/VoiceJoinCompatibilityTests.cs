using FluxerFramework;
using FluxerFramework.WebSocket;
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace FluxerMockTests;

public partial class BotRestTests
{
    private static readonly TimeSpan VoiceDeadline = TimeSpan.FromSeconds(8);
    private const string Queued = """{"op":0,"s":3,"t":"VOICE_JOIN_QUEUED","d":{"guild_id":"123","channel_id":"457","retry_after_ms":120}}""";
    private const string Refusal = """{"op":12,"d":{"code":"STAGE_FULL","message":"This stage is full"}}""";
    private const string Grant = """{"op":0,"s":5,"t":"VOICE_SERVER_UPDATE","d":{"guild_id":"123","channel_id":"457","connection_id":"test-connection","room":"audience","shard":12,"token":"fixture","endpoint":"wss://example.invalid"}}""";

    private static async Task<SocketGuild> StartVoiceAsync(DiscordSocketClient client)
    {
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, "mock-token");
        await client.StartAsync();
        await ready.Task.WaitAsync(VoiceDeadline);
        return client.GetGuild(123);
    }

    private static Task<JsonElement> ReadVoiceAsync(MockServer server)
        => server.VoiceRequests.Reader.ReadAsync().AsTask().WaitAsync(VoiceDeadline);

    [Fact]
    public async Task QueuedStageJoinRetriesWithSameFlagsThenReturnsRefusalWithoutDisconnect()
    {
        await using var server = new MockServer(guildMode: true);
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var guild = await StartVoiceAsync(client);
        var refused = new TaskCompletionSource<VoiceStateUpdateException>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.VoiceStateUpdateFailed += error => { refused.TrySetResult(error); return Task.CompletedTask; };
        var stage = guild.GetStageChannel(457);
        var join = stage.ConnectAsync(selfDeaf: true, selfMute: true);
        var first = await ReadVoiceAsync(server);
        Assert.Equal("457", first.GetProperty("channel_id").GetString());
        Assert.True(first.GetProperty("self_deaf").GetBoolean());
        Assert.True(first.GetProperty("self_mute").GetBoolean());
        var watch = Stopwatch.StartNew();
        await server.SendGatewayAsync(Queued);
        var retry = await ReadVoiceAsync(server);
        Assert.True(watch.ElapsedMilliseconds >= 105);
        Assert.Equal(first.GetRawText(), retry.GetRawText());
        await server.SendGatewayAsync(Refusal);
        var error = await Assert.ThrowsAsync<VoiceStateUpdateException>(() => join.WaitAsync(VoiceDeadline));
        Assert.Equal("STAGE_FULL", error.Code);
        Assert.Equal("This stage is full", error.Reason);
        Assert.Same(error, await refused.Task.WaitAsync(VoiceDeadline));
        Assert.Null(guild.AudioClient);
        Assert.Equal(ConnectionState.Connected, client.ConnectionState);

        var next = guild.GetVoiceChannel(458).ConnectAsync();
        Assert.Equal("458", (await ReadVoiceAsync(server)).GetProperty("channel_id").GetString());
        await server.SendGatewayAsync("""{"op":12,"d":{"code":"VOICE_PERMISSION_DENIED","message":"Missing voice permissions"}}""");
        var denied = await Assert.ThrowsAsync<VoiceStateUpdateException>(() => next.WaitAsync(VoiceDeadline));
        Assert.Equal("VOICE_PERMISSION_DENIED", denied.Code);
        Assert.False(server.VoiceRequests.Reader.TryRead(out _));
        await client.StopAsync();
    }

    [Fact]
    public async Task ExternalStageWaitsForGrantInBackgroundAndLeavesTheGrantedConnectionOnly()
    {
        await using var server = new MockServer(guildMode: true);
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var guild = await StartVoiceAsync(client);
        var granted = new TaskCompletionSource<SocketVoiceServer>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.VoiceServerUpdated += value => { granted.TrySetResult(value); return Task.CompletedTask; };
        var stage = guild.GetStageChannel(457);
        Assert.Null(await stage.ConnectAsync(external: true).WaitAsync(VoiceDeadline));
        var first = await ReadVoiceAsync(server);
        await server.SendGatewayAsync(Queued);
        Assert.Equal(first.GetRawText(), (await ReadVoiceAsync(server)).GetRawText());
        await server.SendGatewayAsync(Grant);
        var grant = await granted.Task.WaitAsync(VoiceDeadline);
        Assert.Equal("audience", grant.Room);
        Assert.Equal(12, grant.Shard);
        await Assert.ThrowsAsync<InvalidOperationException>(() => stage.ConnectAsync(external: true, disconnect: false));
        await stage.ModifyAsync((AudioChannelProperties p) => p.SelfMute = true);
        var modified = await ReadVoiceAsync(server);
        Assert.Equal(grant.ConnectionId, modified.GetProperty("connection_id").GetString());
        Assert.True(modified.GetProperty("self_mute").GetBoolean());
        await stage.DisconnectAsync().WaitAsync(VoiceDeadline);
        var leave = await ReadVoiceAsync(server);
        Assert.Equal(JsonValueKind.Null, leave.GetProperty("channel_id").ValueKind);
        Assert.Equal(grant.ConnectionId, leave.GetProperty("connection_id").GetString());
        await client.StopAsync();
        Assert.False(server.VoiceRequests.Reader.TryRead(out _));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task ReconnectScopesPendingVoiceLeavesToTheOriginalGatewaySession(bool leaveWhileOffline, bool rejectResume)
    {
        await using var server = new MockServer(guildMode: true) { RejectResume = rejectResume };
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var guild = await StartVoiceAsync(client);
        var stage = guild.GetStageChannel(457);
        var granted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var restored = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        client.VoiceServerUpdated += _ => { granted.TrySetResult(); return Task.CompletedTask; };
        client.Disconnected += _ => { disconnected.TrySetResult(); return Task.CompletedTask; };
        client.Connected += () => { if (!rejectResume) restored.TrySetResult(); return Task.CompletedTask; };
        client.Ready += () => { if (rejectResume) restored.TrySetResult(); return Task.CompletedTask; };
        await stage.ConnectAsync(external: true).WaitAsync(VoiceDeadline);
        await ReadVoiceAsync(server);
        await server.SendGatewayAsync(Grant);
        await granted.Task.WaitAsync(VoiceDeadline);
        await server.SendGatewayAsync("""{"op":7,"d":null}""");
        await disconnected.Task.WaitAsync(VoiceDeadline);
        if (leaveWhileOffline)
            await stage.DisconnectAsync().WaitAsync(VoiceDeadline);

        var resume = await server.Resume.Task.WaitAsync(VoiceDeadline);
        Assert.Equal("session", resume.GetProperty("session_id").GetString());
        Assert.Equal(5, resume.GetProperty("seq").GetInt32());
        await restored.Task.WaitAsync(VoiceDeadline);
        if (rejectResume)
        {
            Assert.NotSame(guild, client.GetGuild(123));
            await Assert.ThrowsAsync<InvalidOperationException>(() => stage.ModifyAsync((AudioChannelProperties p) => p.SelfMute = true));
            await Assert.ThrowsAsync<InvalidOperationException>(() => stage.ConnectAsync(external: true));
            var fresh = client.GetGuild(123).GetVoiceChannel(458);
            var join = fresh.ConnectAsync();
            Assert.Equal("458", (await ReadVoiceAsync(server)).GetProperty("channel_id").GetString());
            await server.SendGatewayAsync(Refusal);
            await Assert.ThrowsAsync<VoiceStateUpdateException>(() => join.WaitAsync(VoiceDeadline));
        }
        else
        {
            Assert.Same(guild, client.GetGuild(123));
            if (!leaveWhileOffline)
            {
                await stage.ModifyAsync((AudioChannelProperties p) => p.SelfMute = true);
                var flags = await ReadVoiceAsync(server);
                Assert.True(flags.GetProperty("self_mute").GetBoolean());
                Assert.Equal("test-connection", flags.GetProperty("connection_id").GetString());
                await stage.DisconnectAsync().WaitAsync(VoiceDeadline);
            }
            var leave = await ReadVoiceAsync(server);
            Assert.Equal(JsonValueKind.Null, leave.GetProperty("channel_id").ValueKind);
            Assert.Equal("test-connection", leave.GetProperty("connection_id").GetString());
        }
        await client.StopAsync();
        Assert.False(server.VoiceRequests.Reader.TryRead(out _));
    }

    [Fact]
    public async Task ExplicitStopDuringBackoffForgetsVoiceAndResumeState()
    {
        await using var server = new MockServer(guildMode: true);
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var guild = await StartVoiceAsync(client);
        var stage = guild.GetStageChannel(457);
        var granted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var offline = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        client.VoiceServerUpdated += _ => { granted.TrySetResult(); return Task.CompletedTask; };
        client.Disconnected += _ => { offline.TrySetResult(); return Task.CompletedTask; };
        await stage.ConnectAsync(external: true).WaitAsync(VoiceDeadline);
        await ReadVoiceAsync(server);
        await server.SendGatewayAsync(Grant);
        await granted.Task.WaitAsync(VoiceDeadline);
        await server.SendGatewayAsync("""{"op":7,"d":null}""");
        await offline.Task.WaitAsync(VoiceDeadline);
        await client.StopAsync().WaitAsync(VoiceDeadline);
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
        await client.StartAsync().WaitAsync(VoiceDeadline);
        await ready.Task.WaitAsync(VoiceDeadline);
        Assert.NotSame(guild, client.GetGuild(123));
        Assert.False(server.Resume.Task.IsCompleted);
        Assert.False(server.VoiceRequests.Reader.TryRead(out _));
        await client.StopAsync();
    }

    [Fact]
    public async Task GuildDisconnectDoesNotHoldAudioLockAcrossUserCallbacks()
    {
        await using var server = new MockServer(guildMode: true);
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var guild = await StartVoiceAsync(client);
        var stage = guild.GetStageChannel(457);
        var join = stage.ConnectAsync();
        await ReadVoiceAsync(server);
        var notified = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        guild.AudioClient.Disconnected += async _ =>
        {
            await stage.DisconnectAsync();
            notified.TrySetResult();
        };
        await stage.DisconnectAsync().WaitAsync(VoiceDeadline);
        await notified.Task.WaitAsync(VoiceDeadline);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => join.WaitAsync(VoiceDeadline));
        Assert.Null(guild.AudioClient);
        await client.StopAsync();
    }

    [Fact]
    public async Task StoppingBeforeGrantReleasesSocketAndCleansUpLateGrant()
    {
        await using var server = new MockServer(guildMode: true);
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var guild = await StartVoiceAsync(client);
        var join = guild.GetStageChannel(457).ConnectAsync();
        await ReadVoiceAsync(server);
        await guild.AudioClient.StopAsync().WaitAsync(VoiceDeadline);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => join.WaitAsync(VoiceDeadline));
        Assert.Null(guild.AudioClient);
        var next = guild.GetVoiceChannel(458).ConnectAsync();
        Assert.Equal("458", (await ReadVoiceAsync(server)).GetProperty("channel_id").GetString());
        await server.SendGatewayAsync(Grant);
        var leave = await ReadVoiceAsync(server);
        Assert.Equal(JsonValueKind.Null, leave.GetProperty("channel_id").ValueKind);
        Assert.Equal("test-connection", leave.GetProperty("connection_id").GetString());
        await server.SendGatewayAsync(Refusal);
        await Assert.ThrowsAsync<VoiceStateUpdateException>(() => next.WaitAsync(VoiceDeadline));
        Assert.Null(guild.AudioClient);
        await client.StopAsync();
    }

    [Fact]
    public async Task CancellingStageQueuePreventsRetryAndCleansUpLateGrant()
    {
        await using var server = new MockServer(guildMode: true);
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var guild = await StartVoiceAsync(client);
        var stage = guild.GetStageChannel(457);
        var queued = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        client.StageCountsUpdated += (_, _) => { queued.TrySetResult(); return Task.CompletedTask; };
        var join = stage.ConnectAsync();
        await ReadVoiceAsync(server);
        await server.SendGatewayAsync(Queued.Replace("120", "500", StringComparison.Ordinal));
        await server.SendGatewayAsync("""{"op":0,"s":4,"t":"STAGE_COUNTS_UPDATE","d":{"guild_id":"123","channel_id":"457","listener_count":5,"speaker_count":1,"request_count":0,"video_enabled":true}}""");
        await queued.Task.WaitAsync(VoiceDeadline);
        await stage.DisconnectAsync().WaitAsync(VoiceDeadline);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => join.WaitAsync(VoiceDeadline));
        await server.SendGatewayAsync(Grant);
        var lateLeave = await ReadVoiceAsync(server);
        Assert.Equal(JsonValueKind.Null, lateLeave.GetProperty("channel_id").ValueKind);
        Assert.Equal("test-connection", lateLeave.GetProperty("connection_id").GetString());
        await Task.Delay(800);
        Assert.False(server.VoiceRequests.Reader.TryRead(out _));
        Assert.Null(guild.AudioClient);
        await client.StopAsync();
    }
}
