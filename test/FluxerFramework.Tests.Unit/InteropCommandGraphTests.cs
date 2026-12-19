using System;
using System.Linq;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using D = Discord.Commands;
using DB = Discord.Commands.Builders;
using F = FluxerFramework.Commands;
using FB = FluxerFramework.Commands.Builders;

namespace FluxerFramework.Tests;

public class InteropCommandGraphTests
{
    [Fact]
    public async Task MetadataGraphKeepsExpandedAliasesExactlyOnceAndResolvesStableParentCommandParameterIdentities()
    {
        using var sourceService = new D.CommandService(new() { SeparatorChar = '/', CaseSensitiveCommands = true });
        using var targetService = new F.CommandService(new() { SeparatorChar = '/', CaseSensitiveCommands = true });
        var sourceCalls = 0;
        var targetCalls = 0;
        var source = await sourceService.CreateModuleAsync("Root", module =>
        {
            module.Name = "root name"; module.Group = "group"; module.Summary = ""; module.Remarks = null;
            module.AddAliases("Alt");
            module.AddPrecondition(new D.RequireContextAttribute(D.ContextType.Guild) { Group = "root group" });
            module.AddModule("Child", child =>
            {
                child.Name = "child name";
                child.AddCommand("Echo", (_, _, _, _) => { sourceCalls++; return Task.CompletedTask; }, command =>
                {
                    command.Name = "command name"; command.Summary = ""; command.Remarks = "remarks";
                    command.Priority = -17; command.IgnoreExtraArgs = true;
                    command.AddAliases("Other");
                    command.AddParameter<int>("number", parameter =>
                    {
                        parameter.IsOptional = true; parameter.DefaultValue = 19; parameter.Summary = "parameter summary";
                    });
                });
            });
        });
        var targetContext = Substitute.For<F.ICommandContext>();
        var reader = new TargetReader();
        var graph = new FluxerCommandGraph(sourceService, targetService, new()
        {
            Reader = _ => reader,
            Callback = _ => (context, args, _, command) =>
            {
                targetCalls++;
                Assert.Same(targetContext, context);
                Assert.Equal(17, args.Single());
                Assert.Equal("command name", command.Name);
                return Task.CompletedTask;
            }
        });
        var originalCommand = source.Submodules.Single().Commands.Single();
        var targetCommand = originalCommand.ToFluxer(graph);
        var targetRoot = source.ToFluxer(graph);
        var targetChild = source.Submodules.Single().ToFluxer(graph);
        Assert.Same(targetRoot, targetChild.Parent);
        Assert.Same(targetChild, targetCommand.Module);
        Assert.Same(targetCommand, targetChild.Commands.Single());
        Assert.Same(targetCommand.Parameters.Single(), originalCommand.Parameters.Single().ToFluxer(graph));
        Assert.Same(targetCommand, originalCommand.ToFluxer(graph));
        Assert.Equal(source.Aliases, targetRoot.Aliases);
        Assert.Equal(source.Submodules.Single().Aliases, targetChild.Aliases);
        Assert.Equal(originalCommand.Aliases, targetCommand.Aliases);
        Assert.Equal(source.Submodules.Single().Preconditions.Count, targetChild.Preconditions.Count);
        Assert.Equal("root group", targetChild.Preconditions.Single().Group);
        Assert.Equal(-17, targetCommand.Priority);
        Assert.True(targetCommand.IgnoreExtraArgs);
        Assert.Equal("", targetCommand.Summary);
        Assert.Equal("remarks", targetCommand.Remarks);
        var parameter = targetCommand.Parameters.Single();
        Assert.True(parameter.IsOptional);
        Assert.Equal("parameter summary", parameter.Summary);
        Assert.Equal(19, parameter.DefaultValue);
        Assert.Same(targetCommand, parameter.Command);
        Assert.Equal(23, (await parameter.ParseAsync(targetContext, "23")).Values.Single().Value);
        var result = await targetCommand.ExecuteAsync(targetContext, new object[] { 17 }, Array.Empty<object>(), null);
        Assert.True(result.IsSuccess);
        Assert.Equal(0, sourceCalls);
        Assert.Equal(1, targetCalls);
        await graph.RegisterAsync(source);
        await graph.RegisterAsync(source);
        Assert.Equal(2, targetService.Modules.Count());
        Assert.True(targetService.Search(originalCommand.Aliases.First()).IsSuccess);
        Assert.Same(targetCommand, targetService.Search(originalCommand.Aliases.First()).Commands.First().Command);
    }

    [Fact]
    public async Task BuilderCopiesRetainRawAliasesNullMetadataCollectionsAndExplicitTargetParsingBehavior()
    {
        using var sourceService = new D.CommandService();
        using var targetService = new F.CommandService();
        DB.ModuleBuilder source = null;
        await sourceService.CreateModuleAsync("root", module =>
        {
            source = module;
            module.Group = "group";
            module.AddAttributes(new D.SummaryAttribute("source attribute"));
            module.AddCommand("cmd", (_, _, _, _) => Task.CompletedTask, command =>
            {
                command.RunMode = D.RunMode.Async;
                command.PrimaryAlias = "edited primary";
                command.AddAliases("", "alias");
                command.AddParameter<string>("value", parameter =>
                {
                    parameter.Summary = null;
                    parameter.DefaultValue = null;
                    parameter.IsRemainder = true;
                    parameter.AddPrecondition(new D.DoHierarchyCheckAttribute { NotAGuildErrorMessage = "" });
                });
            });
        });
        var graph = new FluxerCommandGraph(sourceService, targetService, new()
        {
            Callback = _ => (_, _, _, _) => Task.CompletedTask,
            Reader = _ => new TargetReader(), Attribute = attribute => ((D.SummaryAttribute)attribute).ToFluxer()
        });
        var target = source.ToFluxer(graph);
        Assert.Same(targetService, target.Service);
        Assert.Null(target.Parent);
        Assert.Equal(source.Aliases, target.Aliases);
        Assert.Equal("group", target.Group);
        Assert.NotSame(source.Attributes.First(), target.Attributes.First());
        var command = target.Commands.Single();
        Assert.Same(target, command.Module);
        Assert.Equal("edited primary", command.PrimaryAlias);
        Assert.Equal(source.Commands.Single().Aliases, command.Aliases);
        Assert.Equal(F.RunMode.Async, command.RunMode);
        var parameter = command.Parameters.Single();
        Assert.Same(command, parameter.Command);
        Assert.True(parameter.IsRemainder);
        Assert.Null(parameter.DefaultValue);
        Assert.Null(parameter.Summary);
        Assert.Equal("", Assert.IsType<F.DoHierarchyCheckAttribute>(parameter.Preconditions.Single()).NotAGuildErrorMessage);
        source.AddAliases("later");
        Assert.DoesNotContain("later", target.Aliases);
        Assert.Empty(targetService.Modules);
    }

    [Fact]
    public async Task IncompleteMappingsFailWithoutPublishingPartialMetadataOrRegisteringModules()
    {
        using var source = new D.CommandService();
        using var target = new F.CommandService();
        var module = await source.CreateModuleAsync("root", builder => builder.AddCommand("cmd", (_, _, _, _) => Task.CompletedTask,
            command => command.AddParameter<int>("value", _ => { })));
        Assert.Throws<NotSupportedException>(() => module.ToFluxer(new FluxerCommandGraph(source, target)));
        Assert.Empty(target.Modules);
        Assert.Throws<FluxerMappingException>(() => module.ToFluxer(new FluxerCommandGraph(source, target, new()
        {
            Callback = _ => null
        })));
        Assert.Throws<NotSupportedException>(() => module.ToFluxer(new FluxerCommandGraph(source, target, new()
        {
            Callback = _ => (_, _, _, _) => Task.CompletedTask
        })));
        Assert.Throws<FluxerMappingException>(() => module.ToFluxer(new FluxerCommandGraph(source, target, new()
        {
            Callback = _ => (_, _, _, _) => Task.CompletedTask, Reader = _ => null
        })));
        using var other = new D.CommandService();
        Assert.Throws<FluxerMappingException>(() => module.ToFluxer(new FluxerCommandGraph(other, target)));
        Assert.Throws<ArgumentNullException>(() => ((D.CommandInfo)null).ToFluxer(new FluxerCommandGraph(source, target)));
    }

    [Fact]
    public async Task ServiceCopyRegistersActualGraphsAndRebindsReaderRegistriesUsingInputTypes()
    {
        using var source = new D.CommandService();
        using var target = new F.CommandService();
        var module = await source.CreateModuleAsync("root", builder => builder.AddCommand("cmd", (_, _, _, _) => Task.CompletedTask, _ => { }));
        var bound = 0;
        var registeredTypes = new System.Collections.Generic.HashSet<Type>();
        var graph = new FluxerCommandGraph(source, target, new()
        {
            Type = type => type,
            Events = new(),
            Callback = _ => (_, _, _, _) => Task.CompletedTask,
            BindService = (original, mapped) => { Assert.Same(source, original); Assert.Same(target, mapped); bound++; },
            RegisteredReader = (type, _) => { registeredTypes.Add(type); return new TargetReader(); }
        });
        Assert.Same(target, await source.ToFluxer(graph));
        Assert.Same(target, await source.ToFluxer(graph));
        Assert.Equal(1, bound);
        Assert.Contains(typeof(string), registeredTypes);
        Assert.Contains(typeof(int), registeredTypes);
        Assert.Same(module.ToFluxer(graph), target.Modules.Single());
        Assert.True(target.Search("root cmd").IsSuccess);
        Assert.True((await targetServiceCommand().ExecuteAsync(Substitute.For<F.ICommandContext>(),
            Array.Empty<object>(), Array.Empty<object>(), null)).IsSuccess);
        F.CommandInfo targetServiceCommand() => target.Search("root cmd").Commands.Single().Command;
    }

    [Fact]
    public async Task ExplicitReaderBindingUsesOnlyTargetContextsAndStatelessEntityReaderTypesRemainClosed()
    {
        D.TypeReader original = new SourceReader();
        var context = Substitute.For<F.ICommandContext>();
        var mapped = original.ToFluxer((actual, input, _) =>
        {
            Assert.Same(context, actual);
            return Task.FromResult(F.TypeReaderResult.FromSuccess(input + " target"));
        });
        Assert.Equal("value target", (await mapped.ReadAsync(context, "value", null)).Values.Single().Value);
        Assert.IsType<F.ChannelTypeReader<FluxerFramework.ITextChannel>>(new D.ChannelTypeReader<Discord.ITextChannel>().ToFluxer<Discord.ITextChannel, FluxerFramework.ITextChannel>());
        Assert.IsType<F.UserTypeReader<FluxerFramework.IUser>>(new D.UserTypeReader<Discord.IUser>().ToFluxer<Discord.IUser, FluxerFramework.IUser>());
        Assert.IsType<F.RoleTypeReader<FluxerFramework.IRole>>(new D.RoleTypeReader<Discord.IRole>().ToFluxer<Discord.IRole, FluxerFramework.IRole>());
        Assert.IsType<F.MessageTypeReader<FluxerFramework.IMessage>>(new D.MessageTypeReader<Discord.IMessage>().ToFluxer<Discord.IMessage, FluxerFramework.IMessage>());
    }

    [Fact]
    public async Task ModuleBindingsRetainExplicitTargetContextsAndRunOnlyReboundLifecycleCallbacks()
    {
        var source = new SourceModule();
        var originalContext = Substitute.For<D.ICommandContext>();
        ((D.IModuleBase)source).SetContext(originalContext);
        var context = Substitute.For<F.ICommandContext>();
        var calls = new System.Collections.Generic.List<string>();
        var binding = new FluxerCommandModuleBinding<F.ICommandContext>
        {
            BeforeExecute = (actual, _) => { Assert.Same(context, actual); calls.Add("before"); },
            BeforeExecuteAsync = (actual, _) => { Assert.Same(context, actual); calls.Add("before async"); return Task.CompletedTask; },
            AfterExecute = (actual, _) => { Assert.Same(context, actual); calls.Add("after"); },
            AfterExecuteAsync = (actual, _) => { Assert.Same(context, actual); calls.Add("after async"); return Task.CompletedTask; },
            OnModuleBuilding = (actual, _, _) => { Assert.Same(context, actual); calls.Add("build"); }
        };
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(binding));
        var target = source.ToFluxer(binding, original => { Assert.Same(originalContext, original); return context; });
        Assert.Same(context, target.Context);
        var lifecycle = (F.IModuleBase)target;
        lifecycle.BeforeExecute(null); await lifecycle.BeforeExecuteAsync(null);
        lifecycle.AfterExecute(null); await lifecycle.AfterExecuteAsync(null); lifecycle.OnModuleBuilding(null, null);
        Assert.Equal(new[] { "before", "before async", "after", "after async", "build" }, calls);
        Assert.Equal(0, source.Calls);
        var generic = ((D.ModuleBase<D.ICommandContext>)source).ToFluxer<D.ICommandContext, F.ICommandContext>(binding, _ => context);
        Assert.Same(context, generic.Context);
        Assert.IsAssignableFrom<F.IModuleBase>(((D.IModuleBase)source).ToFluxer(binding));
    }

    private sealed class SourceModule : D.ModuleBase
    {
        public int Calls;
        protected override void BeforeExecute(D.CommandInfo command) { Calls++; }
        protected override Task AfterExecuteAsync(D.CommandInfo command) { Calls++; return Task.CompletedTask; }
    }

    private sealed class SourceReader : D.TypeReader
    {
        public override Task<D.TypeReaderResult> ReadAsync(D.ICommandContext context, string input, IServiceProvider services)
            => throw new InvalidOperationException("The original parser must not run.");
    }
    private sealed class TargetReader : F.TypeReader
    {
        public override Task<F.TypeReaderResult> ReadAsync(F.ICommandContext context, string input, IServiceProvider services)
            => Task.FromResult(F.TypeReaderResult.FromSuccess(int.Parse(input)));
    }
}
