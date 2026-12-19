namespace Fluxer.Interop;

/// <summary>Retains execution errors and explicitly maps their service metadata and execution context.</summary>
public static class FluxerExecutionExceptionConversionExtensions
{
    public static Fluxer.Commands.CommandException ToFluxer(this Discord.Commands.CommandException value,
        Func<Discord.Commands.CommandInfo, Fluxer.Commands.CommandInfo>? mapCommand = null,
        Func<Discord.Commands.ICommandContext, Fluxer.Commands.ICommandContext>? mapContext = null)
    {
        ConversionGuard.Exact(value);
        return FluxerExceptionConversionExtensions.CopyDetails(value, new Fluxer.Commands.CommandException(
            Map(value.Command, mapCommand, "command")!, Map(value.Context, mapContext, "command context")!, value.Message, value));
    }

    public static Fluxer.Interactions.InteractionException ToFluxer(this Discord.Interactions.InteractionException value,
        Func<Discord.Interactions.ICommandInfo, Fluxer.Interactions.ICommandInfo>? mapCommand = null,
        Func<Discord.IInteractionContext, Fluxer.IInteractionContext>? mapContext = null)
    {
        ConversionGuard.Exact(value);
        return FluxerExceptionConversionExtensions.CopyDetails(value, new Fluxer.Interactions.InteractionException(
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
