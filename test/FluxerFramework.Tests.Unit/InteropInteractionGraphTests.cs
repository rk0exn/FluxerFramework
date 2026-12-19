using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using D = Discord.Interactions;
using DB = Discord.Interactions.Builders;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Tests;

public class InteropInteractionGraphTests
{
    [Fact]
    public async Task MetadataCopiesEveryCommandKindAndRetainsActualModuleAndParameterIdentities()
    {
        using var sourceService = SourceService();
        using var targetService = TargetService();
        var sourceCalls = 0;
        var targetCalls = 0;
        D.ExecuteCallback callback = (_, _, _, _) => { sourceCalls++; return Task.CompletedTask; };
        var source = await sourceService.CreateModuleAsync("root", null, module =>
        {
            module.SlashGroupName = "group"; module.Description = "description";
            module.AddAttributes(new D.SummaryAttribute("root attribute", ""));
            module.AddPreconditions(new D.RequireContextAttribute(D.ContextType.DM) { Group = "condition" });
            module.AddModule(child =>
            {
                child.AddSlashCommand("find", callback, command =>
                {
                    command.MethodName = "FindMethod"; command.Description = ""; command.IsNsfw = true;
                    command.IsEnabledInDm = false; command.DefaultMemberPermissions = Discord.GuildPermission.ManageRoles;
                    command.ContextTypes = new() { (Discord.InteractionContextType)73 };
                    command.IntegrationTypes = new() { (Discord.ApplicationIntegrationType)74 };
                    command.AddParameter(parameter =>
                    {
                        parameter.WithName("value").SetParameterType(typeof(string));
                        parameter.Description = "value description"; parameter.MinLength = 0; parameter.MaxLength = 73;
                        parameter.SetRequired(false).SetDefaultValue("");
                        parameter.WithChoices(new D.ParameterChoice("choice", "value"));
                    });
                });
                child.AddContextCommand("User command", callback, command => command.CommandType = Discord.ApplicationCommandType.User);
                child.AddContextCommand("Message command", callback, command => command.CommandType = Discord.ApplicationCommandType.Message);
                child.AddComponentCommand("route:*", callback, command => command.AddParameter(parameter =>
                {
                    parameter.WithName("route").SetIsRouteSegment(true).SetParameterType(typeof(string));
                }));
                child.AddAutocompleteCommand("auto", callback, command => { command.ParameterName = "value"; command.CommandName = "find"; });
                child.AddModalCommand("modal:*", callback, command => command.AddParameter(parameter => parameter.WithName("route").SetParameterType(typeof(string))));
            });
        });
        var graph = new FluxerInteractionGraph(sourceService, targetService, new()
        {
            Callback = _ => (_, _, _, _) => { targetCalls++; return Task.CompletedTask; },
            TypeConverter = _ => new TargetSlashConverter(), TypeReader = _ => new TargetReader(),
            Attribute = attribute => ((D.SummaryAttribute)attribute).ToFluxer()
        });
        var childSource = source.SubModules.Single();
        var slashSource = childSource.SlashCommands.Single();
        var slash = slashSource.ToFluxer(graph);
        var root = source.ToFluxer(graph);
        var child = childSource.ToFluxer(graph);
        Assert.Same(root, child.Parent);
        Assert.Same(child, slash.Module);
        Assert.Same(slash, child.SlashCommands.Single());
        Assert.Same(slash, ((D.IApplicationCommandInfo)slashSource).ToFluxer(graph));
        Assert.Same(slash, ((D.CommandInfo<D.SlashCommandParameterInfo>)slashSource).ToFluxer<D.SlashCommandParameterInfo, F.SlashCommandParameterInfo>(graph));
        Assert.Same(slash.Parameters.Single(), slashSource.Parameters.Single().ToFluxer(graph));
        Assert.Equal(childSource.Attributes.Count, child.Attributes.Count);
        Assert.Equal(childSource.Preconditions.Count, child.Preconditions.Count);
        Assert.Equal("condition", child.Preconditions.Single().Group);
        Assert.Equal("FindMethod", slash.MethodName);
        Assert.Equal("", slash.Description);
        Assert.True(slash.IsNsfw);
        Assert.False(slash.IsEnabledInDm);
        Assert.Equal(FluxerFramework.GuildPermission.ManageRoles, slash.DefaultMemberPermissions);
        Assert.Equal(new[] { (FluxerFramework.InteractionContextType)73 }, slash.ContextTypes);
        Assert.Equal(new[] { (FluxerFramework.ApplicationIntegrationType)74 }, slash.IntegrationTypes);
        var parameter = slash.Parameters.Single();
        Assert.Same(slash, parameter.Command);
        Assert.Equal("value description", parameter.Description);
        Assert.Equal(0, parameter.MinLength);
        Assert.Equal(73, parameter.MaxLength);
        Assert.False(parameter.IsRequired);
        Assert.Equal("", parameter.DefaultValue);
        Assert.Equal("choice", parameter.Choices.Single().Name);
        Assert.Equal("value", parameter.Choices.Single().Value);
        Assert.IsType<F.UserCommandInfo>(child.ContextCommands.First());
        Assert.IsType<F.MessageCommandInfo>(child.ContextCommands.Last());
        Assert.Same(child.ContextCommands.First(), ((D.UserCommandInfo)childSource.ContextCommands.First()).ToFluxer(graph));
        Assert.Same(child.ContextCommands.Last(), ((D.MessageCommandInfo)childSource.ContextCommands.Last()).ToFluxer(graph));
        Assert.Same(child.ComponentCommands.Single(), childSource.ComponentCommands.Single().ToFluxer(graph));
        Assert.Same(child.ModalCommands.Single(), childSource.ModalCommands.Single().ToFluxer(graph));
        Assert.Null(child.ModalCommands.Single().Modal);
        Assert.True(child.ComponentCommands.Single().Parameters.Single().IsRouteSegmentParameter);
        Assert.Null(child.ComponentCommands.Single().Parameters.Single().TypeConverter);
        Assert.IsType<TargetReader>(child.ComponentCommands.Single().Parameters.Single().TypeReader);
        Assert.Empty(targetService.Modules);
        await graph.RegisterAsync(source);
        await graph.RegisterAsync(source);
        Assert.Equal(2, targetService.Modules.Count);
        Assert.Same(slash, targetService.SlashCommands.Single());
        var interaction = Substitute.For<FluxerFramework.IAutocompleteInteraction>();
        var context = Substitute.For<FluxerFramework.IInteractionContext>();
        context.Guild.Returns((FluxerFramework.IGuild)null);
        context.Interaction.Returns(interaction);
        interaction.IsDMInteraction.Returns(true);
        var result = await child.AutocompleteCommands.Single().ExecuteAsync(context, null);
        Assert.True(result.IsSuccess);
        Assert.Equal(0, sourceCalls);
        Assert.Equal(1, targetCalls);
    }

    [Fact]
    public void BuilderGraphKeepsRawFlagsNullableMetadataAndIndependentSharedSets()
    {
        using var sourceService = SourceService();
        using var targetService = TargetService();
        var source = new DB.ModuleBuilder(sourceService, "root")
        {
            SlashGroupName = "", Description = null, DontAutoRegister = true, IsNsfw = true,
            ContextTypes = new() { (Discord.InteractionContextType)73 }, IntegrationTypes = new()
        };
        source.AddSlashCommand("find", (_, _, _, _) => Task.CompletedTask, command =>
        {
            command.IgnoreGroupNames = true; command.TreatNameAsRegex = true; command.MethodName = null;
            command.ContextTypes = source.ContextTypes;
            command.AddParameter(parameter =>
            {
                parameter.WithName("value").SetParameterType(typeof(string));
                parameter.DefaultValue = ""; parameter.MinValue = double.NaN; parameter.MaxValue = double.PositiveInfinity;
                parameter.MinLength = -1; parameter.MaxLength = 73; parameter.IsParameterArray = true;
            });
        });
        var graph = new FluxerInteractionGraph(sourceService, targetService, new()
        {
            Callback = _ => (_, _, _, _) => Task.CompletedTask, TypeConverter = _ => new TargetSlashConverter()
        });
        var target = source.ToFluxer(graph);
        Assert.True(target.DontAutoRegister);
        Assert.Null(target.Description);
        Assert.Equal("", target.SlashGroupName);
        Assert.True(target.IsNsfw);
        var command = target.SlashCommands.Single();
        Assert.Same(target, command.Module);
        Assert.True(command.IgnoreGroupNames);
        Assert.True(command.TreatNameAsRegex);
        Assert.Null(command.MethodName);
        Assert.Same(target.ContextTypes, command.ContextTypes);
        Assert.NotSame(source.ContextTypes, target.ContextTypes);
        source.ContextTypes.Add(Discord.InteractionContextType.Guild);
        Assert.Single(target.ContextTypes);
        Assert.Empty(target.IntegrationTypes);
        var parameter = command.Parameters.Single();
        Assert.Same(command, parameter.Command);
        Assert.True(double.IsNaN(parameter.MinValue.Value));
        Assert.Equal(double.PositiveInfinity, parameter.MaxValue);
        Assert.Equal(-1, parameter.MinLength);
        Assert.Equal(73, parameter.MaxLength);
        Assert.True(parameter.IsParameterArray);
        Assert.Equal("", parameter.DefaultValue);
        Assert.IsType<TargetSlashConverter>(parameter.TypeConverter);
    }

    [Fact]
    public async Task ComplexParameterMetadataKeepsInitializerAndFieldsWithStableGraphLookups()
    {
        using var sourceService = SourceService();
        using var targetService = TargetService();
        sourceService.AddTypeConverter<SourceComposite>(new SourceCompositeConverter());
        var source = await sourceService.CreateModuleAsync("root", null, module => module.AddSlashCommand("complex", (_, _, _, _) => Task.CompletedTask,
            command =>
            {
                var parameter = new DB.SlashCommandParameterBuilder(command, "composite", typeof(SourceComposite), _ => new SourceComposite());
                parameter.AddComplexParameterField(field => field.WithName("part").SetParameterType(typeof(string)));
                command.AddParameters(parameter);
            }));
        var initializers = 0;
        var graph = new FluxerInteractionGraph(sourceService, targetService, new()
        {
            Type = type => type == typeof(SourceComposite) ? typeof(TargetComposite) : type,
            Callback = _ => (_, _, _, _) => Task.CompletedTask, TypeConverter = _ => new TargetSlashConverter(),
            ComplexInitializer = _ => values => { initializers++; return new TargetComposite { Value = (string)values[0] }; }
        });
        var command = source.SlashCommands.Single().ToFluxer(graph);
        var parameter = command.Parameters.Single();
        Assert.True(parameter.IsComplexParameter);
        Assert.Same(typeof(TargetComposite), parameter.ParameterType);
        Assert.Same(command, parameter.ComplexParameterFields.Single().Command);
        Assert.Same(parameter.ComplexParameterFields.Single(), source.SlashCommands.Single().Parameters.Single().ComplexParameterFields.Single().ToFluxer(graph));
        Assert.Same(parameter.ComplexParameterFields.Single(), command.FlattenedParameters.Single());
        Assert.Equal(0, initializers);
    }

    [Fact]
    public void UnknownBuildersNullMappingsAndMissingParserBindingsFailWithoutRegistration()
    {
        using var sourceService = SourceService();
        using var targetService = TargetService();
        var source = new DB.ModuleBuilder(sourceService, "root");
        source.AddSlashCommand("find", (_, _, _, _) => Task.CompletedTask,
            (DB.SlashCommandBuilder command) => command.AddParameter(parameter => parameter.WithName("value").SetParameterType(typeof(string))));
        var graph = new FluxerInteractionGraph(sourceService, targetService);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(graph));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerInteractionGraph(sourceService, targetService, new() { Callback = _ => null })));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(new FluxerInteractionGraph(sourceService, targetService, new()
        { Callback = _ => (_, _, _, _) => Task.CompletedTask })));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerInteractionGraph(sourceService, targetService, new()
        { Callback = _ => (_, _, _, _) => Task.CompletedTask, TypeConverter = _ => null })));
        var targetModule = new FB.ModuleBuilder(targetService, "target");
        Assert.Throws<NotSupportedException>(() => Substitute.For<DB.ICommandBuilder>().ToFluxer(graph, targetModule));
        Assert.Throws<ArgumentNullException>(() => ((DB.ICommandBuilder)null).ToFluxer(graph, targetModule));
        Assert.Throws<NotSupportedException>(() => new DerivedModuleBuilder(sourceService).ToFluxer(graph));
        Assert.Empty(targetService.Modules);
    }

    [Fact]
    public async Task ServiceConversionUsesExplicitBindingsAndRegistersItsCopiedGraphOnce()
    {
        using var sourceService = SourceService();
        using var targetService = new F.InteractionService(new FluxerFramework.Rest.DiscordRestClient(), sourceService.ToFluxerConfiguration(new()));
        var source = await sourceService.CreateModuleAsync("root", null, module => module.AddSlashCommand("find", (_, _, _, _) => Task.CompletedTask, (DB.SlashCommandBuilder _) => { }));
        var calls = 0;
        var graph = new FluxerInteractionGraph(sourceService, targetService, new()
        {
            Callback = _ => (_, _, _, _) => Task.CompletedTask,
            Events = new(),
            BindService = (original, target) => { Assert.Same(sourceService, original); Assert.Same(targetService, target); calls++; }
        });
        Assert.Same(targetService, await sourceService.ToFluxer(graph));
        Assert.Same(targetService, await sourceService.ToFluxer(graph));
        Assert.Equal(1, calls);
        Assert.Same(source.ToFluxer(graph), targetService.Modules.Single());
        Assert.Same(source.SlashCommands.Single().ToFluxer(graph), targetService.SlashCommands.Single());
    }

    private static D.InteractionService SourceService() => new(new Discord.Rest.DiscordRestClient());
    private static F.InteractionService TargetService() => new(new FluxerFramework.Rest.DiscordRestClient(), new() { UseCompiledLambda = false });
    private sealed class SourceComposite;
    private sealed class SourceCompositeConverter : D.TypeConverter<SourceComposite>
    {
        public override Discord.ApplicationCommandOptionType GetDiscordType() => Discord.ApplicationCommandOptionType.String;
        public override Task<D.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IApplicationCommandInteractionDataOption option,
            IServiceProvider services) => throw new InvalidOperationException("The source composite converter must not execute.");
    }
    private sealed class TargetComposite { public string Value { get; set; } }
    private sealed class DerivedModuleBuilder(D.InteractionService service) : DB.ModuleBuilder(service, "derived");
    private sealed class TargetSlashConverter : F.TypeConverter<string>
    {
        public override FluxerFramework.ApplicationCommandOptionType GetDiscordType() => FluxerFramework.ApplicationCommandOptionType.String;
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IApplicationCommandInteractionDataOption option,
            IServiceProvider services) => Task.FromResult(F.TypeConverterResult.FromSuccess(option.Value));
    }
    private sealed class TargetReader : F.TypeReader<string>
    {
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, string option, IServiceProvider services)
            => Task.FromResult(F.TypeConverterResult.FromSuccess(option));
    }
}
