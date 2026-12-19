using D = Discord.Interactions;
using DB = Discord.Interactions.Builders;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Interop;

public static class FluxerInteractionGraphConversionExtensions
{
    public static F.ModuleInfo ToFluxer(this D.ModuleInfo value, FluxerInteractionGraph graph) { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value); }
    public static F.ICommandInfo ToFluxer(this D.ICommandInfo value, FluxerInteractionGraph graph) { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value); }
    public static F.IApplicationCommandInfo ToFluxer(this D.IApplicationCommandInfo value, FluxerInteractionGraph graph)
        => (F.IApplicationCommandInfo)((D.ICommandInfo)value).ToFluxer(graph);
    public static F.SlashCommandInfo ToFluxer(this D.SlashCommandInfo value, FluxerInteractionGraph graph) => (F.SlashCommandInfo)((D.ICommandInfo)value).ToFluxer(graph);
    public static F.ContextCommandInfo ToFluxer(this D.ContextCommandInfo value, FluxerInteractionGraph graph) => (F.ContextCommandInfo)((D.ICommandInfo)value).ToFluxer(graph);
    public static F.UserCommandInfo ToFluxer(this D.UserCommandInfo value, FluxerInteractionGraph graph) => (F.UserCommandInfo)((D.ICommandInfo)value).ToFluxer(graph);
    public static F.MessageCommandInfo ToFluxer(this D.MessageCommandInfo value, FluxerInteractionGraph graph) => (F.MessageCommandInfo)((D.ICommandInfo)value).ToFluxer(graph);
    public static F.ComponentCommandInfo ToFluxer(this D.ComponentCommandInfo value, FluxerInteractionGraph graph) => (F.ComponentCommandInfo)((D.ICommandInfo)value).ToFluxer(graph);
    public static F.AutocompleteCommandInfo ToFluxer(this D.AutocompleteCommandInfo value, FluxerInteractionGraph graph) => (F.AutocompleteCommandInfo)((D.ICommandInfo)value).ToFluxer(graph);
    public static F.ModalCommandInfo ToFluxer(this D.ModalCommandInfo value, FluxerInteractionGraph graph) => (F.ModalCommandInfo)((D.ICommandInfo)value).ToFluxer(graph);
    public static F.CommandInfo<TTargetParameter> ToFluxer<TSourceParameter, TTargetParameter>(this D.CommandInfo<TSourceParameter> value, FluxerInteractionGraph graph)
        where TSourceParameter : class, D.IParameterInfo where TTargetParameter : class, F.IParameterInfo
        => ((D.ICommandInfo)value).ToFluxer(graph) as F.CommandInfo<TTargetParameter>
            ?? throw new FluxerMappingException("The target command uses a different parameter metadata type.");
    public static F.IParameterInfo ToFluxer(this D.IParameterInfo value, FluxerInteractionGraph graph) { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value); }
    public static F.CommandParameterInfo ToFluxer(this D.CommandParameterInfo value, FluxerInteractionGraph graph) => (F.CommandParameterInfo)((D.IParameterInfo)value).ToFluxer(graph);
    public static F.SlashCommandParameterInfo ToFluxer(this D.SlashCommandParameterInfo value, FluxerInteractionGraph graph) => (F.SlashCommandParameterInfo)((D.IParameterInfo)value).ToFluxer(graph);
    public static F.ComponentCommandParameterInfo ToFluxer(this D.ComponentCommandParameterInfo value, FluxerInteractionGraph graph) => (F.ComponentCommandParameterInfo)((D.IParameterInfo)value).ToFluxer(graph);
    public static F.ModalCommandParameterInfo ToFluxer(this D.ModalCommandParameterInfo value, FluxerInteractionGraph graph) => (F.ModalCommandParameterInfo)((D.IParameterInfo)value).ToFluxer(graph);
    public static FB.ModuleBuilder ToFluxer(this DB.ModuleBuilder value, FluxerInteractionGraph graph, FB.ModuleBuilder? parent = null) { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value, parent); }
    public static FB.ICommandBuilder ToFluxer(this DB.ICommandBuilder value, FluxerInteractionGraph graph, FB.ModuleBuilder module) { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value, module); }
    public static FB.SlashCommandBuilder ToFluxer(this DB.SlashCommandBuilder value, FluxerInteractionGraph graph, FB.ModuleBuilder module) => (FB.SlashCommandBuilder)((DB.ICommandBuilder)value).ToFluxer(graph, module);
    public static FB.ContextCommandBuilder ToFluxer(this DB.ContextCommandBuilder value, FluxerInteractionGraph graph, FB.ModuleBuilder module) => (FB.ContextCommandBuilder)((DB.ICommandBuilder)value).ToFluxer(graph, module);
    public static FB.ComponentCommandBuilder ToFluxer(this DB.ComponentCommandBuilder value, FluxerInteractionGraph graph, FB.ModuleBuilder module) => (FB.ComponentCommandBuilder)((DB.ICommandBuilder)value).ToFluxer(graph, module);
    public static FB.AutocompleteCommandBuilder ToFluxer(this DB.AutocompleteCommandBuilder value, FluxerInteractionGraph graph, FB.ModuleBuilder module) => (FB.AutocompleteCommandBuilder)((DB.ICommandBuilder)value).ToFluxer(graph, module);
    public static FB.ModalCommandBuilder ToFluxer(this DB.ModalCommandBuilder value, FluxerInteractionGraph graph, FB.ModuleBuilder module) => (FB.ModalCommandBuilder)((DB.ICommandBuilder)value).ToFluxer(graph, module);
    public static FB.IParameterBuilder ToFluxer(this DB.IParameterBuilder value, FluxerInteractionGraph graph, FB.ICommandBuilder command) { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value, command); }
    public static FB.CommandParameterBuilder ToFluxer(this DB.CommandParameterBuilder value, FluxerInteractionGraph graph, FB.ICommandBuilder command) => (FB.CommandParameterBuilder)((DB.IParameterBuilder)value).ToFluxer(graph, command);
    public static FB.SlashCommandParameterBuilder ToFluxer(this DB.SlashCommandParameterBuilder value, FluxerInteractionGraph graph, FB.ICommandBuilder command) => (FB.SlashCommandParameterBuilder)((DB.IParameterBuilder)value).ToFluxer(graph, command);
    public static FB.ComponentCommandParameterBuilder ToFluxer(this DB.ComponentCommandParameterBuilder value, FluxerInteractionGraph graph, FB.ICommandBuilder command) => (FB.ComponentCommandParameterBuilder)((DB.IParameterBuilder)value).ToFluxer(graph, command);
    public static FB.ModalCommandParameterBuilder ToFluxer(this DB.ModalCommandParameterBuilder value, FluxerInteractionGraph graph, FB.ICommandBuilder command) => (FB.ModalCommandParameterBuilder)((DB.IParameterBuilder)value).ToFluxer(graph, command);

    public static FB.CommandBuilder<TTargetInfo, TTargetBuilder, TTargetParameter> ToFluxer<TSourceInfo, TSourceBuilder, TSourceParameter, TTargetInfo, TTargetBuilder, TTargetParameter>(
        this DB.CommandBuilder<TSourceInfo, TSourceBuilder, TSourceParameter> value, FluxerInteractionGraph graph, FB.ModuleBuilder module)
        where TSourceInfo : class, D.ICommandInfo
        where TSourceBuilder : DB.CommandBuilder<TSourceInfo, TSourceBuilder, TSourceParameter>
        where TSourceParameter : class, DB.IParameterBuilder
        where TTargetInfo : class, F.ICommandInfo
        where TTargetBuilder : FB.CommandBuilder<TTargetInfo, TTargetBuilder, TTargetParameter>
        where TTargetParameter : class, FB.IParameterBuilder
        => ((DB.ICommandBuilder)value).ToFluxer(graph, module) as FB.CommandBuilder<TTargetInfo, TTargetBuilder, TTargetParameter>
            ?? throw new FluxerMappingException("The requested target command builder generic arguments do not match its standard concrete kind.");

    public static FB.ParameterBuilder<TTargetInfo, TTargetBuilder> ToFluxer<TSourceInfo, TSourceBuilder, TTargetInfo, TTargetBuilder>(
        this DB.ParameterBuilder<TSourceInfo, TSourceBuilder> value, FluxerInteractionGraph graph, FB.ICommandBuilder command)
        where TSourceInfo : class, D.IParameterInfo where TSourceBuilder : DB.ParameterBuilder<TSourceInfo, TSourceBuilder>
        where TTargetInfo : class, F.IParameterInfo where TTargetBuilder : FB.ParameterBuilder<TTargetInfo, TTargetBuilder>
        => ((DB.IParameterBuilder)value).ToFluxer(graph, command) as FB.ParameterBuilder<TTargetInfo, TTargetBuilder>
            ?? throw new FluxerMappingException("The requested target parameter builder generic arguments do not match its standard concrete kind.");

    /// <summary>Registers complete copied metadata locally. Server application-command registration remains an explicit target service operation.</summary>
    public static async Task<F.InteractionService> ToFluxer(this D.InteractionService value, FluxerInteractionGraph graph)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(graph);
        if (!ReferenceEquals(value, graph.SourceService)) throw new FluxerMappingException("The service does not match the declared interaction graph source.");
        await graph.ServiceCopyLock.WaitAsync().ConfigureAwait(false);
        try
        {
            if (graph.ServiceCopied) return graph.TargetService;
            if (graph.Mapping.Events is null)
                throw new NotSupportedException("Interaction service conversion requires explicit target event bindings, including an empty binding when no migrated subscribers are selected.");
            graph.Mapping.Events.Validate();
            var configuration = FluxerGraphServiceConversionExtensions.ValidateConfiguration(graph);
            var parsers = new FluxerInteractionParserRegistryCopy(graph);
            var roots = FluxerInteractionGraphAccessors.SourceModules(value).Where(static module => module.Parent is null).ToArray();
            foreach (var root in roots) graph.Copy(root);
            var typed = FluxerInteractionGraphAccessors.SourceTypedModules(value).Select(pair =>
                new KeyValuePair<Type, F.ModuleInfo>(graph.MapType(pair.Key)!, graph.Copy(pair.Value))).ToArray();
            var sourceModals = new Dictionary<Type, D.ModalInfo>(FluxerInteractionGraphAccessors.SourceModals(value));
            foreach (var pair in FluxerInteractionModalCacheAccessors.Source(null))
                if (ReferenceEquals(FluxerInteractionModalSourceAccessors.Service(pair.Value), value))
                {
                    if (sourceModals.TryGetValue(pair.Key, out var existing) && !ReferenceEquals(existing, pair.Value))
                        throw new FluxerMappingException("The source modal caches contain conflicting definitions for one type.");
                    sourceModals[pair.Key] = pair.Value;
                }
            var modals = sourceModals.Select(pair =>
                new KeyValuePair<Type, F.ModalInfo>(graph.MapType(pair.Key)!, graph.Modals.Copy(pair.Value))).ToArray();
            var handlers = FluxerInteractionGraphAccessors.SourceAutocomplete(value).Select(pair =>
                new KeyValuePair<Type, F.IAutocompleteHandler>(graph.MapType(pair.Key)!, graph.Mapping.AutocompleteHandler is null
                    ? throw new NotSupportedException("A target autocomplete-handler binding is required for registered handlers.")
                    : graph.Mapping.AutocompleteHandler(pair.Value) ?? throw new FluxerMappingException("The registered autocomplete mapper returned null."))).ToArray();
            if (typed.Select(static pair => pair.Key).Distinct().Count() != typed.Length ||
                modals.Select(static pair => pair.Key).Distinct().Count() != modals.Length || handlers.Select(static pair => pair.Key).Distinct().Count() != handlers.Length)
                throw new FluxerMappingException("Distinct source registry keys collapse to one target type.");
            graph.Mapping.BindService?.Invoke(value, graph.TargetService);
            foreach (var root in roots) await graph.RegisterAsync(root).ConfigureAwait(false);
            parsers.Apply(graph.TargetService);
            graph.TargetService.LocalizationManager = configuration.LocalizationManager;
            FluxerInteractionTargetServiceAccessors.ResponseCallback(graph.TargetService) = configuration.RestResponseCallback;
            foreach (var pair in typed) FluxerInteractionGraphAccessors.TargetTypedModules(graph.TargetService)[pair.Key] = pair.Value;
            foreach (var pair in modals)
            {
                FluxerInteractionGraphAccessors.TargetModals(graph.TargetService)[pair.Key] = pair.Value;
                FluxerInteractionModalCacheAccessors.Target(null)[pair.Key] = pair.Value;
            }
            foreach (var pair in handlers) FluxerInteractionGraphAccessors.TargetAutocomplete(graph.TargetService)[pair.Key] = pair.Value;
            graph.Mapping.Events.Apply(graph.TargetService);
            graph.ServiceCopied = true;
            return graph.TargetService;
        }
        finally { graph.ServiceCopyLock.Release(); }
    }
}
