using System;
using System.Linq;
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

public class InteropInteractionModalInfoTests
{
    [Fact]
    public void ModalMetadataCopiesAllElevenKindsAndRetainsParentTypedViewAndLookupIdentities()
    {
        using var originalService = SourceService();
        using var targetService = TargetService();
        var sourceCalls = 0;
        var targetCalls = 0;
        var builder = new DB.ModalBuilder(typeof(SourceModal), _ => { sourceCalls++; return new SourceModal(); }, originalService) { Title = "" };
        builder.AddTextInputComponent(item => { item.CustomId = "text"; item.Style = (Discord.TextInputStyle)73; item.MinLength = -1; item.MaxLength = 77; });
        builder.AddSelectMenuInputComponent(item =>
        {
            item.CustomId = "select";
            var option = new Discord.SelectMenuOptionBuilder("label", "value", null, new Discord.Emoji("x"), false);
            SourceModalInfoAccessors.OptionDescription(option) = "";
            item.AddOption(option);
        });
        builder.AddUserSelectInputComponent(item => { item.CustomId = "user"; item.AddDefaultValue(new(1, Discord.SelectDefaultValueType.User)); });
        builder.AddRoleSelectInputComponent(item => item.CustomId = "role");
        builder.AddMentionableSelectInputComponent(item => item.CustomId = "mention");
        builder.AddChannelSelectInputComponent(item => { item.CustomId = "channel"; item.WithChannelTypes(Discord.ChannelType.Text, (Discord.ChannelType)73); });
        builder.AddFileUploadInputComponent(item => { item.CustomId = "file"; item.MinValues = 0; item.MaxValues = 3; item.AddFileType(".png"); });
        builder.AddTextDisplayComponent(item => item.Content = null);
        builder.AddCheckboxComponent(item => { item.CustomId = "check"; item.DefaultState = true; });
        builder.AddCheckboxGroupComponent(item => item.AddOption(new Discord.CheckboxGroupOptionProperties("value", "label", "", null)));
        builder.AddRadioGroupComponent(item => item.AddOption(new Discord.RadioGroupOptionProperties("radio", "label", null, false)));
        var source = SourceModalInfoAccessors.Build(builder);
        var graph = new FluxerInteractionModalGraph(originalService, targetService, new()
        {
            Type = _ => typeof(TargetModal),
            Initializer = _ => _ => { targetCalls++; return new TargetModal(); },
            SelectDefault = value => new(value.Id + 100, value.Type.ToFluxer())
        });
        var target = source.ToFluxer(graph);
        Assert.Same(target, source.ToFluxer(graph));
        Assert.Equal(0, sourceCalls);
        Assert.Equal(0, targetCalls);
        Assert.Equal("", target.Title);
        Assert.Same(typeof(TargetModal), target.Type);
        Assert.Equal(11, target.Components.Count);
        Assert.Equal(10, target.InputComponents.Count);
        Assert.All(target.Components, item => Assert.Same(target, item.Modal));
        var originals = source.Components.ToArray();
        var copies = target.Components.ToArray();
        for (var index = 0; index < originals.Length; index++) Assert.Same(copies[index], originals[index].ToFluxer(graph));
        Assert.Same(target.TextInputComponents.Single(), source.TextInputComponents.Single().ToFluxer(graph));
        Assert.Same(target.SelectMenuComponents.Single(), source.SelectMenuComponents.Single().ToFluxer(graph));
        Assert.Same(target.UserSelectComponents.Single(), source.UserSelectComponents.Single().ToFluxer(graph));
        Assert.Same(target.RoleSelectComponents.Single(), source.RoleSelectComponents.Single().ToFluxer(graph));
        Assert.Same(target.MentionableSelectComponents.Single(), source.MentionableSelectComponents.Single().ToFluxer(graph));
        Assert.Same(target.ChannelSelectComponents.Single(), source.ChannelSelectComponents.Single().ToFluxer(graph));
        Assert.Same(target.FileUploadComponents.Single(), source.FileUploadComponents.Single().ToFluxer(graph));
        Assert.Same(target.TextDisplayComponents.Single(), source.TextDisplayComponents.Single().ToFluxer(graph));
        Assert.Same(target.CheckboxComponents.Single(), source.CheckboxComponents.Single().ToFluxer(graph));
        Assert.Same(target.CheckboxGroupComponents.Single(), source.CheckboxGroupComponents.Single().ToFluxer(graph));
        Assert.Same(target.RadioGroupComponents.Single(), source.RadioGroupComponents.Single().ToFluxer(graph));
        Assert.Same(target.TextInputComponents.Single(), ((D.InputComponentInfo)source.TextInputComponents.Single()).ToFluxer(graph));
        Assert.Same(target.UserSelectComponents.Single(), ((D.SnowflakeSelectComponentInfo)source.UserSelectComponents.Single()).ToFluxer(graph));
        var text = target.TextInputComponents.Single();
        Assert.Equal((FluxerFramework.TextInputStyle)73, text.Style);
        Assert.Equal(-1, text.MinLength);
        Assert.Equal(77, text.MaxLength);
        Assert.Equal(101UL, target.UserSelectComponents.Single().DefaultValues.Single().Id);
        Assert.Equal("", target.SelectMenuComponents.Single().Options.Single().Description);
        Assert.Equal(new[] { FluxerFramework.ChannelType.Text, (FluxerFramework.ChannelType)73 }, target.ChannelSelectComponents.Single().ChannelTypes);
        Assert.Null(target.TextDisplayComponents.Single().Content);
        Assert.True(target.CheckboxComponents.Single().DefaultState);
        Assert.Null(target.CheckboxGroupComponents.Single().Options.Single().DefaultState);
        Assert.False(target.RadioGroupComponents.Single().Options.Single().IsDefault);
        ((DB.FileUploadComponentBuilder)builder.Components.ElementAt(6)).AddFileType(".jpg");
        Assert.Equal(new[] { ".png", ".jpg" }, source.FileUploadComponents.Single().FileTypes);
        Assert.Equal(new[] { ".png" }, target.FileUploadComponents.Single().FileTypes);
    }

    [Fact]
    public async Task CopiedModalExecutesOnlyTargetInitializerConvertersAndDefaultValues()
    {
        using var sourceService = SourceService();
        using var targetService = TargetService();
        var builder = new DB.ModalBuilder(typeof(SourceModal), _ => throw new InvalidOperationException("source initializer must not run"), sourceService);
        var sourceConverter = new SourceConverter();
        var targetConverter = new TargetConverter();
        builder.AddTextInputComponent(item =>
        {
            item.CustomId = "value";
            item.Id = -7;
            item.IsRequired = false;
            item.DefaultValue = "fallback";
            SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetType(item, typeof(string));
            SourceComponentAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetProperty(item, typeof(SourceModal).GetProperty(nameof(SourceModal.Value)));
            SourceInputAccessors<D.TextInputComponentInfo, DB.TextInputComponentBuilder>.SetConverter(item, sourceConverter);
            item.WithAttributes(new D.RequiredInputAttribute(false), null);
        });
        var source = SourceModalInfoAccessors.Build(builder);
        var graph = new FluxerInteractionModalGraph(sourceService, targetService, new()
        {
            Type = type => type == typeof(SourceModal) ? typeof(TargetModal) : type,
            Property = _ => typeof(TargetModal).GetProperty(nameof(TargetModal.Value)),
            Initializer = _ => args => new TargetModal { Value = (string)args[0] },
            TypeConverter = converter => { Assert.Same(sourceConverter, converter); return targetConverter; },
            Attribute = attribute => Assert.IsType<D.RequiredInputAttribute>(attribute).ToFluxer()
        });
        var target = source.ToFluxer(graph);
        var component = target.TextInputComponents.Single();
        Assert.Equal(-7, component.Id);
        Assert.Same(targetConverter, component.TypeConverter);
        Assert.Same(typeof(TargetModal).GetProperty(nameof(TargetModal.Value)), component.PropertyInfo);
        Assert.False(Assert.IsType<F.RequiredInputAttribute>(component.Attributes.First()).IsRequired);
        Assert.Null(component.Attributes.Last());
        var context = Substitute.For<FluxerFramework.IInteractionContext>();
        var interaction = Substitute.For<FluxerFramework.IModalInteraction>();
        var data = Substitute.For<FluxerFramework.IModalInteractionData>();
        var input = Substitute.For<FluxerFramework.IComponentInteractionData>();
        input.CustomId.Returns("value");
        input.Value.Returns("submitted");
        data.Components.Returns(new[] { input });
        interaction.Data.Returns(data);
        context.Interaction.Returns(interaction);
        var result = Assert.IsType<F.TypeConverterResult>(await target.CreateModalAsync(context));
        Assert.True(result.IsSuccess);
        Assert.Equal("target:submitted", Assert.IsType<TargetModal>(result.Value).Value);
        data.Components.Returns(Array.Empty<FluxerFramework.IComponentInteractionData>());
        var defaults = Assert.IsType<F.TypeConverterResult>(await target.CreateModalAsync(context));
        Assert.Equal("fallback", Assert.IsType<TargetModal>(defaults.Value).Value);
        var missing = Assert.IsType<F.TypeConverterResult>(await target.CreateModalAsync(context, throwOnMissingField: true));
        Assert.False(missing.IsSuccess);
        Assert.Equal(F.InteractionCommandError.BadArgs, missing.Error);
    }

    [Fact]
    public void ModalGraphRequiresExplicitBindingsAndRejectsForeignOwnershipAndRecursiveMappers()
    {
        using var sourceService = SourceService();
        using var targetService = TargetService();
        var source = SourceModalInfoAccessors.Build(new(typeof(SourceModal), _ => new SourceModal(), sourceService));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(new FluxerInteractionModalGraph(sourceService, targetService)));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerInteractionModalGraph(sourceService, targetService, new() { Type = _ => null })));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(new FluxerInteractionModalGraph(sourceService, targetService, new() { Type = _ => typeof(TargetModal) })));
        using var foreign = SourceService();
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerInteractionModalGraph(foreign, targetService)));
        FluxerInteractionModalGraph recursive = null;
        recursive = new(sourceService, targetService, new() { Type = _ => { source.ToFluxer(recursive); return typeof(TargetModal); } });
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(recursive));
        Assert.Throws<ArgumentNullException>(() => ((D.ModalInfo)null).ToFluxer(new FluxerInteractionModalGraph(sourceService, targetService)));
    }

    [Fact]
    public void GenericModalBuilderBasesDispatchToStandardConcreteKindsAndModalInstanceBindsOnlyTargetTitle()
    {
        using var sourceService = SourceService();
        using var targetService = TargetService();
        var original = new DB.ModalBuilder(typeof(SourceModal), _ => new SourceModal(), sourceService);
        var modal = new FB.ModalBuilder(typeof(TargetModal), _ => new TargetModal(), targetService);
        DB.ModalComponentBuilder<D.TextInputComponentInfo, DB.TextInputComponentBuilder> common = new DB.TextInputComponentBuilder(original) { CustomId = "text" };
        Assert.IsType<FB.TextInputComponentBuilder>(common.ToFluxer<D.TextInputComponentInfo, DB.TextInputComponentBuilder, F.TextInputComponentInfo, FB.TextInputComponentBuilder>(modal));
        DB.InputComponentBuilder<D.TextInputComponentInfo, DB.TextInputComponentBuilder> input = (DB.TextInputComponentBuilder)common;
        Assert.IsType<FB.TextInputComponentBuilder>(input.ToFluxer<D.TextInputComponentInfo, DB.TextInputComponentBuilder, F.TextInputComponentInfo, FB.TextInputComponentBuilder>(modal));
        DB.SnowflakeSelectComponentBuilder<D.UserSelectComponentInfo, DB.UserSelectComponentBuilder> snowflake = new DB.UserSelectComponentBuilder(original);
        Assert.IsType<FB.UserSelectComponentBuilder>(snowflake.ToFluxer<D.UserSelectComponentInfo, DB.UserSelectComponentBuilder, F.UserSelectComponentInfo, FB.UserSelectComponentBuilder>(modal));
        var title = "first";
        var target = ((D.IModal)new ThrowingModal()).ToFluxer(new FluxerModalOperationBinding { GetTitle = () => title });
        Assert.Equal("first", target.Title);
        title = "second";
        Assert.Equal("second", target.Title);
    }

    private static D.InteractionService SourceService() => new(new Discord.Rest.DiscordRestClient());
    private static F.InteractionService TargetService() => new(new FluxerFramework.Rest.DiscordRestClient());
    private sealed class SourceModal : D.IModal { public string Title => "source"; public string Value { get; set; } }
    private sealed class TargetModal : F.IModal { public string Title => "target"; public string Value { get; set; } }
    private sealed class ThrowingModal : D.IModal { public string Title => throw new InvalidOperationException("source title must not run"); }
    private sealed class SourceConverter : D.ModalComponentTypeConverter
    {
        public override bool CanConvertTo(Type type) => throw new InvalidOperationException("source converter must not run");
        public override Task<D.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IComponentInteractionData option, IServiceProvider services)
            => throw new InvalidOperationException("source converter must not run");
    }
    private sealed class TargetConverter : F.ModalComponentTypeConverter
    {
        public override bool CanConvertTo(Type type) => type == typeof(string);
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services)
            => Task.FromResult(F.TypeConverterResult.FromSuccess("target:" + option.Value));
    }
}

internal static class SourceModalInfoAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_description")]
    internal static extern ref string OptionDescription(Discord.SelectMenuOptionBuilder value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Build")]
    internal static extern D.ModalInfo Build(DB.ModalBuilder value);
}
