using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using D = Discord.Interactions;
using DB = Discord.Interactions.Builders;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Interop;

internal static class FluxerInteractionGraphAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_TypeInfo")]
    internal static extern TypeInfo? BuilderType(DB.ModuleBuilder value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_complexParameterInitializer")]
    internal static extern ref D.ComplexParameterInitializer ComplexInitializer(D.SlashCommandParameterInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_TypeConverter")]
    internal static extern void SetSlashConverter(FB.SlashCommandParameterBuilder value, F.TypeConverter converter);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_TypeConverter")]
    internal static extern void SetComponentConverter(FB.ComponentCommandParameterBuilder value, F.ComponentTypeConverter converter);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_TypeReader")]
    internal static extern void SetComponentReader(FB.ComponentCommandParameterBuilder value, F.TypeReader reader);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Modal")]
    internal static extern void SetModal(FB.ModalCommandParameterBuilder value, F.ModalInfo modal);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_TypeReader")]
    internal static extern void SetModalReader(FB.ModalCommandParameterBuilder value, F.TypeReader reader);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlashCommands>k__BackingField")]
    internal static extern ref IReadOnlyList<F.SlashCommandInfo> ModuleSlash(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ContextCommands>k__BackingField")]
    internal static extern ref IReadOnlyList<F.ContextCommandInfo> ModuleContext(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ComponentCommands>k__BackingField")]
    internal static extern ref IReadOnlyCollection<F.ComponentCommandInfo> ModuleComponent(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutocompleteCommands>k__BackingField")]
    internal static extern ref IReadOnlyCollection<F.AutocompleteCommandInfo> ModuleAutocomplete(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ModalCommands>k__BackingField")]
    internal static extern ref IReadOnlyCollection<F.ModalCommandInfo> ModuleModal(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SubModules>k__BackingField")]
    internal static extern ref IReadOnlyList<F.ModuleInfo> SubModules(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ContextTypes>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.InteractionContextType> ModuleContexts(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IntegrationTypes>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ApplicationIntegrationType> ModuleIntegrations(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ContextTypes>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.InteractionContextType> SlashContexts(F.SlashCommandInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IntegrationTypes>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ApplicationIntegrationType> SlashIntegrations(F.SlashCommandInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ContextTypes>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.InteractionContextType> ContextContexts(F.ContextCommandInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IntegrationTypes>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ApplicationIntegrationType> ContextIntegrations(F.ContextCommandInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_lock")]
    internal static extern ref SemaphoreSlim ServiceLock(F.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "LoadModuleInternal")]
    internal static extern void LoadModule(F.InteractionService value, F.ModuleInfo module);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_typedModuleDefs")]
    internal static extern ref ConcurrentDictionary<Type, D.ModuleInfo> SourceTypedModules(D.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_typedModuleDefs")]
    internal static extern ref ConcurrentDictionary<Type, F.ModuleInfo> TargetTypedModules(F.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_moduleDefs")]
    internal static extern ref HashSet<D.ModuleInfo> SourceModules(D.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_modalInfos")]
    internal static extern ref ConcurrentDictionary<Type, D.ModalInfo> SourceModals(D.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_modalInfos")]
    internal static extern ref ConcurrentDictionary<Type, F.ModalInfo> TargetModals(F.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_autocompleteHandlers")]
    internal static extern ref ConcurrentDictionary<Type, D.IAutocompleteHandler> SourceAutocomplete(D.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_autocompleteHandlers")]
    internal static extern ref ConcurrentDictionary<Type, F.IAutocompleteHandler> TargetAutocomplete(F.InteractionService value);
}

internal static class FluxerInteractionSourceCommandAccessors<TParameter> where TParameter : class, D.IParameterInfo
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_action")]
    internal static extern ref D.ExecuteCallback Callback(D.CommandInfo<TParameter> value);
}

internal static class FluxerInteractionParameterAccessors<TInfo, TBuilder>
    where TInfo : class, F.IParameterInfo where TBuilder : FB.ParameterBuilder<TInfo, TBuilder>
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ParameterType")]
    internal static extern void SetType(FB.ParameterBuilder<TInfo, TBuilder> value, Type type);
}
