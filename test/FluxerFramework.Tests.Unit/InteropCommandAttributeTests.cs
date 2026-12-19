using System;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using DC = Discord.Commands;
using FC = FluxerFramework.Commands;

namespace FluxerFramework.Tests;

public class InteropCommandAttributeTests
{
    [Fact]
    public void AliasesAreIndependentAndKeepNullEmptyAndUnusualLabels()
    {
        var aliases = new[] { "", "space alias", null };
        var source = new DC.AliasAttribute(aliases);
        var target = source.ToFluxer();
        Assert.NotSame(aliases, target.Aliases);
        aliases[1] = "changed source";
        Assert.Equal(new[] { "", "space alias", null }, target.Aliases);
        target.Aliases[0] = "changed target";
        Assert.Equal("", source.Aliases[0]);
        Assert.Null(new DC.AliasAttribute((string[])null).ToFluxer().Aliases);
        Assert.Empty(new DC.AliasAttribute(Array.Empty<string>()).ToFluxer().Aliases);
    }

    [Fact]
    public void CommandAttributesKeepNullableExtraArgumentPolicyAndEveryNamedProperty()
    {
        foreach (bool? ignoreExtraArgs in new bool?[] { null, true, false })
        {
            var source = ignoreExtraArgs.HasValue
                ? new DC.CommandAttribute(null, ignoreExtraArgs.Value)
                : new DC.CommandAttribute();
            source.RunMode = DC.RunMode.Async;
            source.Summary = "";
            source.Aliases = new[] { "before", null };
            source.Remarks = "remarks";
            var target = source.ToFluxer();
            source.Aliases[0] = "after";
            source.Summary = "changed";
            Assert.Null(target.Text);
            Assert.Equal(ignoreExtraArgs, target.IgnoreExtraArgs);
            Assert.Equal(FC.RunMode.Async, target.RunMode);
            Assert.Equal("", target.Summary);
            Assert.Equal("remarks", target.Remarks);
            Assert.Equal(new[] { "before", null }, target.Aliases);
        }
        var defaults = new DC.CommandAttribute("literal command").ToFluxer();
        Assert.Equal("literal command", defaults.Text);
        Assert.Null(defaults.IgnoreExtraArgs);
        Assert.Null(defaults.Summary);
        Assert.Null(defaults.Aliases);
        Assert.Null(defaults.Remarks);
        Assert.Equal(FC.RunMode.Default, defaults.RunMode);
        var unknownRunMode = new DC.CommandAttribute("") { RunMode = (DC.RunMode)123, Aliases = Array.Empty<string>() }.ToFluxer();
        Assert.Equal((FC.RunMode)123, unknownRunMode.RunMode);
        Assert.Equal("", unknownRunMode.Text);
        Assert.Empty(unknownRunMode.Aliases);
    }

    [Fact]
    public void DeclarationAttributesPreserveLabelsPrioritiesAndMarkerKinds()
    {
        Assert.Null(new DC.GroupAttribute().ToFluxer().Prefix);
        Assert.Equal("", new DC.GroupAttribute("").ToFluxer().Prefix);
        Assert.Equal("group name", new DC.GroupAttribute("group name").ToFluxer().Prefix);
        Assert.Null(new DC.NameAttribute(null).ToFluxer().Text);
        Assert.Equal("name", new DC.NameAttribute("name").ToFluxer().Text);
        Assert.Equal("", new DC.RemarksAttribute("").ToFluxer().Text);
        Assert.Equal("summary", new DC.SummaryAttribute("summary").ToFluxer().Text);
        Assert.Null(new DC.SummaryAttribute(null).ToFluxer().Text);
        Assert.Equal(int.MinValue, new DC.PriorityAttribute(int.MinValue).ToFluxer().Priority);
        Assert.IsType<FC.DontAutoLoadAttribute>(new DC.DontAutoLoadAttribute().ToFluxer());
        Assert.IsType<FC.DontInjectAttribute>(new DC.DontInjectAttribute().ToFluxer());
        Assert.IsType<FC.NamedArgumentTypeAttribute>(new DC.NamedArgumentTypeAttribute().ToFluxer());
        Assert.IsType<FC.RemainderAttribute>(new DC.RemainderAttribute().ToFluxer());
    }

    [Fact]
    public async Task PermissionAttributesKeepGuildAndChannelBranchesAndPreconditionMessages()
    {
        var guildPermission = Discord.GuildPermission.ManageRoles | Discord.GuildPermission.ManageChannels;
        var channelPermission = Discord.ChannelPermission.ViewChannel | Discord.ChannelPermission.SendMessages;
        DC.PreconditionAttribute botGuildSource = new DC.RequireBotPermissionAttribute(guildPermission)
            { Group = "bot guild group", ErrorMessage = "", NotAGuildErrorMessage = "bot guild required" };
        DC.PreconditionAttribute botChannelSource = new DC.RequireBotPermissionAttribute(channelPermission)
            { Group = null, ErrorMessage = "bot channel denied", NotAGuildErrorMessage = "" };
        DC.PreconditionAttribute userGuildSource = new DC.RequireUserPermissionAttribute(guildPermission)
            { Group = "user guild group", ErrorMessage = "user guild denied", NotAGuildErrorMessage = "user guild required" };
        DC.PreconditionAttribute userChannelSource = new DC.RequireUserPermissionAttribute(channelPermission)
            { Group = "", ErrorMessage = null, NotAGuildErrorMessage = null };

        var botGuild = Assert.IsType<FC.RequireBotPermissionAttribute>(botGuildSource.ToFluxer());
        var botChannel = Assert.IsType<FC.RequireBotPermissionAttribute>(botChannelSource.ToFluxer());
        var userGuild = Assert.IsType<FC.RequireUserPermissionAttribute>(userGuildSource.ToFluxer());
        var userChannel = Assert.IsType<FC.RequireUserPermissionAttribute>(userChannelSource.ToFluxer());
        Assert.Equal(FluxerFramework.GuildPermission.ManageRoles | FluxerFramework.GuildPermission.ManageChannels, botGuild.GuildPermission);
        Assert.Null(botGuild.ChannelPermission);
        Assert.Null(botChannel.GuildPermission);
        Assert.Equal(FluxerFramework.ChannelPermission.ViewChannel | FluxerFramework.ChannelPermission.SendMessages, botChannel.ChannelPermission);
        Assert.Equal(botGuild.GuildPermission, userGuild.GuildPermission);
        Assert.Null(userGuild.ChannelPermission);
        Assert.Equal(botChannel.ChannelPermission, userChannel.ChannelPermission);
        Assert.Null(userChannel.GuildPermission);
        Assert.Equal("bot guild group", botGuild.Group);
        Assert.Equal("", botGuild.ErrorMessage);
        Assert.Equal("bot guild required", botGuild.NotAGuildErrorMessage);
        Assert.Null(botChannel.Group);
        Assert.Equal("bot channel denied", botChannel.ErrorMessage);
        Assert.Equal("", botChannel.NotAGuildErrorMessage);
        Assert.Equal("", userChannel.Group);
        Assert.Null(userChannel.ErrorMessage);
        Assert.Null(userChannel.NotAGuildErrorMessage);
        var nonguildContext = Substitute.For<FC.ICommandContext>();
        // Interface properties otherwise receive recursive substitutes, including a non-null guild.
        nonguildContext.Guild.Returns((FluxerFramework.IGuild)null);
        nonguildContext.User.Returns(Substitute.For<FluxerFramework.IUser>());
        var originalNonguildContext = Substitute.For<DC.ICommandContext>();
        originalNonguildContext.Guild.Returns((Discord.IGuild)null);
        originalNonguildContext.User.Returns(Substitute.For<Discord.IUser>());
        Assert.Equal("bot guild required", (await botGuild.CheckPermissionsAsync(nonguildContext, null, null)).ErrorReason);
        Assert.Equal("user guild required", (await userGuild.CheckPermissionsAsync(nonguildContext, null, null)).ErrorReason);
        Assert.Equal("bot guild required", (await botGuildSource.CheckPermissionsAsync(originalNonguildContext, null, null)).ErrorReason);
        Assert.Equal("user guild required", (await userGuildSource.CheckPermissionsAsync(originalNonguildContext, null, null)).ErrorReason);
        Assert.Equal("user guild denied", userGuild.ErrorMessage);
    }

    [Fact]
    public void ContextNsfwAndOwnerPreconditionsCopyBaseMetadataWithoutNormalizingNullOrEmpty()
    {
        var source = new DC.RequireContextAttribute(DC.ContextType.DM | DC.ContextType.Group)
            { Group = "either private context", ErrorMessage = "private only" };
        var target = Assert.IsType<FC.RequireContextAttribute>(((DC.PreconditionAttribute)source).ToFluxer());
        source.Group = "changed";
        source.ErrorMessage = "changed";
        Assert.Equal(FC.ContextType.DM | FC.ContextType.Group, target.Contexts);
        Assert.Equal("either private context", target.Group);
        Assert.Equal("private only", target.ErrorMessage);

        DC.PreconditionAttribute nsfwSource = new DC.RequireNsfwAttribute { Group = "", ErrorMessage = "" };
        var nsfw = Assert.IsType<FC.RequireNsfwAttribute>(nsfwSource.ToFluxer());
        Assert.Equal("", nsfw.Group);
        Assert.Equal("", nsfw.ErrorMessage);
        DC.PreconditionAttribute ownerSource = new DC.RequireOwnerAttribute { Group = null, ErrorMessage = null };
        var owner = Assert.IsType<FC.RequireOwnerAttribute>(ownerSource.ToFluxer());
        Assert.Null(owner.Group);
        Assert.Null(owner.ErrorMessage);
    }

    [Fact]
    public async Task HierarchyParameterPreconditionsCopyBothMessagesAndKeepParameterDispatch()
    {
        var source = new DC.DoHierarchyCheckAttribute { ErrorMessage = "", NotAGuildErrorMessage = "guild needed" };
        DC.ParameterPreconditionAttribute baseSource = source;
        var target = Assert.IsType<FC.DoHierarchyCheckAttribute>(baseSource.ToFluxer());
        source.ErrorMessage = "changed";
        source.NotAGuildErrorMessage = "changed";
        Assert.Equal("", target.ErrorMessage);
        Assert.Equal("guild needed", target.NotAGuildErrorMessage);
        var context = Substitute.For<FC.ICommandContext>();
        Assert.Equal("guild needed", (await target.CheckPermissionsAsync(context, null, null, null)).ErrorReason);

        var nullableMessages = new DC.DoHierarchyCheckAttribute { ErrorMessage = null, NotAGuildErrorMessage = null }.ToFluxer();
        Assert.Null(nullableMessages.ErrorMessage);
        Assert.Null(nullableMessages.NotAGuildErrorMessage);
    }

    [Fact]
    public void RoleNamesCopyAsLabelsAndRoleIdsRequireExplicitTargetMapping()
    {
        var source = new DC.RequireRoleAttribute(17UL) { Group = "roles", NotAGuildErrorMessage = "" };
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((DC.PreconditionAttribute)source).ToFluxer());
        var calls = 0;
        var target = Assert.IsType<FC.RequireRoleAttribute>(((DC.PreconditionAttribute)source).ToFluxer(mapRoleId: sourceId =>
        {
            calls++;
            Assert.Equal(17UL, sourceId);
            return 170UL;
        }));
        Assert.Equal(1, calls);
        Assert.Equal((ulong?)170UL, target.RoleId);
        Assert.Null(target.RoleName);
        Assert.Equal("roles", target.Group);
        Assert.Equal("", target.NotAGuildErrorMessage);

        var nameSource = new DC.RequireRoleAttribute("label role") { Group = "", NotAGuildErrorMessage = null };
        var nameTarget = nameSource.ToFluxer(_ => throw new InvalidOperationException("must not map a label"));
        Assert.Equal("label role", nameTarget.RoleName);
        Assert.Null(nameTarget.RoleId);
        Assert.Equal("", nameTarget.Group);
        Assert.Null(nameTarget.NotAGuildErrorMessage);
        Assert.Null(new DC.RequireRoleAttribute((string)null).ToFluxer().RoleName);
    }

    [Fact]
    public void TypeReaderOverrideRequiresMappingAndValidatesTheTargetReaderHierarchy()
    {
        var source = new DC.OverrideTypeReaderAttribute(typeof(SourceReader));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var calls = 0;
        var target = source.ToFluxer(type =>
        {
            calls++;
            Assert.Same(typeof(SourceReader), type);
            return typeof(TargetReader);
        });
        Assert.Equal(1, calls);
        Assert.Same(typeof(TargetReader), target.TypeReader);
        Assert.NotSame(source.TypeReader, target.TypeReader);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => null));
        Assert.Throws<ArgumentException>(() => source.ToFluxer(type => type));
        Assert.Throws<ArgumentException>(() => source.ToFluxer(_ => typeof(string)));
    }

    [Fact]
    public async Task DerivedAttributesRequireExplicitBehaviorMappingAndRejectNullMappedBehavior()
    {
        Assert.Throws<NotSupportedException>(() => new DerivedAliasAttribute().ToFluxer());
        var source = new DerivedNsfwAttribute(73) { Group = "custom" };
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((DC.PreconditionAttribute)source).ToFluxer());
        var mapped = new TargetCustomPreconditionAttribute(73) { Group = source.Group };
        var calls = 0;
        var target = ((DC.PreconditionAttribute)source).ToFluxer(mapCustom: attribute =>
        {
            calls++;
            Assert.Same(source, attribute);
            return mapped;
        });
        Assert.Equal(1, calls);
        Assert.Same(mapped, target);
        Assert.Equal("custom", target.Group);
        Assert.Equal("custom:73", (await target.CheckPermissionsAsync(null, null, null)).ErrorReason);
        Assert.Throws<FluxerMappingException>(() => ((DC.PreconditionAttribute)source).ToFluxer(mapCustom: _ => null));

        var parameterSource = new DerivedHierarchyAttribute(91);
        Assert.Throws<NotSupportedException>(() => parameterSource.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((DC.ParameterPreconditionAttribute)parameterSource).ToFluxer());
        var mappedParameter = new TargetCustomParameterAttribute(91);
        var parameterTarget = ((DC.ParameterPreconditionAttribute)parameterSource).ToFluxer(attribute =>
        {
            Assert.Same(parameterSource, attribute);
            return mappedParameter;
        });
        Assert.Same(mappedParameter, parameterTarget);
        Assert.Equal("parameter:91", (await parameterTarget.CheckPermissionsAsync(null, null, null, null)).ErrorReason);
        Assert.Throws<FluxerMappingException>(() => ((DC.ParameterPreconditionAttribute)parameterSource).ToFluxer(_ => null));
    }

    private sealed class SourceReader : DC.TypeReader
    {
        public override Task<DC.TypeReaderResult> ReadAsync(DC.ICommandContext context, string input, IServiceProvider services)
            => Task.FromResult(DC.TypeReaderResult.FromSuccess(input));
    }

    private sealed class TargetReader : FC.TypeReader
    {
        public override Task<FC.TypeReaderResult> ReadAsync(FC.ICommandContext context, string input, IServiceProvider services)
            => Task.FromResult(FC.TypeReaderResult.FromSuccess(input));
    }

    private sealed class DerivedAliasAttribute : DC.AliasAttribute
    {
        public DerivedAliasAttribute() : base("custom") { }
    }

    private sealed class DerivedNsfwAttribute(int token) : DC.RequireNsfwAttribute
    {
        public int Token { get; } = token;
    }

    private sealed class DerivedHierarchyAttribute(int token) : DC.DoHierarchyCheckAttribute
    {
        public int Token { get; } = token;
    }

    private sealed class TargetCustomPreconditionAttribute(int token) : FC.PreconditionAttribute
    {
        public override Task<FC.PreconditionResult> CheckPermissionsAsync(FC.ICommandContext context, FC.CommandInfo command, IServiceProvider services)
            => Task.FromResult(FC.PreconditionResult.FromError("custom:" + token));
    }

    private sealed class TargetCustomParameterAttribute(int token) : FC.ParameterPreconditionAttribute
    {
        public override Task<FC.PreconditionResult> CheckPermissionsAsync(FC.ICommandContext context, FC.ParameterInfo parameter, object value, IServiceProvider services)
            => Task.FromResult(FC.PreconditionResult.FromError("parameter:" + token));
    }
}

