using System.Collections.Immutable;
using D = Discord.Interactions;
using F = FluxerFramework.Interactions;
using static FluxerFramework.Interop.FluxerManagementPropertiesConversionExtensions;

namespace FluxerFramework.Interop;

/// <summary>Copies standard interaction result snapshots with explicit mappings for service references.</summary>
public static class FluxerInteractionResultConversionExtensions
{
    public static F.InteractionCommandError ToFluxer(this D.InteractionCommandError value)
        => (F.InteractionCommandError)(int)value;

    public static F.ExecuteResult ToFluxer(this D.ExecuteResult value)
        => FluxerResultConstructors.InteractionExecute(value.Exception, value.Error?.ToFluxer(), value.ErrorReason);

    public static F.ParseResult ToFluxer(this D.ParseResult value, FluxerInteractionResultMapping? mapping = null)
        => FluxerResultConstructors.InteractionParse(value.Args is null ? null :
            value.Args.Select(item => FluxerResultValueMapping.Map(item, mapping?.Value)).ToArray(),
            value.Error?.ToFluxer(), value.ErrorReason);

    public static F.TypeConverterResult ToFluxer(this D.TypeConverterResult value, FluxerInteractionResultMapping? mapping = null)
        => FluxerResultConstructors.InteractionConverter(FluxerResultValueMapping.Map(value.Value, mapping?.Value),
            value.Error?.ToFluxer(), value.ErrorReason);

    public static F.AutocompletionResult ToFluxer(this D.AutocompletionResult value, FluxerInteractionResultMapping? mapping = null)
        => FluxerResultConstructors.InteractionAutocomplete(value.Suggestions is null ? null :
            value.Suggestions.Select(item => item is null ? null! :
                item.ToFluxer(input => FluxerResultValueMapping.Map(input, mapping?.Value)!)).ToImmutableArray(),
            value.Error?.ToFluxer(), value.ErrorReason);

    public static F.PreconditionResult ToFluxer(this D.PreconditionResult value, FluxerInteractionResultMapping? mapping = null)
        => ConvertPrecondition(value, mapping, NewPath());

    public static F.PreconditionGroupResult ToFluxer(this D.PreconditionGroupResult value, FluxerInteractionResultMapping? mapping = null)
        => Require<F.PreconditionGroupResult>(ConvertPrecondition(value, mapping, NewPath()));

    public static F.RuntimeResult ToFluxer(this D.RuntimeResult value, FluxerInteractionResultMapping mapping)
        => Require<F.RuntimeResult>(MapCustom(value, mapping));

    /// <summary>
    /// Copies a search result with explicitly typed source and target command metadata.
    /// A non-null source command requires a mapper returning a non-null target command.
    /// </summary>
    public static F.SearchResult<TTarget> ToFluxer<TSource, TTarget>(this D.SearchResult<TSource> value,
        Func<TSource, TTarget>? mapCommand)
        where TSource : class, D.ICommandInfo
        where TTarget : class, F.ICommandInfo
        => FluxerInteractionSearchResultConstructor<TTarget>.Create(value.Text, MapReference(value.Command, mapCommand),
            value.RegexCaptureGroups is null ? null : (string[])value.RegexCaptureGroups.Clone(),
            value.Error?.ToFluxer(), value.ErrorReason);

    public static F.SearchResult<F.ICommandInfo> ToFluxer(this D.SearchResult<D.ICommandInfo> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.ICommandInfo, F.ICommandInfo>(value, mapping);

    public static F.SearchResult<F.SlashCommandInfo> ToFluxer(this D.SearchResult<D.SlashCommandInfo> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.SlashCommandInfo, F.SlashCommandInfo>(value, mapping);

    public static F.SearchResult<F.ComponentCommandInfo> ToFluxer(this D.SearchResult<D.ComponentCommandInfo> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.ComponentCommandInfo, F.ComponentCommandInfo>(value, mapping);

    public static F.SearchResult<F.ModalCommandInfo> ToFluxer(this D.SearchResult<D.ModalCommandInfo> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.ModalCommandInfo, F.ModalCommandInfo>(value, mapping);

    public static F.SearchResult<F.ContextCommandInfo> ToFluxer(this D.SearchResult<D.ContextCommandInfo> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.ContextCommandInfo, F.ContextCommandInfo>(value, mapping);

    public static F.SearchResult<F.UserCommandInfo> ToFluxer(this D.SearchResult<D.UserCommandInfo> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.UserCommandInfo, F.UserCommandInfo>(value, mapping);

    public static F.SearchResult<F.MessageCommandInfo> ToFluxer(this D.SearchResult<D.MessageCommandInfo> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.MessageCommandInfo, F.MessageCommandInfo>(value, mapping);

    public static F.SearchResult<F.AutocompleteCommandInfo> ToFluxer(this D.SearchResult<D.AutocompleteCommandInfo> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.AutocompleteCommandInfo, F.AutocompleteCommandInfo>(value, mapping);

    public static F.SearchResult<F.CommandInfo<F.IParameterInfo>> ToFluxer(this D.SearchResult<D.CommandInfo<D.IParameterInfo>> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.CommandInfo<D.IParameterInfo>, F.CommandInfo<F.IParameterInfo>>(value, mapping);

    public static F.SearchResult<F.CommandInfo<F.CommandParameterInfo>> ToFluxer(this D.SearchResult<D.CommandInfo<D.CommandParameterInfo>> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.CommandInfo<D.CommandParameterInfo>, F.CommandInfo<F.CommandParameterInfo>>(value, mapping);

    public static F.SearchResult<F.CommandInfo<F.SlashCommandParameterInfo>> ToFluxer(this D.SearchResult<D.CommandInfo<D.SlashCommandParameterInfo>> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.CommandInfo<D.SlashCommandParameterInfo>, F.CommandInfo<F.SlashCommandParameterInfo>>(value, mapping);

    public static F.SearchResult<F.CommandInfo<F.ComponentCommandParameterInfo>> ToFluxer(this D.SearchResult<D.CommandInfo<D.ComponentCommandParameterInfo>> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.CommandInfo<D.ComponentCommandParameterInfo>, F.CommandInfo<F.ComponentCommandParameterInfo>>(value, mapping);

    public static F.SearchResult<F.CommandInfo<F.ModalCommandParameterInfo>> ToFluxer(this D.SearchResult<D.CommandInfo<D.ModalCommandParameterInfo>> value,
        FluxerInteractionResultMapping? mapping = null)
        => ConvertSearch<D.CommandInfo<D.ModalCommandParameterInfo>, F.CommandInfo<F.ModalCommandParameterInfo>>(value, mapping);

    /// <summary>
    /// Copies standard results without erasing their concrete kind. Search results with application-defined
    /// command metadata type arguments require CustomResult; their typed conversion can use ToFluxer&lt;TSource, TTarget&gt;.
    /// </summary>
    public static F.IResult ToFluxer(this D.IResult value, FluxerInteractionResultMapping? mapping = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            D.ExecuteResult execute => execute.ToFluxer(),
            D.ParseResult parse => parse.ToFluxer(mapping),
            D.TypeConverterResult converter => converter.ToFluxer(mapping),
            D.AutocompletionResult autocomplete => autocomplete.ToFluxer(mapping),
            D.PreconditionResult precondition => ConvertPrecondition(precondition, mapping, NewPath()),
            D.SearchResult<D.ICommandInfo> search => search.ToFluxer(mapping),
            D.SearchResult<D.SlashCommandInfo> search => search.ToFluxer(mapping),
            D.SearchResult<D.ComponentCommandInfo> search => search.ToFluxer(mapping),
            D.SearchResult<D.ModalCommandInfo> search => search.ToFluxer(mapping),
            D.SearchResult<D.ContextCommandInfo> search => search.ToFluxer(mapping),
            D.SearchResult<D.UserCommandInfo> search => search.ToFluxer(mapping),
            D.SearchResult<D.MessageCommandInfo> search => search.ToFluxer(mapping),
            D.SearchResult<D.AutocompleteCommandInfo> search => search.ToFluxer(mapping),
            D.SearchResult<D.CommandInfo<D.IParameterInfo>> search => search.ToFluxer(mapping),
            D.SearchResult<D.CommandInfo<D.CommandParameterInfo>> search => search.ToFluxer(mapping),
            D.SearchResult<D.CommandInfo<D.SlashCommandParameterInfo>> search => search.ToFluxer(mapping),
            D.SearchResult<D.CommandInfo<D.ComponentCommandParameterInfo>> search => search.ToFluxer(mapping),
            D.SearchResult<D.CommandInfo<D.ModalCommandParameterInfo>> search => search.ToFluxer(mapping),
            _ => MapCustom(value, mapping)
        };
    }

    private static F.SearchResult<TTarget> ConvertSearch<TSource, TTarget>(D.SearchResult<TSource> value,
        FluxerInteractionResultMapping? mapping)
        where TSource : class, D.ICommandInfo
        where TTarget : class, F.ICommandInfo
        => value.ToFluxer<TSource, TTarget>(source =>
        {
            var target = MapReference<D.ICommandInfo, F.ICommandInfo>(source, mapping?.Command);
            return target as TTarget ?? throw new FluxerMappingException(
                $"The interaction command mapper must return {typeof(TTarget).FullName}.");
        });

    private static F.PreconditionResult ConvertPrecondition(D.PreconditionResult value,
        FluxerInteractionResultMapping? mapping, HashSet<object> path)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.GetType() == typeof(D.PreconditionResult))
            return FluxerResultConstructors.InteractionPrecondition(value.Error?.ToFluxer(), value.ErrorReason);
        if (value.GetType() != typeof(D.PreconditionGroupResult))
            return Require<F.PreconditionResult>(MapCustom(value, mapping));

        if (!path.Add(value)) throw new FluxerMappingException("A cycle was found in grouped interaction preconditions.");
        try
        {
            var group = (D.PreconditionGroupResult)value;
            return FluxerResultConstructors.InteractionGroup(group.Error?.ToFluxer(), group.ErrorReason,
                group.Results is null ? null : group.Results
                    .Select(item => item is null ? null! : ConvertPrecondition(item, mapping, path)).ToImmutableArray());
        }
        finally { path.Remove(value); }
    }

    private static F.IResult MapCustom(D.IResult value, FluxerInteractionResultMapping? mapping)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (mapping?.CustomResult is null)
            throw new NotSupportedException($"An explicit mapper is required for custom interaction result {value.GetType().FullName}.");
        return mapping.CustomResult(value) ?? throw new FluxerMappingException("The custom interaction result mapper returned null.");
    }

    private static T Require<T>(F.IResult result) where T : class, F.IResult
        => result as T ?? throw new FluxerMappingException($"The custom result mapper must return {typeof(T).FullName}.");

    private static HashSet<object> NewPath() => new(ReferenceEqualityComparer.Instance);
}

