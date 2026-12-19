namespace FluxerFramework.Interop;

internal static class LocalizationCopy
{
    // The upstream builder validates on assignment but exposes the resulting
    // dictionary through an interface that callers can mutate afterwards. Start
    // with an empty accepted dictionary, then copy the current stored values.
    public static void Copy(IReadOnlyDictionary<string, string> source,
        Action<IDictionary<string, string>> initialize,
        Func<IReadOnlyDictionary<string, string>> target)
    {
        initialize(new Dictionary<string, string>());
        if (target() is not IDictionary<string, string> destination)
            throw new NotSupportedException("The target localization dictionary is not writable.");
        foreach (var entry in source) destination.Add(entry.Key, entry.Value);
    }
}
