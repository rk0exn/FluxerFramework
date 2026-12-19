using DC = Discord.Commands;
using DI = Discord.Interactions;
using FC = FluxerFramework.Commands;
using FI = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

/// <summary>Application-selected target subscriptions. No source subscriber is inspected or retained.</summary>
public sealed class FluxerCommandServiceEventBindings
{
    public IReadOnlyList<Func<FluxerFramework.LogMessage, Task>> Log { get; init; } = [];
    public IReadOnlyList<Func<FluxerFramework.Optional<FC.CommandInfo>, FC.ICommandContext, FC.IResult, Task>> CommandExecuted { get; init; } = [];
    internal void Validate() { Validate(Log); Validate(CommandExecuted); }
    internal void Apply(FC.CommandService target)
    {
        Validate();
        foreach (var handler in Log) target.Log += handler;
        foreach (var handler in CommandExecuted) target.CommandExecuted += handler;
    }
    internal static void Validate<T>(IReadOnlyList<T> handlers) where T : Delegate
    { ArgumentNullException.ThrowIfNull(handlers); foreach (var handler in handlers) ArgumentNullException.ThrowIfNull(handler); }
}

/// <summary>Individual target interaction event subscriptions; arbitrary source callbacks are not migrated implicitly.</summary>
public sealed class FluxerInteractionServiceEventBindings
{
    public IReadOnlyList<Func<FluxerFramework.LogMessage, Task>> Log { get; init; } = [];
    public IReadOnlyList<Func<FI.SlashCommandInfo, FluxerFramework.IInteractionContext, FI.IResult, Task>> SlashCommandExecuted { get; init; } = [];
    public IReadOnlyList<Func<FI.ContextCommandInfo, FluxerFramework.IInteractionContext, FI.IResult, Task>> ContextCommandExecuted { get; init; } = [];
    public IReadOnlyList<Func<FI.ComponentCommandInfo, FluxerFramework.IInteractionContext, FI.IResult, Task>> ComponentCommandExecuted { get; init; } = [];
    public IReadOnlyList<Func<FI.AutocompleteCommandInfo, FluxerFramework.IInteractionContext, FI.IResult, Task>> AutocompleteCommandExecuted { get; init; } = [];
    public IReadOnlyList<Func<FI.IAutocompleteHandler, FluxerFramework.IInteractionContext, FI.IResult, Task>> AutocompleteHandlerExecuted { get; init; } = [];
    public IReadOnlyList<Func<FI.ModalCommandInfo, FluxerFramework.IInteractionContext, FI.IResult, Task>> ModalCommandExecuted { get; init; } = [];
    internal void Validate()
    {
        FluxerCommandServiceEventBindings.Validate(Log);
        FluxerCommandServiceEventBindings.Validate(SlashCommandExecuted);
        FluxerCommandServiceEventBindings.Validate(ContextCommandExecuted);
        FluxerCommandServiceEventBindings.Validate(ComponentCommandExecuted);
        FluxerCommandServiceEventBindings.Validate(AutocompleteCommandExecuted);
        FluxerCommandServiceEventBindings.Validate(AutocompleteHandlerExecuted);
        FluxerCommandServiceEventBindings.Validate(ModalCommandExecuted);
    }
    internal void Apply(FI.InteractionService target)
    {
        Validate();
        foreach (var handler in Log) target.Log += handler;
        foreach (var handler in SlashCommandExecuted) target.SlashCommandExecuted += handler;
        foreach (var handler in ContextCommandExecuted) target.ContextCommandExecuted += handler;
        foreach (var handler in ComponentCommandExecuted) target.ComponentCommandExecuted += handler;
        foreach (var handler in AutocompleteCommandExecuted) target.AutocompleteCommandExecuted += handler;
        foreach (var handler in AutocompleteHandlerExecuted) target.AutocompleteHandlerExecuted += handler;
        foreach (var handler in ModalCommandExecuted) target.ModalCommandExecuted += handler;
    }
}

public static class FluxerGraphServiceConversionExtensions
{
    /// <summary>Creates a service with a snapshot of the actual stored parser configuration and copies its declaration and reader registries.</summary>
    public static async Task<FC.CommandService> ToFluxer(this DC.CommandService source, FluxerCommandGraphMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var target = new FC.CommandService(source.ToFluxerConfiguration());
        try { return await source.ToFluxer(new FluxerCommandGraph(source, target, mapping)).ConfigureAwait(false); }
        catch { ((IDisposable)target).Dispose(); throw; }
    }

    /// <summary>Creates a service using an explicitly selected target REST client and a snapshot of actual source configuration.</summary>
    public static async Task<FI.InteractionService> ToFluxer(this DI.InteractionService source, FluxerFramework.Rest.DiscordRestClient targetClient,
        FluxerInteractionGraphMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(targetClient);
        ArgumentNullException.ThrowIfNull(mapping);
        var configuration = source.ToFluxerConfiguration(mapping);
        var target = new FI.InteractionService(targetClient, configuration);
        var graph = new FluxerInteractionGraph(source, target, mapping) { ServiceConfiguration = configuration };
        try { return await source.ToFluxer(graph).ConfigureAwait(false); }
        catch { target.Dispose(); throw; }
    }

    public static FC.CommandServiceConfig ToFluxerConfiguration(this DC.CommandService source)
    {
        ConversionGuard.Exact(source);
        if (FluxerGraphServiceSourceAccessors.CommandDisposed(source)) throw new ObjectDisposedException(nameof(source));
        return new()
        {
            CaseSensitiveCommands = FluxerGraphServiceSourceAccessors.CommandCaseSensitive(source),
            ThrowOnError = FluxerGraphServiceSourceAccessors.CommandThrowOnError(source),
            IgnoreExtraArgs = FluxerGraphServiceSourceAccessors.CommandIgnoreExtraArgs(source),
            SeparatorChar = FluxerGraphServiceSourceAccessors.CommandSeparator(source),
            DefaultRunMode = FluxerGraphServiceSourceAccessors.CommandRunMode(source).ToFluxer(),
            LogLevel = FluxerGraphServiceSourceAccessors.LogLevel(FluxerGraphServiceSourceAccessors.CommandLogger(source)).ToFluxer(),
            QuotationMarkAliasMap = FluxerGraphServiceSourceAccessors.CommandQuotes(source).ToDictionary(static item => item.Key, static item => item.Value)
        };
    }

    public static FI.InteractionServiceConfig ToFluxerConfiguration(this DI.InteractionService source, FluxerInteractionGraphMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        if (source.LocalizationManager is not null && mapping.LocalizationManager is null)
            throw new NotSupportedException("An explicit target localization provider binding is required.");
        var original = new DI.InteractionServiceConfig
        {
            LogLevel = FluxerGraphServiceSourceAccessors.LogLevel(FluxerGraphServiceSourceAccessors.InteractionLogger(source)),
            DefaultRunMode = FluxerGraphServiceSourceAccessors.InteractionRunMode(source),
            ThrowOnError = FluxerGraphServiceSourceAccessors.InteractionThrowOnError(source),
            InteractionCustomIdDelimiters = FluxerGraphServiceSourceAccessors.ComponentSeparators(FluxerGraphServiceSourceAccessors.ComponentMap(source)).ToArray(),
            WildCardExpression = FluxerGraphServiceSourceAccessors.InteractionWildcard(source),
            UseCompiledLambda = FluxerGraphServiceSourceAccessors.InteractionCompiled(source),
            EnableAutocompleteHandlers = FluxerGraphServiceSourceAccessors.InteractionAutocomplete(source),
            AutoServiceScopes = FluxerGraphServiceSourceAccessors.InteractionScopes(source),
            ExitOnMissingModalField = FluxerGraphServiceSourceAccessors.InteractionMissingModal(source),
            RestResponseCallback = FluxerGraphServiceSourceAccessors.InteractionResponseCallback(source),
            LocalizationManager = source.LocalizationManager
        };
        return original.ToFluxer(mapping.RestResponseCallback, mapping.LocalizationManager);
    }

    internal static void ValidateConfiguration(FluxerCommandGraph graph)
    {
        var expected = graph.SourceService.ToFluxerConfiguration();
        var actual = graph.TargetService;
        if (actual._caseSensitive != expected.CaseSensitiveCommands || actual._throwOnError != expected.ThrowOnError ||
            actual._ignoreExtraArgs != expected.IgnoreExtraArgs || actual._separatorChar != expected.SeparatorChar ||
            actual._defaultRunMode != expected.DefaultRunMode || actual._logManager.Level != expected.LogLevel ||
            !actual._quotationMarkAliasMap.OrderBy(static item => item.Key).SequenceEqual(expected.QuotationMarkAliasMap.OrderBy(static item => item.Key)))
            throw new FluxerMappingException("The selected target command service configuration differs from the stored source configuration. Use the service factory overload to copy it.");
    }

    internal static FI.InteractionServiceConfig ValidateConfiguration(FluxerInteractionGraph graph)
    {
        var expected = graph.ServiceConfiguration ??= graph.SourceService.ToFluxerConfiguration(graph.Mapping);
        var actual = graph.TargetService;
        if (actual._throwOnError != expected.ThrowOnError || actual._runMode != expected.DefaultRunMode ||
            actual._wildCardExp != expected.WildCardExpression || actual._useCompiledLambda != expected.UseCompiledLambda ||
            actual._enableAutocompleteHandlers != expected.EnableAutocompleteHandlers || actual._autoServiceScopes != expected.AutoServiceScopes ||
            actual._exitOnMissingModalField != expected.ExitOnMissingModalField || actual._logManager.Level != expected.LogLevel ||
            !FluxerInteractionTargetServiceAccessors.ComponentMap(actual).Seperators.SequenceEqual(expected.InteractionCustomIdDelimiters) ||
            !FluxerInteractionTargetServiceAccessors.ModalMap(actual).Seperators.SequenceEqual(expected.InteractionCustomIdDelimiters))
            throw new FluxerMappingException("The selected target interaction service configuration differs from the stored source configuration. Use the service factory overload to copy it.");
        return expected;
    }
}
