using System.Reflection;
using System.Runtime.CompilerServices;
using D = Discord.Interactions;
using DB = Discord.Interactions.Builders;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Interop;

/// <summary>Copies interaction modal builders into an explicitly selected target service or parent modal.</summary>
public static class FluxerInteractionModalBuilderConversionExtensions
{
    public static FB.ModalComponentBuilder<TTargetInfo, TTargetBuilder> ToFluxer<TSourceInfo, TSourceBuilder, TTargetInfo, TTargetBuilder>(
        this DB.ModalComponentBuilder<TSourceInfo, TSourceBuilder> value, FB.ModalBuilder modal, FluxerInteractionModalBuilderMapping? mapping = null)
        where TSourceInfo : D.ModalComponentInfo where TSourceBuilder : DB.ModalComponentBuilder<TSourceInfo, TSourceBuilder>
        where TTargetInfo : F.ModalComponentInfo where TTargetBuilder : FB.ModalComponentBuilder<TTargetInfo, TTargetBuilder>
        => ((DB.IModalComponentBuilder)value).ToFluxer(modal, mapping) as FB.ModalComponentBuilder<TTargetInfo, TTargetBuilder>
            ?? throw new FluxerMappingException("The requested target modal component builder arguments do not match its concrete kind.");

    public static FB.InputComponentBuilder<TTargetInfo, TTargetBuilder> ToFluxer<TSourceInfo, TSourceBuilder, TTargetInfo, TTargetBuilder>(
        this DB.InputComponentBuilder<TSourceInfo, TSourceBuilder> value, FB.ModalBuilder modal, FluxerInteractionModalBuilderMapping? mapping = null)
        where TSourceInfo : D.InputComponentInfo where TSourceBuilder : DB.InputComponentBuilder<TSourceInfo, TSourceBuilder>
        where TTargetInfo : F.InputComponentInfo where TTargetBuilder : FB.InputComponentBuilder<TTargetInfo, TTargetBuilder>
        => ((DB.IModalComponentBuilder)value).ToFluxer(modal, mapping) as FB.InputComponentBuilder<TTargetInfo, TTargetBuilder>
            ?? throw new FluxerMappingException("The requested target input component builder arguments do not match its concrete kind.");

    public static FB.SnowflakeSelectComponentBuilder<TTargetInfo, TTargetBuilder> ToFluxer<TSourceInfo, TSourceBuilder, TTargetInfo, TTargetBuilder>(
        this DB.SnowflakeSelectComponentBuilder<TSourceInfo, TSourceBuilder> value, FB.ModalBuilder modal, FluxerInteractionModalBuilderMapping? mapping = null)
        where TSourceInfo : D.InputComponentInfo where TSourceBuilder : DB.InputComponentBuilder<TSourceInfo, TSourceBuilder>, DB.ISnowflakeSelectComponentBuilder
        where TTargetInfo : F.InputComponentInfo where TTargetBuilder : FB.InputComponentBuilder<TTargetInfo, TTargetBuilder>, FB.ISnowflakeSelectComponentBuilder
        => ((DB.IModalComponentBuilder)value).ToFluxer(modal, mapping) as FB.SnowflakeSelectComponentBuilder<TTargetInfo, TTargetBuilder>
            ?? throw new FluxerMappingException("The requested target snowflake-select builder arguments do not match its concrete kind.");

    public static FB.ModalBuilder ToFluxer(this DB.ModalBuilder value, F.InteractionService service,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(service);
        var type = MapReference(value.Type, mapping?.Type, "modal type");
        var initializer = MapReference(value.ModalInitializer, mapping?.Initializer, "modal initializer");
        var target = new FB.ModalBuilder(type!, initializer!, service) { Title = value.Title };
        var copies = new Dictionary<DB.IModalComponentBuilder, FB.IModalComponentBuilder>(ReferenceEqualityComparer.Instance);
        foreach (var component in value.Components)
        {
            if (component is null)
            {
                FluxerModalBuilderAccessors.Components(target).Add(null!);
                continue;
            }
            if (!ReferenceEquals(component.Modal, value))
                throw new FluxerMappingException("A source component belongs to a different modal builder.");
            if (!copies.TryGetValue(component, out var copy))
            {
                copy = component.ToFluxer(target, mapping);
                copies.Add(component, copy);
            }
            FluxerModalBuilderAccessors.Components(target).Add(copy);
        }
        return target;
    }

    public static FB.IModalComponentBuilder ToFluxer(this DB.IModalComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(modal);
        return value switch
        {
            DB.TextInputComponentBuilder item when item.GetType() == typeof(DB.TextInputComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.SelectMenuComponentBuilder item when item.GetType() == typeof(DB.SelectMenuComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.UserSelectComponentBuilder item when item.GetType() == typeof(DB.UserSelectComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.RoleSelectComponentBuilder item when item.GetType() == typeof(DB.RoleSelectComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.MentionableSelectComponentBuilder item when item.GetType() == typeof(DB.MentionableSelectComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.ChannelSelectComponentBuilder item when item.GetType() == typeof(DB.ChannelSelectComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.FileUploadComponentBuilder item when item.GetType() == typeof(DB.FileUploadComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.TextDisplayComponentBuilder item when item.GetType() == typeof(DB.TextDisplayComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.CheckboxComponentBuilder item when item.GetType() == typeof(DB.CheckboxComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.CheckboxGroupComponentBuilder item when item.GetType() == typeof(DB.CheckboxGroupComponentBuilder) => item.ToFluxer(modal, mapping),
            DB.RadioGroupComponentBuilder item when item.GetType() == typeof(DB.RadioGroupComponentBuilder) => item.ToFluxer(modal, mapping),
            _ => MapCustom(value, modal, mapping)
        };
    }

    public static FB.IInputComponentBuilder ToFluxer(this DB.IInputComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        var target = ((DB.IModalComponentBuilder)value).ToFluxer(modal, mapping);
        return target as FB.IInputComponentBuilder
            ?? throw new FluxerMappingException("The mapped input component does not implement the target input interface.");
    }

    public static FB.ISnowflakeSelectComponentBuilder ToFluxer(this DB.ISnowflakeSelectComponentBuilder value,
        FB.ModalBuilder modal, FluxerInteractionModalBuilderMapping? mapping = null)
    {
        var target = ((DB.IModalComponentBuilder)value).ToFluxer(modal, mapping);
        return target as FB.ISnowflakeSelectComponentBuilder
            ?? throw new FluxerMappingException("The mapped select component does not implement the target snowflake select interface.");
    }

    public static FB.TextInputComponentBuilder ToFluxer(this DB.TextInputComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        return CopyInput(value, new FB.TextInputComponentBuilder(modal)
        {
            Style = value.Style.ToFluxer(), Placeholder = value.Placeholder, MinLength = value.MinLength,
            MaxLength = value.MaxLength, InitialValue = value.InitialValue
        }, mapping);
    }

    public static FB.SelectMenuComponentBuilder ToFluxer(this DB.SelectMenuComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        var target = CopyInput(value, new FB.SelectMenuComponentBuilder(modal)
        {
            Placeholder = value.Placeholder, MinValues = value.MinValues, MaxValues = value.MaxValues
        }, mapping);
        foreach (var option in value.Options)
            target.AddOption(option is null ? null! : option.ToFluxer());
        return target;
    }

    public static FB.UserSelectComponentBuilder ToFluxer(this DB.UserSelectComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        return CopySnowflake(value, new FB.UserSelectComponentBuilder(modal), mapping);
    }

    public static FB.RoleSelectComponentBuilder ToFluxer(this DB.RoleSelectComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        return CopySnowflake(value, new FB.RoleSelectComponentBuilder(modal), mapping);
    }

    public static FB.MentionableSelectComponentBuilder ToFluxer(this DB.MentionableSelectComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        return CopySnowflake(value, new FB.MentionableSelectComponentBuilder(modal), mapping);
    }

    public static FB.ChannelSelectComponentBuilder ToFluxer(this DB.ChannelSelectComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        var target = CopySnowflake(value, new FB.ChannelSelectComponentBuilder(modal), mapping);
        target.WithChannelTypes(value.ChannelTypes.Select(static type => type.ToFluxer()).ToArray());
        return target;
    }

    public static FB.FileUploadComponentBuilder ToFluxer(this DB.FileUploadComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        var target = CopyInput(value, new FB.FileUploadComponentBuilder(modal)
        {
            MinValues = value.MinValues, MaxValues = value.MaxValues
        }, mapping);
        foreach (var type in value.FileTypes) target.AddFileType(type);
        return target;
    }

    public static FB.TextDisplayComponentBuilder ToFluxer(this DB.TextDisplayComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        var target = CopyCommon(value, new FB.TextDisplayComponentBuilder(modal) { Content = value.Content }, mapping);
        if (target.Type is not null && target.Type != typeof(string))
            throw new FluxerMappingException("A text display property must map to System.String.");
        return target;
    }

    public static FB.CheckboxComponentBuilder ToFluxer(this DB.CheckboxComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        var target = FluxerModalBuilderAccessors.Checkbox(modal);
        target.DefaultState = value.DefaultState;
        return CopyInput(value, target, mapping);
    }

    public static FB.CheckboxGroupComponentBuilder ToFluxer(this DB.CheckboxGroupComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        var target = FluxerModalBuilderAccessors.CheckboxGroup(modal);
        target.MinValues = value.MinValues;
        target.MaxValues = value.MaxValues;
        CopyInput(value, target, mapping);
        foreach (var option in value.Options) target.AddOption(option.ToFluxer());
        return target;
    }

    public static FB.RadioGroupComponentBuilder ToFluxer(this DB.RadioGroupComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping = null)
    {
        Check(value, modal);
        var target = CopyInput(value, FluxerModalBuilderAccessors.RadioGroup(modal), mapping);
        foreach (var option in value.Options) target.AddOption(option.ToFluxer());
        return target;
    }

    private static void Check<T>(T value, FB.ModalBuilder modal) where T : class
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(modal);
    }

    private static TBuilder CopyCommon<TInfo, TBuilder>(DB.IModalComponentBuilder source,
        FB.ModalComponentBuilder<TInfo, TBuilder> target, FluxerInteractionModalBuilderMapping? mapping)
        where TInfo : F.ModalComponentInfo
        where TBuilder : FB.ModalComponentBuilder<TInfo, TBuilder>
    {
        target.WithComponentType(source.ComponentType.ToFluxer());
        var type = MapReference(source.Type, mapping?.Type, "component property type");
        FluxerModalComponentAccessors<TInfo, TBuilder>.SetType(target, type!);
        var property = MapReference(source.PropertyInfo, mapping?.Property, "component property metadata");
        if (property is not null)
        {
            if (property.DeclaringType is null || !property.DeclaringType.IsAssignableFrom(target.Modal.Type))
                throw new FluxerMappingException("The mapped property does not belong to the target modal type.");
            if (type is not null && property.PropertyType != type)
                throw new FluxerMappingException("The mapped property type does not match the mapped component type.");
        }
        FluxerModalComponentAccessors<TInfo, TBuilder>.SetProperty(target, property!);
        target.DefaultValue = FluxerResultValueMapping.Map(source.DefaultValue, mapping?.Value)!;
        target.Id = source.Id;
        target.WithAttributes(source.Attributes.Select(attribute => MapReference(attribute, mapping?.Attribute, "component attribute")!).ToArray());
        return (TBuilder)target;
    }

    private static TBuilder CopyInput<TInfo, TBuilder>(DB.IInputComponentBuilder source,
        FB.InputComponentBuilder<TInfo, TBuilder> target, FluxerInteractionModalBuilderMapping? mapping)
        where TInfo : F.InputComponentInfo
        where TBuilder : FB.InputComponentBuilder<TInfo, TBuilder>
    {
        CopyCommon(source, target, mapping);
        target.CustomId = source.CustomId;
        target.Label = source.Label;
        target.Description = source.Description;
        target.IsRequired = source.IsRequired;
        var converter = MapReference(source.TypeConverter, mapping?.TypeConverter, "component type converter");
        FluxerModalInputAccessors<TInfo, TBuilder>.SetConverter(target, converter!);
        return (TBuilder)target;
    }

    private static TBuilder CopySnowflake<TInfo, TBuilder>(DB.ISnowflakeSelectComponentBuilder source,
        FB.SnowflakeSelectComponentBuilder<TInfo, TBuilder> target, FluxerInteractionModalBuilderMapping? mapping)
        where TInfo : F.InputComponentInfo
        where TBuilder : FB.InputComponentBuilder<TInfo, TBuilder>, FB.ISnowflakeSelectComponentBuilder
    {
        CopyInput(source, target, mapping);
        target.MinValues = source.MinValues;
        target.MaxValues = source.MaxValues;
        target.Placeholder = source.Placeholder;
        foreach (var value in source.DefaultValues)
        {
            if (mapping?.SelectDefault is null)
                throw new NotSupportedException("An explicit mapper is required for a select default resource ID.");
            var copy = mapping.SelectDefault(value);
            if (copy.Type != value.Type.ToFluxer())
                throw new FluxerMappingException("The select default mapper changed the resource kind.");
            // Existing defaults can precede a later component-kind edit; preserve the stored snapshot.
            FluxerModalSnowflakeAccessors<TInfo, TBuilder>.Defaults(target).Add(copy);
        }
        return (TBuilder)(object)target;
    }

    private static TTarget? MapReference<TSource, TTarget>(TSource? value, Func<TSource, TTarget>? mapper, string description)
        where TSource : class where TTarget : class
    {
        if (value is null) return null;
        if (mapper is null) throw new NotSupportedException($"An explicit mapper is required for {description}.");
        return mapper(value) ?? throw new FluxerMappingException($"The {description} mapper returned null.");
    }

    private static FB.IModalComponentBuilder MapCustom(DB.IModalComponentBuilder value, FB.ModalBuilder modal,
        FluxerInteractionModalBuilderMapping? mapping)
    {
        if (mapping?.CustomComponent is null)
            throw new NotSupportedException($"An explicit mapper is required for custom modal component {value.GetType().FullName}.");
        var target = mapping.CustomComponent(value, modal)
            ?? throw new FluxerMappingException("The custom modal component mapper returned null.");
        if (!ReferenceEquals(target.Modal, modal))
            throw new FluxerMappingException("The mapped component belongs to a different target modal builder.");
        return target;
    }
}

internal static class FluxerModalBuilderAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_components")]
    internal static extern ref List<FB.IModalComponentBuilder> Components(FB.ModalBuilder value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern FB.CheckboxComponentBuilder Checkbox(FB.ModalBuilder modal);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern FB.CheckboxGroupComponentBuilder CheckboxGroup(FB.ModalBuilder modal);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern FB.RadioGroupComponentBuilder RadioGroup(FB.ModalBuilder modal);
}

// Generic declaring classes keep these accessors closed and statically bindable in NativeAOT.
internal static class FluxerModalComponentAccessors<TInfo, TBuilder>
    where TInfo : F.ModalComponentInfo
    where TBuilder : FB.ModalComponentBuilder<TInfo, TBuilder>
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetType(FB.ModalComponentBuilder<TInfo, TBuilder> value, Type type);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_PropertyInfo")]
    internal static extern void SetProperty(FB.ModalComponentBuilder<TInfo, TBuilder> value, PropertyInfo property);
}

internal static class FluxerModalInputAccessors<TInfo, TBuilder>
    where TInfo : F.InputComponentInfo
    where TBuilder : FB.InputComponentBuilder<TInfo, TBuilder>
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_TypeConverter")]
    internal static extern void SetConverter(FB.InputComponentBuilder<TInfo, TBuilder> value, F.ModalComponentTypeConverter converter);
}

internal static class FluxerModalSnowflakeAccessors<TInfo, TBuilder>
    where TInfo : F.InputComponentInfo
    where TBuilder : FB.InputComponentBuilder<TInfo, TBuilder>, FB.ISnowflakeSelectComponentBuilder
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_defaultValues")]
    internal static extern ref List<FluxerFramework.SelectMenuDefaultValue> Defaults(FB.SnowflakeSelectComponentBuilder<TInfo, TBuilder> value);
}
