using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Audio;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class LiveKitDisconnectTests
{
    [Fact]
    public void ReconnectWindowIgnoresAnotherConnectionAndStaleTimeouts()
    {
        var window = new WebSocket.VoiceReconnectWindow();
        var first = window.Begin("one");
        window.Confirm("other");
        window.Confirm(null);
        Assert.True(window.IsPending("one"));
        window.Confirm("one");
        Assert.False(window.IsPending("one"));
        var second = window.Begin("one");
        Assert.False(window.Expire(first));
        Assert.True(window.Expire(second));
        Assert.False(window.Expire(second));
        var cancelled = window.Begin("two");
        window.Reset();
        Assert.False(window.Expire(cancelled));
        Assert.False(window.IsPending("two"));
    }

    [Theory]
    [InlineData("user_123_c1", false, 123)]
    [InlineData("user_123_c1", true, 123)]
    [InlineData("m:123", true, 123)]
    [InlineData("m:123", false, 0)]
    [InlineData("m:0", true, 0)]
    [InlineData("m:+1", true, 0)]
    [InlineData("m:1_c1", true, 0)]
    [InlineData("m:18446744073709551616", true, 0)]
    [InlineData("user_123_", false, 0)]
    [InlineData("user_0_c1", false, 0)]
    [InlineData(null, true, 0)]
    public void OnlyAudienceRoomsRecognizeStageRelaySpeakers(string identity, bool audience, int expected)
    {
        Assert.Equal(expected != 0, FluxerLiveKitAudioClient.TryUserId(identity, audience, out var userId));
        Assert.Equal((ulong)expected, userId);
    }

    [Fact]
    public async Task UnexpectedDisconnectReachesThePublicEventAndLeavesOnce()
    {
        int leaves = 0;
        int events = 0;
        using var client = new FluxerLiveKitAudioClient(201, () =>
        {
            Interlocked.Increment(ref leaves);
            return Task.CompletedTask;
        });
        Exception observed = null;
        var reason = FluxerLiveKitAudioClient.GetDisconnectException((LiveKit.Proto.DisconnectReason)12345);
        client.Disconnected += error =>
        {
            observed = error;
            Interlocked.Increment(ref events);
            return Task.CompletedTask;
        };

        await client.StopAsync(true, reason);
        await client.StopAsync(true, reason);

        Assert.Same(reason, observed);
        Assert.Equal(1, events);
        Assert.Equal(1, leaves);
        Assert.Equal(ConnectionState.Disconnected, client.ConnectionState);
        Assert.True(client.IsFinished);
    }

    [Fact]
    public async Task RoomStopAndGuildCleanupShareOnePendingGatewayLeave()
    {
        var accepted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int attempts = 0;
        using var client = new FluxerLiveKitAudioClient(201, () =>
        {
            Interlocked.Increment(ref attempts);
            return accepted.Task;
        });
        var stopping = client.StopAsync();
        var cleanup = client.LeaveOnceAsync();
        Assert.False(stopping.IsCompleted);
        Assert.Same(accepted.Task, cleanup);
        Assert.Equal(1, attempts);
        accepted.SetResult();
        await Task.WhenAll(stopping, cleanup);
        await client.LeaveOnceAsync();
        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task GuildStopCanSendTheLeaveAfterClosingTheRoom()
    {
        int attempts = 0;
        using var client = new FluxerLiveKitAudioClient(201, () =>
        {
            Interlocked.Increment(ref attempts);
            return Task.CompletedTask;
        });
        await client.StopAsync(sendLeave: false);
        Assert.Equal(0, attempts);
        client.Dispose();
        await client.LeaveOnceAsync();
        await client.LeaveOnceAsync();
        Assert.Equal(1, attempts);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(12345)]
    public void UnknownAndFutureDisconnectReasonsRemainDiagnostic(int reason)
    {
        var nativeReason = (LiveKit.Proto.DisconnectReason)reason;
        var error = Assert.IsType<IOException>(FluxerLiveKitAudioClient.GetDisconnectException(nativeReason));
        Assert.Contains(nativeReason.ToString(), error.Message);
    }

    [Fact]
    public async Task RequestedStopHasNoFailureAndInvokesTheEventOnce()
    {
        using var client = new FluxerLiveKitAudioClient(201, null);
        int events = 0;
        client.Disconnected += error =>
        {
            Assert.Null(error);
            Interlocked.Increment(ref events);
            return Task.CompletedTask;
        };

        Assert.Null(FluxerLiveKitAudioClient.GetDisconnectException(LiveKit.Proto.DisconnectReason.ClientInitiated));
        await Task.WhenAll(client.StopAsync(), client.StopAsync());
        Assert.Equal(1, events);
    }
}
