namespace FluxerFramework.Interop;

/// <summary>Retains execution errors and explicitly maps their service metadata and execution context.</summary>
public static class FluxerExecutionExceptionConversionExtensions
{
    public static FluxerFramework.Commands.CommandException ToFluxer(this Discord.Commands.CommandException value,
        Func<Discord.Commands.CommandInfo, FluxerFramework.Commands.CommandInfo>? mapCommand = null,
        Func<Discord.Commands.ICommandContext, FluxerFramework.Commands.ICommandContext>? mapContext = null)
    {
        ConversionGuard.Exact(value);
        return FluxerExceptionConversionExtensions.CopyDetails(value, new FluxerFramework.Commands.CommandException(
            Map(value.Command, mapCommand, "command")!, Map(value.Context, mapContext, "command context")!, value.Message, value));
    }

    public static FluxerFramework.Interactions.InteractionException ToFluxer(this Discord.Interactions.InteractionException value,
        Func<Discord.Interactions.ICommandInfo, FluxerFramework.Interactions.ICommandInfo>? mapCommand = null,
        Func<Discord.IInteractionContext, FluxerFramework.IInteractionContext>? mapContext = null)
    {
        ConversionGuard.Exact(value);
        return FluxerExceptionConversionExtensions.CopyDetails(value, new FluxerFramework.Interactions.InteractionException(
            Map(value.CommandInfo, mapCommand, "interaction command")!, Map(value.InteractionContext, mapContext, "interaction context")!, value.Message, value));
    }

    private static TTarget? Map<TSource, TTarget>(TSource? source, Func<TSource, TTarget>? map, string label)
        where TSource : class where TTarget : class
    {
        if (source is null) return null;
        if (map is null) throw new NotSupportedException($"An explicit mapper is required for the {label}.");
        return map(source) ?? throw new FluxerMappingException($"The {label} mapper returned null.");
    }
}
