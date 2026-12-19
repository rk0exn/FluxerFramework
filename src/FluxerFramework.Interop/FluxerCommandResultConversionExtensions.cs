using System.Collections.Immutable;
using D = Discord.Commands;
using F = FluxerFramework.Commands;
using static FluxerFramework.Interop.FluxerManagementPropertiesConversionExtensions;

namespace FluxerFramework.Interop;

/// <summary>Copies standard command result snapshots with explicit mappings for service references.</summary>
public static class FluxerCommandResultConversionExtensions
{
    public static F.CommandError ToFluxer(this D.CommandError value) => (F.CommandError)(int)value;

    public static F.ExecuteResult ToFluxer(this D.ExecuteResult value)
        => FluxerResultConstructors.CommandExecute(value.Exception, value.Error?.ToFluxer(), value.ErrorReason);

    public static F.TypeReaderValue ToFluxer(this D.TypeReaderValue value, FluxerCommandResultMapping? mapping = null)
        => new(FluxerResultValueMapping.Map(value.Value, mapping?.Value), value.Score);

    public static F.TypeReaderResult ToFluxer(this D.TypeReaderResult value, FluxerCommandResultMapping? mapping = null)
        => FluxerResultConstructors.CommandReader(value.Values is null ? null : value.Values.Select(item => item.ToFluxer(mapping)).ToImmutableArray(),
            value.Error?.ToFluxer(), value.ErrorReason);

    public static F.CommandMatch ToFluxer(this D.CommandMatch value, FluxerCommandResultMapping? mapping = null)
        => new(MapReference(value.Command, mapping?.Command), value.Alias);

    public static F.ParseResult ToFluxer(this D.ParseResult value, FluxerCommandResultMapping? mapping = null)
        => FluxerResultConstructors.CommandParse(CopyReaders(value.ArgValues, mapping), CopyReaders(value.ParamValues, mapping),
            value.Error?.ToFluxer(), value.ErrorReason, MapReference(value.ErrorParameter, mapping?.Parameter));

    public static F.SearchResult ToFluxer(this D.SearchResult value, FluxerCommandResultMapping? mapping = null)
        => FluxerResultConstructors.CommandSearch(value.Text, value.Commands is null ? null : value.Commands.Select(item => item.ToFluxer(mapping)).ToImmutableArray(),
            value.Error?.ToFluxer(), value.ErrorReason);

    public static F.PreconditionResult ToFluxer(this D.PreconditionResult value, FluxerCommandResultMapping? mapping = null)
        => ConvertPrecondition(value, mapping, NewPath());

    public static F.PreconditionGroupResult ToFluxer(this D.PreconditionGroupResult value, FluxerCommandResultMapping? mapping = null)
        => Require<F.PreconditionGroupResult>(ConvertPrecondition(value, mapping, NewPath()));

    public static F.MatchResult ToFluxer(this D.MatchResult value, FluxerCommandResultMapping? mapping = null)
        => Require<F.MatchResult>(ConvertResult(value, mapping, NewPath()));

    public static F.RuntimeResult ToFluxer(this D.RuntimeResult value, FluxerCommandResultMapping mapping)
        => Require<F.RuntimeResult>(MapCustom(value, mapping));

    public static F.IResult ToFluxer(this D.IResult value, FluxerCommandResultMapping? mapping = null)
        => ConvertResult(value, mapping, NewPath());

    private static F.IResult ConvertResult(D.IResult value, FluxerCommandResultMapping? mapping, HashSet<object> path)
    {
        ArgumentNullException.ThrowIfNull(value);
        switch (value)
        {
            case D.ExecuteResult execute: return execute.ToFluxer();
            case D.TypeReaderResult reader: return reader.ToFluxer(mapping);
            case D.ParseResult parse: return parse.ToFluxer(mapping);
            case D.SearchResult search: return search.ToFluxer(mapping);
            case D.PreconditionResult precondition: return ConvertPrecondition(precondition, mapping, path);
            case D.MatchResult match when value.GetType() == typeof(D.MatchResult):
                if (!path.Add(value)) throw new FluxerMappingException("A cycle was found in the command result pipeline.");
                try
                {
                    return FluxerResultConstructors.CommandMatch(match.Match?.ToFluxer(mapping),
                        match.Pipeline is null ? null : ConvertResult(match.Pipeline, mapping, path), match.Error?.ToFluxer(), match.ErrorReason);
                }
                finally { path.Remove(value); }
            default: return MapCustom(value, mapping);
        }
    }

    private static F.PreconditionResult ConvertPrecondition(D.PreconditionResult value, FluxerCommandResultMapping? mapping, HashSet<object> path)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.GetType() == typeof(D.PreconditionResult))
            return FluxerResultConstructors.CommandPrecondition(value.Error?.ToFluxer(), value.ErrorReason);
        if (value.GetType() != typeof(D.PreconditionGroupResult))
            return Require<F.PreconditionResult>(MapCustom(value, mapping));

        if (!path.Add(value)) throw new FluxerMappingException("A cycle was found in grouped command preconditions.");
        try
        {
            var group = (D.PreconditionGroupResult)value;
            return FluxerResultConstructors.CommandGroup(group.Error?.ToFluxer(), group.ErrorReason,
                group.PreconditionResults is null ? null : group.PreconditionResults
                    .Select(item => item is null ? null! : ConvertPrecondition(item, mapping, path)).ToArray());
        }
        finally { path.Remove(value); }
    }

    private static F.IResult MapCustom(D.IResult value, FluxerCommandResultMapping? mapping)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (mapping?.CustomResult is null)
            throw new NotSupportedException($"An explicit mapper is required for custom command result {value.GetType().FullName}.");
        return mapping.CustomResult(value) ?? throw new FluxerMappingException("The custom command result mapper returned null.");
    }

    private static T Require<T>(F.IResult result) where T : class, F.IResult
        => result as T ?? throw new FluxerMappingException($"The custom result mapper must return {typeof(T).FullName}.");

    private static IReadOnlyList<F.TypeReaderResult>? CopyReaders(IReadOnlyList<D.TypeReaderResult>? values, FluxerCommandResultMapping? mapping)
        => values is null ? null : values.Select(value => value.ToFluxer(mapping)).ToImmutableArray();

    private static HashSet<object> NewPath() => new(ReferenceEqualityComparer.Instance);
}
