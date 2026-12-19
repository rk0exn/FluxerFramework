using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using DC = Discord.Commands;
using FC = FluxerFramework.Commands;
using DI = Discord.Interactions;
using FI = FluxerFramework.Interactions;

namespace FluxerFramework.Tests;

public class InteropResultConversionTests
{
    [Fact]
    public void ExecuteResultsKeepExceptionReferencesAndPreviouslyStoredReasons()
    {
        var exception = new MutableMessageException("original");
        var command = DC.ExecuteResult.FromError(exception);
        var interaction = DI.ExecuteResult.FromError(exception);
        exception.CurrentMessage = "changed after creation";

        var convertedCommand = Assert.IsType<FC.ExecuteResult>(((DC.IResult)command).ToFluxer());
        var convertedInteraction = Assert.IsType<FI.ExecuteResult>(((DI.IResult)interaction).ToFluxer());
        Assert.Same(exception, convertedCommand.Exception);
        Assert.Same(exception, convertedInteraction.Exception);
        Assert.Equal("original", convertedCommand.ErrorReason);
        Assert.Equal("original", convertedInteraction.ErrorReason);
        Assert.Equal(FC.CommandError.Exception, convertedCommand.Error);
        Assert.Equal(FI.InteractionCommandError.Exception, convertedInteraction.Error);
        Assert.False(convertedCommand.IsSuccess);
        Assert.False(convertedInteraction.IsSuccess);
    }

    [Fact]
    public void CommandDefaultsPreserveNullCollectionsAndConcreteResultKinds()
    {
        var execute = Assert.IsType<FC.ExecuteResult>(((DC.IResult)default(DC.ExecuteResult)).ToFluxer());
        var reader = Assert.IsType<FC.TypeReaderResult>(((DC.IResult)default(DC.TypeReaderResult)).ToFluxer());
        var parse = Assert.IsType<FC.ParseResult>(((DC.IResult)default(DC.ParseResult)).ToFluxer());
        var search = Assert.IsType<FC.SearchResult>(((DC.IResult)default(DC.SearchResult)).ToFluxer());

        Assert.Null(execute.Exception);
        Assert.Null(reader.Values);
        Assert.Null(parse.ArgValues);
        Assert.Null(parse.ParamValues);
        Assert.Null(parse.ErrorParameter);
        Assert.Null(search.Text);
        Assert.Null(search.Commands);
        foreach (FC.IResult result in new FC.IResult[] { execute, reader, parse, search })
        {
            Assert.Null(result.Error);
            Assert.Null(result.ErrorReason);
            Assert.True(result.IsSuccess);
        }
        var match = default(DC.CommandMatch).ToFluxer();
        Assert.Null(match.Command);
        Assert.Null(match.Alias);
        Assert.Null(default(DC.TypeReaderValue).ToFluxer().Value);
    }

    [Fact]
    public void InteractionDefaultsPreserveNullCollectionsAndConcreteResultKinds()
    {
        var execute = Assert.IsType<FI.ExecuteResult>(((DI.IResult)default(DI.ExecuteResult)).ToFluxer());
        var parse = Assert.IsType<FI.ParseResult>(((DI.IResult)default(DI.ParseResult)).ToFluxer());
        var converter = Assert.IsType<FI.TypeConverterResult>(((DI.IResult)default(DI.TypeConverterResult)).ToFluxer());
        var autocomplete = Assert.IsType<FI.AutocompletionResult>(((DI.IResult)default(DI.AutocompletionResult)).ToFluxer());
        var search = Assert.IsType<FI.SearchResult<FI.ICommandInfo>>(
            ((DI.IResult)default(DI.SearchResult<DI.ICommandInfo>)).ToFluxer());

        Assert.Null(execute.Exception);
        Assert.Null(parse.Args);
        Assert.Null(converter.Value);
        Assert.Null(autocomplete.Suggestions);
        Assert.Null(search.Text);
        Assert.Null(search.Command);
        Assert.Null(search.RegexCaptureGroups);
        foreach (FI.IResult result in new FI.IResult[] { execute, parse, converter, autocomplete, search })
        {
            Assert.Null(result.Error);
            Assert.Null(result.ErrorReason);
            Assert.True(result.IsSuccess);
        }
    }

    [Fact]
    public void ReaderSnapshotsCopyValuesAndKeepScoresWithoutSelectingOnlyTheBestMatch()
    {
        var payload = new List<int> { 1 };
        var values = new List<DC.TypeReaderValue>
        {
            new(payload, -0.0f), new("winner", 0.875f), new(null, float.NaN)
        };
        var source = DC.TypeReaderResult.FromSuccess(values);
        var calls = 0;
        var target = source.ToFluxer(new FluxerCommandResultMapping
        {
            Value = value =>
            {
                calls++;
                return value is List<int> items ? items.ToArray() : value;
            }
        });
        payload[0] = 9;
        values.Clear();

        Assert.Equal(2, calls);
        var copied = target.Values.ToArray();
        Assert.Equal(3, copied.Length);
        Assert.Equal(new[] { 1 }, Assert.IsType<int[]>(copied[0].Value));
        Assert.Equal(BitConverter.SingleToInt32Bits(-0.0f), BitConverter.SingleToInt32Bits(copied[0].Score));
        Assert.Equal(0.875f, copied[1].Score);
        Assert.True(float.IsNaN(copied[2].Score));
        Assert.Null(copied[2].Value);
        Assert.Equal(3, target.Values.Count);
    }

    [Fact]
    public void ReaderAndSearchDistinguishEmptyCollectionsFromAbsentCollections()
    {
        var emptyReader = DC.TypeReaderResult.FromSuccess(Array.Empty<DC.TypeReaderValue>()).ToFluxer();
        var emptySearch = DC.SearchResult.FromSuccess("", Array.Empty<DC.CommandMatch>()).ToFluxer();
        Assert.NotNull(emptyReader.Values);
        Assert.Empty(emptyReader.Values);
        Assert.NotNull(emptySearch.Commands);
        Assert.Empty(emptySearch.Commands);
        Assert.Equal("", emptySearch.Text);
        Assert.Null(DC.TypeReaderResult.FromError(DC.CommandError.ParseFailed, "").ToFluxer().Values);
        Assert.Null(DC.SearchResult.FromError(DC.CommandError.UnknownCommand, "").ToFluxer().Commands);
    }

    [Fact]
    public async Task DenseCommandParseErrorsKeepPayloadsNullableErrorAndMappedParameter()
    {
        var (sourceCommand, targetCommand) = await CreateCommandsAsync();
        var sourceValue = new List<int> { 7 };
        var sourceReaderValues = new List<DC.TypeReaderValue> { new(sourceValue, 0.25f), new("other", 0.75f) };
        var args = new[] { NewCommandReader(sourceReaderValues, DC.CommandError.MultipleMatches, "reader reason") };
        var parameters = new[] { DC.TypeReaderResult.FromSuccess(new DC.TypeReaderValue(null, -1f)) };
        var source = NewCommandParse(args, parameters, null, "stored success reason", sourceCommand.Parameters[0]);
        var mapping = new FluxerCommandResultMapping
        {
            Parameter = parameter =>
            {
                Assert.Same(sourceCommand.Parameters[0], parameter);
                return targetCommand.Parameters[0];
            },
            Value = value => value is List<int> list ? list.ToArray() : value
        };

        var target = source.ToFluxer(mapping);
        args[0] = default;
        parameters[0] = default;
        sourceReaderValues.Clear();
        sourceValue[0] = 99;

        Assert.True(target.IsSuccess);
        Assert.Null(target.Error);
        Assert.Equal("stored success reason", target.ErrorReason);
        Assert.Same(targetCommand.Parameters[0], target.ErrorParameter);
        Assert.Equal(FC.CommandError.MultipleMatches, target.ArgValues[0].Error);
        Assert.Equal("reader reason", target.ArgValues[0].ErrorReason);
        Assert.Equal(2, target.ArgValues[0].Values.Count);
        Assert.Equal(new[] { 7 }, Assert.IsType<int[]>(target.ArgValues[0].Values.First().Value));
        Assert.Equal(0.25f, target.ArgValues[0].Values.First().Score);
        Assert.Equal(-1f, target.ParamValues[0].Values.Single().Score);
        Assert.Null(target.ParamValues[0].Values.Single().Value);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
    }

    [Fact]
    public void ParseMultipleMatchErrorsAreNotRecomputedOrDiscarded()
    {
        var args = new[] { DC.TypeReaderResult.FromSuccess(new[]
        {
            new DC.TypeReaderValue("first", 0.8f), new DC.TypeReaderValue("second", 0.2f)
        }) };
        var source = DC.ParseResult.FromSuccess(args, Array.Empty<DC.TypeReaderResult>());
        var target = source.ToFluxer();
        Assert.Equal(FC.CommandError.MultipleMatches, target.Error);
        Assert.Equal(source.ErrorReason, target.ErrorReason);
        Assert.Equal(2, target.ArgValues.Single().Values.Count);
        Assert.Empty(target.ParamValues);
    }

    [Fact]
    public async Task CommandSearchAndMatchUseExplicitServiceMetadataAndIndependentSnapshots()
    {
        var (sourceCommand, targetCommand) = await CreateCommandsAsync();
        var sourceMatches = new List<DC.CommandMatch> { new(sourceCommand, "exact alias") };
        var search = DC.SearchResult.FromSuccess("exact alias input", sourceMatches);
        var mapping = new FluxerCommandResultMapping { Command = source =>
        {
            Assert.Same(sourceCommand, source);
            return targetCommand;
        } };
        Assert.Throws<NotSupportedException>(() => search.ToFluxer());
        var targetSearch = Assert.IsType<FC.SearchResult>(((DC.IResult)search).ToFluxer(mapping));
        sourceMatches.Clear();
        Assert.Equal("exact alias input", targetSearch.Text);
        Assert.Same(targetCommand, targetSearch.Commands.Single().Command);
        Assert.Equal("exact alias", targetSearch.Commands.Single().Alias);

        var pipeline = DC.ParseResult.FromError(DC.CommandError.ParseFailed, "pipeline reason");
        var match = NewCommandMatch(new DC.CommandMatch(sourceCommand, "selected alias"), pipeline,
            DC.CommandError.BadArgCount, "outer stored reason");
        var targetMatch = Assert.IsType<FC.MatchResult>(((DC.IResult)match).ToFluxer(mapping));
        Assert.Same(targetCommand, targetMatch.Match.Value.Command);
        Assert.Equal("selected alias", targetMatch.Match.Value.Alias);
        Assert.Equal(FC.CommandError.BadArgCount, targetMatch.Error);
        Assert.Equal("outer stored reason", targetMatch.ErrorReason);
        Assert.Equal("pipeline reason", Assert.IsType<FC.ParseResult>(targetMatch.Pipeline).ErrorReason);
    }

    [Fact]
    public void CommandGroupsRetainGroupKindThroughBaseAndInterfaceDispatch()
    {
        var child = DC.PreconditionResult.FromError("child reason");
        var sourceChildren = new List<DC.PreconditionResult> { child, null, child };
        DC.PreconditionResult source = DC.PreconditionGroupResult.FromError("group reason", sourceChildren);
        var target = Assert.IsType<FC.PreconditionGroupResult>(source.ToFluxer());
        var throughInterface = Assert.IsType<FC.PreconditionGroupResult>(((DC.IResult)source).ToFluxer());
        sourceChildren.Clear();

        Assert.Equal(3, target.PreconditionResults.Count);
        Assert.Equal(3, throughInterface.PreconditionResults.Count);
        Assert.Equal("group reason", target.ErrorReason);
        Assert.Equal(FC.CommandError.UnmetPrecondition, target.Error);
        Assert.Null(target.PreconditionResults.ElementAt(1));
        Assert.Equal("child reason", target.PreconditionResults.First().ErrorReason);
        Assert.Empty(DC.PreconditionGroupResult.FromSuccess().ToFluxer().PreconditionResults);
    }

    [Fact]
    public void CommandGroupsRejectCyclesInsteadOfRecursingForever()
    {
        var children = new List<DC.PreconditionResult>();
        var source = DC.PreconditionGroupResult.FromError("cycle", children);
        children.Add(source);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer());
        Assert.Throws<FluxerMappingException>(() => ((DC.IResult)source).ToFluxer());

        children.Clear();
        var outerChildren = new List<DC.PreconditionResult> { source };
        var outer = DC.PreconditionGroupResult.FromError("outer", outerChildren);
        children.Add(outer);
        Assert.Throws<FluxerMappingException>(() => ((DC.PreconditionResult)outer).ToFluxer());
    }

    [Fact]
    public void DerivedCommandPreconditionsAndRuntimeResultsRequireExplicitCustomMappings()
    {
        DC.PreconditionResult source = new SourceCommandPrecondition(12);
        var target = new TargetCommandPrecondition(12);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var mapping = new FluxerCommandResultMapping { CustomResult = result =>
        {
            Assert.Same(source, result);
            return target;
        } };
        Assert.Same(target, source.ToFluxer(mapping));
        Assert.Equal(12, ((TargetCommandPrecondition)source.ToFluxer(mapping)).Token);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(
            new FluxerCommandResultMapping { CustomResult = _ => FC.ExecuteResult.FromSuccess() }));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(
            new FluxerCommandResultMapping { CustomResult = _ => null }));

        DC.RuntimeResult runtime = new SourceCommandRuntime(31);
        var mappedRuntime = new TargetCommandRuntime(31);
        Assert.Throws<NotSupportedException>(() => ((DC.IResult)runtime).ToFluxer());
        Assert.Same(mappedRuntime, runtime.ToFluxer(
            new FluxerCommandResultMapping { CustomResult = _ => mappedRuntime }));
        Assert.Equal(31, mappedRuntime.Token);
        Assert.Throws<FluxerMappingException>(() => runtime.ToFluxer(
            new FluxerCommandResultMapping { CustomResult = _ => target }));
    }

    [Fact]
    public void ResultValuesOnlyCopyKnownImmutableBclValuesByDefault()
    {
        var immutable = new object[] { "text", 1, 1.5m, Guid.NewGuid(), DateTimeOffset.UtcNow,
            TimeSpan.FromTicks(3), new Version(1, 2), new Uri("https://example.com/") };
        foreach (var value in immutable)
            Assert.Same(value, DC.TypeReaderResult.FromSuccess(value).ToFluxer().Values.Single().Value);

        foreach (var value in new object[] { new List<int>(), new object(), Discord.ChannelType.Text, LocalEnum.Value })
        {
            Assert.Throws<NotSupportedException>(() => DC.TypeReaderResult.FromSuccess(value).ToFluxer());
            Assert.Throws<NotSupportedException>(() => DI.TypeConverterResult.FromSuccess(value).ToFluxer());
        }
        var mapped = DC.TypeReaderResult.FromSuccess(Discord.ChannelType.Text)
            .ToFluxer(new FluxerCommandResultMapping { Value = _ => FluxerFramework.ChannelType.Text });
        Assert.Equal(FluxerFramework.ChannelType.Text, mapped.Values.Single().Value);
    }

    [Fact]
    public async Task NonNullResultPayloadAndMetadataMappersCannotReturnNull()
    {
        Assert.Throws<FluxerMappingException>(() => DC.TypeReaderResult.FromSuccess("value")
            .ToFluxer(new FluxerCommandResultMapping { Value = _ => null }));
        Assert.Throws<FluxerMappingException>(() => DI.TypeConverterResult.FromSuccess("value")
            .ToFluxer(new FluxerInteractionResultMapping { Value = _ => null }));

        var (sourceCommand, _) = await CreateCommandsAsync();
        Assert.Throws<InvalidOperationException>(() => new DC.CommandMatch(sourceCommand, "alias")
            .ToFluxer(new FluxerCommandResultMapping { Command = _ => null }));
        var sourceParse = DC.ParseResult.FromError(DC.CommandError.ParseFailed, "reason", sourceCommand.Parameters[0]);
        Assert.Throws<InvalidOperationException>(() => sourceParse
            .ToFluxer(new FluxerCommandResultMapping { Parameter = _ => null }));
    }

    [Fact]
    public void InteractionParseCopiesArgsAndMapsOnlyNonNullApplicationValues()
    {
        var mutable = new List<int> { 5 };
        var args = new object[] { "literal", mutable, null, 10 };
        var source = NewInteractionParse(args, DI.InteractionCommandError.ParseFailed, "stored parse reason");
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var calls = 0;
        var target = Assert.IsType<FI.ParseResult>(((DI.IResult)source).ToFluxer(
            new FluxerInteractionResultMapping { Value = value =>
            {
                calls++;
                return value is List<int> items ? items.ToArray() : value;
            } }));
        args[0] = "mutated";
        mutable[0] = 9;
        Assert.Equal(3, calls);
        Assert.Equal("literal", target.Args[0]);
        Assert.Equal(new[] { 5 }, Assert.IsType<int[]>(target.Args[1]));
        Assert.Null(target.Args[2]);
        Assert.Equal(10, target.Args[3]);
        Assert.Equal(FI.InteractionCommandError.ParseFailed, target.Error);
        Assert.Equal("stored parse reason", target.ErrorReason);
        Assert.Empty(DI.ParseResult.FromSuccess(Array.Empty<object>()).ToFluxer().Args);
    }

    [Fact]
    public void InteractionTypeConvertersKeepValueEvenWhenAnErrorIsAlsoStored()
    {
        var source = NewInteractionConverter("partial", DI.InteractionCommandError.ConvertFailed, "stored reason");
        var target = Assert.IsType<FI.TypeConverterResult>(((DI.IResult)source).ToFluxer());
        Assert.Equal("partial", target.Value);
        Assert.Equal(FI.InteractionCommandError.ConvertFailed, target.Error);
        Assert.Equal("stored reason", target.ErrorReason);
        var successful = NewInteractionConverter(null, null, "successful explanation").ToFluxer(
            new FluxerInteractionResultMapping { Value = _ => throw new InvalidOperationException("must not map null") });
        Assert.Null(successful.Value);
        Assert.True(successful.IsSuccess);
        Assert.Equal("successful explanation", successful.ErrorReason);
    }

    [Fact]
    public void AutocompletionCopiesMutableSuggestionsAndPreservesNullVersusEmpty()
    {
        var suggestion = new Discord.AutocompleteResult("before", 42);
        var source = NewInteractionAutocomplete(new[] { suggestion, null, new Discord.AutocompleteResult() },
            DI.InteractionCommandError.Unsuccessful, "stored autocomplete reason");
        var target = Assert.IsType<FI.AutocompletionResult>(((DI.IResult)source).ToFluxer());
        suggestion.Name = "after";
        suggestion.Value = 99;
        var copied = target.Suggestions.ToArray();
        Assert.Equal(3, copied.Length);
        Assert.NotSame(suggestion, copied[0]);
        Assert.Equal("before", copied[0].Name);
        Assert.Equal(42, copied[0].Value);
        Assert.Null(copied[1]);
        Assert.Null(copied[2].Name);
        Assert.Null(copied[2].Value);
        Assert.Equal(FI.InteractionCommandError.Unsuccessful, target.Error);
        Assert.Equal("stored autocomplete reason", target.ErrorReason);
        Assert.Null(DI.AutocompletionResult.FromSuccess().ToFluxer().Suggestions);
        Assert.Empty(DI.AutocompletionResult.FromSuccess(Array.Empty<Discord.AutocompleteResult>()).ToFluxer().Suggestions);

        var mapped = DI.AutocompletionResult.FromSuccess(new[] { new Discord.AutocompleteResult("number", 2) })
            .ToFluxer(new FluxerInteractionResultMapping { Value = value => (int)value + 10 });
        Assert.Equal(12, mapped.Suggestions.Single().Value);
    }

    [Fact]
    public void InteractionGroupsKeepNestedKindNullEntriesAndAbsentVersusEmptyChildren()
    {
        var nested = DI.PreconditionGroupResult.FromError("nested", new[] { DI.PreconditionResult.FromError("leaf") });
        DI.PreconditionResult source = DI.PreconditionGroupResult.FromError("outer", new DI.PreconditionResult[] { nested, null });
        var target = Assert.IsType<FI.PreconditionGroupResult>(source.ToFluxer());
        var throughInterface = Assert.IsType<FI.PreconditionGroupResult>(((DI.IResult)source).ToFluxer());
        Assert.Equal(2, throughInterface.Results.Count);
        Assert.Equal("outer", target.ErrorReason);
        Assert.Equal("nested", Assert.IsType<FI.PreconditionGroupResult>(target.Results.First()).ErrorReason);
        Assert.Null(target.Results.Last());
        Assert.Null(DI.PreconditionGroupResult.FromSuccess().ToFluxer().Results);
        Assert.Empty(DI.PreconditionGroupResult.FromError("", Array.Empty<DI.PreconditionResult>()).ToFluxer().Results);
    }

    [Fact]
    public void DerivedInteractionPreconditionsAndRuntimeResultsRequireCustomMappings()
    {
        DI.PreconditionResult source = new SourceInteractionPrecondition(27);
        var target = new TargetInteractionPrecondition(27);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Same(target, source.ToFluxer(new FluxerInteractionResultMapping { CustomResult = _ => target }));
        Assert.Equal(27, target.Token);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(
            new FluxerInteractionResultMapping { CustomResult = _ => FI.ExecuteResult.FromSuccess() }));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(
            new FluxerInteractionResultMapping { CustomResult = _ => null }));

        DI.RuntimeResult runtime = new SourceInteractionRuntime(44);
        var targetRuntime = new TargetInteractionRuntime(44);
        Assert.Throws<NotSupportedException>(() => ((DI.IResult)runtime).ToFluxer());
        Assert.Same(targetRuntime, runtime.ToFluxer(new FluxerInteractionResultMapping { CustomResult = _ => targetRuntime }));
        Assert.Equal(44, targetRuntime.Token);
        Assert.Throws<FluxerMappingException>(() => runtime.ToFluxer(
            new FluxerInteractionResultMapping { CustomResult = _ => target }));
    }

    [Fact]
    public void UnknownResultImplementationsDoNotSilentlyLoseApplicationState()
    {
        DC.IResult command = new SourceUnknownCommandResult();
        DI.IResult interaction = new SourceUnknownInteractionResult();
        Assert.Throws<NotSupportedException>(() => command.ToFluxer());
        Assert.Throws<NotSupportedException>(() => interaction.ToFluxer());
        var commandTarget = FC.ExecuteResult.FromError(FC.CommandError.Unsuccessful, "mapped custom");
        var interactionTarget = FI.ExecuteResult.FromError(FI.InteractionCommandError.Unsuccessful, "mapped custom");
        Assert.Equal("mapped custom", command.ToFluxer(new FluxerCommandResultMapping { CustomResult = result =>
        {
            Assert.Same(command, result);
            return commandTarget;
        } }).ErrorReason);
        Assert.Equal("mapped custom", interaction.ToFluxer(new FluxerInteractionResultMapping { CustomResult = result =>
        {
            Assert.Same(interaction, result);
            return interactionTarget;
        } }).ErrorReason);
    }

    [Fact]
    public async Task TypedInteractionSearchMapsMetadataAndCopiesCaptureGroups()
    {
        var (sourceCommand, targetCommand) = await CreateInteractionCommandsAsync();
        var captures = new[] { "first", null, "" };
        var source = NewInteractionSearch<DI.SlashCommandInfo>.Create("input", sourceCommand, captures,
            DI.InteractionCommandError.UnknownCommand, "stored search reason");
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var mapping = new FluxerInteractionResultMapping { Command = sourceInfo =>
        {
            Assert.Same(sourceCommand, sourceInfo);
            return targetCommand;
        } };
        var target = source.ToFluxer(mapping);
        var throughInterface = Assert.IsType<FI.SearchResult<FI.SlashCommandInfo>>(((DI.IResult)source).ToFluxer(mapping));
        captures[0] = "mutated";
        Assert.Same(targetCommand, target.Command);
        Assert.Same(targetCommand, throughInterface.Command);
        Assert.Equal("input", target.Text);
        Assert.Equal(new[] { "first", null, "" }, target.RegexCaptureGroups);
        Assert.NotSame(captures, target.RegexCaptureGroups);
        Assert.Equal(FI.InteractionCommandError.UnknownCommand, target.Error);
        Assert.Equal("stored search reason", target.ErrorReason);

        var typed = source.ToFluxer<DI.SlashCommandInfo, FI.ICommandInfo>(_ => targetCommand);
        Assert.Same(targetCommand, typed.Command);
        Assert.Equal("stored search reason", typed.ErrorReason);
    }

    [Fact]
    public async Task InteractionSearchRejectsMissingNullAndWrongMetadataMappings()
    {
        var (sourceCommand, _) = await CreateInteractionCommandsAsync();
        var source = DI.SearchResult<DI.SlashCommandInfo>.FromSuccess("input", sourceCommand);
        Assert.Throws<NotSupportedException>(() => ((DI.IResult)source).ToFluxer());
        Assert.Throws<InvalidOperationException>(() => source.ToFluxer(
            new FluxerInteractionResultMapping { Command = _ => null }));
        var wrongKind = Substitute.For<FI.ICommandInfo>();
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(
            new FluxerInteractionResultMapping { Command = _ => wrongKind }));
        Assert.Throws<InvalidOperationException>(() => source.ToFluxer<DI.SlashCommandInfo, FI.ICommandInfo>(_ => null));
        var error = DI.SearchResult<DI.SlashCommandInfo>.FromError("kept input", DI.InteractionCommandError.UnknownCommand, "");
        var targetError = Assert.IsType<FI.SearchResult<FI.SlashCommandInfo>>(((DI.IResult)error).ToFluxer());
        Assert.Equal("kept input", targetError.Text);
        Assert.Equal("", targetError.ErrorReason);
        Assert.Null(targetError.Command);
        Assert.Null(targetError.RegexCaptureGroups);
        var emptyCaptures = DI.SearchResult<DI.SlashCommandInfo>.FromSuccess("input", null, Array.Empty<string>()).ToFluxer();
        Assert.Empty(emptyCaptures.RegexCaptureGroups);
    }

    [Fact]
    public void CustomSearchMetadataUsesTypedMappingOrExplicitInterfaceResultMapping()
    {
        var sourceCommand = Substitute.For<ICustomDiscordCommand>();
        var targetCommand = Substitute.For<FI.ICommandInfo>();
        var source = DI.SearchResult<ICustomDiscordCommand>.FromSuccess("custom", sourceCommand, new[] { "capture" });
        var typed = source.ToFluxer<ICustomDiscordCommand, FI.ICommandInfo>(sourceInfo =>
        {
            Assert.Same(sourceCommand, sourceInfo);
            return targetCommand;
        });
        Assert.Same(targetCommand, typed.Command);
        Assert.Equal("capture", typed.RegexCaptureGroups.Single());
        Assert.Throws<NotSupportedException>(() => ((DI.IResult)source).ToFluxer(
            new FluxerInteractionResultMapping { Command = _ => targetCommand }));
        var mapped = Assert.IsType<FI.SearchResult<FI.ICommandInfo>>(((DI.IResult)source).ToFluxer(
            new FluxerInteractionResultMapping { CustomResult = _ => typed }));
        Assert.Same(targetCommand, mapped.Command);
    }

    [Fact]
    public void AllStandardInteractionSearchKindsDispatchWithoutErasingTheirGenericArgument()
    {
        Assert.IsType<FI.SearchResult<FI.ICommandInfo>>(((DI.IResult)default(DI.SearchResult<DI.ICommandInfo>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.SlashCommandInfo>>(((DI.IResult)default(DI.SearchResult<DI.SlashCommandInfo>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.ComponentCommandInfo>>(((DI.IResult)default(DI.SearchResult<DI.ComponentCommandInfo>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.ModalCommandInfo>>(((DI.IResult)default(DI.SearchResult<DI.ModalCommandInfo>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.ContextCommandInfo>>(((DI.IResult)default(DI.SearchResult<DI.ContextCommandInfo>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.UserCommandInfo>>(((DI.IResult)default(DI.SearchResult<DI.UserCommandInfo>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.MessageCommandInfo>>(((DI.IResult)default(DI.SearchResult<DI.MessageCommandInfo>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.AutocompleteCommandInfo>>(((DI.IResult)default(DI.SearchResult<DI.AutocompleteCommandInfo>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.CommandInfo<FI.IParameterInfo>>>(
            ((DI.IResult)default(DI.SearchResult<DI.CommandInfo<DI.IParameterInfo>>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.CommandInfo<FI.CommandParameterInfo>>>(
            ((DI.IResult)default(DI.SearchResult<DI.CommandInfo<DI.CommandParameterInfo>>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.CommandInfo<FI.SlashCommandParameterInfo>>>(
            ((DI.IResult)default(DI.SearchResult<DI.CommandInfo<DI.SlashCommandParameterInfo>>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.CommandInfo<FI.ComponentCommandParameterInfo>>>(
            ((DI.IResult)default(DI.SearchResult<DI.CommandInfo<DI.ComponentCommandParameterInfo>>)).ToFluxer());
        Assert.IsType<FI.SearchResult<FI.CommandInfo<FI.ModalCommandParameterInfo>>>(
            ((DI.IResult)default(DI.SearchResult<DI.CommandInfo<DI.ModalCommandParameterInfo>>)).ToFluxer());
    }

    [Fact]
    public void ResultEnumConversionsPreserveUnknownErrorCodesAndNonErrorReasons()
    {
        var command = DC.PreconditionResult.FromError(DC.ExecuteResult.FromError((DC.CommandError)12345, null)).ToFluxer();
        var interaction = DI.PreconditionResult.FromError(DI.ExecuteResult.FromError((DI.InteractionCommandError)23456, "")).ToFluxer();
        Assert.Equal((FC.CommandError)12345, command.Error);
        Assert.Null(command.ErrorReason);
        Assert.False(command.IsSuccess);
        Assert.Equal((FI.InteractionCommandError)23456, interaction.Error);
        Assert.Equal("", interaction.ErrorReason);
        Assert.False(interaction.IsSuccess);
        Assert.Equal(FC.CommandError.BadArgCount, DC.CommandError.BadArgCount.ToFluxer());
        Assert.Equal(FI.InteractionCommandError.ConvertFailed, DI.InteractionCommandError.ConvertFailed.ToFluxer());
    }

    private static async Task<(DC.CommandInfo Source, FC.CommandInfo Target)> CreateCommandsAsync()
    {
        using var source = new DC.CommandService();
        using var target = new FC.CommandService();
        var sourceModule = await source.CreateModuleAsync("source", module => module.AddCommand("work",
            (_, _, _, _) => Task.CompletedTask, command => command.AddParameter<string>("value", _ => { })));
        var targetModule = await target.CreateModuleAsync("target", module => module.AddCommand("work",
            (_, _, _, _) => Task.CompletedTask, command => command.AddParameter<string>("value", _ => { })));
        return (sourceModule.Commands.Single(), targetModule.Commands.Single());
    }

    private static async Task<(DI.SlashCommandInfo Source, FI.SlashCommandInfo Target)> CreateInteractionCommandsAsync()
    {
        using var source = new DI.InteractionService(Substitute.For<Discord.Rest.IRestClientProvider>());
        using var target = new FI.InteractionService(Substitute.For<FluxerFramework.Rest.IRestClientProvider>());
        var sourceModule = await source.CreateModuleAsync("source", null, module =>
            module.AddSlashCommand("work", (_, _, _, _) => Task.CompletedTask,
                (DI.Builders.SlashCommandBuilder command) => command.WithDescription("description")));
        var targetModule = await target.CreateModuleAsync("target", null, module =>
            module.AddSlashCommand("work", (_, _, _, _) => Task.CompletedTask,
                (FI.Builders.SlashCommandBuilder command) => command.WithDescription("description")));
        return (sourceModule.SlashCommands.Single(), targetModule.SlashCommands.Single());
    }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DC.TypeReaderResult NewCommandReader(IReadOnlyCollection<DC.TypeReaderValue> values, DC.CommandError? error, string reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DC.ParseResult NewCommandParse(IReadOnlyList<DC.TypeReaderResult> args, IReadOnlyList<DC.TypeReaderResult> parameters,
        DC.CommandError? error, string reason, DC.ParameterInfo errorParameter);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DC.MatchResult NewCommandMatch(DC.CommandMatch? match, DC.IResult pipeline, DC.CommandError? error, string reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DI.ParseResult NewInteractionParse(object[] args, DI.InteractionCommandError? error, string reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DI.TypeConverterResult NewInteractionConverter(object value, DI.InteractionCommandError? error, string reason);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DI.AutocompletionResult NewInteractionAutocomplete(IEnumerable<Discord.AutocompleteResult> suggestions,
        DI.InteractionCommandError? error, string reason);

    private static class NewInteractionSearch<T> where T : class, DI.ICommandInfo
    {
        [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
        internal static extern DI.SearchResult<T> Create(string text, T command, string[] captureGroups,
            DI.InteractionCommandError? error, string reason);
    }

    private sealed class MutableMessageException(string message) : Exception
    {
        public string CurrentMessage { get; set; } = message;
        public override string Message => CurrentMessage;
    }

    private sealed class SourceCommandPrecondition(int token) : DC.PreconditionResult(null, "custom success")
    {
        public int Token { get; } = token;
    }

    private sealed class TargetCommandPrecondition(int token) : FC.PreconditionResult(null, "custom success")
    {
        public int Token { get; } = token;
    }

    private sealed class SourceCommandRuntime(int token) : DC.RuntimeResult(null, "runtime success")
    {
        public int Token { get; } = token;
    }

    private sealed class TargetCommandRuntime(int token) : FC.RuntimeResult(null, "runtime success")
    {
        public int Token { get; } = token;
    }

    private sealed class SourceInteractionPrecondition(int token) : DI.PreconditionResult(null, "custom success")
    {
        public int Token { get; } = token;
    }

    private sealed class TargetInteractionPrecondition(int token) : FI.PreconditionResult(null, "custom success")
    {
        public int Token { get; } = token;
    }

    private sealed class SourceInteractionRuntime(int token) : DI.RuntimeResult(null, "runtime success")
    {
        public int Token { get; } = token;
    }

    private sealed class TargetInteractionRuntime(int token) : FI.RuntimeResult(null, "runtime success")
    {
        public int Token { get; } = token;
    }

    private sealed class SourceUnknownCommandResult : DC.IResult
    {
        public DC.CommandError? Error => null;
        public string ErrorReason => "application state";
        public bool IsSuccess => true;
    }

    private sealed class SourceUnknownInteractionResult : DI.IResult
    {
        public DI.InteractionCommandError? Error => null;
        public string ErrorReason => "application state";
        public bool IsSuccess => true;
    }

    public interface ICustomDiscordCommand : DI.ICommandInfo { }
    private enum LocalEnum { Value }
}

