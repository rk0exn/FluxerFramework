using System;
using System.Linq;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using DC = Discord.Commands;
using FC = FluxerFramework.Commands;
using DI = Discord.Interactions;
using FI = FluxerFramework.Interactions;

namespace FluxerFramework.Tests;

public class InteropExecutionExceptionTests
{
    [Fact]
    public async Task CommandExceptionKeepsStoredMessageOriginalCauseStackAndMappedMetadata()
    {
        using var sourceService = new DC.CommandService();
        using var targetService = new FC.CommandService();
        var sourceModule = await sourceService.CreateModuleAsync("old", module => module.AddCommand("old-command",
            (_, _, _, _) => Task.CompletedTask, command => command.Name = "before"));
        var targetModule = await targetService.CreateModuleAsync("new", module => module.AddCommand("new-command",
            (_, _, _, _) => Task.CompletedTask, command => command.Name = "after"));
        var sourceCommand = sourceModule.Commands.Single();
        var targetCommand = targetModule.Commands.Single();
        var sourceContext = Substitute.For<DC.ICommandContext>();
        sourceContext.Guild.Returns((Discord.IGuild)null);
        var targetContext = Substitute.For<FC.ICommandContext>();
        var cause = new InvalidOperationException("cause");
        var source = new DC.CommandException(sourceCommand, sourceContext, cause)
        {
            Source = "plugin", HelpLink = "https://source.test/help"
        };
        var key = new object();
        var data = new object();
        source.Data.Add(key, data);
        source.Data.Add("nullable", null);
        try { throw source; } catch (DC.CommandException) { }

        var target = source.ToFluxer(command => { Assert.Same(sourceCommand, command); return targetCommand; },
            context => { Assert.Same(sourceContext, context); return targetContext; });
        Assert.Same(targetCommand, target.Command);
        Assert.Same(targetContext, target.Context);
        Assert.Equal(source.Message, target.Message);
        Assert.Contains("before", target.Message);
        Assert.DoesNotContain("after", target.Message);
        Assert.Same(source, target.InnerException);
        Assert.Same(cause, target.InnerException.InnerException);
        Assert.Equal("plugin", target.Source);
        Assert.Equal(source.HelpLink, target.HelpLink);
        Assert.Same(data, target.Data[key]);
        Assert.Null(target.Data["nullable"]);
        Assert.Contains(nameof(CommandExceptionKeepsStoredMessageOriginalCauseStackAndMappedMetadata), target.StackTrace);
        target.Data.Add("target only", 3);
        Assert.False(source.Data.Contains("target only"));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(_ => targetCommand));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => null, _ => targetContext));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => targetCommand, _ => null));
    }

    [Fact]
    public async Task InteractionExceptionMapsMetadataAndKeepsItsOriginalMessage()
    {
        using var sourceService = new DI.InteractionService(Substitute.For<Discord.Rest.IRestClientProvider>());
        using var targetService = new FI.InteractionService(Substitute.For<FluxerFramework.Rest.IRestClientProvider>());
        var sourceModule = await sourceService.CreateModuleAsync("old", null, module =>
            module.AddSlashCommand("before", (_, _, _, _) => Task.CompletedTask,
                (DI.Builders.SlashCommandBuilder builder) => builder.WithDescription("source")));
        var targetModule = await targetService.CreateModuleAsync("new", null, module =>
            module.AddSlashCommand("after", (_, _, _, _) => Task.CompletedTask,
                (FI.Builders.SlashCommandBuilder builder) => builder.WithDescription("target")));
        var command = sourceModule.SlashCommands.Single();
        var context = Substitute.For<Discord.IInteractionContext>();
        var targetCommand = targetModule.SlashCommands.Single();
        var targetContext = Substitute.For<FluxerFramework.IInteractionContext>();
        var source = new DI.InteractionException(command, context, new Exception("cause"));
        source.Data["value"] = 7;
        var target = source.ToFluxer(value => { Assert.Same(command, value); return targetCommand; },
            value => { Assert.Same(context, value); return targetContext; });
        Assert.Equal(source.Message, target.Message);
        Assert.NotEqual(new FI.InteractionException(targetCommand, targetContext, source).Message, target.Message);
        Assert.Same(targetCommand, target.CommandInfo);
        Assert.Same(targetContext, target.InteractionContext);
        Assert.Same(source, target.InnerException);
        Assert.Equal(7, target.Data["value"]);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(_ => targetCommand));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => null, _ => targetContext));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => targetCommand, _ => null));
    }

    [Fact]
    public void NullInteractionMetadataSkipsMappersAndDerivedExceptionsAreRejected()
    {
        var source = new DI.InteractionException(null, null, null);
        var target = source.ToFluxer(_ => throw new Exception(), _ => throw new Exception());
        Assert.Equal(source.Message, target.Message);
        Assert.Null(target.CommandInfo);
        Assert.Null(target.InteractionContext);
        Assert.Same(source, target.InnerException);
        Assert.Throws<NotSupportedException>(() => new DerivedInteractionException().ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((DI.InteractionException)null).ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((DC.CommandException)null).ToFluxer());
    }

    [Fact]
    public void CapturedMessageConstructorsAllowDetachedMetadataWithoutFormattingItAgain()
    {
        var source = new Exception("original");
        var command = new FC.CommandException(null, null, "cached command message", source);
        Assert.Equal("cached command message", command.Message);
        Assert.Same(source, command.InnerException);
        Assert.Null(command.Command);
        Assert.Null(command.Context);
        var interaction = new FI.InteractionException(null, null, "cached interaction message", source);
        Assert.Equal("cached interaction message", interaction.Message);
        Assert.Same(source, interaction.InnerException);
    }

    private sealed class DerivedInteractionException() : DI.InteractionException(null, null, null);
}
