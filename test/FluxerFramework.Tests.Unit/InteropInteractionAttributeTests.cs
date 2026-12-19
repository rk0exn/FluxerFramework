using System;
using System.Linq;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Tests;

public class InteropInteractionAttributeTests
{
    [Fact]
    public void CommandsKeepRoutingMetadataIncludingRegexAndUnknownRunModes()
    {
        var component = new D.ComponentInteractionAttribute("item:*", true, (D.RunMode)73) { TreatAsRegex = true }.ToFluxer();
        Assert.Equal("item:*", component.CustomId);
        Assert.True(component.IgnoreGroupNames);
        Assert.True(component.TreatAsRegex);
        Assert.Equal((F.RunMode)73, component.RunMode);
        var modal = new D.ModalInteractionAttribute("", false, D.RunMode.Sync) { TreatAsRegex = true }.ToFluxer();
        Assert.Equal("", modal.CustomId);
        Assert.False(modal.IgnoreGroupNames);
        Assert.True(modal.TreatAsRegex);
        Assert.Equal(F.RunMode.Sync, modal.RunMode);
        var slash = new D.SlashCommandAttribute("name", "", true, D.RunMode.Async).ToFluxer();
        Assert.Equal("name", slash.Name);
        Assert.Equal("", slash.Description);
        Assert.True(slash.IgnoreGroupNames);
        Assert.Equal(F.RunMode.Async, slash.RunMode);
        var autocomplete = new D.AutocompleteCommandAttribute(null, "command", D.RunMode.Sync).ToFluxer();
        Assert.Null(autocomplete.ParameterName);
        Assert.Equal("command", autocomplete.CommandName);
        Assert.Equal(F.RunMode.Sync, autocomplete.RunMode);
        D.ContextCommandAttribute userSource = new D.UserCommandAttribute("user", D.RunMode.Async);
        var user = Assert.IsType<F.UserCommandAttribute>(userSource.ToFluxer());
        Assert.Equal("user", user.Name);
        Assert.Equal(FluxerFramework.ApplicationCommandType.User, user.CommandType);
        Assert.Equal(F.RunMode.Async, user.RunMode);
        var message = Assert.IsType<F.MessageCommandAttribute>(((D.ContextCommandAttribute)new D.MessageCommandAttribute(null)).ToFluxer());
        Assert.Null(message.Name);
        Assert.Equal(FluxerFramework.ApplicationCommandType.Message, message.CommandType);
    }

    [Fact]
    public void ChoiceConstructorsKeepBoxedTypesAndNullStrings()
    {
        var text = new D.ChoiceAttribute(null, (string)null).ToFluxer();
        Assert.Null(text.Name);
        Assert.Null(text.Value);
        Assert.Equal(F.SlashCommandChoiceType.String, text.Type);
        var integer = new D.ChoiceAttribute("integer", int.MinValue).ToFluxer();
        Assert.IsType<int>(integer.Value);
        Assert.Equal(int.MinValue, integer.Value);
        Assert.Equal(F.SlashCommandChoiceType.Integer, integer.Type);
        var number = new D.ChoiceAttribute("number", double.NaN).ToFluxer();
        Assert.IsType<double>(number.Value);
        Assert.True(double.IsNaN((double)number.Value));
        Assert.Equal(F.SlashCommandChoiceType.Number, number.Type);
        Assert.Equal("", new D.ChoiceDisplayAttribute("").ToFluxer().Name);
    }

    [Fact]
    public void ScalarDeclarationAttributesKeepNullEmptyAndBoundaryValues()
    {
        var group = new D.GroupAttribute(null, "").ToFluxer();
        Assert.Null(group.Name);
        Assert.Equal("", group.Description);
        var summary = new D.SummaryAttribute("", null).ToFluxer();
        Assert.Equal("", summary.Name);
        Assert.Null(summary.Description);
        Assert.Equal(int.MinValue, new D.MinLengthAttribute(int.MinValue).ToFluxer().Length);
        Assert.Equal(int.MaxValue, new D.MaxLengthAttribute(int.MaxValue).ToFluxer().Length);
        Assert.Equal(double.NegativeInfinity, new D.MinValueAttribute(double.NegativeInfinity).ToFluxer().Value);
        Assert.Equal(double.PositiveInfinity, new D.MaxValueAttribute(double.PositiveInfinity).ToFluxer().Value);
        Assert.False(new D.NsfwCommandAttribute(false).ToFluxer().IsNsfw);
        Assert.False(new D.RequiredInputAttribute(false).ToFluxer().IsRequired);
        Assert.IsType<F.DontAutoRegisterAttribute>(new D.DontAutoRegisterAttribute().ToFluxer());
        Assert.IsType<F.ComplexParameterCtorAttribute>(new D.ComplexParameterCtorAttribute().ToFluxer());
        Assert.True(new D.HideAttribute().ToFluxer().Predicate(null));
        var label = new D.InputLabelAttribute(null, "").ToFluxer();
        Assert.Null(label.Label);
        Assert.Equal("", label.Description);
        Assert.Equal((FluxerFramework.GuildPermission)(1UL << 63), new D.DefaultMemberPermissionsAttribute((Discord.GuildPermission)(1UL << 63)).ToFluxer().Permissions);
#pragma warning disable CS0618 // Existing attributes remain convertible during migration.
        Assert.False(new D.DefaultPermissionAttribute(false).ToFluxer().IsDefaultPermission);
        Assert.True(new D.EnabledInDmAttribute(true).ToFluxer().IsEnabled);
#pragma warning restore CS0618
    }

    [Fact]
    public void EnumCollectionsKeepUnknownValuesOrderingAndOriginalDistinctnessRules()
    {
        var channels = new D.ChannelTypesAttribute(Discord.ChannelType.Text, (Discord.ChannelType)123, Discord.ChannelType.Text).ToFluxer();
        Assert.Equal(new[] { FluxerFramework.ChannelType.Text, (FluxerFramework.ChannelType)123, FluxerFramework.ChannelType.Text }, channels.ChannelTypes);
        var contexts = new D.CommandContextTypeAttribute((Discord.InteractionContextType)123, Discord.InteractionContextType.Guild, (Discord.InteractionContextType)123).ToFluxer();
        Assert.Equal(new[] { (FluxerFramework.InteractionContextType)123, FluxerFramework.InteractionContextType.Guild }, contexts.ContextTypes);
        var integrations = new D.IntegrationTypeAttribute((Discord.ApplicationIntegrationType)123, (Discord.ApplicationIntegrationType)123).ToFluxer();
        Assert.Equal(new[] { (FluxerFramework.ApplicationIntegrationType)123 }, integrations.IntegrationTypes);
    }

    [Fact]
    public void AutocompleteHandlerTypesRequireValidatedExplicitMappings()
    {
        Assert.Null(new D.AutocompleteAttribute().ToFluxer().AutocompleteHandlerType);
        var source = new D.AutocompleteAttribute(typeof(SourceHandler));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var calls = 0;
        var target = source.ToFluxer(type =>
        {
            calls++;
            Assert.Same(typeof(SourceHandler), type);
            return typeof(TargetHandler);
        });
        Assert.Equal(1, calls);
        Assert.Same(typeof(TargetHandler), target.AutocompleteHandlerType);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => null));
        Assert.Throws<InvalidOperationException>(() => source.ToFluxer(type => type));
        Assert.Throws<InvalidOperationException>(() => source.ToFluxer(_ => typeof(string)));
    }

    [Fact]
    public void GenericAutocompleteHandlerMappingUsesClosedCompileTimeTypes()
    {
        var source = new D.AutocompleteAttribute<SourceHandler>();
        var target = source.ToFluxer<SourceHandler, TargetHandler>();
        Assert.IsType<F.AutocompleteAttribute<TargetHandler>>(target);
        Assert.Same(typeof(TargetHandler), target.AutocompleteHandlerType);
        Assert.Throws<NotSupportedException>(() => ((D.AutocompleteAttribute)source).ToFluxer(_ => typeof(TargetHandler)));
        Assert.Throws<NotSupportedException>(() => new DerivedGenericAutocompleteAttribute().ToFluxer<SourceHandler, TargetHandler>());
    }

    [Fact]
    public void ComplexConstructorSignaturesNeedTypeMappingsAndIndependentArrays()
    {
        Assert.Null(new D.ComplexParameterAttribute().ToFluxer().PrioritizedCtorSignature);
        Assert.Empty(new D.ComplexParameterAttribute(Array.Empty<Type>()).ToFluxer().PrioritizedCtorSignature);
        var types = new[] { typeof(SourceHandler), typeof(string) };
        var source = new D.ComplexParameterAttribute(types);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var calls = 0;
        var target = source.ToFluxer(type =>
        {
            calls++;
            return type == typeof(SourceHandler) ? typeof(TargetHandler) : type;
        });
        Assert.Equal(2, calls);
        Assert.NotSame(types, target.PrioritizedCtorSignature);
        types[0] = typeof(int);
        Assert.Equal(new[] { typeof(TargetHandler), typeof(string) }, target.PrioritizedCtorSignature);
        target.PrioritizedCtorSignature[1] = typeof(double);
        Assert.Same(typeof(string), source.PrioritizedCtorSignature[1]);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => null));
    }

    [Fact]
    public void ModalTextInputsKeepEditedPropertiesThroughEveryBaseDispatch()
    {
        var source = new D.ModalTextInputAttribute("field")
        {
            Id = -17, Style = (Discord.TextInputStyle)73, Placeholder = "", MinLength = -5, MaxLength = 99, InitialValue = null
        };
        var target = Assert.IsType<F.ModalTextInputAttribute>(((D.ModalComponentAttribute)source).ToFluxer());
        Assert.Equal("field", target.CustomId);
        Assert.Equal(-17, target.Id);
        Assert.Equal((FluxerFramework.TextInputStyle)73, target.Style);
        Assert.Equal("", target.Placeholder);
        Assert.Equal(-5, target.MinLength);
        Assert.Equal(99, target.MaxLength);
        Assert.Null(target.InitialValue);
        Assert.Equal(FluxerFramework.ComponentType.TextInput, target.ComponentType);
        Assert.IsType<F.ModalTextInputAttribute>(((D.ModalInputAttribute)source).ToFluxer());
        source.InitialValue = "changed";
        Assert.Null(target.InitialValue);
    }

    [Fact]
    public void EveryModalSelectKindKeepsCurrentBoundsPlaceholderAndIdentifier()
    {
        D.ModalSelectComponentAttribute[] sources =
        [
            new D.ModalChannelSelectAttribute("channel"), new D.ModalMentionableSelectAttribute("mentionable"),
            new D.ModalRoleSelectAttribute("role"), new D.ModalSelectMenuAttribute("string"), new D.ModalUserSelectAttribute("user")
        ];
        var expectedTypes = new[] { typeof(F.ModalChannelSelectAttribute), typeof(F.ModalMentionableSelectAttribute),
            typeof(F.ModalRoleSelectAttribute), typeof(F.ModalSelectMenuAttribute), typeof(F.ModalUserSelectAttribute) };
        for (var index = 0; index < sources.Length; index++)
        {
            var source = sources[index];
            source.Id = index + 13;
            source.MinValues = index - 2;
            source.MaxValues = index + 9;
            source.Placeholder = index % 2 == 0 ? null : "";
            var target = source.ToFluxer();
            Assert.Equal(expectedTypes[index], target.GetType());
            Assert.Equal(source.CustomId, target.CustomId);
            Assert.Equal(source.Id, target.Id);
            Assert.Equal(source.MinValues, target.MinValues);
            Assert.Equal(source.MaxValues, target.MaxValues);
            Assert.Equal(source.Placeholder, target.Placeholder);
            Assert.Equal((FluxerFramework.ComponentType)source.ComponentType, target.ComponentType);
            Assert.Equal(expectedTypes[index], ((D.ModalInputAttribute)source).ToFluxer().GetType());
            Assert.Equal(expectedTypes[index], ((D.ModalComponentAttribute)source).ToFluxer().GetType());
        }
    }

    [Fact]
    public void CheckboxRadioFileAndTextDisplayAttributesKeepDistinctKindsAndUpdatedMetadata()
    {
        var checkbox = new D.ModalCheckboxAttribute(null, 7).ToFluxer();
        Assert.Null(checkbox.CustomId);
        Assert.Equal(7, checkbox.Id);
        Assert.Equal(FluxerFramework.ComponentType.Checkbox, checkbox.ComponentType);
        var radio = new D.ModalRadioGroupAttribute("", 8).ToFluxer();
        Assert.Equal("", radio.CustomId);
        Assert.Equal(8, radio.Id);
        Assert.Equal(FluxerFramework.ComponentType.RadioGroup, radio.ComponentType);
        var checkboxGroupSource = new D.ModalCheckboxGroupAttribute("checks") { MinValues = -1, MaxValues = 13, Id = 9 };
        var checkboxGroup = Assert.IsType<F.ModalCheckboxGroupAttribute>(((D.ModalComponentAttribute)checkboxGroupSource).ToFluxer());
        Assert.Equal(-1, checkboxGroup.MinValues);
        Assert.Equal(13, checkboxGroup.MaxValues);
        Assert.Equal(9, checkboxGroup.Id);
        Assert.Equal(FluxerFramework.ComponentType.CheckboxGroup, checkboxGroup.ComponentType);
        var fileSource = new D.ModalFileUploadAttribute("files") { MinValues = 0, MaxValues = 7, Id = 10 };
        var file = Assert.IsType<F.ModalFileUploadAttribute>(((D.ModalInputAttribute)fileSource).ToFluxer());
        Assert.Equal("files", file.CustomId);
        Assert.Equal(0, file.MinValues);
        Assert.Equal(7, file.MaxValues);
        Assert.Equal(10, file.Id);
        Assert.Equal(FluxerFramework.ComponentType.FileUpload, file.ComponentType);
        var display = Assert.IsType<F.ModalTextDisplayAttribute>(((D.ModalComponentAttribute)new D.ModalTextDisplayAttribute(null, -11)).ToFluxer());
        Assert.Null(display.Content);
        Assert.Equal(-11, display.Id);
        Assert.Equal(FluxerFramework.ComponentType.TextDisplay, display.ComponentType);
        Assert.Equal("", new D.ModalFileTypeAttribute("").ToFluxer().FileType);
    }

    [Fact]
    public void ChoiceOptionAttributesCopyAllMutablePresentationState()
    {
        var enumSource = new D.EnumOptionAttribute { Description = "", IsDefault = true, Emote = null };
        var enumTarget = enumSource.ToFluxer();
        enumSource.Description = "changed";
        Assert.Equal("", enumTarget.Description);
        Assert.True(enumTarget.IsDefault);
        Assert.Null(enumTarget.Emote);
        var checkbox = new D.ModalCheckboxGroupOptionAttribute(null, "", "description", true).ToFluxer();
        Assert.Null(checkbox.Label);
        Assert.Equal("", checkbox.Value);
        Assert.Equal("description", checkbox.Description);
        Assert.True(checkbox.DefaultState);
        var radio = new D.ModalRadioGroupOptionAttribute("label", null, "", true).ToFluxer();
        Assert.Equal("label", radio.Label);
        Assert.Null(radio.Value);
        Assert.Equal("", radio.Description);
        Assert.True(radio.IsDefault);
        var menu = new D.ModalSelectMenuOptionAttribute("label", "value", null, "🙂", true).ToFluxer();
        Assert.Equal("label", menu.Label);
        Assert.Equal("value", menu.Value);
        Assert.Null(menu.Description);
        Assert.Equal("🙂", menu.Emote);
        Assert.True(menu.IsDefault);
    }

    [Fact]
    public async Task PermissionPreconditionsPreserveBranchesAndExecuteEquivalentNonGuildChecks()
    {
        D.PreconditionAttribute[] sources =
        [
            new D.RequireBotPermissionAttribute(Discord.GuildPermission.ManageRoles) { NotAGuildErrorMessage = "bot guild", Group = "a" },
            new D.RequireBotPermissionAttribute(Discord.ChannelPermission.SendMessages) { NotAGuildErrorMessage = "", Group = null },
            new D.RequireUserPermissionAttribute(Discord.GuildPermission.ManageRoles) { NotAGuildErrorMessage = "user guild", Group = "" },
            new D.RequireUserPermissionAttribute(Discord.ChannelPermission.SendMessages) { NotAGuildErrorMessage = null, Group = "b" },
            new D.RequireContextPermissionAttribute(Discord.GuildPermission.ManageRoles) { NotAGuildErrorMessage = "context guild", Group = "c" },
            new D.RequireContextPermissionAttribute(Discord.ChannelPermission.SendMessages) { NotAGuildErrorMessage = "", Group = "d" }
        ];
        var targets = sources.Select(static source => source.ToFluxer()).ToArray();
        var botGuild = Assert.IsType<F.RequireBotPermissionAttribute>(targets[0]);
        var botChannel = Assert.IsType<F.RequireBotPermissionAttribute>(targets[1]);
        var userGuild = Assert.IsType<F.RequireUserPermissionAttribute>(targets[2]);
        var userChannel = Assert.IsType<F.RequireUserPermissionAttribute>(targets[3]);
        var contextGuild = Assert.IsType<F.RequireContextPermissionAttribute>(targets[4]);
        var contextChannel = Assert.IsType<F.RequireContextPermissionAttribute>(targets[5]);
        Assert.Equal(FluxerFramework.GuildPermission.ManageRoles, botGuild.GuildPermission);
        Assert.Null(botGuild.ChannelPermission);
        Assert.Null(botChannel.GuildPermission);
        Assert.Equal(FluxerFramework.ChannelPermission.SendMessages, botChannel.ChannelPermission);
        Assert.Equal(botGuild.GuildPermission, userGuild.GuildPermission);
        Assert.Null(userGuild.ChannelPermission);
        Assert.Null(userChannel.GuildPermission);
        Assert.Equal(botChannel.ChannelPermission, userChannel.ChannelPermission);
        Assert.Equal(botGuild.GuildPermission, contextGuild.GuildPermission);
        Assert.Null(contextGuild.ChannelPermission);
        Assert.Null(contextChannel.GuildPermission);
        Assert.Equal(botChannel.ChannelPermission, contextChannel.ChannelPermission);
        var sourceContext = Substitute.For<Discord.IInteractionContext>();
        sourceContext.Guild.Returns((Discord.IGuild)null);
        sourceContext.User.Returns(Substitute.For<Discord.IUser>());
        sourceContext.Interaction.GuildId.Returns((ulong?)null);
        var targetContext = Substitute.For<FluxerFramework.IInteractionContext>();
        targetContext.Guild.Returns((FluxerFramework.IGuild)null);
        targetContext.User.Returns(Substitute.For<FluxerFramework.IUser>());
        targetContext.Interaction.GuildId.Returns((ulong?)null);
        for (var index = 0; index < sources.Length; index++)
        {
            Assert.Equal(sources[index].Group, targets[index].Group);
            Assert.Equal(sources[index].ErrorMessage, targets[index].ErrorMessage);
            if (index % 2 != 0) continue;
            var original = await sources[index].CheckRequirementsAsync(sourceContext, null, null);
            var converted = await targets[index].CheckRequirementsAsync(targetContext, null, null);
            Assert.False(original.IsSuccess);
            Assert.Equal(original.ErrorReason, converted.ErrorReason);
        }
    }

    [Fact]
    public void RoleIdsRequireMappingWhileNamesAndTeamRoleArraysRemainIndependent()
    {
        var source = new D.RequireRoleAttribute(17UL) { Group = "role", NotAGuildErrorMessage = "" };
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((D.PreconditionAttribute)source).ToFluxer());
        var calls = 0;
        var target = Assert.IsType<F.RequireRoleAttribute>(((D.PreconditionAttribute)source).ToFluxer(id =>
        {
            calls++;
            Assert.Equal(17UL, id);
            return 170UL;
        }));
        Assert.Equal(1, calls);
        Assert.Equal((ulong?)170UL, target.RoleId);
        Assert.Null(target.RoleName);
        Assert.Equal("role", target.Group);
        Assert.Equal("", target.NotAGuildErrorMessage);
        var name = new D.RequireRoleAttribute("").ToFluxer(_ => throw new InvalidOperationException());
        Assert.Equal("", name.RoleName);
        Assert.Null(name.RoleId);
        var roles = new[] { "developer", "", null };
        var teamSource = new D.RequireTeamAttribute(roles) { Group = "team" };
        var team = Assert.IsType<F.RequireTeamAttribute>(((D.PreconditionAttribute)teamSource).ToFluxer());
        roles[0] = "changed";
        Assert.Equal(new[] { "developer", "", null }, team.TeamRoles);
        Assert.Equal("team", team.Group);
        team.TeamRoles[1] = "target only";
        Assert.Equal("", teamSource.TeamRoles[1]);
        Assert.Empty(new D.RequireTeamAttribute((string[])null).ToFluxer().TeamRoles);
    }

    [Fact]
    public async Task ContextHierarchyAndNsfwPreconditionsKeepMetadataAndFailureBehavior()
    {
        var source = new D.RequireContextAttribute((D.ContextType)73) { Group = "" };
        var target = Assert.IsType<F.RequireContextAttribute>(((D.PreconditionAttribute)source).ToFluxer());
        Assert.Equal((F.ContextType)73, target.Contexts);
        Assert.Equal("", target.Group);
        var owner = Assert.IsType<F.RequireOwnerAttribute>(((D.PreconditionAttribute)new D.RequireOwnerAttribute { Group = null }).ToFluxer());
        Assert.Null(owner.Group);
        var nsfwSource = new D.RequireNsfwAttribute { Group = "nsfw" };
        var nsfw = Assert.IsType<F.RequireNsfwAttribute>(((D.PreconditionAttribute)nsfwSource).ToFluxer());
        Assert.Equal("nsfw", nsfw.Group);
        var sourceContext = Substitute.For<Discord.IInteractionContext>();
        sourceContext.User.Returns(Substitute.For<Discord.IUser>());
        sourceContext.Channel.Returns(Substitute.For<Discord.IMessageChannel>());
        var targetContext = Substitute.For<FluxerFramework.IInteractionContext>();
        targetContext.User.Returns(Substitute.For<FluxerFramework.IUser>());
        targetContext.Channel.Returns(Substitute.For<FluxerFramework.IMessageChannel>());
        Assert.Equal((await nsfwSource.CheckRequirementsAsync(sourceContext, null, null)).ErrorReason,
            (await nsfw.CheckRequirementsAsync(targetContext, null, null)).ErrorReason);
        var hierarchySource = new D.DoHierarchyCheckAttribute { NotAGuildErrorMessage = "" };
        var hierarchy = Assert.IsType<F.DoHierarchyCheckAttribute>(((D.ParameterPreconditionAttribute)hierarchySource).ToFluxer());
        Assert.Equal(hierarchySource.ErrorMessage, hierarchy.ErrorMessage);
        Assert.Equal("", hierarchy.NotAGuildErrorMessage);
        Assert.Equal((await hierarchySource.CheckRequirementsAsync(sourceContext, null, null, null)).ErrorReason,
            (await hierarchy.CheckRequirementsAsync(targetContext, null, null, null)).ErrorReason);
    }

    [Fact]
    public async Task CustomBehaviorIsRejectedOrExplicitlyMappedWithoutLosingItsState()
    {
        Assert.Throws<NotSupportedException>(() => new DerivedHideAttribute().ToFluxer());
        Assert.Throws<NotSupportedException>(() => new DerivedSlashAttribute().ToFluxer());
        var customContext = new DerivedMessageAttribute();
        Assert.Throws<NotSupportedException>(() => customContext.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((D.ContextCommandAttribute)customContext).ToFluxer());
        var mappedContext = new F.MessageCommandAttribute("mapped");
        Assert.Same(mappedContext, ((D.ContextCommandAttribute)customContext).ToFluxer(_ => mappedContext));
        Assert.Throws<FluxerMappingException>(() => ((D.ContextCommandAttribute)customContext).ToFluxer(_ => null));

        var custom = new DerivedNsfwAttribute(73) { Group = "custom" };
        Assert.Throws<NotSupportedException>(() => custom.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((D.PreconditionAttribute)custom).ToFluxer());
        var mapped = new TargetCustomPreconditionAttribute(73) { Group = custom.Group };
        var target = ((D.PreconditionAttribute)custom).ToFluxer(mapCustom: value =>
        {
            Assert.Same(custom, value);
            return mapped;
        });
        Assert.Same(mapped, target);
        Assert.Equal("custom", target.Group);
        Assert.Equal("custom:73", (await target.CheckRequirementsAsync(null, null, null)).ErrorReason);
        Assert.Throws<FluxerMappingException>(() => ((D.PreconditionAttribute)custom).ToFluxer(mapCustom: _ => null));

        var parameterSource = new DerivedHierarchyAttribute();
        Assert.Throws<NotSupportedException>(() => parameterSource.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((D.ParameterPreconditionAttribute)parameterSource).ToFluxer());
        var mappedParameter = new TargetCustomParameterAttribute();
        Assert.Same(mappedParameter, ((D.ParameterPreconditionAttribute)parameterSource).ToFluxer(_ => mappedParameter));
        Assert.Throws<FluxerMappingException>(() => ((D.ParameterPreconditionAttribute)parameterSource).ToFluxer(_ => null));
    }

    [Fact]
    public void DerivedModalBehaviorRequiresMappingAtEachBaseLevel()
    {
        var source = new DerivedChannelSelectAttribute();
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((D.ModalSelectComponentAttribute)source).ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((D.ModalInputAttribute)source).ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((D.ModalComponentAttribute)source).ToFluxer());
        var mapped = new F.ModalChannelSelectAttribute("mapped") { Id = 73 };
        Assert.Same(mapped, ((D.ModalSelectComponentAttribute)source).ToFluxer(_ => mapped));
        Assert.Same(mapped, ((D.ModalInputAttribute)source).ToFluxer(_ => mapped));
        Assert.Same(mapped, ((D.ModalComponentAttribute)source).ToFluxer(_ => mapped));
        Assert.Throws<FluxerMappingException>(() => ((D.ModalSelectComponentAttribute)source).ToFluxer(_ => null));
        Assert.Throws<FluxerMappingException>(() => ((D.ModalInputAttribute)source).ToFluxer(_ => null));
        Assert.Throws<FluxerMappingException>(() => ((D.ModalComponentAttribute)source).ToFluxer(_ => null));
    }

    [Fact]
    public void NullReceiversFailBeforeInvokingAnyMapper()
    {
        Assert.Throws<ArgumentNullException>(() => ((D.AutocompleteAttribute)null).ToFluxer(_ => throw new InvalidOperationException()));
        Assert.Throws<ArgumentNullException>(() => ((D.PreconditionAttribute)null).ToFluxer(mapCustom: _ => throw new InvalidOperationException()));
        Assert.Throws<ArgumentNullException>(() => ((D.ParameterPreconditionAttribute)null).ToFluxer(_ => throw new InvalidOperationException()));
        Assert.Throws<ArgumentNullException>(() => ((D.ModalComponentAttribute)null).ToFluxer(_ => throw new InvalidOperationException()));
        Assert.Throws<ArgumentNullException>(() => ((D.ModalInputAttribute)null).ToFluxer(_ => throw new InvalidOperationException()));
        Assert.Throws<ArgumentNullException>(() => ((D.ModalSelectComponentAttribute)null).ToFluxer(_ => throw new InvalidOperationException()));
    }

    private sealed class SourceHandler : D.AutocompleteHandler
    {
        public override Task<D.AutocompletionResult> GenerateSuggestionsAsync(Discord.IInteractionContext context,
            Discord.IAutocompleteInteraction autocompleteInteraction, D.IParameterInfo parameter, IServiceProvider services)
            => Task.FromResult(D.AutocompletionResult.FromSuccess(Array.Empty<Discord.AutocompleteResult>()));
    }

    private sealed class TargetHandler : F.AutocompleteHandler
    {
        public override Task<F.AutocompletionResult> GenerateSuggestionsAsync(FluxerFramework.IInteractionContext context,
            FluxerFramework.IAutocompleteInteraction autocompleteInteraction, F.IParameterInfo parameter, IServiceProvider services)
            => Task.FromResult(F.AutocompletionResult.FromSuccess(Array.Empty<FluxerFramework.AutocompleteResult>()));
    }

    private sealed class DerivedGenericAutocompleteAttribute : D.AutocompleteAttribute<SourceHandler>;
    private sealed class DerivedHideAttribute : D.HideAttribute;
    private sealed class DerivedSlashAttribute() : D.SlashCommandAttribute("custom", "custom");
    private sealed class DerivedMessageAttribute() : D.MessageCommandAttribute("custom");
    private sealed class DerivedChannelSelectAttribute() : D.ModalChannelSelectAttribute("custom");
    private sealed class DerivedNsfwAttribute(int state) : D.RequireNsfwAttribute { public int State { get; } = state; }
    private sealed class DerivedHierarchyAttribute : D.DoHierarchyCheckAttribute;

    private sealed class TargetCustomPreconditionAttribute(int state) : F.PreconditionAttribute
    {
        public override Task<F.PreconditionResult> CheckRequirementsAsync(FluxerFramework.IInteractionContext context, F.ICommandInfo commandInfo,
            IServiceProvider services) => Task.FromResult(F.PreconditionResult.FromError("custom:" + state));
    }

    private sealed class TargetCustomParameterAttribute : F.ParameterPreconditionAttribute
    {
        public override Task<F.PreconditionResult> CheckRequirementsAsync(FluxerFramework.IInteractionContext context, F.IParameterInfo parameterInfo,
            object value, IServiceProvider services) => Task.FromResult(F.PreconditionResult.FromError("custom parameter"));
    }
}
