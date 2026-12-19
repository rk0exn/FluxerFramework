namespace FluxerFramework.Interop;

/// <summary>Explicit mappings for command results containing service metadata or application values.</summary>
public sealed class FluxerCommandResultMapping
{
    /// <summary>Maps a source command to a command registered with the target service.</summary>
    public Func<Discord.Commands.CommandInfo, FluxerFramework.Commands.CommandInfo>? Command { get; init; }

    /// <summary>Maps a source parameter to the corresponding target command parameter.</summary>
    public Func<Discord.Commands.ParameterInfo, FluxerFramework.Commands.ParameterInfo>? Parameter { get; init; }

    /// <summary>
    /// Maps non-null reader values. Without this mapper only known immutable BCL values are copied.
    /// Null values are preserved without invoking the mapper; a mapper must not return null for a non-null input.
    /// </summary>
    public Func<object, object>? Value { get; init; }

    /// <summary>Maps custom results and derived classes whose additional state cannot be inferred.</summary>
    public Func<Discord.Commands.IResult, FluxerFramework.Commands.IResult>? CustomResult { get; init; }
}

internal static class FluxerResultValueMapping
{
    internal static object? Map(object? value, Func<object, object>? map)
    {
        if (value is null) return null;
        if (map is not null)
            return map(value) ?? throw new FluxerMappingException("The result value mapper returned null for a non-null value.");
        if (value is string or bool or char or byte or sbyte or short or ushort or int or uint or long or ulong or
            float or double or decimal or Half or Int128 or UInt128 or IntPtr or UIntPtr or Guid or DateTime or
            DateTimeOffset or DateOnly or TimeOnly or TimeSpan or System.Numerics.BigInteger or System.Numerics.Complex or
            System.Text.Rune or Version)
            return value;
        if (value.GetType() == typeof(Uri)) return value;
        if (value is Enum && value.GetType().Assembly == typeof(object).Assembly) return value;
        throw new NotSupportedException($"An explicit mapper is required for result value {value.GetType().FullName}.");
    }
}
