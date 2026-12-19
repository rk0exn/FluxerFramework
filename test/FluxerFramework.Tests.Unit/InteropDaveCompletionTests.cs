using System;
using System.Runtime.InteropServices;
using FluxerFramework.Interop;
using Xunit;
using D = Discord.LibDave;
using F = FluxerFramework.LibDave;

namespace FluxerFramework.Tests;

public class InteropDaveCompletionTests
{
    [Fact]
    public unsafe void NativeSpanIsIndependentlyCopiedAndCopiesShareOneReleaseOwner()
    {
        var pointer = (int*)NativeMemory.Alloc((nuint)(3 * sizeof(int)));
        pointer[0] = 1; pointer[1] = 2; pointer[2] = 3;
        try
        {
            var original = new D.DaveAllocatedSpan<int>(pointer, 3);
            var target = original.ToFluxer();
            pointer[0] = 99;
            Assert.Equal(new[] { 1, 2, 3 }, target.ToArray());
            var alias = target;
            target.Dispose();
            Assert.True(alias.IsNull);
            Assert.False(alias.HasData);
            Assert.Throws<NullReferenceException>(() => alias.ToArray());
            alias.Dispose(); target.Dispose();
            Assert.Equal(99, original[0]);
        }
        finally { NativeMemory.Free(pointer); }
    }

    [Fact]
    public unsafe void SpanConversionKeepsNullVersusAllocatedEmptyAndMapsUnmanagedValues()
    {
        var absent = new D.DaveAllocatedSpan<byte>(null, 4).ToFluxer();
        Assert.True(absent.IsNull);
        Assert.False(absent.IsEmpty);
        Assert.Equal(4, absent.Length);
        var pointer = (byte*)NativeMemory.Alloc(2);
        try
        {
            pointer[0] = 1; pointer[1] = 2;
            using var empty = new D.DaveAllocatedSpan<byte>(pointer, 0).ToFluxer();
            Assert.False(empty.IsNull);
            Assert.True(empty.IsEmpty);
            using var mapped = new D.DaveAllocatedSpan<byte>(pointer, 2).ToFluxer(value => (ushort)(value + 100));
            Assert.Equal(new ushort[] { 101, 102 }, mapped.ToArray());
        }
        finally { NativeMemory.Free(pointer); }
    }

    [Fact]
    public void NativeCounterpartsAreExplicitIndependentAndPreserveStandardKinds()
    {
        var bindings = new FluxerDaveBindings();
        var source = new D.DaveSession(0);
        var target = new F.DaveSession(0);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(bindings));
        bindings.Bind(source, target);
        Assert.Same(target, source.ToFluxer(bindings));
        Assert.Same(target, ((D.INativeHandle)source).ToFluxer(bindings));
        Assert.Throws<FluxerMappingException>(() => bindings.Bind(new D.DaveSession(1), new F.DaveSession(1)));
        Assert.Throws<FluxerMappingException>(() => bindings.Bind(new D.DaveSession(0), new F.DaveSession(1)));
        Assert.Throws<FluxerMappingException>(() => bindings.Bind(new D.DaveSession(0), new F.DaveEncryptor(0)));
        var commit = new D.DaveCommitResult(0);
        var mappedCommit = new F.DaveCommitResult(0);
        bindings.Bind(commit, mappedCommit);
        Assert.Same(mappedCommit, ((D.IRosterProvider)commit).ToFluxer(bindings));
        Assert.Throws<ArgumentNullException>(() => source.ToFluxer(null));
        // All handles above are null or rejected before invocation; no native library is loaded.
    }

    [Fact]
    public void NativeCallbacksPreserveOrderArgumentsAndUnknownSeverityValues()
    {
        var calls = "";
        D.MLSFailureEventHandler failure = (source, reason) => calls += "a:" + source + ":" + reason;
        failure += (_, _) => calls += ";b";
        failure.ToFluxer()(null, "failure");
        Assert.Equal("a::failure;b", calls);
        D.DaveLogSinkDelegate log = (severity, file, line, message) =>
        {
            Assert.Equal((D.Binding.LoggingSeverity)123, severity);
            Assert.Equal("", file); Assert.Equal(-1, line); Assert.Null(message);
        };
        log.ToFluxer()((F.Binding.LoggingSeverity)123, "", -1, null);
        Assert.Throws<ArgumentNullException>(() => ((D.MLSFailureEventHandler)null).ToFluxer());
    }
}
