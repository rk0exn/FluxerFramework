using D = Discord.Audio.Streams;
using F = FluxerFramework.Audio.Streams;

namespace FluxerFramework.Interop;

/// <summary>
/// Selects an independently configured destination voice pipeline. Codec/cipher state,
/// queued frames, sequence counters and active work are not transplanted between connections.
/// For IO on the original connection, explicitly use the original-transport stream adapter instead.
/// </summary>
public sealed class FluxerAudioPipelineBinding
{
    public Discord.Audio.AudioStream Original { get; }
    public FluxerFramework.Audio.AudioStream Target { get; }
    public FluxerAudioPipelineBinding(Discord.Audio.AudioStream original, FluxerFramework.Audio.AudioStream target)
    {
        Original = original ?? throw new ArgumentNullException(nameof(original));
        Target = target ?? throw new ArgumentNullException(nameof(target));
    }
    internal T Resolve<T>(Discord.Audio.AudioStream source) where T : FluxerFramework.Audio.AudioStream
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!ReferenceEquals(source, Original)) throw new FluxerMappingException("The original voice pipeline differs from the bound connection.");
        if (Target is not T target || source.GetType().Assembly != typeof(D.InputStream).Assembly ||
            target.GetType().Assembly != typeof(F.InputStream).Assembly ||
            target.GetType().FullName != "FluxerFramework." + source.GetType().FullName![8..])
            throw new FluxerMappingException("The target must be an independently initialized pipeline of the same standard concrete kind.");
        if (source.CanRead != target.CanRead || source.CanWrite != target.CanWrite || source.CanSeek != target.CanSeek)
            throw new FluxerMappingException("The source and destination pipelines have different available IO capabilities.");
        return target;
    }
}

/// <summary>Resolves concrete voice pipelines without sharing their native ownership or changing either lifetime.</summary>
public static class FluxerAudioPipelineBindingConversionExtensions
{
    public static F.BufferedWriteStream ToFluxer(this D.BufferedWriteStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.BufferedWriteStream>(value);
    public static F.DaveDecryptStream ToFluxer(this D.DaveDecryptStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.DaveDecryptStream>(value);
    public static F.DaveEncryptStream ToFluxer(this D.DaveEncryptStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.DaveEncryptStream>(value);
    public static F.InputStream ToFluxer(this D.InputStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.InputStream>(value);
    public static F.OpusDecodeStream ToFluxer(this D.OpusDecodeStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.OpusDecodeStream>(value);
    public static F.OpusEncodeStream ToFluxer(this D.OpusEncodeStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.OpusEncodeStream>(value);
    public static F.OutputStream ToFluxer(this D.OutputStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.OutputStream>(value);
    public static F.RTPReadStream ToFluxer(this D.RTPReadStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.RTPReadStream>(value);
    public static F.RTPWriteStream ToFluxer(this D.RTPWriteStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.RTPWriteStream>(value);
    public static F.SodiumDecryptStream ToFluxer(this D.SodiumDecryptStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.SodiumDecryptStream>(value);
    public static F.SodiumEncryptStream ToFluxer(this D.SodiumEncryptStream value, FluxerAudioPipelineBinding binding) => Require(binding).Resolve<F.SodiumEncryptStream>(value);
    private static FluxerAudioPipelineBinding Require(FluxerAudioPipelineBinding binding)
        => binding ?? throw new ArgumentNullException(nameof(binding));
}
