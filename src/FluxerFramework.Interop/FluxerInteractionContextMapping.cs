namespace FluxerFramework.Interop;

/// <summary>Destination identity/session bindings for interaction contexts. No source session or response sink is reused automatically.</summary>
public sealed class FluxerInteractionContextMapping
{
    public FluxerEntityConversionContext Entities { get; }
    /// <summary>
    /// Supplies an application-owned destination HTTP response sink for a non-null source sink.
    /// The mapper must supply the intended destination behavior; behavior is not inferred from delegate metadata.
    /// </summary>
    public Func<Func<string, Task>, Func<string, Task>>? ResponseCallback { get; init; }
    /// <summary>Explicit handling of custom context state. The result still undergoes destination identity and session checks.</summary>
    public Func<Discord.IInteractionContext, FluxerFramework.IInteractionContext>? CustomContext { get; init; }

    public FluxerInteractionContextMapping(FluxerEntityConversionContext entities)
    {
        ArgumentNullException.ThrowIfNull(entities);
        Entities = entities;
    }
}
