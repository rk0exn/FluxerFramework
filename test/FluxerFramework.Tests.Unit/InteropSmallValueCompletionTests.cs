#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using DS = Discord.WebSocket;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Tests;

public class InteropSmallValueCompletionTests
{
    [Fact]
    public void PresenceRetainsActivitiesAndNullCollectionStatesWithoutAliasing()
    {
        var source = SourcePresence();
        var clients = new[] { Discord.ClientType.Desktop, Discord.ClientType.Mobile };
        var activities = new Discord.IActivity[] { new Discord.Game("reading"), null! };
        SourceStatus(source) = Discord.UserStatus.DoNotDisturb;
        SourceClients(source) = clients;
        SourceActivities(source) = activities;
        var result = Assert.IsType<FS.SocketPresence>(((Discord.IPresence)source).ToFluxer());
        Assert.Equal(FluxerFramework.UserStatus.DoNotDisturb, result.Status);
        Assert.Equal("reading", result.Activities.First().Name);
        Assert.Null(result.Activities.Last());
        clients[0] = Discord.ClientType.Web;
        activities[0] = new Discord.Game("changed");
        Assert.Equal(FluxerFramework.ClientType.Desktop, result.ActiveClients.First());
        Assert.Equal("reading", result.Activities.First().Name);

        var blank = SourcePresence().ToFluxer();
        Assert.Null(blank.ActiveClients);
        Assert.Null(blank.Activities);
        Assert.Throws<NotSupportedException>(() => ((Discord.IPresence)new UnknownPresence()).ToFluxer());
    }

    [Fact]
    public void RestReactionCopiesEveryCountAndColorAndPreservesNull()
    {
        var colors = new[] { new Discord.Color(0x112233u), new Discord.Color(0x445566u) };
        var source = SourceRestReaction(new Discord.Emoji("x"), 7, true, 2, 5, colors, true);
        var result = Assert.IsType<FluxerFramework.Rest.RestReaction>(((Discord.IReaction)source).ToFluxer());
        Assert.Equal(7, result.Count);
        Assert.Equal(2, result.BurstCount);
        Assert.Equal(5, result.NormalCount);
        Assert.True(result.Me);
        Assert.True(result.MeBurst);
        colors[0] = new Discord.Color(0u);
        Assert.Equal(0x112233u, result.BurstColors.First().RawValue);
        var blank = SourceRestReaction(null!, 0, false, 0, 0, null!, false).ToFluxer();
        Assert.Null(blank.Emote);
        Assert.Null(blank.BurstColors);
    }

    [Fact]
    public void SocketReactionPreservesOptionalStatesAndRejectsMismatchedReferences()
    {
        var sourceChannel = Substitute.For<DS.ISocketMessageChannel>();
        sourceChannel.Id.Returns(10UL);
        var targetChannel = Substitute.For<FS.ISocketMessageChannel>();
        targetChannel.Id.Returns(110UL);
        var source = SourceSocketReaction(sourceChannel, 20, default, 30, new Discord.Optional<Discord.IUser>(null!),
            new Discord.Emoji("x"), true, new[] { new Discord.Color(0x123456u) }, (Discord.ReactionType)1);
        var result = source.ToFluxer(_ => targetChannel, id => id + 100, id => id + 100,
            _ => throw new InvalidOperationException(), _ => throw new InvalidOperationException());
        Assert.False(result.Message.IsSpecified);
        Assert.True(result.User.IsSpecified);
        Assert.Null(result.User.Value);
        Assert.Equal(120UL, result.MessageId);
        Assert.Equal(130UL, result.UserId);
        Assert.Same(targetChannel, result.Channel);
        Assert.True(result.IsBurst);
        Assert.Equal((FluxerFramework.ReactionType)1, result.ReactionType);

        var sourceMessage = SourceSocketMessage(null!, 20, sourceChannel, null!, Discord.MessageSource.User);
        var targetMessage = new FS.SocketUserMessage(null!, 121, targetChannel, null!, FluxerFramework.MessageSource.User);
        var withMessage = SourceSocketReaction(sourceChannel, 20, sourceMessage, 30, default, null!, false, null!, default);
        Assert.Throws<FluxerMappingException>(() => withMessage.ToFluxer(_ => targetChannel, id => id + 100, id => id + 100,
            _ => targetMessage, _ => throw new InvalidOperationException()));
        Assert.Throws<NotSupportedException>(() => ((Discord.IReaction)source).ToFluxer());
    }

    [Fact]
    public async Task CapabilityInterfacesResolveTheWholeDestinationEntity()
    {
        using var sourceClient = new Discord.Rest.DiscordRestClient();
        using var client = new FluxerFramework.Rest.DiscordRestClient(new() { DisplayInitialLog = false });
        var source = SourceRestUser(sourceClient, 10);
        var target = new FluxerFramework.Rest.RestUser(client, 110);
        var ids = new FluxerIdMap(new Dictionary<ulong, ulong> { [10] = 110 }, new Dictionary<ulong, ulong>(),
            new Dictionary<ulong, ulong>(), new Dictionary<(ulong, ulong), ulong>());
        var context = new FluxerEntityConversionContext(client, ids, knownEntities: new[] { target });
        Assert.Same(target, await ((Discord.IEntity<ulong>)source).ToFluxer(context));
        Assert.Same(target, await ((Discord.ISnowflakeEntity)source).ToFluxer(context));
        Assert.Same(target, await ((Discord.IMentionable)source).ToFluxer(context));
        Assert.Same(target, await ((Discord.IUpdateable)source).ToFluxer(context));
        Assert.Same(target, await ((Discord.IPresence)source).ToFluxer(context));
        Assert.Throws<NotSupportedException>(() => ((Discord.IPresence)source).ToFluxer());
        var unknown = Substitute.For<Discord.IEntity<ulong>>();
        await Assert.ThrowsAsync<NotSupportedException>(() => unknown.ToFluxer(context));
    }

    [Fact]
    public async Task SocketReactionContextUsesMappedDestinationObjectsAndCapabilities()
    {
        using var sourceClient = new DS.DiscordSocketClient();
        using var targetClient = new FS.DiscordSocketClient(new() { DisplayInitialLog = false });
        var sourceUser = SourceSocketUser(sourceClient, 30);
        var targetUser = new FS.SocketUnknownUser(targetClient, 130);
        var sourceChannel = SourceSocketDm(sourceClient, 10, sourceUser);
        var targetChannel = new FS.SocketDMChannel(targetClient, 110, targetUser);
        var sourceMessage = SourceSocketMessage(sourceClient, 20, sourceChannel, sourceUser, Discord.MessageSource.User);
        var targetMessage = new FS.SocketUserMessage(targetClient, 120, targetChannel, targetUser, FluxerFramework.MessageSource.User);
        var source = SourceSocketReaction(sourceChannel, 20, sourceMessage, 30, new Discord.Optional<Discord.IUser>(sourceUser),
            new Discord.Emoji("x"), false, Array.Empty<Discord.Color>(), default);
        var ids = new FluxerIdMap(new Dictionary<ulong, ulong> { [30] = 130 }, new Dictionary<ulong, ulong>(),
            new Dictionary<ulong, ulong> { [10] = 110 }, new Dictionary<(ulong, ulong), ulong> { [(10, 20)] = 120 });
        var context = new FluxerEntityConversionContext(targetClient, ids,
            knownEntities: new object[] { targetChannel, targetUser, targetMessage });
        var result = await source.ToFluxer(context);
        Assert.Same(targetChannel, result.Channel);
        Assert.Same(targetUser, result.User.Value);
        Assert.Same(targetMessage, result.Message.Value);
        Assert.Same(targetMessage, await ((Discord.IDeletable)sourceMessage).ToFluxer(context));
    }

    [Fact]
    public void ProjectionsAreExplicitAndCopyRouteCollections()
    {
        var segments = new Discord.IRouteSegmentMatch[] { new Segment("first"), null! };
        var source = Substitute.For<Discord.IRouteMatchContainer>();
        source.SegmentMatches.Returns(segments);
        var result = source.ToFluxer(FluxerInterfaceProjection.DeclaredValues);
        segments[0] = new Segment("changed");
        Assert.Equal("first", result.SegmentMatches.First().Value);
        Assert.Null(result.SegmentMatches.Last());
        var replacement = new FluxerFramework.IRouteSegmentMatch[] { new TargetSegment("new") };
        result.SetSegmentMatches(replacement);
        replacement[0] = new TargetSegment("changed");
        Assert.Equal("new", result.SegmentMatches.Single().Value);
        Assert.Throws<ArgumentOutOfRangeException>(() => source.ToFluxer((FluxerInterfaceProjection)1));

        var tag = Substitute.For<Discord.ITag>();
        tag.Index.Returns(3);
        tag.Length.Returns(4);
        tag.Key.Returns(10UL);
        tag.Value.Returns("source");
        var projectedTag = tag.ToFluxer(FluxerInterfaceProjection.DeclaredValues, _ => "target", id => id + 100);
        Assert.Equal(3, projectedTag.Index);
        Assert.Equal(4, projectedTag.Length);
        Assert.Equal(110UL, projectedTag.Key);
        Assert.Equal("target", projectedTag.Value);

        var sourceInteraction = Substitute.For<Discord.IMessageInteraction>();
        var sourceUser = Substitute.For<Discord.IUser>();
        var targetUser = Substitute.For<FluxerFramework.IUser>();
        sourceInteraction.Id.Returns(7UL);
        sourceInteraction.Name.Returns("inspect");
        sourceInteraction.User.Returns(sourceUser);
        var interaction = sourceInteraction.ToFluxer(FluxerInterfaceProjection.DeclaredValues, _ => targetUser, id => id + 100);
        Assert.Equal(107UL, interaction.Id);
        Assert.Equal("inspect", interaction.Name);
        Assert.Same(targetUser, interaction.User);
    }

    [Fact]
    public void WireRecurrenceCopiesNestedArraysAndRetainsNullElements()
    {
        var day = new Discord.API.GuildScheduledEventRecurrenceRuleByNWeekday { WeekNumber = 2, Day = (Discord.RecurrenceRuleWeekday)3 };
        var source = new Discord.API.GuildScheduledEventRecurrenceRule
        {
            StartAt = DateTimeOffset.UnixEpoch, EndAt = DateTimeOffset.UnixEpoch.AddDays(2), Frequency = (Discord.RecurrenceFrequency)1,
            Interval = 3, Count = 4, ByNWeekday = new[] { day, null! }, ByMonthDay = new[] { 5 }, ByYearDay = new[] { 6 },
            ByMonth = new[] { (Discord.RecurrenceRuleMonth)7 }, ByWeekday = new[] { (Discord.RecurrenceRuleWeekday)1 }
        };
        var result = source.ToFluxer();
        source.ByMonthDay[0] = 20;
        day.WeekNumber = 9;
        Assert.Equal(5, result.ByMonthDay[0]);
        Assert.Equal(2, result.ByNWeekday[0].WeekNumber);
        Assert.Null(result.ByNWeekday[1]);
        Assert.Equal(source.StartAt, result.StartAt);
        Assert.Equal(source.EndAt, result.EndAt);
        Assert.Equal(4, result.Count);
        Assert.Null(new Discord.API.GuildScheduledEventRecurrenceRule().ToFluxer().ByNWeekday);
        Assert.Throws<NotSupportedException>(() => new DerivedRecurrence().ToFluxer());
    }

    [Fact]
    public void WebhookEditsPreserveOptionalNullAndOwnIndependentUploads()
    {
        using var input = new MemoryStream(new byte[] { 1, 2, 3 });
        var source = new Discord.Webhook.WebhookMessageProperties
        {
            Content = new Discord.Optional<string>(null!),
            Embeds = new Discord.Optional<IEnumerable<Discord.Embed>>(null!),
            Attachments = new[] { new Discord.FileAttachment(input, "value.bin") }
        };
        // The upstream attachment constructor resets Position; set the state to
        // preserve after constructing that source value, immediately before conversion.
        input.Position = 1;
        var result = source.ToFluxer();
        Assert.True(result.Content.IsSpecified);
        Assert.Null(result.Content.Value);
        Assert.True(result.Embeds.IsSpecified);
        Assert.Null(result.Embeds.Value);
        Assert.False(result.Components.IsSpecified);
        using var copied = Assert.Single(result.Attachments.Value);
        Assert.NotSame(input, copied.Stream);
        Assert.Equal(1, input.Position);
        Assert.Equal(new byte[] { 1, 2, 3 }, ReadAll(copied.Stream));

        Stream? first = null;
        var calls = 0;
        source.Attachments = new[] { new Discord.FileAttachment(input, "one.bin"), new Discord.FileAttachment(input, "two.bin") };
        Assert.Throws<InvalidOperationException>(() => source.ToFluxer(attachment =>
        {
            if (++calls == 2) throw new InvalidOperationException();
            var mapped = attachment.ToFluxer();
            first = mapped.Stream;
            return mapped;
        }));
        Assert.NotNull(first);
        Assert.False(first!.CanRead);
        Assert.True(input.CanRead);
    }

    [Fact]
    public void RemainingConvertersRetainExceptionIdentityAndDtoValues()
    {
        var reconnect = new DS.GatewayReconnectException("retry") { HelpLink = "https://example.com/retry", Source = "test" };
        reconnect.Data["attempt"] = 2;
        var result = reconnect.ToFluxer();
        Assert.Equal("retry", result.Message);
        Assert.Same(reconnect, result.InnerException);
        Assert.Equal(2, result.Data["attempt"]);
        Assert.Equal(reconnect.HelpLink, result.HelpLink);
        var signature = SourceSignatureException();
        Assert.Same(signature, signature.ToFluxer().InnerException);
        var resume = new Discord.API.Voice.ResumeParams { ServerId = 42, SessionId = "session", Token = "fixture" }.ToFluxer();
        Assert.Equal(42UL, resume.ServerId);
        Assert.Equal("session", resume.SessionId);
        Assert.Equal("fixture", resume.Token);
        Assert.IsType<FluxerFramework.Net.Converters.UnixTimestampConverter>(new Discord.Net.Converters.UnixTimestampConverter().ToFluxer());
    }

    private static byte[] ReadAll(Stream stream)
    {
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }

    private sealed class UnknownPresence : Discord.IPresence
    {
        public Discord.UserStatus Status => default;
        public IReadOnlyCollection<Discord.ClientType> ActiveClients => Array.Empty<Discord.ClientType>();
        public IReadOnlyCollection<Discord.IActivity> Activities => Array.Empty<Discord.IActivity>();
    }
    private sealed record Segment(string Value) : Discord.IRouteSegmentMatch;
    private sealed record TargetSegment(string Value) : FluxerFramework.IRouteSegmentMatch;
    private sealed class DerivedRecurrence : Discord.API.GuildScheduledEventRecurrenceRule { }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketPresence SourcePresence();
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    private static extern ref Discord.UserStatus SourceStatus(DS.SocketPresence value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ActiveClients>k__BackingField")]
    private static extern ref IReadOnlyCollection<Discord.ClientType> SourceClients(DS.SocketPresence value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Activities>k__BackingField")]
    private static extern ref IReadOnlyCollection<Discord.IActivity> SourceActivities(DS.SocketPresence value);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern Discord.Rest.RestReaction SourceRestReaction(Discord.IEmote emote, int count, bool me, int burst,
        int normal, IReadOnlyCollection<Discord.Color> colors, bool meBurst);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketReaction SourceSocketReaction(DS.ISocketMessageChannel channel, ulong messageId,
        Discord.Optional<DS.SocketUserMessage> message, ulong userId, Discord.Optional<Discord.IUser> user,
        Discord.IEmote emote, bool isBurst, IReadOnlyCollection<Discord.Color> colors, Discord.ReactionType type);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketUserMessage SourceSocketMessage(DS.DiscordSocketClient client, ulong id,
        DS.ISocketMessageChannel channel, DS.SocketUser user, Discord.MessageSource source);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketDMChannel SourceSocketDm(DS.DiscordSocketClient client, ulong id, DS.SocketUser recipient);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketUnknownUser SourceSocketUser(DS.DiscordSocketClient client, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern Discord.Rest.RestUser SourceRestUser(Discord.Rest.BaseDiscordClient client, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern Discord.Rest.BadSignatureException SourceSignatureException();
}
