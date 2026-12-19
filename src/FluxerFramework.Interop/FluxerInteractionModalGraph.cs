using System.Runtime.CompilerServices;
using D = Discord.Interactions;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Interop;

/// <summary>Copies complete modal metadata and retains parent and component identities in the selected target service.</summary>
public sealed class FluxerInteractionModalGraph
{
    private readonly object _gate = new();
    private readonly Dictionary<D.ModalInfo, F.ModalInfo> _modals = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<D.ModalComponentInfo, F.ModalComponentInfo> _components = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<D.ModalInfo> _inProgress = new(ReferenceEqualityComparer.Instance);
    public D.InteractionService SourceService { get; }
    public F.InteractionService TargetService { get; }
    public FluxerInteractionModalBuilderMapping Mapping { get; }

    public FluxerInteractionModalGraph(D.InteractionService sourceService, F.InteractionService targetService,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        ConversionGuard.Exact(sourceService);
        ArgumentNullException.ThrowIfNull(targetService);
        SourceService = sourceService;
        TargetService = targetService;
        Mapping = mapping ?? new();
    }

    public F.ModalInfo Copy(D.ModalInfo source)
    {
        ConversionGuard.Exact(source);
        lock (_gate)
        {
            if (_modals.TryGetValue(source, out var cached)) return cached;
            if (!ReferenceEquals(FluxerInteractionModalSourceAccessors.Service(source), SourceService))
                throw new FluxerMappingException("The modal belongs to another source interaction service.");
            if (!_inProgress.Add(source))
                throw new FluxerMappingException("A modal mapper requested an unfinished metadata graph recursively.");
            try
            {
                var builder = new FB.ModalBuilder(Map(source.Type, Mapping.Type, "modal type")!,
                    Map(FluxerInteractionModalSourceAccessors.Initializer(source), Mapping.Initializer, "modal initializer")!, TargetService)
                { Title = source.Title };
                var originals = source.Components.ToArray();
                var seen = new HashSet<D.ModalComponentInfo>(ReferenceEqualityComparer.Instance);
                foreach (var component in originals)
                {
                    ArgumentNullException.ThrowIfNull(component);
                    if (!ReferenceEquals(component.Modal, source))
                        throw new FluxerMappingException("A modal component has an inconsistent parent.");
                    if (!seen.Add(component))
                        throw new FluxerMappingException("A modal component occurs repeatedly in the source metadata graph.");
                    FluxerModalBuilderAccessors.Components(builder).Add(CopyBuilder(component, builder));
                }
                var target = new F.ModalInfo(builder);
                var copies = target.Components.ToArray();
                for (var index = 0; index < originals.Length; index++)
                {
                    if (originals[index] is D.SelectMenuComponentInfo originalSelect)
                        FluxerModalInfoTargetAccessors.SelectOptions((F.SelectMenuComponentInfo)copies[index]) =
                            originalSelect.Options?.Select(static option => option?.ToFluxer()!).ToArray()!;
                    _components.Add(originals[index], copies[index]);
                }
                _modals.Add(source, target);
                return target;
            }
            finally { _inProgress.Remove(source); }
        }
    }

    public F.ModalComponentInfo Copy(D.ModalComponentInfo source)
    {
        ArgumentNullException.ThrowIfNull(source);
        lock (_gate)
        {
            Copy(source.Modal);
            return _components.TryGetValue(source, out var target) ? target
                : throw new FluxerMappingException("The modal component is absent from its declared parent metadata.");
        }
    }

    private FB.IModalComponentBuilder CopyBuilder(D.ModalComponentInfo source, FB.ModalBuilder modal)
    {
        return source switch
        {
            D.TextInputComponentInfo item when item.GetType() == typeof(D.TextInputComponentInfo) => CopyInput(item, new FB.TextInputComponentBuilder(modal)
            { Style = item.Style.ToFluxer(), Placeholder = item.Placeholder, MinLength = item.MinLength, MaxLength = item.MaxLength, InitialValue = item.InitialValue }),
            D.SelectMenuComponentInfo item when item.GetType() == typeof(D.SelectMenuComponentInfo) => CopySelect(item, modal),
            D.UserSelectComponentInfo item when item.GetType() == typeof(D.UserSelectComponentInfo) => CopySnowflake(item, new FB.UserSelectComponentBuilder(modal)),
            D.RoleSelectComponentInfo item when item.GetType() == typeof(D.RoleSelectComponentInfo) => CopySnowflake(item, new FB.RoleSelectComponentBuilder(modal)),
            D.MentionableSelectComponentInfo item when item.GetType() == typeof(D.MentionableSelectComponentInfo) => CopySnowflake(item, new FB.MentionableSelectComponentBuilder(modal)),
            D.ChannelSelectComponentInfo item when item.GetType() == typeof(D.ChannelSelectComponentInfo) => CopyChannel(item, modal),
            D.FileUploadComponentInfo item when item.GetType() == typeof(D.FileUploadComponentInfo) => CopyFile(item, modal),
            D.TextDisplayComponentInfo item when item.GetType() == typeof(D.TextDisplayComponentInfo) => CopyCommon(item, new FB.TextDisplayComponentBuilder(modal) { Content = item.Content }),
            D.CheckboxComponentInfo item when item.GetType() == typeof(D.CheckboxComponentInfo) => CopyInput(item, new FB.CheckboxComponentBuilder(modal) { DefaultState = item.DefaultState }),
            D.CheckboxGroupComponentInfo item when item.GetType() == typeof(D.CheckboxGroupComponentInfo) => CopyCheckboxGroup(item, modal),
            D.RadioGroupComponentInfo item when item.GetType() == typeof(D.RadioGroupComponentInfo) => CopyRadioGroup(item, modal),
            _ => throw new NotSupportedException($"Unsupported modal component metadata {source.GetType().FullName}. Bind unknown component behavior explicitly before converting its metadata.")
        };
    }

    private FB.SelectMenuComponentBuilder CopySelect(D.SelectMenuComponentInfo source, FB.ModalBuilder modal)
    {
        var target = CopyInput(source, new FB.SelectMenuComponentBuilder(modal)
        { Placeholder = source.Placeholder, MinValues = source.MinValues, MaxValues = source.MaxValues });
        // These are stored option snapshots, not new user input. Restore them
        // on the final metadata object after construction so builder validation
        // cannot normalize or reject historical nullable/unusual values.
        return target;
    }

    private FB.ChannelSelectComponentBuilder CopyChannel(D.ChannelSelectComponentInfo source, FB.ModalBuilder modal)
    {
        var target = CopySnowflake(source, new FB.ChannelSelectComponentBuilder(modal));
        target.WithChannelTypes(source.ChannelTypes.Select(static type => type.ToFluxer()).ToArray());
        return target;
    }

    private FB.FileUploadComponentBuilder CopyFile(D.FileUploadComponentInfo source, FB.ModalBuilder modal)
    {
        var target = CopyInput(source, new FB.FileUploadComponentBuilder(modal) { MinValues = source.MinValues, MaxValues = source.MaxValues });
        foreach (var type in source.FileTypes) target.AddFileType(type);
        return target;
    }

    private FB.CheckboxGroupComponentBuilder CopyCheckboxGroup(D.CheckboxGroupComponentInfo source, FB.ModalBuilder modal)
    {
        var target = CopyInput(source, new FB.CheckboxGroupComponentBuilder(modal) { MinValues = source.MinValues, MaxValues = source.MaxValues });
        foreach (var option in source.Options)
            target.AddOption(new FluxerFramework.CheckboxGroupOptionProperties(option.Value, option.Label, option.Description, option.DefaultState));
        return target;
    }

    private FB.RadioGroupComponentBuilder CopyRadioGroup(D.RadioGroupComponentInfo source, FB.ModalBuilder modal)
    {
        var target = CopyInput(source, new FB.RadioGroupComponentBuilder(modal));
        foreach (var option in source.Options)
            target.AddOption(new FluxerFramework.RadioGroupOptionProperties(option.Value, option.Label, option.Description, option.IsDefault));
        return target;
    }

    private TBuilder CopyCommon<TInfo, TBuilder>(D.ModalComponentInfo source, FB.ModalComponentBuilder<TInfo, TBuilder> target)
        where TInfo : F.ModalComponentInfo where TBuilder : FB.ModalComponentBuilder<TInfo, TBuilder>
    {
        target.WithComponentType(source.ComponentType.ToFluxer());
        var type = Map(source.Type, Mapping.Type, "component property type");
        var property = Map(source.PropertyInfo, Mapping.Property, "component property metadata");
        if (property is not null && (property.DeclaringType is null || !property.DeclaringType.IsAssignableFrom(target.Modal.Type)))
            throw new FluxerMappingException("The mapped property does not belong to the target modal type.");
        if (property is not null && type is not null && property.PropertyType != type)
            throw new FluxerMappingException("The mapped property type differs from the mapped component type.");
        FluxerModalComponentAccessors<TInfo, TBuilder>.SetType(target, type!);
        FluxerModalComponentAccessors<TInfo, TBuilder>.SetProperty(target, property!);
        target.DefaultValue = FluxerResultValueMapping.Map(source.DefaultValue, Mapping.Value)!;
        target.Id = source.Id;
        target.WithAttributes(source.Attributes.Select(attribute => Map(attribute, Mapping.Attribute, "component attribute")!).ToArray());
        return (TBuilder)target;
    }

    private TBuilder CopyInput<TInfo, TBuilder>(D.InputComponentInfo source, FB.InputComponentBuilder<TInfo, TBuilder> target)
        where TInfo : F.InputComponentInfo where TBuilder : FB.InputComponentBuilder<TInfo, TBuilder>
    {
        CopyCommon(source, target);
        target.CustomId = source.CustomId;
        target.Label = source.Label;
        target.Description = source.Description;
        target.IsRequired = source.IsRequired;
        FluxerModalInputAccessors<TInfo, TBuilder>.SetConverter(target, Map(source.TypeConverter, Mapping.TypeConverter, "modal component converter")!);
        return (TBuilder)target;
    }

    private TBuilder CopySnowflake<TInfo, TBuilder>(D.SnowflakeSelectComponentInfo source, FB.SnowflakeSelectComponentBuilder<TInfo, TBuilder> target)
        where TInfo : F.InputComponentInfo where TBuilder : FB.InputComponentBuilder<TInfo, TBuilder>, FB.ISnowflakeSelectComponentBuilder
    {
        CopyInput(source, target);
        target.MinValues = source.MinValues;
        target.MaxValues = source.MaxValues;
        target.Placeholder = source.Placeholder;
        if (target.DefaultValuesType != source.DefaultValueType?.ToFluxer())
            throw new FluxerMappingException("The source select-default resource kind is inconsistent with its component type.");
        foreach (var value in source.DefaultValues)
        {
            if (Mapping.SelectDefault is null) throw new NotSupportedException("An explicit mapper is required for select-default resource IDs.");
            var copy = Mapping.SelectDefault(value);
            if (copy.Type != value.Type.ToFluxer()) throw new FluxerMappingException("The select-default mapper changed the resource kind.");
            FluxerModalSnowflakeAccessors<TInfo, TBuilder>.Defaults(target).Add(copy);
        }
        return (TBuilder)(object)target;
    }

    private static TTarget? Map<TSource, TTarget>(TSource? value, Func<TSource, TTarget>? mapper, string label)
        where TSource : class where TTarget : class
    {
        if (value is null) return null;
        if (mapper is null) throw new NotSupportedException($"An explicit mapper is required for {label}.");
        return mapper(value) ?? throw new FluxerMappingException($"The {label} mapper returned null.");
    }
}

internal static class FluxerModalInfoTargetAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.SelectMenuOption> SelectOptions(F.SelectMenuComponentInfo value);
}

internal static class FluxerInteractionModalSourceAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_interactionService")]
    internal static extern ref D.InteractionService Service(D.ModalInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_initializer")]
    internal static extern ref D.ModalInitializer Initializer(D.ModalInfo value);
}

internal static class FluxerInteractionModalCacheAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_modalInfos")]
    internal static extern ref System.Collections.Concurrent.ConcurrentDictionary<Type, D.ModalInfo> Source(
        [UnsafeAccessorType("Discord.Interactions.ModalUtils, Discord.Net.Interactions")] object? declaringType);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_modalInfos")]
    internal static extern ref System.Collections.Concurrent.ConcurrentDictionary<Type, F.ModalInfo> Target(
        [UnsafeAccessorType("FluxerFramework.Interactions.ModalUtils, FluxerFramework.Interactions")] object? declaringType);
}
