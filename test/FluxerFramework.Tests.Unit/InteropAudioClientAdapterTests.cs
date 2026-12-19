using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using Xunit;
using DA = Discord.Audio;
using FA = FluxerFramework.Audio;

namespace FluxerFramework.Tests;

public sealed class InteropAudioClientAdapterTests
{
    [Fact]
    public async Task ExplicitTransportFlagPropertiesOperationsAndInputIdentityArePreserved()
    {
        var source = new SourceAudioClient();
        Assert.Throws<ArgumentNullException>(() => ((DA.IAudioClient)null).ToFluxer(true));
        Assert.Throws<ArgumentException>(() => source.ToFluxer(false));
        using var target = source.ToFluxer(true);
        Assert.Equal(FluxerFramework.ConnectionState.Connected, target.ConnectionState);
        Assert.Equal(-11, target.Latency);
        Assert.Equal(int.MaxValue, target.UdpLatency);
        Assert.Same(source.StopTask, target.StopAsync());
        Assert.Same(source.SpeakTask, target.SetSpeakingAsync(true));
        Assert.True(source.Speaking);
        var one = target.GetStreams();
        var two = target.GetStreams();
        Assert.NotSame(one, two);
        Assert.Same(one[42], one[43]);
        Assert.Same(one[42], two[42]);
        FA.AudioInStream fromEvent = null;
        target.StreamCreated += (id, stream) => { Assert.Equal(42UL, id); fromEvent = stream; return Task.CompletedTask; };
        await source.Emit("StreamCreated");
        Assert.Same(one[42], fromEvent);
        Assert.Equal(3, fromEvent.AvailableFrames);
        var frame = await fromEvent.ReadFrameAsync(default);
        Assert.Equal((ushort)65530, frame.Sequence);
        Assert.Equal(uint.MaxValue, frame.Timestamp);
        Assert.True(frame.Missed);
        var sourceFrame = source.Input.Frame;
        Assert.Equal(sourceFrame.Payload, frame.Payload);
        Assert.NotSame(sourceFrame.Payload, frame.Payload);
        Assert.True(fromEvent.TryReadFrame(default, out var synchronous));
        Assert.Equal(frame.Sequence, synchronous.Sequence);
        source.Streams.Clear();
        Assert.Equal(2, one.Count);
        Assert.Empty(target.GetStreams());
    }

    [Fact]
    public async Task EachOutputFactoryForwardsArgumentsAndItsWrapperOwnsTheCreatedStream()
    {
        var source = new SourceAudioClient();
        using var client = source.ToFluxer(true);
        var opus = client.CreateOpusStream(321);
        var directOpus = client.CreateDirectOpusStream();
        var pcm = client.CreatePCMStream(FA.AudioApplication.Music, 64000, 123, 7);
        var directPcm = client.CreateDirectPCMStream(FA.AudioApplication.Voice, null, 19);
        Assert.Equal(new[] { "opus:321", "direct-opus", $"pcm:{DA.AudioApplication.Music}:64000:123:7", $"direct-pcm:{DA.AudioApplication.Voice}::19" }, source.FactoryCalls);
        var wrappers = new[] { opus, directOpus, pcm, directPcm };
        for (var index = 0; index < wrappers.Length; index++)
        {
            var wrapper = wrappers[index];
            Assert.True(wrapper.CanWrite);
            wrapper.WriteHeader(9, 10, true);
            await wrapper.WriteAsync(new byte[] { 1, 2, 3 }, 1, 2, default);
            await wrapper.FlushAsync(default);
            Assert.Equal(((ushort)9, (uint)10, true), source.Outputs[index].Header);
            Assert.Equal(new byte[] { 2, 3 }, source.Outputs[index].Written);
            Assert.Equal(1, source.Outputs[index].Flushes);
            wrapper.Dispose();
            await wrapper.DisposeAsync();
            Assert.Equal(1, source.Outputs[index].Disposals);
            Assert.False(wrapper.CanWrite);
            Assert.Throws<ObjectDisposedException>(() => wrapper.WriteByte(1));
        }
        Assert.Equal(0, source.Disposals);
    }

    [Fact]
    public async Task DestroyingTheLastStreamIdRetiresItsWrapperAndTheSameSourceCanBeWrappedAgain()
    {
        var source = new SourceAudioClient();
        using var target = source.ToFluxer(true);
        var original = target.GetStreams()[42];
        Assert.Same(original, target.GetStreams()[43]);
        var destroyed = new List<ulong>();
        target.StreamDestroyed += id =>
        {
            destroyed.Add(id);
            Assert.Equal(id == 42, original.CanRead);
            return Task.CompletedTask;
        };
        source.Streams.Remove(42);
        await source.Destroy(42);
        Assert.True(original.CanRead);
        Assert.Same(original, target.GetStreams()[43]);
        source.Streams.Remove(43);
        await source.Destroy(43);
        Assert.False(original.CanRead);
        Assert.Throws<ObjectDisposedException>(() => original.TryReadFrame(default, out _));
        Assert.Empty(target.GetStreams());
        Assert.Equal(new ulong[] { 42, 43 }, destroyed);
        Assert.Equal(0, source.Input.Disposals);
        source.Streams[42] = source.Input;
        FA.AudioInStream recreated = null;
        target.StreamCreated += (_, stream) => { recreated = stream; return Task.CompletedTask; };
        await source.Emit("StreamCreated");
        Assert.NotNull(recreated);
        Assert.NotSame(original, recreated);
        Assert.Same(recreated, target.GetStreams()[42]);
        Assert.True(recreated.CanRead);
        Assert.True(recreated.TryReadFrame(default, out _));
        Assert.Equal(0, source.Input.Disposals);
    }

    [Theory]
    [InlineData("Connected")]
    [InlineData("Disconnected")]
    [InlineData("LatencyUpdated")]
    [InlineData("UdpLatencyUpdated")]
    [InlineData("StreamCreated")]
    [InlineData("StreamDestroyed")]
    [InlineData("SpeakingUpdated")]
    [InlineData("ClientDisconnected")]
    public async Task EveryAudioEventAwaitsEachSubscriberInOrder(string eventName)
    {
        var source = new SourceAudioClient();
        using var target = source.ToFluxer(true);
        var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var order = new List<int>();
        async Task First()
        {
            order.Add(1);
            entered.SetResult(true);
            await release.Task;
            order.Add(2);
        }
        Task Second() { order.Add(3); return Task.CompletedTask; }
        Attach(target, source, eventName, First);
        Attach(target, source, eventName, Second);
        var emitting = source.Emit(eventName);
        await entered.Task;
        Assert.False(emitting.IsCompleted);
        Assert.Equal(new[] { 1 }, order);
        release.SetResult(true);
        await emitting;
        Assert.Equal(new[] { 1, 2, 3 }, order);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DisposalDetachesEveryEventAndClosesOnlyOwnedResources(bool leaveOpen)
    {
        var source = new SourceAudioClient();
        var target = source.ToFluxer(true, leaveOpen);
        var input = target.GetStreams()[42];
        var calls = 0;
        foreach (var name in EventNames) Attach(target, source, name, () => { calls++; return Task.CompletedTask; });
        Assert.Equal(8, source.Subscribers);
        foreach (var name in EventNames) await source.Emit(name);
        Assert.Equal(8, calls);
        target.Dispose();
        target.Dispose();
        Assert.Equal(0, source.Subscribers);
        foreach (var name in EventNames) await source.Emit(name);
        Assert.Equal(8, calls);
        Assert.Equal(leaveOpen ? 0 : 1, source.Disposals);
        Assert.Equal(0, source.Input.Disposals);
        Assert.False(input.CanRead);
        Assert.Throws<ObjectDisposedException>(() => input.TryReadFrame(default, out _));
        Assert.Throws<ObjectDisposedException>(() => { _ = target.ConnectionState; });
        Assert.Throws<ObjectDisposedException>(() => target.GetStreams());
        Assert.Throws<ObjectDisposedException>(() => { _ = target.StopAsync(); });
        Assert.Throws<ObjectDisposedException>(() => { _ = target.SetSpeakingAsync(false); });
        Assert.Throws<ObjectDisposedException>(() => target.CreateOpusStream());
        Assert.Throws<ObjectDisposedException>(() => target.CreateDirectOpusStream());
        Assert.Throws<ObjectDisposedException>(() => target.CreatePCMStream(FA.AudioApplication.Music));
        Assert.Throws<ObjectDisposedException>(() => target.CreateDirectPCMStream(FA.AudioApplication.Music));
    }

    private static readonly string[] EventNames = { "Connected", "Disconnected", "LatencyUpdated", "UdpLatencyUpdated", "StreamCreated", "StreamDestroyed", "SpeakingUpdated", "ClientDisconnected" };

    private static void Attach(FA.IAudioClient target, SourceAudioClient source, string name, Func<Task> action)
    {
        switch (name)
        {
            case "Connected": target.Connected += action; break;
            case "Disconnected": target.Disconnected += error => { Assert.Same(source.Error, error); return action(); }; break;
            case "LatencyUpdated": target.LatencyUpdated += (old, current) => { Assert.Equal(-1, old); Assert.Equal(10, current); return action(); }; break;
            case "UdpLatencyUpdated": target.UdpLatencyUpdated += (old, current) => { Assert.Equal(20, old); Assert.Equal(30, current); return action(); }; break;
            case "StreamCreated": target.StreamCreated += (id, stream) => { Assert.Equal(42UL, id); Assert.Same(target.GetStreams()[42], stream); return action(); }; break;
            case "StreamDestroyed": target.StreamDestroyed += id => { Assert.Equal(42UL, id); return action(); }; break;
            case "SpeakingUpdated": target.SpeakingUpdated += (id, speaking) => { Assert.Equal(42UL, id); Assert.True(speaking); return action(); }; break;
            case "ClientDisconnected": target.ClientDisconnected += id => { Assert.Equal(42UL, id); return action(); }; break;
            default: throw new ArgumentOutOfRangeException(nameof(name));
        }
    }

    private sealed class SourceAudioClient : DA.IAudioClient
    {
        public event Func<Task> Connected;
        public event Func<Exception, Task> Disconnected;
        public event Func<int, int, Task> LatencyUpdated;
        public event Func<int, int, Task> UdpLatencyUpdated;
        public event Func<ulong, DA.AudioInStream, Task> StreamCreated;
        public event Func<ulong, Task> StreamDestroyed;
        public event Func<ulong, bool, Task> SpeakingUpdated;
        public event Func<ulong, Task> ClientDisconnected;
        public readonly SourceInput Input = new();
        public readonly Dictionary<ulong, DA.AudioInStream> Streams;
        public readonly List<string> FactoryCalls = new();
        public readonly List<SourceOutput> Outputs = new();
        public readonly Exception Error = new InvalidOperationException("source event");
        public readonly Task StopTask = Task.FromResult(123);
        public readonly Task SpeakTask = Task.FromResult(456);
        public bool Speaking;
        public int Disposals;
        public SourceAudioClient() => Streams = new() { [42] = Input, [43] = Input };
        public int Subscribers => (Connected?.GetInvocationList().Length ?? 0) + (Disconnected?.GetInvocationList().Length ?? 0)
            + (LatencyUpdated?.GetInvocationList().Length ?? 0) + (UdpLatencyUpdated?.GetInvocationList().Length ?? 0)
            + (StreamCreated?.GetInvocationList().Length ?? 0) + (StreamDestroyed?.GetInvocationList().Length ?? 0)
            + (SpeakingUpdated?.GetInvocationList().Length ?? 0) + (ClientDisconnected?.GetInvocationList().Length ?? 0);
        public Discord.ConnectionState ConnectionState => Discord.ConnectionState.Connected;
        public int Latency => -11;
        public int UdpLatency => int.MaxValue;
        public IReadOnlyDictionary<ulong, DA.AudioInStream> GetStreams() => Streams;
        public Task StopAsync() => StopTask;
        public Task SetSpeakingAsync(bool value) { Speaking = value; return SpeakTask; }
        private SourceOutput Output(string call) { FactoryCalls.Add(call); var value = new SourceOutput(); Outputs.Add(value); return value; }
        public DA.AudioOutStream CreateOpusStream(int bufferMillis = 1000) => Output($"opus:{bufferMillis}");
        public DA.AudioOutStream CreateDirectOpusStream() => Output("direct-opus");
        public DA.AudioOutStream CreatePCMStream(DA.AudioApplication application, int? bitrate = null, int bufferMillis = 1000, int packetLoss = 30)
            => Output($"pcm:{application}:{bitrate}:{bufferMillis}:{packetLoss}");
        public DA.AudioOutStream CreateDirectPCMStream(DA.AudioApplication application, int? bitrate = null, int packetLoss = 30)
            => Output($"direct-pcm:{application}:{bitrate}:{packetLoss}");
        public Task Destroy(ulong id) => StreamDestroyed?.Invoke(id) ?? Task.CompletedTask;
        public Task Emit(string name) => name switch
        {
            "Connected" => Connected?.Invoke() ?? Task.CompletedTask,
            "Disconnected" => Disconnected?.Invoke(Error) ?? Task.CompletedTask,
            "LatencyUpdated" => LatencyUpdated?.Invoke(-1, 10) ?? Task.CompletedTask,
            "UdpLatencyUpdated" => UdpLatencyUpdated?.Invoke(20, 30) ?? Task.CompletedTask,
            "StreamCreated" => StreamCreated?.Invoke(42, Input) ?? Task.CompletedTask,
            "StreamDestroyed" => Destroy(42),
            "SpeakingUpdated" => SpeakingUpdated?.Invoke(42, true) ?? Task.CompletedTask,
            "ClientDisconnected" => ClientDisconnected?.Invoke(42) ?? Task.CompletedTask,
            _ => throw new ArgumentOutOfRangeException(nameof(name))
        };
        public void Dispose() => Disposals++;
    }

    private sealed class SourceInput : DA.AudioInStream
    {
        public int Disposals;
        public DA.RTPFrame Frame = new(65530, uint.MaxValue, new byte[] { 1, 2, 3 }, true);
        public override int AvailableFrames => 3;
        public override Task<DA.RTPFrame> ReadFrameAsync(CancellationToken cancelToken) { cancelToken.ThrowIfCancellationRequested(); return Task.FromResult(Frame); }
        public override bool TryReadFrame(CancellationToken cancelToken, out DA.RTPFrame frame) { cancelToken.ThrowIfCancellationRequested(); frame = Frame; return true; }
        protected override void Dispose(bool disposing) { if (disposing) Disposals++; base.Dispose(disposing); }
    }

    private sealed class SourceOutput : DA.AudioOutStream
    {
        public int Disposals;
        public int Flushes;
        public (ushort, uint, bool) Header;
        public readonly List<byte> Written = new();
        public override void WriteHeader(ushort sequence, uint timestamp, bool missed) => Header = (sequence, timestamp, missed);
        public override Task FlushAsync(CancellationToken cancellationToken) { cancellationToken.ThrowIfCancellationRequested(); Flushes++; return Task.CompletedTask; }
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        { cancellationToken.ThrowIfCancellationRequested(); Written.AddRange(buffer.Skip(offset).Take(count)); return Task.CompletedTask; }
        protected override void Dispose(bool disposing) { if (disposing) Disposals++; base.Dispose(disposing); }
    }
}
