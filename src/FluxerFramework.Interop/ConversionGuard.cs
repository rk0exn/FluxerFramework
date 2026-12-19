namespace FluxerFramework.Interop;

internal static class ConversionGuard
{
    // A subclass can carry extra state that the base conversion cannot preserve.
    internal static void Exact<T>(T value) where T : class
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.GetType() != typeof(T))
            throw new NotSupportedException($"Cannot preserve state of {value.GetType().FullName} with the {typeof(T).FullName} converter.");
    }
}
