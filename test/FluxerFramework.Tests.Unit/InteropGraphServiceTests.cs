using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using DC = Discord.Commands;
using DI = Discord.Interactions;
using FC = FluxerFramework.Commands;
using FI = FluxerFramework.Interactions;

namespace FluxerFramework.Tests;

public class InteropGraphServiceTests
{
    [Fact]
    public async Task CommandFactoryCopiesStoredConfigurationBuiltinReadersAndExplicitTargetEvents()
    {
        var config = new DC.CommandServiceConfig
        {
            CaseSensitiveCommands = true, SeparatorChar = '|', ThrowOnError = false, IgnoreExtraArgs = true,
            LogLevel = Discord.LogSeverity.Debug, QuotationMarkAliasMap = new() { ['「'] = '」' }
        };
        using var source = new DC.CommandService(config);
        var module = await source.CreateModuleAsync("Root", item => item.AddCommand("Echo", (_, _, _, _) => throw new InvalidOperationException("source callback must not run"), _ => { }));
        source.CommandExecuted += (_, _, _) => throw new InvalidOperationException("source event must not run");
        var snapshot = source.ToFluxerConfiguration();
        Assert.True(snapshot.CaseSensitiveCommands);
        Assert.Equal('|', snapshot.SeparatorChar);
        Assert.Equal(FluxerFramework.LogSeverity.Debug, snapshot.LogLevel);
        snapshot.QuotationMarkAliasMap.Clear();
        Assert.Single(source.ToFluxerConfiguration().QuotationMarkAliasMap);
        var events = 0;
        using var target = await source.ToFluxer(new FluxerCommandGraphMapping
        {
            Callback = _ => (_, _, _, _) => Task.CompletedTask,
            Events = new() { CommandExecuted = [(_, _, _) => { events++; return Task.CompletedTask; }] }
        });
        var command = target.Commands.Single();
        Assert.Equal(module.Commands.Single().Aliases, command.Aliases);
        var alias = command.Aliases.Single();
        Assert.True(target.Search(alias).IsSuccess);
        Assert.False(target.Search(alias.ToLowerInvariant()).IsSuccess);
        Assert.True((await command.ExecuteAsync(Substitute.For<FC.ICommandContext>(), Array.Empty<object>(), Array.Empty<object>(), null)).IsSuccess);
        Assert.Equal(1, events);
        Assert.NotNull(target.GetDefaultTypeReader(typeof(int?)));
        Assert.NotNull(target.GetDefaultTypeReader(typeof(TimeSpan)));
    }

    [Fact]
    public async Task InteractionFactoryCopiesFourParserRegistriesGenericReaderAndTargetConfiguration()
    {
        using var source = new DI.InteractionService(new Discord.Rest.DiscordRestClient(), new()
        {
            DefaultRunMode = DI.RunMode.Sync, UseCompiledLambda = false, AutoServiceScopes = false,
            ThrowOnError = false, EnableAutocompleteHandlers = false, ExitOnMissingModalField = true,
            LogLevel = Discord.LogSeverity.Verbose, InteractionCustomIdDelimiters = ['|'], WildCardExpression = "?"
        });
        var originalSlash = new SourceSlash();
        var originalComponent = new SourceComponent();
        var originalReader = new SourceReader();
        var originalModal = new SourceModalConverter();
        source.AddTypeConverter<SourcePayload>(originalSlash);
        source.AddComponentTypeConverter<SourcePayload>(originalComponent);
        source.AddTypeReader<SourcePayload>(originalReader);
        source.AddModalComponentTypeConverter<SourcePayload>(originalModal);
        source.AddGenericTypeReader<SourcePayload>(typeof(SourceGenericReader<>));
        await source.CreateModuleAsync("root", null, item => item.AddAutocompleteCommand("auto", (_, _, _, _) => throw new InvalidOperationException("source callback must not run"),
            command => { command.ParameterName = "value"; command.CommandName = "find"; }));
        source.AutocompleteCommandExecuted += (_, _, _) => throw new InvalidOperationException("source event must not run");
        var targetEvents = 0;
        var slash = new TargetSlash();
        var component = new TargetComponent();
        var reader = new TargetReader();
        var modal = new TargetModalConverter();
        using var targetClient = new FluxerFramework.Rest.DiscordRestClient();
        using var target = await source.ToFluxer(targetClient, new FluxerInteractionGraphMapping
        {
            Type = type => type == typeof(SourcePayload) ? typeof(TargetPayload) : type,
            Callback = _ => (_, _, _, _) => Task.CompletedTask,
            RegisteredTypeConverter = (type, value) => { Assert.Same(typeof(SourcePayload), type); Assert.Same(originalSlash, value); return slash; },
            RegisteredComponentTypeConverter = (_, value) => { Assert.Same(originalComponent, value); return component; },
            RegisteredTypeReader = (_, value) => { Assert.Same(originalReader, value); return reader; },
            RegisteredModalTypeConverter = (_, value) => { Assert.Same(originalModal, value); return modal; },
            GenericTypeReader = type => { Assert.Same(typeof(SourceGenericReader<>), type); return typeof(TargetGenericReader<>); },
            Events = new() { AutocompleteCommandExecuted = [(_, _, _) => { targetEvents++; return Task.CompletedTask; }] }
        });
        Assert.Same(targetClient, target.RestClient);
        Assert.Same(slash, target.GetTypeConverter(typeof(TargetPayload)));
        Assert.Same(component, target.GetComponentTypeConverter(typeof(TargetPayload)));
        Assert.Same(reader, target.GetTypeReader(typeof(TargetPayload)));
        Assert.Same(modal, target.GetModalComponentTypeConverter(typeof(TargetPayload)));
        Assert.NotNull(target.GetTypeConverter(typeof(TimeSpan)));
        Assert.True(target.TryRemoveGenericModalComponentTypeConverter(typeof(Nullable<>), out var nullableModal));
        Assert.Equal("FluxerFramework.Interactions.NullableModalComponentConverter`1", nullableModal.FullName);
        Assert.True(target.TryRemoveGenericTypeReader<TargetPayload>(out var generic));
        Assert.Same(typeof(TargetGenericReader<>), generic);
        Assert.True((await slash.ReadAsync(null, null, null)).IsSuccess);
        var context = Substitute.For<FluxerFramework.IInteractionContext>();
        var interaction = Substitute.For<FluxerFramework.IAutocompleteInteraction>();
        context.Interaction.Returns(interaction);
        interaction.IsDMInteraction.Returns(true);
        Assert.True((await target.Modules.Single().AutocompleteCommands.Single().ExecuteAsync(context, null)).IsSuccess);
        Assert.Equal(1, targetEvents);
        var snapshot = source.ToFluxerConfiguration(new());
        Assert.Equal(FI.RunMode.Sync, snapshot.DefaultRunMode);
        Assert.False(snapshot.AutoServiceScopes);
        Assert.False(snapshot.EnableAutocompleteHandlers);
        Assert.True(snapshot.ExitOnMissingModalField);
        Assert.Equal(new[] { '|' }, snapshot.InteractionCustomIdDelimiters);
        Assert.Equal("?", snapshot.WildCardExpression);
        Assert.Equal(FluxerFramework.LogSeverity.Verbose, snapshot.LogLevel);
    }

    [Fact]
    public async Task InteractionServiceCopiesTheActualStaticModalCacheAndReusesItForCommandMetadata()
    {
        using var source = new DI.InteractionService(new Discord.Rest.DiscordRestClient(), new() { UseCompiledLambda = false });
        var originalBuilder = new Discord.Interactions.Builders.ModalBuilder(typeof(SourceForm), _ => new SourceForm(), source) { Title = "form" };
        originalBuilder.AddTextInputComponent(item => item.CustomId = "value");
        var original = SourceModalInfoAccessors.Build(originalBuilder);
        GraphServiceTestAccessors.SourceModalCache(null)[typeof(SourceForm)] = original;
        try
        {
            var module = await source.CreateModuleAsync("root", null, item => item.AddModalCommand("form", (_, _, _, _) => Task.CompletedTask,
                command => command.AddParameter(parameter => parameter.WithName("modal").SetParameterType(typeof(SourceForm)))));
            var targetConfig = source.ToFluxerConfiguration(new());
            using var target = new FI.InteractionService(new FluxerFramework.Rest.DiscordRestClient(), targetConfig);
            var graph = new FluxerInteractionGraph(source, target, new()
            {
                Type = type => type == typeof(SourceForm) ? typeof(TargetForm) : type,
                Callback = _ => (_, _, _, _) => Task.CompletedTask,
                ModalMetadata = new() { Type = _ => typeof(TargetForm), Initializer = _ => _ => new TargetForm() },
                Events = new()
            });
            await source.ToFluxer(graph);
            var copied = original.ToFluxer(graph.Modals);
            Assert.Same(copied, module.ModalCommands.Single().Parameters.Single().ToFluxer(graph).Modal);
            Assert.Same(copied, target.Modals.Single(item => item.Type == typeof(TargetForm)));
        }
        finally
        {
            GraphServiceTestAccessors.SourceModalCache(null).TryRemove(typeof(SourceForm), out _);
            GraphServiceTestAccessors.TargetModalCache(null).TryRemove(typeof(TargetForm), out _);
        }
    }

    [Fact]
    public async Task ServiceConversionRequiresEventSelectionAndRejectsMismatchedTargetConfiguration()
    {
        using var source = new DC.CommandService(new() { SeparatorChar = '|' });
        using var target = new FC.CommandService();
        await Assert.ThrowsAsync<NotSupportedException>(() => source.ToFluxer(new FluxerCommandGraph(source, target, new() { BindService = (_, _) => { } })));
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(new FluxerCommandGraph(source, target, new() { Events = new() })));
        Assert.Empty(target.Modules);
    }

    public class SourcePayload;
    public class TargetPayload;
    public sealed class SourceForm : DI.IModal { public string Title => "source"; }
    public sealed class TargetForm : FI.IModal { public string Title => "target"; }
    private sealed class SourceSlash : DI.TypeConverter<SourcePayload>
    {
        public override Discord.ApplicationCommandOptionType GetDiscordType() => Discord.ApplicationCommandOptionType.String;
        public override Task<DI.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IApplicationCommandInteractionDataOption option, IServiceProvider services) => throw new InvalidOperationException("source parser must not run");
    }
    private sealed class SourceComponent : DI.ComponentTypeConverter<SourcePayload>
    { public override Task<DI.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IComponentInteractionData option, IServiceProvider services) => throw new InvalidOperationException("source parser must not run"); }
    private sealed class SourceReader : DI.TypeReader<SourcePayload>
    { public override Task<DI.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, string option, IServiceProvider services) => throw new InvalidOperationException("source parser must not run"); }
    private sealed class SourceModalConverter : DI.ModalComponentTypeConverter<SourcePayload>
    { public override Task<DI.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IComponentInteractionData option, IServiceProvider services) => throw new InvalidOperationException("source parser must not run"); }
    private sealed class TargetSlash : FI.TypeConverter<TargetPayload>
    {
        public override FluxerFramework.ApplicationCommandOptionType GetDiscordType() => FluxerFramework.ApplicationCommandOptionType.String;
        public override Task<FI.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IApplicationCommandInteractionDataOption option, IServiceProvider services) => Task.FromResult(FI.TypeConverterResult.FromSuccess(new TargetPayload()));
    }
    private sealed class TargetComponent : FI.ComponentTypeConverter<TargetPayload>
    { public override Task<FI.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services) => Task.FromResult(FI.TypeConverterResult.FromSuccess(new TargetPayload())); }
    private sealed class TargetReader : FI.TypeReader<TargetPayload>
    { public override Task<FI.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, string option, IServiceProvider services) => Task.FromResult(FI.TypeConverterResult.FromSuccess(new TargetPayload())); }
    private sealed class TargetModalConverter : FI.ModalComponentTypeConverter<TargetPayload>
    { public override Task<FI.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services) => Task.FromResult(FI.TypeConverterResult.FromSuccess(new TargetPayload())); }
    public sealed class SourceGenericReader<T> : DI.TypeReader<T> where T : SourcePayload
    { public override Task<DI.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, string option, IServiceProvider services) => throw new InvalidOperationException("source parser must not run"); }
    public sealed class TargetGenericReader<T> : FI.TypeReader<T> where T : TargetPayload
    { public override Task<FI.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, string option, IServiceProvider services) => Task.FromResult(FI.TypeConverterResult.FromSuccess(null)); }
}

internal static class GraphServiceTestAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_modalInfos")]
    internal static extern ref ConcurrentDictionary<Type, DI.ModalInfo> SourceModalCache([UnsafeAccessorType("Discord.Interactions.ModalUtils, Discord.Net.Interactions")] object value);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_modalInfos")]
    internal static extern ref ConcurrentDictionary<Type, FI.ModalInfo> TargetModalCache([UnsafeAccessorType("FluxerFramework.Interactions.ModalUtils, FluxerFramework.Interactions")] object value);
}
