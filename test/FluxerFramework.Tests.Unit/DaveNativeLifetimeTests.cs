#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.LibDave;
using Xunit;

namespace FluxerFramework.Tests;

// These tests exercise managed operation ownership and NativeMemory allocations.
// They never call libdave, create a native session or perform cryptography.
public class DaveNativeLifetimeTests
{
    [Fact]
    public async Task SynchronousCallbackKeepsItsLeaseUntilNativeStartReturns()
    {
        var releases = 0;
        var request = new DaveSession.FingerprintRequest(42, default, () => releases++);
        var bytes = new byte[] { 1, 2, 3 };
        request.Complete(bytes);
        bytes[0] = 9;
        request.EndCallback();
        Assert.False(request.IsReleased);
        Assert.Equal(0, releases);
        request.EndStart();
        Assert.True(request.IsReleased);
        Assert.Equal(1, releases);
        Assert.Equal(new byte[] { 1, 2, 3 }, (await request.Task).ToArray());
    }

    [Fact]
    public async Task CancellationKeepsNativeContextAliveUntilTheLateCallback()
    {
        using var cancellation = new CancellationTokenSource();
        var releases = 0;
        var request = new DaveSession.FingerprintRequest(42, cancellation.Token, () => releases++);
        var context = request.NativeContext;
        request.EndStart();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request.Task);
        Assert.False(request.IsReleased);
        Assert.Equal(0, releases);
        Assert.Same(request, DaveSession.FingerprintRequest.FromNativeContext(context));
        request.Complete(new byte[] { 4, 5 });
        request.EndCallback();
        Assert.True(request.IsReleased);
        Assert.Equal(1, releases);
        Assert.True(request.Task.IsCanceled);
    }

    [Fact]
    public async Task SuccessfulCompletionUnregistersCancellationAndReleasesExactlyOnce()
    {
        using var cancellation = new CancellationTokenSource();
        var releases = 0;
        var request = new DaveSession.FingerprintRequest(42, cancellation.Token, () => releases++);
        request.EndStart();
        request.Complete(new byte[] { 7 });
        request.EndCallback();
        Assert.Equal(new byte[] { 7 }, (await request.Task).ToArray());
        cancellation.Cancel();
        request.EndStart();
        request.EndCallback();
        Assert.Equal(1, releases);
        Assert.True(request.Task.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task NativeStartAndCallbackMayFinishOnDifferentThreads()
    {
        var releases = 0;
        var request = new DaveSession.FingerprintRequest(42, default, () => Interlocked.Increment(ref releases));
        await Task.WhenAll(Task.Run(request.EndStart), Task.Run(() =>
        {
            request.Complete(new byte[] { 8 });
            request.EndCallback();
        }));
        Assert.True(request.IsReleased);
        Assert.Equal(1, releases);
        Assert.Equal(new byte[] { 8 }, (await request.Task).ToArray());
    }

    [Fact]
    public async Task NativeStartFailureReleasesTheUnsubmittedCallbackContext()
    {
        var releases = 0;
        var request = new DaveSession.FingerprintRequest(42, default, () => releases++);
        var error = new InvalidOperationException("fixture failure");
        request.FailStart(error);
        Assert.False(request.IsReleased);
        request.EndStart();
        Assert.Same(error, await Assert.ThrowsAsync<InvalidOperationException>(() => request.Task));
        Assert.True(request.IsReleased);
        Assert.Equal(1, releases);
    }

    [Fact]
    public void NativeContextRootsTheRequestAndItsNulTerminatedUserId()
    {
        var context = RootedContext(out var weak);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.True(weak.TryGetTarget(out var request));
        Assert.Same(request, DaveSession.FingerprintRequest.FromNativeContext(context));
        Assert.Equal(ulong.MaxValue.ToString(CultureInfo.InvariantCulture), Marshal.PtrToStringUTF8(request!.UserIdAddress));
        request.EndStart();
        request.Complete(ReadOnlySpan<byte>.Empty);
        request.EndCallback();
        Assert.True(request.IsReleased);
    }

    [Theory]
    [InlineData(0UL)]
    [InlineData(ulong.MaxValue)]
    public unsafe void IdCStringIsTerminatedAndDisposeIsIdempotent(ulong id)
    {
        var owner = FluxerFramework.LibDave.Utils.ToCString(id, out var text);
        try
        {
            Assert.Equal(id.ToString(CultureInfo.InvariantCulture), Marshal.PtrToStringUTF8(owner.Pointer));
            Assert.Equal(0, ((byte*)owner.Pointer)[text.Length]);
            Assert.InRange(text.Length, 1, FluxerFramework.LibDave.Utils.SnowflakeMaxCStringLength - 1);
            owner.Dispose();
            Assert.Equal(IntPtr.Zero, owner.Pointer);
            owner.Dispose();
        }
        finally { owner.Dispose(); }
    }

    [Fact]
    public unsafe void IdArrayOwnsItsIndependentStringsAndHandlesEmptyAndRepeatedDispose()
    {
        var source = new List<ulong> { 0, ulong.MaxValue };
        var owner = FluxerFramework.LibDave.Utils.GetIds(source);
        try
        {
            source[0] = 12;
            Assert.Equal(2, owner.Length);
            Assert.Equal("0", Marshal.PtrToStringUTF8((IntPtr)owner.Pointer[0]));
            Assert.Equal(ulong.MaxValue.ToString(CultureInfo.InvariantCulture), Marshal.PtrToStringUTF8((IntPtr)owner.Pointer[1]));
            owner.Dispose();
            Assert.True(owner.Pointer is null);
            owner.Dispose();
        }
        finally { owner.Dispose(); }

        var empty = FluxerFramework.LibDave.Utils.GetIds(Array.Empty<ulong>());
        Assert.Equal(0, empty.Length);
        empty.Dispose();
        Assert.True(empty.Pointer is null);
        empty.Dispose();
    }

    [Fact]
    public void CopiedAllocatedSpanSharesOneReleaseOwner()
    {
        var first = DaveAllocatedSpan<int>.CopyFrom(new[] { 1, 2 });
        var second = first;
        Assert.Equal(new[] { 1, 2 }, second.ToArray());
        first.Dispose();
        Assert.True(second.IsNull);
        second.Dispose();
        first.Dispose();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static IntPtr RootedContext(out WeakReference<DaveSession.FingerprintRequest> weak)
    {
        var request = new DaveSession.FingerprintRequest(ulong.MaxValue, default, static () => { });
        weak = new(request);
        return request.NativeContext;
    }
}
