namespace Fluxer.Interop;

/// <summary>Copies DAVE statistics without sharing native handles or allocated memory.</summary>
public static class FluxerDaveStatisticsConversionExtensions
{
    public static Fluxer.LibDave.Binding.EncryptorStats ToFluxer(this Discord.LibDave.Binding.EncryptorStats value)
        => new(value.PassThroughCount, value.EncryptSuccessCount, value.EncryptFailureCount,
            value.EncryptDuration, value.EncryptAttempts, value.EncryptMaxAttempts, value.EncryptMissingKeyCount);

    public static Fluxer.LibDave.Binding.DecryptorStats ToFluxer(this Discord.LibDave.Binding.DecryptorStats value)
        => new(value.PassThroughCount, value.DecryptSuccessCount, value.DecryptFailureCount,
            value.DecryptDuration, value.DecryptAttempts, value.DecryptMissingKeyCount, value.DecryptInvalidNonceCount);
}
