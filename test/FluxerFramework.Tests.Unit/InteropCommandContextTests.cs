using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using D = Discord.Commands;
using DS = Discord.WebSocket;
using F = FluxerFramework.Commands;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Tests;

public class InteropCommandContextTests
{
    [Fact]
    public async Task PlainContextResolvesDestinationEntitiesAndKeepsTheTargetClient()
    {
        var fixture = new PlainFixture();
        var target = await fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly);
        Assert.IsType<F.CommandContext>(target);
        Assert.Same(fixture.Client, target.Client);
        Assert.Same(fixture.TargetMessage, target.Message);
        Assert.Same(fixture.TargetChannel, target.Channel);
        Assert.Same(fixture.TargetUser, target.User);
        Assert.Same(fixture.TargetGuild, target.Guild);
        Assert.NotSame(fixture.Source.Client, target.Client);
        Assert.False(target.IsPrivate);
    }

    [Fact]
    public async Task PrivateContextKeepsItsPrivateChannelAndAbsentGuild()
    {
        var fixture = new PlainFixture(isPrivate: true);
        var target = await fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly);
        Assert.True(fixture.Source.IsPrivate);
        Assert.True(target.IsPrivate);
        Assert.Null(target.Guild);
        Assert.Same(fixture.TargetMessage, target.Message);
    }

    [Fact]
    public async Task CacheModeOptionsCancellationAndScopedIdsReachEachLookupExactlyOnce()
    {
        var fixture = new PlainFixture();
        using var cancellation = new CancellationTokenSource();
        var options = new FluxerFramework.RequestOptions { CancelToken = cancellation.Token };
        var mapping = Substitute.For<IFluxerIdMapping>();
        mapping.MapChannelAsync(12, cancellation.Token).Returns(new ValueTask<ulong?>(102));
        mapping.MapGuildAsync(11, cancellation.Token).Returns(new ValueTask<ulong?>(101));
        mapping.MapMessageAsync(12, 14, cancellation.Token).Returns(new ValueTask<ulong?>(104));
        mapping.MapUserAsync(13, cancellation.Token).Returns(new ValueTask<ulong?>(103));

        var target = await ((D.ICommandContext)fixture.Source).ToFluxer(fixture.Client, mapping, FluxerFramework.CacheMode.CacheOnly, options);

        Assert.IsType<F.CommandContext>(target);
        _ = mapping.Received(1).MapChannelAsync(12, cancellation.Token);
        _ = mapping.Received(1).MapGuildAsync(11, cancellation.Token);
        _ = mapping.Received(1).MapMessageAsync(12, 14, cancellation.Token);
        _ = mapping.Received(1).MapUserAsync(13, cancellation.Token);
        _ = fixture.Client.Received(1).GetChannelAsync(102, FluxerFramework.CacheMode.CacheOnly, options);
        _ = fixture.TargetChannel.Received(1).GetMessageAsync(104, FluxerFramework.CacheMode.CacheOnly, options);
    }

    [Theory]
    [InlineData("channel")]
    [InlineData("guild")]
    [InlineData("message")]
    [InlineData("user")]
    public async Task EveryResourceRequiresAnExplicitIdMapping(string missing)
    {
        var fixture = new PlainFixture();
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(missing), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task SameNumericAuthorIdDoesNotReplaceAnAbsentUserMapping()
    {
        var fixture = new PlainFixture();
        fixture.TargetUser.Id.Returns(13UL);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap("user"), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task MessageAuthorMustMatchTheMappedContextAuthor()
    {
        var fixture = new PlainFixture();
        fixture.TargetUser.Id.Returns(999UL);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task ChangedSourceMessageAuthorDoesNotSilentlyRebindAnExistingContext()
    {
        var fixture = new PlainFixture();
        var replacement = Substitute.For<Discord.IUser>();
        replacement.Id.Returns(99UL);
        fixture.SourceMessage.Author.Returns(replacement);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
        _ = fixture.Client.DidNotReceive().GetChannelAsync(Arg.Any<ulong>(), Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>());
    }

    [Fact]
    public async Task TargetGuildObjectMustAgreeWithTheMappedChannelGuildId()
    {
        var fixture = new PlainFixture();
        fixture.TargetGuild.Id.Returns(999UL);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task LookupCannotReturnTheSameChannelIdFromAnotherGuildInstance()
    {
        var fixture = new PlainFixture();
        var differentGuild = Substitute.For<FluxerFramework.IGuild>();
        differentGuild.Id.Returns(999UL);
        var differentChannel = Substitute.For<FluxerFramework.ITextChannel>();
        differentChannel.Id.Returns(102UL);
        differentChannel.GuildId.Returns(999UL);
        differentChannel.Guild.Returns(differentGuild);
        differentChannel.ChannelType.Returns(FluxerFramework.ChannelType.Text);
        fixture.TargetMessage.Channel.Returns(differentChannel);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task SourceGuildContextMustAgreeWithItsMessageChannel()
    {
        var fixture = new PlainFixture();
        ((Discord.IGuildChannel)fixture.SourceChannel).GuildId.Returns(999UL);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
        _ = fixture.Client.DidNotReceive().GetChannelAsync(Arg.Any<ulong>(), Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>());
    }

    [Fact]
    public async Task ASourceGuildMemberCannotBecomeAUserWithoutItsGuildContext()
    {
        var fixture = new PlainFixture(sourceMember: true);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task GuildMemberAuthorMustBelongToTheMappedGuild()
    {
        var fixture = new PlainFixture(sourceMember: true, targetMember: true);
        Assert.Same(fixture.TargetUser, (await fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly)).User);
        ((FluxerFramework.IGuildUser)fixture.TargetUser).GuildId.Returns(999UL);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task MemberMetadataInAPrivateMessageDoesNotCreateAContextGuild()
    {
        var fixture = new PlainFixture(isPrivate: true, sourceMember: true, targetMember: true);
        var target = await fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly);
        Assert.True(target.IsPrivate);
        Assert.Null(target.Guild);
        Assert.Same(fixture.TargetUser, target.User);
        Assert.Equal(101UL, Assert.IsAssignableFrom<FluxerFramework.IGuildUser>(target.User).GuildId);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap("guild"), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task CancellationIsObservedBeforeClientAccess()
    {
        var fixture = new PlainFixture();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(),
            FluxerFramework.CacheMode.CacheOnly, new FluxerFramework.RequestOptions { CancelToken = cancellation.Token }));
        _ = fixture.Client.DidNotReceive().GetChannelAsync(Arg.Any<ulong>(), Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>());
    }

    [Fact]
    public async Task KnownUncachedMessageStillRequiresItsIdAndCurrentChannelInstance()
    {
        var fixture = new PlainFixture();
        fixture.TargetChannel.GetMessageAsync(Arg.Any<ulong>(), Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>())
            .Returns(Task.FromResult<FluxerFramework.IMessage>(null));
        var target = await fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly, mappedMessage: fixture.TargetMessage);
        Assert.Same(fixture.TargetMessage, target.Message);
        _ = fixture.TargetChannel.DidNotReceive().GetMessageAsync(Arg.Any<ulong>(), Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>());

        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap("message"),
            FluxerFramework.CacheMode.CacheOnly, mappedMessage: fixture.TargetMessage));
        var differentChannel = Substitute.For<FluxerFramework.ITextChannel>();
        differentChannel.Id.Returns(102UL);
        fixture.TargetMessage.Channel.Returns(differentChannel);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(),
            FluxerFramework.CacheMode.CacheOnly, mappedMessage: fixture.TargetMessage));
    }

    [Fact]
    public async Task DerivedAndCustomContextsRequireAnExplicitBehaviorMapper()
    {
        var fixture = new PlainFixture();
        var source = new DerivedSourceContext(fixture.Source.Client, fixture.SourceMessage, 73);
        await Assert.ThrowsAsync<NotSupportedException>(() => source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
        await Assert.ThrowsAsync<NotSupportedException>(() => ((D.ICommandContext)source).ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
        var target = new DerivedTargetContext(fixture.Client, fixture.TargetMessage, 73);
        var converted = await ((D.ICommandContext)source).ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly,
            mapCustom: value =>
            {
                Assert.Same(source, value);
                return target;
            });
        Assert.Same(target, converted);
        Assert.Equal(73, Assert.IsType<DerivedTargetContext>(converted).Marker);
    }

    [Fact]
    public async Task CustomMapperCannotReturnNullOrChangeTheResolvedMessageOrClient()
    {
        var fixture = new PlainFixture();
        D.ICommandContext source = new DerivedSourceContext(fixture.Source.Client, fixture.SourceMessage, 73);
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly,
            mapCustom: _ => null));
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly,
            mapCustom: _ => new F.CommandContext(Substitute.For<FluxerFramework.IDiscordClient>(), fixture.TargetMessage)));
        var anotherMessage = Substitute.For<FluxerFramework.IUserMessage>();
        anotherMessage.Channel.Returns(fixture.TargetChannel);
        anotherMessage.Author.Returns(fixture.TargetUser);
        anotherMessage.Id.Returns(104UL);
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly,
            mapCustom: _ => new F.CommandContext(fixture.Client, anotherMessage)));
    }

    [Fact]
    public async Task NullArgumentsAreRejectedWithoutInvokingCustomMappers()
    {
        var fixture = new PlainFixture();
        await Assert.ThrowsAsync<ArgumentNullException>(() => ((D.CommandContext)null).ToFluxer(fixture.Client, CreateMap()));
        await Assert.ThrowsAsync<ArgumentNullException>(() => fixture.Source.ToFluxer(null, CreateMap()));
        await Assert.ThrowsAsync<ArgumentNullException>(() => fixture.Source.ToFluxer(fixture.Client, null));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ((D.ICommandContext)null).ToFluxer(fixture.Client, CreateMap(),
            mapCustom: _ => throw new InvalidOperationException()));
    }

    [Fact]
    public async Task SocketContextUsesTheActualCachedSocketMessage()
    {
        using var fixture = new SocketFixture();
        var target = await fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly);
        Assert.IsType<F.SocketCommandContext>(target);
        Assert.Same(fixture.Client, target.Client);
        Assert.Same(fixture.TargetMessage, target.Message);
        Assert.Same(fixture.TargetMessage.Channel, target.Channel);
        Assert.Same(fixture.TargetMessage.Author, target.User);
        Assert.Same(fixture.TargetGuild, target.Guild);
        var dispatched = await ((D.ICommandContext)fixture.Source).ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly);
        Assert.IsType<F.SocketCommandContext>(dispatched);
    }

    [Fact]
    public async Task SocketContextCannotUseAnOtherwiseMatchingRestMessage()
    {
        using var fixture = new SocketFixture(overrideChannel: true);
        fixture.OverrideChannel.ReturnedMessage = new FluxerFramework.Rest.RestUserMessage(fixture.Client, 104, fixture.OverrideChannel,
            fixture.TargetMessage.Author, FluxerFramework.MessageSource.User);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap()));
    }

    [Fact]
    public async Task SocketMessageAndAuthorMustBelongToTheRequestedClient()
    {
        using var fixture = new SocketFixture(overrideChannel: true);
        using var otherClient = NewTargetClient();
        fixture.OverrideChannel.ReturnedMessage = new FS.SocketUserMessage(otherClient, 104, fixture.OverrideChannel,
            new FS.SocketUnknownUser(otherClient, 103), FluxerFramework.MessageSource.User);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap()));
    }

    [Fact]
    public async Task UncachedDirectSocketMessageCanBeSuppliedWithFullResourceValidation()
    {
        using var fixture = new SocketFixture(isPrivate: true);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly));
        var target = await fixture.Source.ToFluxer(fixture.Client, CreateMap(), FluxerFramework.CacheMode.CacheOnly, mappedMessage: fixture.TargetMessage);
        Assert.True(target.IsPrivate);
        Assert.Null(target.Guild);
        Assert.Same(fixture.TargetMessage, target.Message);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client, CreateMap("message"),
            FluxerFramework.CacheMode.CacheOnly, mappedMessage: fixture.TargetMessage));
    }

    [Fact]
    public async Task SocketContextInterfaceRequiresASocketClient()
    {
        using var fixture = new SocketFixture();
        await Assert.ThrowsAsync<FluxerMappingException>(() => ((D.ICommandContext)fixture.Source)
            .ToFluxer(Substitute.For<FluxerFramework.IDiscordClient>(), CreateMap(), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task ShardedContextSelectsTheDestinationShardAfterGuildIdMapping()
    {
        using var fixture = new ShardedFixture();
        var target = await fixture.Source.ToFluxer(fixture.Client, CreateMap(guildId: ShardedFixture.TargetGuildId), FluxerFramework.CacheMode.CacheOnly);
        Assert.IsType<F.ShardedCommandContext>(target);
        Assert.Same(fixture.Client, target.Client);
        Assert.Same(fixture.Client.GetShard(1), ((F.SocketCommandContext)target).Client);
        Assert.Same(fixture.TargetMessage, target.Message);
        Assert.Same(fixture.SourceClient.GetShard(0), ((D.SocketCommandContext)fixture.Source).Client);
        var dispatched = await ((D.ICommandContext)fixture.Source).ToFluxer(fixture.Client, CreateMap(guildId: ShardedFixture.TargetGuildId), FluxerFramework.CacheMode.CacheOnly);
        Assert.IsType<F.ShardedCommandContext>(dispatched);
    }

    [Fact]
    public async Task GuildChannelFoundOnAnIncorrectDestinationShardIsRejected()
    {
        using var fixture = new ShardedFixture(wrongShard: true);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Client,
            CreateMap(guildId: ShardedFixture.TargetGuildId), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task ShardedContextCannotBeDowngradedThroughItsSocketBaseOrInterface()
    {
        using var fixture = new ShardedFixture();
        await Assert.ThrowsAsync<NotSupportedException>(() => ((D.SocketCommandContext)fixture.Source).ToFluxer(fixture.Client.GetShard(1),
            CreateMap(guildId: ShardedFixture.TargetGuildId), FluxerFramework.CacheMode.CacheOnly));
        await Assert.ThrowsAsync<FluxerMappingException>(() => ((D.ICommandContext)fixture.Source).ToFluxer(fixture.Client.GetShard(1),
            CreateMap(guildId: ShardedFixture.TargetGuildId), FluxerFramework.CacheMode.CacheOnly));
    }

    [Fact]
    public async Task UninitializedAutomaticShardsProduceAMappingErrorBeforeLookup()
    {
        using var fixture = new ShardedFixture();
        using var uninitialized = new FS.DiscordShardedClient(new FS.DiscordSocketConfig { DisplayInitialLog = false });
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(uninitialized,
            CreateMap(guildId: ShardedFixture.TargetGuildId), FluxerFramework.CacheMode.CacheOnly));
    }

    private static FluxerIdMap CreateMap(string missing = null, ulong guildId = 101)
        => new(missing == "user" ? new Dictionary<ulong, ulong>() : new Dictionary<ulong, ulong> { [13] = 103 },
            missing == "guild" ? new Dictionary<ulong, ulong>() : new Dictionary<ulong, ulong> { [11] = guildId },
            missing == "channel" ? new Dictionary<ulong, ulong>() : new Dictionary<ulong, ulong> { [12] = 102 },
            missing == "message" ? new Dictionary<(ulong, ulong), ulong>() : new Dictionary<(ulong, ulong), ulong> { [(12, 14)] = 104 });

    private static FS.DiscordSocketClient NewTargetClient()
        => new(new FS.DiscordSocketConfig { MessageCacheSize = 5, DisplayInitialLog = false });

    private sealed class PlainFixture
    {
        public D.CommandContext Source { get; }
        public Discord.IUserMessage SourceMessage { get; } = Substitute.For<Discord.IUserMessage>();
        public Discord.IMessageChannel SourceChannel { get; }
        public FluxerFramework.IDiscordClient Client { get; } = Substitute.For<FluxerFramework.IDiscordClient>();
        public FluxerFramework.IUserMessage TargetMessage { get; } = Substitute.For<FluxerFramework.IUserMessage>();
        public FluxerFramework.IMessageChannel TargetChannel { get; }
        public FluxerFramework.IUser TargetUser { get; }
        public FluxerFramework.IGuild TargetGuild { get; } = Substitute.For<FluxerFramework.IGuild>();

        public PlainFixture(bool isPrivate = false, bool sourceMember = false, bool targetMember = false)
        {
            var sourceGuild = Substitute.For<Discord.IGuild>();
            sourceGuild.Id.Returns(11UL);
            TargetGuild.Id.Returns(101UL);
            var sourceUser = sourceMember ? Substitute.For<Discord.IGuildUser>() : Substitute.For<Discord.IUser>();
            sourceUser.Id.Returns(13UL);
            if (sourceMember)
            {
                ((Discord.IGuildUser)sourceUser).GuildId.Returns(11UL);
                ((Discord.IGuildUser)sourceUser).Guild.Returns(sourceGuild);
            }
            TargetUser = targetMember ? Substitute.For<FluxerFramework.IGuildUser>() : Substitute.For<FluxerFramework.IUser>();
            TargetUser.Id.Returns(103UL);
            if (targetMember)
            {
                ((FluxerFramework.IGuildUser)TargetUser).GuildId.Returns(101UL);
                ((FluxerFramework.IGuildUser)TargetUser).Guild.Returns(TargetGuild);
            }
            if (isPrivate)
            {
                SourceChannel = Substitute.For<Discord.IDMChannel>();
                SourceChannel.ChannelType.Returns(Discord.ChannelType.DM);
                TargetChannel = Substitute.For<FluxerFramework.IDMChannel>();
                TargetChannel.ChannelType.Returns(FluxerFramework.ChannelType.DM);
            }
            else
            {
                var sourceChannel = Substitute.For<Discord.ITextChannel>();
                sourceChannel.Guild.Returns(sourceGuild);
                sourceChannel.GuildId.Returns(11UL);
                sourceChannel.ChannelType.Returns(Discord.ChannelType.Text);
                SourceChannel = sourceChannel;
                var targetChannel = Substitute.For<FluxerFramework.ITextChannel>();
                targetChannel.Guild.Returns(TargetGuild);
                targetChannel.GuildId.Returns(101UL);
                targetChannel.ChannelType.Returns(FluxerFramework.ChannelType.Text);
                TargetChannel = targetChannel;
            }
            SourceChannel.Id.Returns(12UL);
            TargetChannel.Id.Returns(102UL);
            SourceMessage.Id.Returns(14UL);
            SourceMessage.Channel.Returns(SourceChannel);
            SourceMessage.Author.Returns(sourceUser);
            TargetMessage.Id.Returns(104UL);
            TargetMessage.Channel.Returns(TargetChannel);
            TargetMessage.Author.Returns(TargetUser);
            Client.GetChannelAsync(102, Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>())
                .Returns(Task.FromResult<FluxerFramework.IChannel>(TargetChannel));
            TargetChannel.GetMessageAsync(104, Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>())
                .Returns(Task.FromResult<FluxerFramework.IMessage>(TargetMessage));
            Source = new(Substitute.For<Discord.IDiscordClient>(), SourceMessage);
        }
    }

    private sealed class SocketFixture : IDisposable
    {
        public DS.DiscordSocketClient SourceClient { get; } = new(new DS.DiscordSocketConfig { MessageCacheSize = 5 });
        public FS.DiscordSocketClient Client { get; } = NewTargetClient();
        public D.SocketCommandContext Source { get; }
        public FS.SocketUserMessage TargetMessage { get; }
        public FS.SocketGuild TargetGuild { get; }
        public OverrideTextChannel OverrideChannel { get; }

        public SocketFixture(bool isPrivate = false, bool overrideChannel = false)
        {
            var sourceUser = NewSourceUnknownUser(SourceClient, 13);
            var targetUser = new FS.SocketUnknownUser(Client, 103);
            Discord.WebSocket.ISocketMessageChannel sourceChannel;
            FS.ISocketMessageChannel targetChannel;
            if (isPrivate)
            {
                var sourceDirect = NewSourceDirectChannel(SourceClient, 12, sourceUser);
                SetSourceChannelType(sourceDirect, Discord.ChannelType.DM);
                sourceChannel = sourceDirect;
                var direct = new FS.SocketDMChannel(Client, 102, targetUser) { ChannelType = FluxerFramework.ChannelType.DM };
                Client.State.AddChannel(direct);
                targetChannel = direct;
            }
            else
            {
                var sourceGuild = NewSourceGuild(SourceClient, 11);
                sourceChannel = NewSourceTextChannel(SourceClient, 12, sourceGuild);
                TargetGuild = new FS.SocketGuild(Client, 101);
                Client.State.AddGuild(TargetGuild);
                var targetText = overrideChannel ? new OverrideTextChannel(Client, 102, TargetGuild) : new FS.SocketTextChannel(Client, 102, TargetGuild);
                OverrideChannel = targetText as OverrideTextChannel;
                Client.State.AddChannel(targetText);
                targetChannel = targetText;
            }
            var sourceMessage = NewSourceMessage(SourceClient, 14, sourceChannel, sourceUser, Discord.MessageSource.User);
            Source = new(SourceClient, sourceMessage);
            TargetMessage = new FS.SocketUserMessage(Client, 104, targetChannel, targetUser, FluxerFramework.MessageSource.User);
            if (targetChannel is FS.SocketTextChannel text) text.AddMessage(TargetMessage);
            if (OverrideChannel is not null) OverrideChannel.ReturnedMessage = TargetMessage;
        }

        public void Dispose()
        {
            SourceClient.Dispose();
            Client.Dispose();
        }
    }

    private sealed class ShardedFixture : IDisposable
    {
        public const ulong TargetGuildId = (1UL << 22) + 101;
        public DS.DiscordShardedClient SourceClient { get; } = new(new DS.DiscordSocketConfig { TotalShards = 2, MessageCacheSize = 5 });
        public FS.DiscordShardedClient Client { get; } = new(new FS.DiscordSocketConfig { TotalShards = 2, MessageCacheSize = 5, DisplayInitialLog = false });
        public D.ShardedCommandContext Source { get; }
        public FS.SocketUserMessage TargetMessage { get; }

        public ShardedFixture(bool wrongShard = false)
        {
            var sourceOwner = SourceClient.GetShard(0);
            var sourceGuild = NewSourceGuild(sourceOwner, 11);
            var sourceChannel = NewSourceTextChannel(sourceOwner, 12, sourceGuild);
            var sourceUser = NewSourceUnknownUser(sourceOwner, 13);
            Source = new(SourceClient, NewSourceMessage(sourceOwner, 14, sourceChannel, sourceUser, Discord.MessageSource.User));
            var targetOwner = Client.GetShard(wrongShard ? 0 : 1);
            var targetGuild = new FS.SocketGuild(targetOwner, TargetGuildId);
            var targetChannel = new FS.SocketTextChannel(targetOwner, 102, targetGuild);
            targetOwner.State.AddGuild(targetGuild);
            targetOwner.State.AddChannel(targetChannel);
            TargetMessage = new FS.SocketUserMessage(targetOwner, 104, targetChannel,
                new FS.SocketUnknownUser(targetOwner, 103), FluxerFramework.MessageSource.User);
            targetChannel.AddMessage(TargetMessage);
        }

        public void Dispose()
        {
            SourceClient.Dispose();
            Client.Dispose();
        }
    }

    private sealed class OverrideTextChannel(FS.DiscordSocketClient client, ulong id, FS.SocketGuild guild)
        : FS.SocketTextChannel(client, id, guild)
    {
        public FluxerFramework.IMessage ReturnedMessage { get; set; }
        public override Task<FluxerFramework.IMessage> GetMessageAsync(ulong id, FluxerFramework.RequestOptions options = null)
            => Task.FromResult(ReturnedMessage);
    }

    private sealed class DerivedSourceContext(Discord.IDiscordClient client, Discord.IUserMessage message, int marker)
        : D.CommandContext(client, message)
    {
        public int Marker { get; } = marker;
    }

    private sealed class DerivedTargetContext(FluxerFramework.IDiscordClient client, FluxerFramework.IUserMessage message, int marker)
        : F.CommandContext(client, message)
    {
        public int Marker { get; } = marker;
    }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketGuild NewSourceGuild(DS.DiscordSocketClient client, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketTextChannel NewSourceTextChannel(DS.DiscordSocketClient client, ulong id, DS.SocketGuild guild);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketUnknownUser NewSourceUnknownUser(DS.DiscordSocketClient client, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketDMChannel NewSourceDirectChannel(DS.DiscordSocketClient client, ulong id, DS.SocketUser recipient);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelType")]
    private static extern void SetSourceChannelType(DS.SocketChannel channel, Discord.ChannelType type);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DS.SocketUserMessage NewSourceMessage(DS.DiscordSocketClient client, ulong id, DS.ISocketMessageChannel channel,
        DS.SocketUser author, Discord.MessageSource source);
}
