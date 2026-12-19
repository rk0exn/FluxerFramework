using System;
using System.Runtime.InteropServices;
using FluxerFramework.Interop;
using Xunit;

namespace FluxerFramework.Tests;

public class InteropDaveStatisticsTests
{
    [Fact]
    public void EncryptorCountersKeepNativeFieldOrderAndUnsignedRange()
    {
        // The baseline is a sequential native struct with seven readonly ulong fields.
        // Materialize a native response rather than relying on a constructor added by FluxerFramework.
        ulong[] words = [0, 1, ulong.MaxValue, 0x8000000000000000, 17, 29, 43];
        var source = MemoryMarshal.Read<Discord.LibDave.Binding.EncryptorStats>(MemoryMarshal.AsBytes(words.AsSpan()));
        var target = source.ToFluxer();
        Assert.Equal(source.PassThroughCount, target.PassThroughCount);
        Assert.Equal(source.EncryptSuccessCount, target.EncryptSuccessCount);
        Assert.Equal(source.EncryptFailureCount, target.EncryptFailureCount);
        Assert.Equal(source.EncryptDuration, target.EncryptDuration);
        Assert.Equal(source.EncryptAttempts, target.EncryptAttempts);
        Assert.Equal(source.EncryptMaxAttempts, target.EncryptMaxAttempts);
        Assert.Equal(source.EncryptMissingKeyCount, target.EncryptMissingKeyCount);
        Assert.Equal(ulong.MaxValue, target.EncryptFailureCount);
        Assert.Equal(7 * sizeof(ulong), Marshal.SizeOf<FluxerFramework.LibDave.Binding.EncryptorStats>());
        words[6] = 0;
        Assert.Equal(43UL, target.EncryptMissingKeyCount);
    }

    [Fact]
    public void DecryptorCountersKeepNativeFieldOrderAndUnsignedRange()
    {
        ulong[] words = [ulong.MaxValue, 2, 3, 0x8000000000000000, 19, 31, 47];
        var source = MemoryMarshal.Read<Discord.LibDave.Binding.DecryptorStats>(MemoryMarshal.AsBytes(words.AsSpan()));
        var target = source.ToFluxer();
        Assert.Equal(source.PassThroughCount, target.PassThroughCount);
        Assert.Equal(source.DecryptSuccessCount, target.DecryptSuccessCount);
        Assert.Equal(source.DecryptFailureCount, target.DecryptFailureCount);
        Assert.Equal(source.DecryptDuration, target.DecryptDuration);
        Assert.Equal(source.DecryptAttempts, target.DecryptAttempts);
        Assert.Equal(source.DecryptMissingKeyCount, target.DecryptMissingKeyCount);
        Assert.Equal(source.DecryptInvalidNonceCount, target.DecryptInvalidNonceCount);
        Assert.Equal(ulong.MaxValue, target.PassThroughCount);
        Assert.Equal(7 * sizeof(ulong), Marshal.SizeOf<FluxerFramework.LibDave.Binding.DecryptorStats>());
        words[6] = 0;
        Assert.Equal(47UL, target.DecryptInvalidNonceCount);
    }

    [Fact]
    public void DefaultStatisticsRemainZeroWithoutLoadingNativeLibrary()
    {
        var encryption = default(Discord.LibDave.Binding.EncryptorStats).ToFluxer();
        var decryption = default(Discord.LibDave.Binding.DecryptorStats).ToFluxer();
        Assert.Equal(default(FluxerFramework.LibDave.Binding.EncryptorStats), encryption);
        Assert.Equal(default(FluxerFramework.LibDave.Binding.DecryptorStats), decryption);
    }
}
