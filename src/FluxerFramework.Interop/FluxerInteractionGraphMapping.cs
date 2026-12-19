using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

/// <summary>Individual target behavior and type bindings used by the structural interaction graph copier.</summary>
public sealed class FluxerInteractionGraphMapping
{
    public Func<Type, Type>? Type { get; init; }
    public Func<object, object>? Value { get; init; }
    public Func<Attribute, Attribute>? Attribute { get; init; }
    public Func<D.ExecuteCallback, F.ExecuteCallback>? Callback { get; init; }
    public Func<D.TypeConverter, F.TypeConverter>? TypeConverter { get; init; }
    public Func<D.ComponentTypeConverter, F.ComponentTypeConverter>? ComponentTypeConverter { get; init; }
    public Func<D.TypeReader, F.TypeReader>? TypeReader { get; init; }
    public Func<Type, D.TypeConverter, F.TypeConverter>? RegisteredTypeConverter { get; init; }
    public Func<Type, D.ComponentTypeConverter, F.ComponentTypeConverter>? RegisteredComponentTypeConverter { get; init; }
    public Func<Type, D.TypeReader, F.TypeReader>? RegisteredTypeReader { get; init; }
    public Func<Type, D.ModalComponentTypeConverter, F.ModalComponentTypeConverter>? RegisteredModalTypeConverter { get; init; }
    public Func<Type, Type>? GenericTypeConverter { get; init; }
    public Func<Type, Type>? GenericComponentTypeConverter { get; init; }
    public Func<Type, Type>? GenericTypeReader { get; init; }
    public Func<Type, Type>? GenericModalTypeConverter { get; init; }
    public Func<D.IAutocompleteHandler, F.IAutocompleteHandler>? AutocompleteHandler { get; init; }
    public Func<D.ComplexParameterInitializer, F.ComplexParameterInitializer>? ComplexInitializer { get; init; }
    /// <summary>Individual property, initializer, converter, and resource bindings for structurally copied modal metadata.</summary>
    public FluxerInteractionModalBuilderMapping? ModalMetadata { get; init; }
    public Func<D.PreconditionAttribute, F.PreconditionAttribute>? CustomPrecondition { get; init; }
    public Func<D.ParameterPreconditionAttribute, F.ParameterPreconditionAttribute>? CustomParameterPrecondition { get; init; }
    public Func<ulong, ulong>? RoleId { get; init; }
    public Func<IEqualityComparer<Discord.InteractionContextType>, IEqualityComparer<FluxerFramework.InteractionContextType>>? ContextComparer { get; init; }
    public Func<IEqualityComparer<Discord.ApplicationIntegrationType>, IEqualityComparer<FluxerFramework.ApplicationIntegrationType>>? IntegrationComparer { get; init; }
    public Func<D.RestResponseCallback, F.RestResponseCallback>? RestResponseCallback { get; init; }
    public Func<D.ILocalizationManager, F.ILocalizationManager>? LocalizationManager { get; init; }
    /// <summary>Explicit target event subscribers. Source handlers and their captured state are never invoked or shared.</summary>
    public FluxerInteractionServiceEventBindings? Events { get; init; }
    /// <summary>Optional additional application setup after standard configuration and parser registries are copied.</summary>
    public Action<D.InteractionService, F.InteractionService>? BindService { get; init; }
}
