using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using DR = Discord.Rest;
using DS = Discord.WebSocket;
using FR = FluxerFramework.Rest;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Tests;

public class InteropAuxiliarySnapshotTests
{
    [Fact]
    public void ConcreteIntegrationAccountKeepsItsTypeAndCopiesItsStoredValues()
    {
        var source = NewAccount();
        SourceAccountId(source, "external"); SourceAccountName(source, "account");
        FR.RestIntegrationAccount target = source.ToFluxer(id => id + "-mapped");
        Assert.Equal("external-mapped", target.Id);
        Assert.Equal("account", target.Name);
        SourceAccountName(source, "changed");
        Assert.Equal("account", target.Name);
    }

    [Fact]
    public async Task ConcreteRestVoiceStateResolvesItsTargetOwnerAndRetainsTargetSessionMetadata()
    {
        using var client = new FR.DiscordRestClient();
        var sourceGuild = Substitute.For<Discord.IGuild>(); sourceGuild.Id.Returns(10UL);
        var source = NewRestVoiceState(null, sourceGuild, 30);
        SourceRestVoiceChannel(source, 20); SourceRestVoiceSession(source, "historical-source");
        var guild = new FR.RestGuild(client, 110);
        var target = new FR.RestVoiceState(client, guild, 130);
        TargetRestVoiceChannel(target, 120); TargetRestVoiceSession(target, "independent-target");
        var ids = new FluxerIdMap(new Dictionary<ulong, ulong> { [30] = 130 }, new Dictionary<ulong, ulong> { [10] = 110 },
            new Dictionary<ulong, ulong> { [20] = 120 }, new Dictionary<(ulong, ulong), ulong>());
        var context = new FluxerEntityConversionContext(client, ids, knownEntities: new object[] { guild, target }, cacheMode: FluxerFramework.CacheMode.CacheOnly);
        Assert.Same(target, await source.ToFluxer(context));
        Assert.Equal("independent-target", target.VoiceSessionId);
        Assert.Same(guild, target.Guild);
        TargetRestVoiceChannel(target, 999);
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(context));
    }

    [Fact]
    public void IntegrationAccountCopiesHistoricalValuesAndCanMapItsExternalIdentifier()
    {
        var source = Substitute.For<Discord.IIntegrationAccount>();
        source.Id.Returns("external-source");
        source.Name.Returns("account");
        var target = source.ToFluxer();
        Assert.IsType<FR.RestIntegrationAccount>(target);
        Assert.Equal("external-source", target.Id);
        Assert.Equal("account", target.Name);
        source.Name.Returns("changed");
        Assert.Equal("account", target.Name);
        Assert.Equal("external-target", source.ToFluxer(value => { Assert.Equal("external-source", value); return "external-target"; }).Id);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => null));
        source.Id.Returns((string)null);
        Assert.Null(source.ToFluxer(_ => throw new InvalidOperationException()).Id);
    }

    [Fact]
    public void WidgetAndInteractionPropertiesPreserveNullsAndRequireExplicitResourceMappings()
    {
        var widget = NewWidget(true, 42);
        Assert.Throws<NotSupportedException>(() => widget.ToFluxer());
        var copiedWidget = widget.ToFluxer(id => id + 100);
        Assert.True(copiedWidget.IsEnabled);
        Assert.Equal(142UL, copiedWidget.ChannelId);
        Assert.Throws<FluxerMappingException>(() => widget.ToFluxer(_ => 0));
        Assert.Null(NewWidget(false, null).ToFluxer().ChannelId);

        var properties = default(DR.InteractionProperties);
        SourceType(ref properties) = Discord.InteractionType.ApplicationCommand;
        SourceCommandType(ref properties) = Discord.ApplicationCommandType.User;
        SourceName(ref properties) = "Inspect";
        SourceCustomId(ref properties) = "opaque-handler-value";
        SourceGuildId(ref properties) = 10;
        SourceChannelId(ref properties) = 20;
        Assert.Throws<NotSupportedException>(() => properties.ToFluxer());
        var target = properties.ToFluxer(id => id + 100, id => id + 200);
        Assert.Equal(FluxerFramework.InteractionType.ApplicationCommand, target.Type);
        Assert.Equal(FluxerFramework.ApplicationCommandType.User, target.CommandType);
        Assert.Equal("Inspect", target.Name);
        Assert.Equal("opaque-handler-value", target.CustomId);
        Assert.Equal(110UL, target.GuildId);
        Assert.Equal(220UL, target.ChannelId);
        var empty = default(DR.InteractionProperties).ToFluxer();
        Assert.Null(empty.Name);
        Assert.Null(empty.CustomId);
        Assert.Null(empty.GuildId);
        Assert.Null(empty.ChannelId);
    }

    [Fact]
    public async Task ThreadContainerResolvesTheActualTargetChannelAndEnforcesItsOwner()
    {
        using var client = new FR.DiscordRestClient();
        using var other = new FR.DiscordRestClient();
        var originalGuild = Substitute.For<Discord.IGuild>();
        originalGuild.Id.Returns(10UL);
        var source = NewText(null, originalGuild, 20, 10);
        var guild = new FR.RestGuild(client, 110);
        var target = new FR.RestTextChannel(client, guild, 120, 110);
        var ids = new FluxerIdMap(new Dictionary<ulong, ulong>(), new Dictionary<ulong, ulong> { [10] = 110 },
            new Dictionary<ulong, ulong> { [20] = 120 }, new Dictionary<(ulong, ulong), ulong>());
        var context = new FluxerEntityConversionContext(client, ids, knownEntities: new object[] { guild, target }, cacheMode: FluxerFramework.CacheMode.CacheOnly);
        Assert.Same(target, await ((Discord.IThreadContainerChannel)source).ToFluxer(context));
        var wrong = new FR.RestTextChannel(other, guild, 120, 110);
        await Assert.ThrowsAsync<FluxerMappingException>(() => ((Discord.IThreadContainerChannel)source).ToFluxer(
            new FluxerEntityConversionContext(client, ids, knownEntities: new object[] { guild, wrong }, cacheMode: FluxerFramework.CacheMode.CacheOnly)));
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ((Discord.IThreadContainerChannel)source).ToFluxer(
            new FluxerEntityConversionContext(client, ids, knownEntities: new object[] { guild, target },
                options: new FluxerFramework.RequestOptions { CancelToken = cancellation.Token })));
    }

    [Fact]
    public void VoiceStateSnapshotCopiesEveryStatusAndSeparatesMappedChannelFromHistoricalSessionText()
    {
        var source = Substitute.For<Discord.IVoiceState>();
        var sourceChannel = Substitute.For<Discord.IVoiceChannel>();
        sourceChannel.Id.Returns(20UL);
        var targetChannel = Substitute.For<FluxerFramework.IVoiceChannel>();
        targetChannel.Id.Returns(120UL);
        source.VoiceChannel.Returns(sourceChannel);
        source.VoiceChannelId.Returns(20UL);
        source.VoiceSessionId.Returns("historical-session");
        source.IsSelfMuted.Returns(true); source.IsSelfDeafened.Returns(false);
        source.IsMuted.Returns(false); source.IsDeafened.Returns(true);
        source.IsSuppressed.Returns(true); source.IsStreaming.Returns(true); source.IsVideoing.Returns(false);
        var timestamp = new DateTimeOffset(2026, 11, 10, 0, 0, 0, TimeSpan.Zero);
        source.RequestToSpeakTimestamp.Returns(timestamp);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var copied = source.ToFluxer(_ => targetChannel);
        Assert.Same(targetChannel, copied.VoiceChannel);
        Assert.Equal(120UL, copied.VoiceChannelId);
        Assert.Equal("historical-session", copied.VoiceSessionId);
        Assert.True(copied.IsSelfMuted); Assert.False(copied.IsSelfDeafened);
        Assert.False(copied.IsMuted); Assert.True(copied.IsDeafened);
        Assert.True(copied.IsSuppressed); Assert.True(copied.IsStreaming); Assert.False(copied.IsVideoing);
        Assert.Equal(timestamp, copied.RequestToSpeakTimestamp);
        Assert.Equal("independent-target-session", source.ToFluxer(_ => targetChannel, id => id + 100, _ => "independent-target-session").VoiceSessionId);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => targetChannel, _ => 121));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => targetChannel, mapSessionId: _ => null));
        source.VoiceChannelId.Returns(21UL);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => targetChannel));
        var absent = Substitute.For<Discord.IVoiceState>();
        absent.VoiceChannel.Returns((Discord.IVoiceChannel)null);
        Assert.Null(absent.ToFluxer().VoiceChannel);
    }

    [Fact]
    public void SocketVoiceStatePreservesFlagsTimestampAndNullableDetachedChannelIdentity()
    {
        var timestamp = new DateTimeOffset(2026, 11, 10, 0, 0, 0, TimeSpan.Zero);
        var source = NewVoiceState(null, timestamp, "original-session", true, false, true, false, true, false, true);
        SourceVoiceChannelId(ref source) = 5;
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var target = source.ToFluxer(mapChannelId: id => id + 100, mapSessionId: _ => "new-session", targetConnectionId: "new-connection");
        Assert.Null(target.VoiceChannel);
        Assert.Equal(105UL, target.VoiceChannelId);
        Assert.Equal("new-session", target.VoiceSessionId);
        Assert.Equal("new-connection", target.ConnectionId);
        Assert.Equal(timestamp, target.RequestToSpeakTimestamp);
        Assert.True(target.IsSelfMuted); Assert.False(target.IsSelfDeafened);
        Assert.True(target.IsMuted); Assert.False(target.IsDeafened);
        Assert.True(target.IsSuppressed); Assert.False(target.IsStreaming); Assert.True(target.IsVideoing);
        var empty = DS.SocketVoiceState.Default.ToFluxer();
        Assert.Null(empty.VoiceChannelId);
        Assert.Null(empty.VoiceSessionId);
        Assert.Null(empty.ConnectionId);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("guild_110_channel_120", null)]
    [InlineData("guild_110_channel_120_s3", 3)]
    public void VoiceServerUsesOnlyTheIndependentTargetGrantAndChecksItsActualOwningGuild(string room, int? shard)
    {
        using var client = new FS.DiscordSocketClient(new() { DisplayInitialLog = false });
        using var other = new FS.DiscordSocketClient(new() { DisplayInitialLog = false });
        var sourceDownloads = 0;
        var source = NewVoiceServer(new Discord.Cacheable<Discord.IGuild, ulong>(null, 10, false,
            () => { sourceDownloads++; throw new InvalidOperationException("source transport must not run"); }),
            "https://source.invalid/", "source-fixture-grant");
        var guild = new FS.SocketGuild(client, 110);
        var targetDownloads = 0;
        var grant = new FS.SocketVoiceServer(new FluxerFramework.Cacheable<FluxerFramework.IGuild, ulong>(guild, 110, true,
            () => { targetDownloads++; throw new InvalidOperationException("target grant downloader is replaced with the selected client"); }),
            "https://target.invalid/", "target-fixture-grant", 120, "target-connection", "target-key") { Room = room, Shard = shard };
        var copied = source.ToFluxer(new() { TargetGrant = grant, TargetGuild = guild, TargetClient = client, GuildId = id => id + 100 });
        Assert.NotSame(grant, copied);
        Assert.Same(guild, copied.Guild.Value);
        Assert.Equal(110UL, copied.Guild.Id);
        Assert.True(copied.Guild.HasValue);
        Assert.Equal(grant.Endpoint, copied.Endpoint); Assert.Equal(grant.Token, copied.Token);
        Assert.Equal(grant.ChannelId, copied.ChannelId); Assert.Equal(grant.ConnectionId, copied.ConnectionId); Assert.Equal(grant.E2eeKey, copied.E2eeKey);
        Assert.Equal(room, copied.Room); Assert.Equal(shard, copied.Shard);
        Assert.Equal(0, sourceDownloads); Assert.Equal(0, targetDownloads);
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new() { TargetGrant = grant, TargetGuild = guild, TargetClient = other, GuildId = _ => 110 }));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new() { TargetGrant = grant, TargetGuild = guild, TargetClient = client, GuildId = _ => 111 }));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new() { TargetGrant = grant, TargetGuild = new FS.SocketGuild(client, 110), TargetClient = client, GuildId = _ => 110 }));
    }

    [Fact]
    public async Task AutoModActionSnapshotsKeepEveryCacheStateAndOnlyUseTargetDownloaders()
    {
        using var client = new FS.DiscordSocketClient(new() { DisplayInitialLog = false });
        var guild = new FS.SocketGuild(client, 1);
        var user = new FS.SocketGuildUser(guild, NewTargetGlobalUser(client, 120));
        var rule = Substitute.For<FluxerFramework.IAutoModRule>(); rule.Id.Returns(110UL);
        var channel = Substitute.For<FS.ISocketMessageChannel>(); channel.Id.Returns(130UL);
        var message = Substitute.For<FluxerFramework.IUserMessage>(); message.Id.Returns(140UL);
        var originalDownloads = 0;
        Task<T> Original<T>() { originalDownloads++; throw new InvalidOperationException("source downloader must not run"); }
        var source = NewAction(
            new Discord.Cacheable<Discord.IAutoModRule, ulong>(null, 10, false, Original<Discord.IAutoModRule>),
            (Discord.AutoModTriggerType)99,
            new Discord.Cacheable<DS.SocketGuildUser, ulong>(null, 20, false, Original<DS.SocketGuildUser>),
            new Discord.Cacheable<DS.ISocketMessageChannel, ulong>(null, 30, false, Original<DS.ISocketMessageChannel>),
            new Discord.Cacheable<Discord.IUserMessage, ulong>(null, 40, false, Original<Discord.IUserMessage>),
            50, "content", "matched", "keyword");
        var targetDownloads = new List<ulong>();
        FluxerTargetCacheBinding<TSource, TTarget> Bind<TSource, TTarget>(TTarget target)
            where TSource : class, Discord.IEntity<ulong> where TTarget : class, FluxerFramework.IEntity<ulong>
            => new()
            {
                CachedValue = _ => throw new InvalidOperationException("uncached wrappers must not map a cached value"),
                Id = id => id + 100,
                Download = id => { targetDownloads.Add(id); return Task.FromResult(target); }
            };
        var copied = source.ToFluxer(new()
        {
            Rule = Bind<Discord.IAutoModRule, FluxerFramework.IAutoModRule>(rule), User = Bind<DS.SocketGuildUser, FS.SocketGuildUser>(user),
            Channel = Bind<DS.ISocketMessageChannel, FS.ISocketMessageChannel>(channel), Message = Bind<Discord.IUserMessage, FluxerFramework.IUserMessage>(message),
            AlertMessageId = id => id + 100
        });
        Assert.Equal((FluxerFramework.AutoModTriggerType)99, copied.TriggerType);
        Assert.Equal(150UL, copied.AlertMessageId);
        Assert.Equal("content", copied.Content); Assert.Equal("matched", copied.MatchedContent); Assert.Equal("keyword", copied.MatchedKeyword);
        Assert.False(copied.Rule.HasValue); Assert.False(copied.User.HasValue); Assert.False(copied.Channel.HasValue); Assert.False(copied.Message.Value.HasValue);
        Assert.Empty(targetDownloads);
        Assert.Same(rule, await copied.Rule.DownloadAsync()); Assert.Same(user, await copied.User.DownloadAsync());
        Assert.Same(channel, await copied.Channel.DownloadAsync()); Assert.Same(message, await copied.Message.Value.DownloadAsync());
        Assert.Equal(new ulong[] { 110, 120, 130, 140 }, targetDownloads);
        Assert.Equal(0, originalDownloads);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TargetCacheBindingRejectsMissingOrMismatchedDownloads(bool returnNull)
    {
        var source = new Discord.Cacheable<Discord.IAutoModRule, ulong>(null, 10, false, () => throw new InvalidOperationException("source transport must not run"));
        var wrong = Substitute.For<FluxerFramework.IAutoModRule>(); wrong.Id.Returns(999UL);
        var binding = new FluxerTargetCacheBinding<Discord.IAutoModRule, FluxerFramework.IAutoModRule>
        {
            CachedValue = _ => throw new InvalidOperationException(), Id = _ => 110,
            Download = _ => Task.FromResult(returnNull ? null : wrong)
        };
        var action = NewAction(source, default, default, default, null, 0, null, null, null);
        var copied = action.ToFluxer(new()
        {
            Rule = binding,
            User = new() { CachedValue = _ => null, Id = id => id, Download = _ => Task.FromResult<FS.SocketGuildUser>(null) },
            Channel = new() { CachedValue = _ => null, Id = id => id, Download = _ => Task.FromResult<FS.ISocketMessageChannel>(null) },
            Message = new() { CachedValue = _ => null, Id = id => id, Download = _ => Task.FromResult<FluxerFramework.IUserMessage>(null) },
            AlertMessageId = id => id
        });
        await Assert.ThrowsAsync<FluxerMappingException>(() => copied.Rule.DownloadAsync());
    }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DR.RestGuildWidget NewWidget(bool enabled, ulong? channelId);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DR.RestIntegrationAccount NewAccount();
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Id")]
    private static extern void SourceAccountId(DR.RestIntegrationAccount value, string id);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    private static extern void SourceAccountName(DR.RestIntegrationAccount value, string name);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DR.RestVoiceState NewRestVoiceState(DR.BaseDiscordClient client, Discord.IGuild guild, ulong userId);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_VoiceChannelId")]
    private static extern void SourceRestVoiceChannel(DR.RestVoiceState value, ulong? id);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_VoiceSessionId")]
    private static extern void SourceRestVoiceSession(DR.RestVoiceState value, string session);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_VoiceChannelId")]
    private static extern void TargetRestVoiceChannel(FR.RestVoiceState value, ulong? id);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_VoiceSessionId")]
    private static extern void TargetRestVoiceSession(FR.RestVoiceState value, string session);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DR.RestTextChannel NewText(DR.BaseDiscordClient client, Discord.IGuild guild, ulong id, ulong guildId);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    private static extern ref Discord.InteractionType SourceType(ref DR.InteractionProperties value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandType>k__BackingField")]
    private static extern ref Discord.ApplicationCommandType? SourceCommandType(ref DR.InteractionProperties value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    private static extern ref string SourceName(ref DR.InteractionProperties value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    private static extern ref string SourceCustomId(ref DR.InteractionProperties value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<GuildId>k__BackingField")]
    private static extern ref ulong? SourceGuildId(ref DR.InteractionProperties value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    private static extern ref ulong? SourceChannelId(ref DR.InteractionProperties value);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketVoiceState NewVoiceState(DS.SocketVoiceChannel channel, DateTimeOffset? requestToSpeak, string sessionId,
        bool selfMuted, bool selfDeafened, bool muted, bool deafened, bool suppressed, bool stream, bool video);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VoiceChannelId>k__BackingField")]
    private static extern ref ulong? SourceVoiceChannelId(ref DS.SocketVoiceState value);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketVoiceServer NewVoiceServer(Discord.Cacheable<Discord.IGuild, ulong> guild, string endpoint, string token);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern FS.SocketGlobalUser NewTargetGlobalUser(FS.DiscordSocketClient client, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.AutoModActionExecutedData NewAction(Discord.Cacheable<Discord.IAutoModRule, ulong> rule, Discord.AutoModTriggerType type,
        Discord.Cacheable<DS.SocketGuildUser, ulong> user, Discord.Cacheable<DS.ISocketMessageChannel, ulong> channel,
        Discord.Cacheable<Discord.IUserMessage, ulong>? message, ulong alertMessageId, string content, string matchedContent, string matchedKeyword);
}
