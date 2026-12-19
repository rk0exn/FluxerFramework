using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Tests;

public class InteropInteractionOperationBindingTests
{
    [Fact]
    public async Task SlashOperationBindingRunsTargetReadWriteAndOptionTypeWithoutInvokingSourceCode()
    {
        var source = new SourceSlashConverter();
        var context = Substitute.For<FluxerFramework.IInteractionContext>();
        var option = Substitute.For<FluxerFramework.IApplicationCommandInteractionDataOption>();
        option.Value.Returns("target data");
        var writes = 0;
        var binding = new FluxerSlashTypeConverterBinding
        {
            CanConvertTo = type => type == typeof(Guid), OptionType = (FluxerFramework.ApplicationCommandOptionType)73,
            Read = (actualContext, actualOption, _) =>
            {
                Assert.Same(context, actualContext); Assert.Same(option, actualOption);
                return Task.FromResult(F.TypeConverterResult.FromSuccess(actualOption.Value));
            },
            Write = (properties, _) => { properties.Description = "target writer"; writes++; }
        };
        var target = ((D.TypeConverter)source).ToFluxer(binding);
        Assert.True(target.CanConvertTo(typeof(Guid)));
        Assert.False(target.CanConvertTo(typeof(string)));
        Assert.Equal((FluxerFramework.ApplicationCommandOptionType)73, target.GetDiscordType());
        Assert.Equal("target data", (await target.ReadAsync(context, option, null)).Value);
        var properties = new FluxerFramework.ApplicationCommandOptionProperties();
        target.Write(properties, null);
        Assert.Equal("target writer", properties.Description);
        Assert.Equal(1, writes);
        var generic = source.ToFluxer<string, string>(binding);
        Assert.True(generic.CanConvertTo(typeof(string)));
        Assert.False(generic.CanConvertTo(typeof(Guid)));
        Assert.Equal("target data", (await generic.ReadAsync(context, option, null)).Value);
    }

    [Fact]
    public async Task ComponentReaderAndModalBindingsPreserveReadSerializeAndGenericWriteOperations()
    {
        var context = Substitute.For<FluxerFramework.IInteractionContext>();
        var data = Substitute.For<FluxerFramework.IComponentInteractionData>();
        var read = new FluxerInteractionReadBinding<FluxerFramework.IComponentInteractionData>
        {
            CanConvertTo = type => type == typeof(string),
            Read = (actual, actualData, _) =>
            {
                Assert.Same(context, actual); Assert.Same(data, actualData);
                return Task.FromResult(F.TypeConverterResult.FromSuccess("target"));
            }
        };
        var componentSource = new SourceComponentConverter();
        Assert.Equal("target", (await ((D.ComponentTypeConverter)componentSource).ToFluxer(read).ReadAsync(context, data, null)).Value);
        Assert.Equal("target", (await componentSource.ToFluxer<string, string>(read).ReadAsync(context, data, null)).Value);
        var readerSource = new SourceReader();
        var readerBinding = new FluxerInteractionTypeReaderBinding
        {
            CanConvertTo = type => type == typeof(string),
            Read = (_, option, _) => Task.FromResult(F.TypeConverterResult.FromSuccess(option + " read")),
            Serialize = (value, _) => Task.FromResult(value + " serialized")
        };
        var reader = ((D.TypeReader)readerSource).ToFluxer(readerBinding);
        Assert.Equal("data read", (await reader.ReadAsync(context, "data", null)).Value);
        Assert.Equal("data serialized", await reader.SerializeAsync("data", null));
        var genericReader = readerSource.ToFluxer<string, string>(readerBinding);
        Assert.True(genericReader.CanConvertTo(typeof(string)));
        Assert.Equal("data serialized", await genericReader.SerializeAsync("data", null));
        var writer = new TargetModalWriter();
        var modalBinding = new FluxerModalTypeConverterBinding
        {
            CanConvertTo = type => type == typeof(string), Read = read.Read, Writer = writer
        };
        var modalSource = new SourceModalConverter();
        var modal = ((D.ModalComponentTypeConverter)modalSource).ToFluxer(modalBinding);
        Assert.Equal("target", (await modal.ReadAsync(context, data, null)).Value);
        var text = new FluxerFramework.TextInputBuilder { CustomId = "input" };
        await modal.WriteAsync(text, null, null, "first");
        Assert.Equal("first", text.Value);
        await modalSource.ToFluxer<string, string>(modalBinding).WriteAsync(text, null, null, "second");
        Assert.Equal("second", text.Value);
        Assert.Equal(2, writer.Calls);
    }

    [Fact]
    public async Task AutocompleteBindingsKeepTargetServiceAndSeparateInterfaceExecutionFromFrameworkExecution()
    {
        using var service = new F.InteractionService(new FluxerFramework.Rest.DiscordRestClient(), new() { UseCompiledLambda = false });
        var source = new SourceAutocomplete();
        var interaction = Substitute.For<FluxerFramework.IAutocompleteInteraction>();
        var context = Substitute.For<FluxerFramework.IInteractionContext>();
        context.Interaction.Returns(interaction);
        var suggestions = F.AutocompletionResult.FromSuccess(new[] { new FluxerFramework.AutocompleteResult("target", "value") });
        var binding = new FluxerAutocompleteOperationBinding
        {
            Service = service,
            GenerateSuggestions = (actual, actualInteraction, _, _) =>
            {
                Assert.Same(context, actual); Assert.Same(interaction, actualInteraction);
                return Task.FromResult(suggestions);
            },
            LogString = _ => "target autocomplete"
        };
        var target = source.ToFluxer(binding);
        Assert.Same(service, target.InteractionService);
        Assert.Equal(suggestions, await target.GenerateSuggestionsAsync(context, interaction, null, null));
        Assert.True((await target.ExecuteAsync(context, interaction, null, null)).IsSuccess);
        var executionResult = F.ExecuteResult.FromError(F.InteractionCommandError.UnmetPrecondition, "target failure");
        var custom = ((D.IAutocompleteHandler)source).ToFluxer(new FluxerAutocompleteOperationBinding
        {
            Service = service, GenerateSuggestions = binding.GenerateSuggestions,
            Execute = (_, _, _, _) => Task.FromResult((F.IResult)executionResult)
        });
        Assert.Same(service, custom.InteractionService);
        Assert.Equal(executionResult, await custom.ExecuteAsync(context, interaction, null, null));
        Assert.Throws<NotSupportedException>(() => ((D.IAutocompleteHandler)source).ToFluxer(binding));
    }

    [Fact]
    public async Task InteractionModuleBindingsRebuildSixLifecycleMethodsAndExplicitCurrentContexts()
    {
        var source = new SourceModule();
        var sourceContext = Substitute.For<Discord.IInteractionContext>();
        ((D.IInteractionModuleBase)source).SetContext(sourceContext);
        var targetContext = Substitute.For<FluxerFramework.IInteractionContext>();
        var calls = new List<string>();
        var binding = new FluxerInteractionModuleBinding<FluxerFramework.IInteractionContext>
        {
            BeforeExecute = (context, _) => { Assert.Same(targetContext, context); calls.Add("before"); },
            BeforeExecuteAsync = (context, _) => { Assert.Same(targetContext, context); calls.Add("before async"); return Task.CompletedTask; },
            AfterExecute = (context, _) => { Assert.Same(targetContext, context); calls.Add("after"); },
            AfterExecuteAsync = (context, _) => { Assert.Same(targetContext, context); calls.Add("after async"); return Task.CompletedTask; },
            OnModuleBuilding = (context, _, _) => { Assert.Same(targetContext, context); calls.Add("build"); },
            Construct = (context, _, _) => { Assert.Same(targetContext, context); calls.Add("construct"); }
        };
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(binding));
        var target = source.ToFluxer(binding, original => { Assert.Same(sourceContext, original); return targetContext; });
        Assert.Same(targetContext, target.Context);
        target.BeforeExecute(null); await target.BeforeExecuteAsync(null); target.AfterExecute(null); await target.AfterExecuteAsync(null);
        target.Construct(null, null); target.OnModuleBuilding(null, null);
        Assert.Equal(new[] { "before", "before async", "after", "after async", "construct", "build" }, calls);
        Assert.Equal(0, source.Calls);
        var generic = ((D.InteractionModuleBase<Discord.IInteractionContext>)source).ToFluxer<Discord.IInteractionContext, FluxerFramework.IInteractionContext>(binding, _ => targetContext);
        Assert.Same(targetContext, generic.Context);
        Assert.IsAssignableFrom<F.IInteractionModuleBase>(((D.IInteractionModuleBase)source).ToFluxer(binding));
        using var sourceService = new D.InteractionService(new Discord.Rest.DiscordRestClient());
        using var targetService = new F.InteractionService(new FluxerFramework.Rest.DiscordRestClient());
        var rest = new SourceRestModule { InteractionService = sourceService };
        ((D.IInteractionModuleBase)rest).SetContext(sourceContext);
        Assert.Throws<NotSupportedException>(() => rest.ToFluxer<Discord.IInteractionContext, FluxerFramework.IInteractionContext>(binding));
        var mappedRest = rest.ToFluxer<Discord.IInteractionContext, FluxerFramework.IInteractionContext>(binding, targetService, _ => targetContext);
        Assert.Same(targetContext, mappedRest.Context);
        Assert.Same(targetService, mappedRest.InteractionService);
    }

    [Fact]
    public async Task ExplicitDelegateBindingsKeepTaskIdentityAndNeverExecuteSourceInitializers()
    {
        D.ExecuteCallback source = (_, _, _, _) => throw new InvalidOperationException("original must not run");
        var task = Task.FromResult((F.IResult)F.ExecuteResult.FromSuccess());
        var target = source.ToFluxer((context, values, provider, command) => task);
        Assert.Same(task, target(null, Array.Empty<object>(), null, null));
        Assert.True((await (Task<F.IResult>)target(null, Array.Empty<object>(), null, null)).IsSuccess);
        D.ComplexParameterInitializer complex = _ => throw new InvalidOperationException("original must not run");
        Assert.Equal("target value", complex.ToFluxer(args => "target " + args[0])(new object[] { "value" }));
        D.ModalInitializer modal = _ => throw new InvalidOperationException("original must not run");
        Assert.Equal("target", modal.ToFluxer(_ => new TargetModal())(Array.Empty<object>()).Title);
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer((_, _, _, _) => null)(null, Array.Empty<object>(), null, null));
    }

    private sealed class SourceSlashConverter : D.TypeConverter<string>
    {
        public override Discord.ApplicationCommandOptionType GetDiscordType() => throw new InvalidOperationException("original must not run");
        public override Task<D.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IApplicationCommandInteractionDataOption option,
            IServiceProvider services) => throw new InvalidOperationException("original must not run");
    }
    private sealed class SourceComponentConverter : D.ComponentTypeConverter<string>
    {
        public override Task<D.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IComponentInteractionData option,
            IServiceProvider services) => throw new InvalidOperationException("original must not run");
    }
    private sealed class SourceReader : D.TypeReader<string>
    {
        public override Task<D.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, string option, IServiceProvider services)
            => throw new InvalidOperationException("original must not run");
        public override Task<string> SerializeAsync(object value, IServiceProvider services) => throw new InvalidOperationException("original must not run");
    }
    private sealed class SourceModalConverter : D.ModalComponentTypeConverter<string>
    {
        public override Task<D.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IComponentInteractionData option, IServiceProvider services)
            => throw new InvalidOperationException("original must not run");
    }
    private sealed class TargetModalWriter : IFluxerModalConverterWriter
    {
        public int Calls;
        public Task WriteAsync<TBuilder>(TBuilder builder, FluxerFramework.IDiscordInteraction interaction, F.InputComponentInfo component, object value)
            where TBuilder : class, FluxerFramework.IInteractableComponentBuilder
        { Assert.IsType<FluxerFramework.TextInputBuilder>(builder).Value = (string)value; Calls++; return Task.CompletedTask; }
    }
    private sealed class SourceAutocomplete : D.AutocompleteHandler
    {
        public override Task<D.AutocompletionResult> GenerateSuggestionsAsync(Discord.IInteractionContext context, Discord.IAutocompleteInteraction interaction,
            D.IParameterInfo parameter, IServiceProvider services) => throw new InvalidOperationException("original must not run");
    }
    private sealed class SourceModule : D.InteractionModuleBase
    {
        public int Calls;
        public override void BeforeExecute(D.ICommandInfo command) { Calls++; }
    }
    private sealed class SourceRestModule : D.RestInteractionModuleBase<Discord.IInteractionContext>;
    private sealed class TargetModal : F.IModal { public string Title => "target"; }
}
