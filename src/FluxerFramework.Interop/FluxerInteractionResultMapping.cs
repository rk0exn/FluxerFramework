namespace FluxerFramework.Interop;

/// <summary>Explicit mappings for interaction results containing commands or application values.</summary>
public sealed class FluxerInteractionResultMapping
{
    /// <summary>Maps command metadata to the corresponding target service command.</summary>
    public Func<Discord.Interactions.ICommandInfo, FluxerFramework.Interactions.ICommandInfo>? Command { get; init; }

    /// <summary>
    /// Maps non-null parsed arguments, type-converter values and autocomplete suggestion values.
    /// Without this mapper only known immutable BCL values are copied. Null values are preserved without
    /// invoking the mapper; a mapper must not return null for a non-null input.
    /// </summary>
    public Func<object, object>? Value { get; init; }

    /// <summary>
    /// Maps custom results, derived classes, and interface-dispatched search results with custom metadata
    /// type arguments whose additional state cannot be inferred.
    /// </summary>
    public Func<Discord.Interactions.IResult, FluxerFramework.Interactions.IResult>? CustomResult { get; init; }
}
