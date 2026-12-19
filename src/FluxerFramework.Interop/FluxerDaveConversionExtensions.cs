using D = Discord.LibDave;
using F = FluxerFramework.LibDave;

namespace FluxerFramework.Interop;

/// <summary>
/// Binds independently owned native counterparts. Cryptographic session state and native
/// pointers cannot be copied; callers must initialize the target in its own native library.
/// </summary>
public sealed class FluxerDaveBindings
{
    private readonly object _gate = new();
    private readonly Dictionary<D.INativeHandle, F.INativeHandle> _handles = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<D.IRosterProvider, F.IRosterProvider> _rosters = new(ReferenceEqualityComparer.Instance);

    public void Bind(D.INativeHandle source, F.INativeHandle target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        Validate(source, target);
        lock (_gate)
        {
            _handles[source] = target;
            if (source is D.IRosterProvider original && target is F.IRosterProvider counterpart)
                _rosters[original] = counterpart;
        }
    }

    public void BindRoster(D.IRosterProvider source, F.IRosterProvider target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        if (source is D.INativeHandle original && target is F.INativeHandle counterpart)
        { Bind(original, counterpart); return; }
        lock (_gate) _rosters[source] = target;
    }

    internal T Resolve<T>(D.INativeHandle source) where T : class, F.INativeHandle
    {
        ArgumentNullException.ThrowIfNull(source);
        lock (_gate)
        {
            if (!_handles.TryGetValue(source, out var target) || target is not T result)
                throw new FluxerMappingException("No independently owned native counterpart of the required kind is bound.");
            Validate(source, result);
            if (source is D.DaveEncryptor encryptor && result is F.DaveEncryptor mappedEncryptor)
                ValidateRatchet(encryptor.Ratchet, mappedEncryptor.Ratchet);
            if (source is D.DaveDecryptor decryptor && result is F.DaveDecryptor mappedDecryptor)
                ValidateRatchet(decryptor.Ratchet, mappedDecryptor.Ratchet);
            return result;
        }
    }

    internal F.IRosterProvider Resolve(D.IRosterProvider source)
    {
        ArgumentNullException.ThrowIfNull(source);
        lock (_gate)
        {
            if (!_rosters.TryGetValue(source, out var target))
                throw new FluxerMappingException("No target roster provider is bound.");
            if (source is D.INativeHandle original && target is F.INativeHandle counterpart) Validate(original, counterpart);
            return target;
        }
    }

    private void ValidateRatchet(D.DaveKeyRatchet? source, F.DaveKeyRatchet? target)
    {
        if (source is null && target is null) return;
        if (source is null || target is null || !_handles.TryGetValue(source, out var mapped) || !ReferenceEquals(mapped, target))
            throw new FluxerMappingException("The encryptor/decryptor does not use the explicitly bound target key ratchet.");
        Validate(source, target);
    }

    private static void Validate(D.INativeHandle source, F.INativeHandle target)
    {
        if (source.UnderlyingHandle != 0 && source.UnderlyingHandle == target.UnderlyingHandle)
            throw new FluxerMappingException("Two owning wrappers must not share the same native pointer.");
        if (source.IsAlive != target.IsAlive)
            throw new FluxerMappingException("The native counterparts have different lifetime states.");
        var kindMatches = source switch
        {
            D.DaveSession => target is F.DaveSession,
            D.DaveEncryptor => target is F.DaveEncryptor,
            D.DaveDecryptor => target is F.DaveDecryptor,
            D.DaveKeyRatchet => target is F.DaveKeyRatchet,
            D.DaveCommitResult => target is F.DaveCommitResult,
            D.DaveWelcomeResult => target is F.DaveWelcomeResult,
            _ => true // An explicitly supplied custom interface implementation owns its own contract.
        };
        if (!kindMatches) throw new FluxerMappingException("The native counterpart has a different standard handle kind.");
    }
}

/// <summary>Copies allocated values and resolves explicitly initialized, independently owned native counterparts.</summary>
public static class FluxerDaveConversionExtensions
{
    public static unsafe F.DaveAllocatedSpan<T> ToFluxer<T>(this D.DaveAllocatedSpan<T> value) where T : unmanaged
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value.Length);
        return value.IsNull ? new F.DaveAllocatedSpan<T>(null, value.Length) : F.DaveAllocatedSpan<T>.CopyFrom(value.AsSpan);
    }
    public static unsafe F.DaveAllocatedSpan<TTarget> ToFluxer<TSource, TTarget>(this D.DaveAllocatedSpan<TSource> value,
        Func<TSource, TTarget> map) where TSource : unmanaged where TTarget : unmanaged
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentOutOfRangeException.ThrowIfNegative(value.Length);
        if (value.IsNull) return new F.DaveAllocatedSpan<TTarget>(null, value.Length);
        var source = value.AsSpan;
        var target = new TTarget[source.Length];
        for (var index = 0; index < source.Length; index++) target[index] = map(source[index]);
        return F.DaveAllocatedSpan<TTarget>.CopyFrom(target);
    }
    public static F.DaveSession ToFluxer(this D.DaveSession value, FluxerDaveBindings bindings) => Require(bindings).Resolve<F.DaveSession>(value);
    public static F.DaveEncryptor ToFluxer(this D.DaveEncryptor value, FluxerDaveBindings bindings) => Require(bindings).Resolve<F.DaveEncryptor>(value);
    public static F.DaveDecryptor ToFluxer(this D.DaveDecryptor value, FluxerDaveBindings bindings) => Require(bindings).Resolve<F.DaveDecryptor>(value);
    public static F.DaveKeyRatchet ToFluxer(this D.DaveKeyRatchet value, FluxerDaveBindings bindings) => Require(bindings).Resolve<F.DaveKeyRatchet>(value);
    public static F.DaveCommitResult ToFluxer(this D.DaveCommitResult value, FluxerDaveBindings bindings) => Require(bindings).Resolve<F.DaveCommitResult>(value);
    public static F.DaveWelcomeResult ToFluxer(this D.DaveWelcomeResult value, FluxerDaveBindings bindings) => Require(bindings).Resolve<F.DaveWelcomeResult>(value);
    public static F.INativeHandle ToFluxer(this D.INativeHandle value, FluxerDaveBindings bindings) => Require(bindings).Resolve<F.INativeHandle>(value);
    public static F.IRosterProvider ToFluxer(this D.IRosterProvider value, FluxerDaveBindings bindings) => Require(bindings).Resolve(value);
    public static F.MLSFailureEventHandler ToFluxer(this D.MLSFailureEventHandler value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return (source, reason) => value(source, reason);
    }
    public static F.DaveLogSinkDelegate ToFluxer(this D.DaveLogSinkDelegate value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return (severity, file, line, message) => value((D.Binding.LoggingSeverity)severity, file, line, message);
    }
    private static FluxerDaveBindings Require(FluxerDaveBindings bindings)
        => bindings ?? throw new ArgumentNullException(nameof(bindings));
}
