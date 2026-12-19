using System.Runtime.CompilerServices;
using C = FluxerFramework.Commands;
using I = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

// Public factories normalize state or recompute reasons. These signatures match
// the pinned 3.20.2 constructors and preserve the actual stored result snapshot.
internal static class FluxerResultConstructors
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern C.ExecuteResult CommandExecute(Exception? exception, C.CommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern C.PreconditionResult CommandPrecondition(C.CommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern C.PreconditionGroupResult CommandGroup(C.CommandError? error, string? reason, ICollection<C.PreconditionResult>? results);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern C.TypeReaderResult CommandReader(IReadOnlyCollection<C.TypeReaderValue>? values, C.CommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern C.ParseResult CommandParse(IReadOnlyList<C.TypeReaderResult>? args, IReadOnlyList<C.TypeReaderResult>? parameters,
        C.CommandError? error, string? reason, C.ParameterInfo? errorParameter);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern C.SearchResult CommandSearch(string? text, IReadOnlyList<C.CommandMatch>? commands, C.CommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern C.MatchResult CommandMatch(C.CommandMatch? match, C.IResult? pipeline, C.CommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern I.ExecuteResult InteractionExecute(Exception? exception, I.InteractionCommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern I.PreconditionResult InteractionPrecondition(I.InteractionCommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern I.PreconditionGroupResult InteractionGroup(I.InteractionCommandError? error, string? reason, IEnumerable<I.PreconditionResult>? results);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern I.ParseResult InteractionParse(object?[]? args, I.InteractionCommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern I.TypeConverterResult InteractionConverter(object? value, I.InteractionCommandError? error, string? reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern I.AutocompletionResult InteractionAutocomplete(IEnumerable<FluxerFramework.AutocompleteResult>? suggestions,
        I.InteractionCommandError? error, string? reason);
}

// The type parameter belongs to SearchResult<T>, not to its constructor method.
internal static class FluxerInteractionSearchResultConstructor<T> where T : class, I.ICommandInfo
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern I.SearchResult<T> Create(string? text, T? command, string[]? captureGroups,
        I.InteractionCommandError? error, string? reason);
}
