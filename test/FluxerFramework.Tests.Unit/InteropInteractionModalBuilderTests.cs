using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using D = Discord.Interactions;
using DB = Discord.Interactions.Builders;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Tests;

public class InteropInteractionModalBuilderTests
{
    [Fact]
    public void WholeModalMapsTypeInitializerAndAllElevenComponentKindsIntoOneNewParent()
    {
        var sourceCalls = 0;
        var targetCalls = 0;
        D.ModalInitializer original = _ => { sourceCalls++; return new SourceModal(); };
        var source = new DB.ModalBuilder(typeof(SourceModal), original, SourceService()) { Title = "" };
        source.AddTextInputComponent(builder => { builder.CustomId = "text"; builder.MinLength = -1; builder.MaxLength = 77; });
        source.AddSelectMenuInputComponent(builder => { builder.CustomId = "select"; builder.AddOption(new Discord.SelectMenuOptionBuilder("label", "value")); });
        source.AddUserSelectInputComponent(builder => builder.CustomId = "user");
        source.AddRoleSelectInputComponent(builder => builder.CustomId = "role");
        source.AddMentionableSelectInputComponent(builder => builder.CustomId = "mentionable");
        source.AddChannelSelectInputComponent(builder => { builder.CustomId = "channel"; builder.WithChannelTypes(Discord.ChannelType.Text, (Discord.ChannelType)73); });
        source.AddFileUploadInputComponent(builder => { builder.CustomId = "file"; builder.AddFileType(".png"); });
        source.AddTextDisplayComponent(builder => builder.Content = null);
        source.AddCheckboxComponent(builder => { builder.CustomId = "checkbox"; builder.DefaultState = true; });
        source.AddCheckboxGroupComponent(builder => { builder.CustomId = "checkbox group"; builder.AddOption(new Discord.CheckboxGroupOptionProperties("v", "l", "", null)); });
        source.AddRadioGroupComponent(builder => { builder.CustomId = "radio"; builder.AddOption(new Discord.RadioGroupOptionProperties("r", "label", null, true)); });
        var target = source.ToFluxer(TargetService(), new FluxerInteractionModalBuilderMapping
        {
            Type = type => { Assert.Same(typeof(SourceModal), type); return typeof(TargetModal); },
            Initializer = initializer =>
            {
                Assert.Same(original, initializer);
                return _ => { targetCalls++; return new TargetModal(); };
            }
        });
        Assert.Equal(0, sourceCalls);
        Assert.Equal(0, targetCalls);
        Assert.Equal("", target.Title);
        Assert.Same(typeof(TargetModal), target.Type);
        Assert.IsType<TargetModal>(target.ModalInitializer(Array.Empty<object>()));
        Assert.Equal(1, targetCalls);
        Assert.Equal(0, sourceCalls);
        Type[] expected = [typeof(FB.TextInputComponentBuilder), typeof(FB.SelectMenuComponentBuilder), typeof(FB.UserSelectComponentBuilder),
            typeof(FB.RoleSelectComponentBuilder), typeof(FB.MentionableSelectComponentBuilder), typeof(FB.ChannelSelectComponentBuilder),
            typeof(FB.FileUploadComponentBuilder), typeof(FB.TextDisplayComponentBuilder), typeof(FB.CheckboxComponentBuilder),
            typeof(FB.CheckboxGroupComponentBuilder), typeof(FB.RadioGroupComponentBuilder)];
        Assert.Equal(expected, target.Components.Select(static component => component.GetType()));
        Assert.All(target.Components, component => Assert.Same(target, component.Modal));
        Assert.All(source.Components, component => Assert.Same(source, component.Modal));
        var text = Assert.IsType<FB.TextInputComponentBuilder>(target.Components.First());
        Assert.Equal(-1, text.MinLength);
        Assert.Equal(77, text.MaxLength);
        Assert.Equal("text", text.CustomId);
        Assert.True(Assert.IsType<FB.CheckboxComponentBuilder>(target.Components.ElementAt(8)).DefaultState);
        Assert.Null(Assert.IsType<FB.TextDisplayComponentBuilder>(target.Components.ElementAt(7)).Content);
        source.AddTextDisplayComponent(builder => builder.Content = "later");
        Assert.Equal(11, target.Components.Count);
    }

    [Fact]
    public void InputMetadataMappingsPreservePropertyConverterAndMutableDefaultValueIndependently()
    {
        var parent = SourceModalBuilder();
        var source = new DB.TextInputComponentBuilder(parent)
        {
            CustomId = null, Label = "", Description = "description", IsRequired = false, DefaultValue = new Payload("before"),
            Id = -17, Style = (Discord.TextInputStyle)73, Placeholder = null, InitialValue = "", MinLength = -1, MaxLength = 77
        };
        var property = typeof(SourceModal).GetProperty(nameof(SourceModal.Value));
        SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetType(source, typeof(string));
        SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetProperty(source, property);
        var converter = new SourceConverter();
        SourceInputAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetConverter(source, converter);
        var sourceAttribute = new D.RequiredInputAttribute(false);
        source.WithAttributes(sourceAttribute, null);
        var targetParent = TargetModalBuilder();
        var targetProperty = typeof(TargetModal).GetProperty(nameof(TargetModal.Value));
        var targetConverter = new TargetConverter();
        var target = source.ToFluxer(targetParent, new FluxerInteractionModalBuilderMapping
        {
            Type = type => { Assert.Same(typeof(string), type); return typeof(string); },
            Property = info => { Assert.Same(property, info); return targetProperty; },
            TypeConverter = item => { Assert.Same(converter, item); return targetConverter; },
            Value = value => new Payload(((Payload)value).Value),
            Attribute = attribute => Assert.IsType<D.RequiredInputAttribute>(attribute).ToFluxer()
        });
        Assert.Same(targetParent, target.Modal);
        Assert.Same(targetProperty, target.PropertyInfo);
        Assert.Same(typeof(string), target.Type);
        Assert.Same(targetConverter, target.TypeConverter);
        Assert.Null(target.CustomId);
        Assert.Equal("", target.Label);
        Assert.Equal("description", target.Description);
        Assert.False(target.IsRequired);
        Assert.Equal(-17, target.Id);
        Assert.Equal((FluxerFramework.TextInputStyle)73, target.Style);
        Assert.Null(target.Placeholder);
        Assert.Equal("", target.InitialValue);
        Assert.Equal(-1, target.MinLength);
        Assert.Equal(77, target.MaxLength);
        var payload = Assert.IsType<Payload>(target.DefaultValue);
        Assert.NotSame(source.DefaultValue, payload);
        ((Payload)source.DefaultValue).Value = "after";
        Assert.Equal("before", payload.Value);
        var attributes = target.Attributes.ToArray();
        Assert.False(Assert.IsType<F.RequiredInputAttribute>(attributes[0]).IsRequired);
        Assert.NotSame(sourceAttribute, attributes[0]);
        Assert.Null(attributes[1]);
        source.WithAttributes(new D.RequiredInputAttribute(true));
        Assert.Equal(2, target.Attributes.Count);
    }

    [Fact]
    public void NonNullApplicationMetadataRequiresExplicitMappingsAndRejectsNullResults()
    {
        var source = new DB.TextInputComponentBuilder(SourceModalBuilder());
        var parent = TargetModalBuilder();
        SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetType(source, typeof(string));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(parent));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(parent, new() { Type = _ => null }));
        SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetType(source, null);
        SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetProperty(source, typeof(SourceModal).GetProperty(nameof(SourceModal.Value)));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(parent));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(parent, new() { Property = _ => null }));
        SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetProperty(source, null);
        SourceInputAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetConverter(source, new SourceConverter());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(parent));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(parent, new() { TypeConverter = _ => null }));
        SourceInputAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetConverter(source, null);
        source.WithAttributes(new D.RequiredInputAttribute());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(parent));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(parent, new() { Attribute = _ => null }));
        var plain = new DB.TextInputComponentBuilder(SourceModalBuilder()) { DefaultValue = new Payload("custom") };
        Assert.Throws<NotSupportedException>(() => plain.ToFluxer(parent));
        Assert.Throws<FluxerMappingException>(() => plain.ToFluxer(parent, new() { Value = _ => null }));
    }

    [Fact]
    public void NullMetadataDoesNotInvokeMappersAndImmutableDefaultValuesKeepTheirBoxedKinds()
    {
        var source = new DB.TextInputComponentBuilder(SourceModalBuilder()) { DefaultValue = 17UL };
        var target = source.ToFluxer(TargetModalBuilder(), new()
        {
            Type = _ => throw new InvalidOperationException(), Property = _ => throw new InvalidOperationException(),
            TypeConverter = _ => throw new InvalidOperationException(), Attribute = _ => throw new InvalidOperationException()
        });
        Assert.Null(target.Type);
        Assert.Null(target.PropertyInfo);
        Assert.Null(target.TypeConverter);
        Assert.Empty(target.Attributes);
        Assert.IsType<ulong>(target.DefaultValue);
        Assert.Equal(17UL, target.DefaultValue);
        source.DefaultValue = null;
        Assert.Null(source.ToFluxer(TargetModalBuilder(), new() { Value = _ => throw new InvalidOperationException() }).DefaultValue);
    }

    [Fact]
    public void PropertyMappingsMustBelongToTargetModalAndMatchMappedPropertyTypes()
    {
        var source = new DB.TextInputComponentBuilder(SourceModalBuilder());
        SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetType(source, typeof(string));
        SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetProperty(source, typeof(SourceModal).GetProperty(nameof(SourceModal.Value)));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(TargetModalBuilder(), new()
        {
            Type = _ => typeof(string), Property = info => info
        }));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(TargetModalBuilder(), new()
        {
            Type = _ => typeof(string), Property = _ => typeof(TargetModal).GetProperty(nameof(TargetModal.Number))
        }));
        var display = new DB.TextDisplayComponentBuilder(SourceModalBuilder()).WithType(typeof(string));
        Assert.Throws<FluxerMappingException>(() => display.ToFluxer(TargetModalBuilder(), new() { Type = _ => typeof(int) }));
    }

    [Fact]
    public void SelectOptionsAndFileTypesUseIndependentCollectionsAndPreserveNullEntries()
    {
        var source = new DB.SelectMenuComponentBuilder(SourceModalBuilder()) { Placeholder = "", MinValues = -1, MaxValues = 31 };
        var originalOption = new Discord.SelectMenuOptionBuilder("label", "value") { Description = "before", IsDefault = true, Emote = new Discord.Emoji("🙂") };
        source.AddOption(originalOption).AddOption((Discord.SelectMenuOptionBuilder)null);
        var target = source.ToFluxer(TargetModalBuilder());
        var option = target.Options.First();
        Assert.NotSame(originalOption, option);
        Assert.Equal("label", option.Label);
        Assert.Equal("value", option.Value);
        Assert.Equal("before", option.Description);
        Assert.True(option.IsDefault);
        Assert.Equal("🙂", option.Emote.Name);
        Assert.Null(target.Options.ElementAt(1));
        Assert.Equal("", target.Placeholder);
        Assert.Equal(-1, target.MinValues);
        Assert.Equal(31, target.MaxValues);
        originalOption.Label = "after";
        originalOption.Description = "after";
        source.AddOption(new Discord.SelectMenuOptionBuilder("later", "later"));
        Assert.Equal("label", option.Label);
        Assert.Equal("before", option.Description);
        Assert.Equal(2, target.Options.Count);
        var upload = new DB.FileUploadComponentBuilder(SourceModalBuilder()) { MinValues = 0, MaxValues = 77 };
        upload.AddFileType(".png").AddFileType(null).AddFileType("");
        var uploaded = upload.ToFluxer(TargetModalBuilder());
        upload.AddFileType(".txt");
        Assert.Equal(new[] { ".png", null, "" }, uploaded.FileTypes);
        Assert.Equal(0, uploaded.MinValues);
        Assert.Equal(77, uploaded.MaxValues);
    }

    [Fact]
    public void CheckboxAndRadioOptionsKeepNullableDefaultsAndIndependentValueSnapshots()
    {
        var source = SourceModalBuilder();
        source.AddCheckboxComponent(builder => builder.DefaultState = true);
        source.AddCheckboxGroupComponent(builder =>
        {
            builder.MinValues = -1;
            builder.MaxValues = 77;
            builder.AddOption(new Discord.CheckboxGroupOptionProperties(null, "", null, null));
            builder.AddOption(new Discord.CheckboxGroupOptionProperties("second", "second", "", false));
        });
        source.AddRadioGroupComponent(builder =>
        {
            builder.AddOption(new Discord.RadioGroupOptionProperties("r1", "", "", null));
            builder.AddOption(new Discord.RadioGroupOptionProperties("r2", null, null, true));
        });
        var parent = TargetModalBuilder();
        Assert.True(Assert.IsType<FB.CheckboxComponentBuilder>(source.Components.ElementAt(0).ToFluxer(parent)).DefaultState);
        var group = Assert.IsType<FB.CheckboxGroupComponentBuilder>(source.Components.ElementAt(1).ToFluxer(parent));
        Assert.Equal(-1, group.MinValues);
        Assert.Equal(77, group.MaxValues);
        Assert.Null(group.Options.First().Value);
        Assert.Equal("", group.Options.First().Label);
        Assert.Null(group.Options.First().Description);
        Assert.Null(group.Options.First().DefaultState);
        Assert.False(group.Options.ElementAt(1).DefaultState);
        var radio = Assert.IsType<FB.RadioGroupComponentBuilder>(source.Components.ElementAt(2).ToFluxer(parent));
        Assert.Equal("r1", radio.Options.First().Value);
        Assert.Null(radio.Options.First().IsDefault);
        Assert.True(radio.Options.ElementAt(1).IsDefault);
        ((DB.CheckboxGroupComponentBuilder)source.Components.ElementAt(1)).AddOption(new Discord.CheckboxGroupOptionProperties("later", "later"));
        Assert.Equal(2, group.Options.Count);
    }

    [Fact]
    public void SnowflakeDefaultsRequireExplicitIdMappingsAndRetainOrderKindsAndChangedComponentTypes()
    {
        var parent = SourceModalBuilder();
        var source = new DB.UserSelectComponentBuilder(parent) { MinValues = 0, MaxValues = 73, Placeholder = "" };
        source.AddDefaulValue(17UL).AddDefaulValue(18UL);
        // Public builder APIs permit a component-kind edit after defaults were added.
        source.WithComponentType(Discord.ComponentType.RoleSelect);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(TargetModalBuilder()));
        var calls = 0;
        var target = source.ToFluxer(TargetModalBuilder(), new()
        {
            SelectDefault = value => { calls++; return new FluxerFramework.SelectMenuDefaultValue(value.Id + 100UL, value.Type.ToFluxer()); }
        });
        Assert.Equal(2, calls);
        Assert.Equal(FluxerFramework.ComponentType.RoleSelect, target.ComponentType);
        Assert.Equal(FluxerFramework.SelectDefaultValueType.Role, target.DefaultValuesType);
        Assert.Equal(new[] { 117UL, 118UL }, target.DefaultValues.Select(static value => value.Id));
        Assert.All(target.DefaultValues, value => Assert.Equal(FluxerFramework.SelectDefaultValueType.User, value.Type));
        Assert.Equal(0, target.MinValues);
        Assert.Equal(73, target.MaxValues);
        Assert.Equal("", target.Placeholder);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(TargetModalBuilder(), new()
        {
            SelectDefault = value => new FluxerFramework.SelectMenuDefaultValue(value.Id + 100UL, FluxerFramework.SelectDefaultValueType.Role)
        }));
        source.AddDefaulValue(19UL);
        Assert.Equal(2, target.DefaultValues.Count);
    }

    [Fact]
    public void ChannelAndMentionableDefaultsKeepIndependentKindsAndChannelTypeOrder()
    {
        var sourceParent = SourceModalBuilder();
        var channel = new DB.ChannelSelectComponentBuilder(sourceParent).WithChannelTypes(Discord.ChannelType.Text, (Discord.ChannelType)73, Discord.ChannelType.Text);
        channel.AddDefaulValue(17UL);
        var mapping = new FluxerInteractionModalBuilderMapping { SelectDefault = value => new(value.Id + 100UL, value.Type.ToFluxer()) };
        var targetParent = TargetModalBuilder();
        var target = channel.ToFluxer(targetParent, mapping);
        channel.WithChannelTypes(Discord.ChannelType.Voice);
        Assert.Equal(new[] { FluxerFramework.ChannelType.Text, (FluxerFramework.ChannelType)73, FluxerFramework.ChannelType.Text }, target.ChannelTypes);
        Assert.Equal(117UL, target.DefaultValues.Single().Id);
        var mentionable = new DB.MentionableSelectComponentBuilder(sourceParent);
        mentionable.AddDefaultValue(21UL, Discord.SelectDefaultValueType.Role).AddDefaultValue(22UL, Discord.SelectDefaultValueType.User);
        var copied = Assert.IsType<FB.MentionableSelectComponentBuilder>(((DB.ISnowflakeSelectComponentBuilder)mentionable).ToFluxer(targetParent, mapping));
        Assert.Null(copied.DefaultValuesType);
        Assert.Equal(new[] { FluxerFramework.SelectDefaultValueType.Role, FluxerFramework.SelectDefaultValueType.User }, copied.DefaultValues.Select(static value => value.Type));
        Assert.Equal(new[] { 121UL, 122UL }, copied.DefaultValues.Select(static value => value.Id));
        var role = new DB.RoleSelectComponentBuilder(sourceParent).AddDefaulValue(23UL);
        Assert.Equal(123UL, role.ToFluxer(targetParent, mapping).DefaultValues.Single().Id);
    }

    [Fact]
    public void StandaloneComponentsUseTheSuppliedParentWithoutAppendingOrSharingSourceParents()
    {
        var source = new DB.TextInputComponentBuilder(SourceModalBuilder()) { CustomId = "text" };
        var targetParent = TargetModalBuilder();
        var target = Assert.IsType<FB.TextInputComponentBuilder>(((DB.IInputComponentBuilder)source).ToFluxer(targetParent));
        Assert.Same(targetParent, target.Modal);
        Assert.NotSame(source.Modal, target.Modal);
        Assert.Empty(targetParent.Components);
        Assert.Equal("text", target.CustomId);
    }

    [Fact]
    public void UnknownAndDerivedBuildersRequireExplicitMappingsWithCorrectParentAndInterfaces()
    {
        var source = new DerivedTextInputBuilder(SourceModalBuilder());
        var parent = TargetModalBuilder();
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(parent));
        Assert.Throws<NotSupportedException>(() => ((DB.IModalComponentBuilder)source).ToFluxer(parent));
        var mapped = new FB.TextInputComponentBuilder(parent) { CustomId = "mapped" };
        Assert.Same(mapped, ((DB.IInputComponentBuilder)source).ToFluxer(parent, new()
        {
            CustomComponent = (value, modal) => { Assert.Same(source, value); Assert.Same(parent, modal); return mapped; }
        }));
        Assert.Throws<FluxerMappingException>(() => ((DB.IModalComponentBuilder)source).ToFluxer(parent, new() { CustomComponent = (_, _) => null }));
        Assert.Throws<FluxerMappingException>(() => ((DB.IModalComponentBuilder)source).ToFluxer(parent, new()
        {
            CustomComponent = (_, _) => new FB.TextInputComponentBuilder(TargetModalBuilder())
        }));
        Assert.Throws<FluxerMappingException>(() => ((DB.IInputComponentBuilder)source).ToFluxer(parent, new()
        {
            CustomComponent = (_, _) => new FB.TextDisplayComponentBuilder(parent)
        }));
        var unknown = Substitute.For<DB.ISnowflakeSelectComponentBuilder>();
        Assert.Throws<FluxerMappingException>(() => unknown.ToFluxer(parent, new()
        {
            CustomComponent = (_, _) => new FB.TextInputComponentBuilder(parent)
        }));
        Assert.Throws<NotSupportedException>(() => new DerivedModalBuilder().ToFluxer(TargetService(), new()
        {
            Type = _ => typeof(TargetModal), Initializer = _ => _ => new TargetModal()
        }));
    }

    [Fact]
    public void WholeModalRequiresValidTypeInitializerAndTargetService()
    {
        var source = SourceModalBuilder();
        Assert.Throws<ArgumentNullException>(() => source.ToFluxer(null));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(TargetService()));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(TargetService(), new() { Type = _ => null }));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(TargetService(), new() { Type = _ => typeof(TargetModal) }));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(TargetService(), new()
        {
            Type = _ => typeof(TargetModal), Initializer = _ => null
        }));
        Assert.Throws<ArgumentException>(() => source.ToFluxer(TargetService(), new()
        {
            Type = type => type, Initializer = _ => _ => new TargetModal()
        }));
        var noInitializer = new DB.ModalBuilder(typeof(SourceModal), null, SourceService());
        Assert.Null(noInitializer.ToFluxer(TargetService(), new()
        {
            Type = _ => typeof(TargetModal), Initializer = _ => throw new InvalidOperationException()
        }).ModalInitializer);
    }

    [Fact]
    public void WholeModalKeepsRepeatedComponentIdentityAndRejectsForeignParentOwnership()
    {
        var source = SourceModalBuilder();
        source.AddTextInputComponent(builder => builder.CustomId = "one");
        var original = source.Components.Single();
        SourceModalListAccessors.Components(source).Add(original);
        SourceModalListAccessors.Components(source).Add(null);
        var target = source.ToFluxer(TargetService(), new()
        {
            Type = _ => typeof(TargetModal), Initializer = _ => _ => new TargetModal()
        });
        Assert.Equal(3, target.Components.Count);
        Assert.Same(target.Components.First(), target.Components.ElementAt(1));
        Assert.Null(target.Components.ElementAt(2));
        SourceModalListAccessors.Components(source).Add(new DB.TextInputComponentBuilder(SourceModalBuilder()));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(TargetService(), new()
        {
            Type = _ => typeof(TargetModal), Initializer = _ => _ => new TargetModal()
        }));
    }

    [Fact]
    public void DerivedSelectOptionsAreRejectedInsteadOfDiscardingTheirAdditionalState()
    {
        var source = new DB.SelectMenuComponentBuilder(SourceModalBuilder()).AddOption(new DerivedSelectOption());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(TargetModalBuilder()));
    }

    [Fact]
    public void NullReceiversAndParentsFailBeforeCallingCustomMappers()
    {
        Assert.Throws<ArgumentNullException>(() => ((DB.IModalComponentBuilder)null).ToFluxer(TargetModalBuilder(), new()
        {
            CustomComponent = (_, _) => throw new InvalidOperationException()
        }));
        Assert.Throws<ArgumentNullException>(() => ((DB.IInputComponentBuilder)null).ToFluxer(TargetModalBuilder()));
        Assert.Throws<ArgumentNullException>(() => ((DB.ISnowflakeSelectComponentBuilder)null).ToFluxer(TargetModalBuilder()));
        Assert.Throws<ArgumentNullException>(() => new DB.TextInputComponentBuilder(SourceModalBuilder()).ToFluxer(null));
        Assert.Throws<ArgumentNullException>(() => ((DB.ModalBuilder)null).ToFluxer(TargetService()));
    }

    private static D.InteractionService SourceService() => new(new Discord.Rest.DiscordRestClient());
    private static F.InteractionService TargetService() => new(new FluxerFramework.Rest.DiscordRestClient());
    private static DB.ModalBuilder SourceModalBuilder() => new(typeof(SourceModal), _ => new SourceModal(), SourceService());
    private static FB.ModalBuilder TargetModalBuilder() => new(typeof(TargetModal), _ => new TargetModal(), TargetService());

    private sealed class SourceModal : D.IModal
    {
        public string Title => "source";
        public string Value { get; set; }
    }

    private sealed class TargetModal : F.IModal
    {
        public string Title => "target";
        public string Value { get; set; }
        public int Number { get; set; }
    }

    private sealed class Payload(string value) { public string Value { get; set; } = value; }
    private sealed class DerivedTextInputBuilder(DB.ModalBuilder parent) : DB.TextInputComponentBuilder(parent);
    private sealed class DerivedSelectOption() : Discord.SelectMenuOptionBuilder("custom", "custom");
    private sealed class DerivedModalBuilder() : DB.ModalBuilder(typeof(SourceModal), _ => new SourceModal(), SourceService());

    private sealed class SourceConverter : D.ModalComponentTypeConverter
    {
        public override bool CanConvertTo(Type type) => type == typeof(string);
        public override Task<D.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IComponentInteractionData option,
            IServiceProvider services) => Task.FromResult(D.TypeConverterResult.FromSuccess("source"));
    }

    private sealed class TargetConverter : F.ModalComponentTypeConverter
    {
        public override bool CanConvertTo(Type type) => type == typeof(string);
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option,
            IServiceProvider services) => Task.FromResult(F.TypeConverterResult.FromSuccess("target"));
    }
}

internal static class SourceModalListAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_components")]
    internal static extern ref System.Collections.Generic.List<DB.IModalComponentBuilder> Components(DB.ModalBuilder value);
}

internal static class SourceComponentAccessors<TInfo, TBuilder>
    where TInfo : D.ModalComponentInfo
    where TBuilder : DB.ModalComponentBuilder<TInfo, TBuilder>
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetType(DB.ModalComponentBuilder<TInfo, TBuilder> value, Type type);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_PropertyInfo")]
    internal static extern void SetProperty(DB.ModalComponentBuilder<TInfo, TBuilder> value, PropertyInfo property);
}

internal static class SourceInputAccessors<TInfo, TBuilder>
    where TInfo : D.InputComponentInfo
    where TBuilder : DB.InputComponentBuilder<TInfo, TBuilder>
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_TypeConverter")]
    internal static extern void SetConverter(DB.InputComponentBuilder<TInfo, TBuilder> value, D.ModalComponentTypeConverter converter);
}
