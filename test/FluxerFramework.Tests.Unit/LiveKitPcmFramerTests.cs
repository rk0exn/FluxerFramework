using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Audio;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class LiveKitPcmFramerTests
{
    [Theory]
    [InlineData(true, 1920)]
    [InlineData(false, 3840)]
    public async Task FragmentedWritesPreserveSamplesAndFlushOnlyTheTail(bool direct, int size)
    {
        var frames = new List<byte[]>();
        var framer = new LiveKitPcmFramer(direct, (pcm, _) =>
        {
            frames.Add(pcm.ToArray());
            return Task.CompletedTask;
        });
        var input = Enumerable.Range(0, 3840 * 6 + 480).Select(i => (byte)(i % 251)).ToArray();
        await framer.WriteAsync(input.AsMemory(0, 7), default);
        await framer.WriteAsync(input.AsMemory(7, 577), default);
        await framer.WriteAsync(input.AsMemory(584), default);
        Assert.True(framer.HasPendingSamples);
        Assert.Equal(input.Length / size, frames.Count);
        await framer.FlushAsync(default);
        await framer.FlushAsync(default);
        Assert.False(framer.HasPendingSamples);
        Assert.Equal(input.Length / size + 1, frames.Count);
        Assert.All(frames, frame => Assert.Equal(size, frame.Length));
        var actual = frames.SelectMany(x => x).ToArray();
        Assert.Equal(input, actual[..input.Length]);
        Assert.All(actual[input.Length..], value => Assert.Equal((byte)0, value));
    }

    [Fact]
    public async Task DirectCaptureSplitsTwentyMillisecondsAndCombinesShortPackets()
    {
        int calls = 0;
        var framer = new LiveKitPcmFramer(true, (pcm, _) =>
        {
            Assert.Equal(480 * 2 * sizeof(short), pcm.Length);
            calls++;
            return Task.CompletedTask;
        });
        await framer.WriteAsync(new byte[3840], default);
        Assert.Equal(2, calls);
        for (int i = 0; i < 4; i++)
            await framer.WriteAsync(new byte[480], default);
        Assert.Equal(3, calls);
        Assert.False(framer.HasPendingSamples);
    }

    [Fact]
    public async Task ClearAndFailedCaptureDoNotReplayStaleSamples()
    {
        var calls = 0;
        var framer = new LiveKitPcmFramer(true, (pcm, _) =>
        {
            if (++calls == 1) throw new IOException("test failure");
            Assert.All(pcm, x => Assert.Equal((byte)0, x));
            return Task.CompletedTask;
        });
        await framer.WriteAsync(new byte[] { 1, 2 }, default);
        framer.Clear();
        await framer.FlushAsync(default);
        Assert.Equal(0, calls);
        await Assert.ThrowsAsync<IOException>(() => framer.WriteAsync(Enumerable.Repeat((byte)7, 1920).ToArray(), default));
        Assert.False(framer.HasPendingSamples);
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => framer.WriteAsync(new byte[1920], cancelled.Token));
        await framer.WriteAsync(new byte[1920], default);
        Assert.Equal(2, calls);
    }
}
