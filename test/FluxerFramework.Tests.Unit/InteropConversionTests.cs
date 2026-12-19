using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;

namespace FluxerFramework.Tests;

public class InteropConversionTests
{
    [Fact]
    public void SlashCommandBuildersCopyNestedValuesAndRejectCycles()
    {
        var option = new Discord.SlashCommandOptionBuilder
        {
            Name = "query", Description = "Search query", Type = Discord.ApplicationCommandOptionType.String,
            Choices = new List<Discord.ApplicationCommandOptionChoiceProperties>
            {
                new() { Name = "choice", Value = "value" }
            }
        };
        var source = new Discord.SlashCommandBuilder
        {
            Name = "search", Description = "Search", Options = new List<Discord.SlashCommandOptionBuilder> { option }
        };
        var converted = source.ToFluxer();
        Assert.Equal("query", converted.Options[0].Name);
        Assert.Equal("value", converted.Options[0].Choices[0].Value);
        option.Choices[0].Name = "changed";
        Assert.Equal("choice", converted.Options[0].Choices[0].Name);
        option.Options = new List<Discord.SlashCommandOptionBuilder> { option };
        Assert.Throws<NotSupportedException>(() => option.ToFluxer());

        var enumChoice = new Discord.ApplicationCommandOptionChoiceProperties { Name = "permission", Value = (Discord.GuildPermission)8 };
        Assert.Throws<NotSupportedException>(() => enumChoice.ToFluxer());
        var mappedChoice = enumChoice.ToFluxer(static value => (ulong)(Discord.GuildPermission)value);
        Assert.Equal(8UL, mappedChoice.Value);
    }

    [Fact]
    public async Task RequestOptionsCopiesSettingsAndBridgesRateLimitCallback()
    {
        Discord.IRateLimitInfo received = null;
        var options = new Discord.RequestOptions
        {
            Timeout = 4000, AuditLogReason = "test", UseSystemClock = false,
            RetryMode = Discord.RetryMode.RetryTimeouts,
            RatelimitCallback = info => { received = info; return Task.CompletedTask; }
        };
        var converted = options.ToFluxer();
        Assert.Equal(4000, converted.Timeout);
        Assert.Equal("test", converted.AuditLogReason);
        Assert.False(converted.UseSystemClock);
        Assert.Equal(FluxerFramework.RetryMode.RetryTimeouts, converted.RetryMode);
        var info = Substitute.For<FluxerFramework.IRateLimitInfo>();
        info.IsGlobal.Returns(true);
        info.Remaining.Returns(0);
        info.Endpoint.Returns("channels/1");
        await converted.RatelimitCallback(info);
        Assert.True(received.IsGlobal);
        Assert.Equal(0, received.Remaining);
        Assert.Equal("channels/1", received.Endpoint);
    }

    [Fact]
    public void ContextCommandBuildersCopyValuesAndCollections()
    {
        var user = new Discord.UserCommandBuilder
        {
            Name = "inspect", IsNsfw = true,
            DefaultMemberPermissions = (Discord.GuildPermission)8,
            IntegrationTypes = new HashSet<Discord.ApplicationIntegrationType> { (Discord.ApplicationIntegrationType)0 },
            ContextTypes = new HashSet<Discord.InteractionContextType> { (Discord.InteractionContextType)0 }
        }.WithNameLocalizations(new Dictionary<string, string> { ["en-US"] = "inspect" });
        ((IDictionary<string, string>)user.NameLocalizations)["invalid-locale-key"] = "mutated";
        var converted = user.ToFluxer();
        Assert.Equal("inspect", converted.Name);
        Assert.True(converted.IsNsfw);
        Assert.Equal((FluxerFramework.GuildPermission)8, converted.DefaultMemberPermissions);
        user.IntegrationTypes.Clear();
        Assert.Single(converted.IntegrationTypes);
        Assert.Equal("inspect", converted.NameLocalizations["en-US"]);
        Assert.Equal("mutated", converted.NameLocalizations["invalid-locale-key"]);
        ((IDictionary<string, string>)user.NameLocalizations)["invalid-locale-key"] = "changed";
        Assert.Equal("mutated", converted.NameLocalizations["invalid-locale-key"]);
        Assert.Null(new Discord.MessageCommandBuilder().ToFluxer().Name);
    }

    [Fact]
    public async Task CacheableConversionDefersDownloadAndUsesExplicitMappings()
    {
        var source = Substitute.For<Discord.IUser>();
        var target = Substitute.For<FluxerFramework.IUser>();
        var calls = 0;
        var cache = new Discord.Cacheable<Discord.IUser, ulong>(null, 10, false, () =>
        {
            calls++;
            return Task.FromResult(source);
        });
        var converted = cache.ToFluxer((Discord.IUser _) => target, (ulong id) => id + 100);
        Assert.False(converted.HasValue);
        Assert.Equal(110UL, converted.Id);
        Assert.Equal(0, calls);
        Assert.Same(target, await converted.DownloadAsync());
        Assert.Equal(1, calls);
    }

    [Fact]
    public void ActivityConversionsRetainSubtypeAndCommonValues()
    {
        Discord.IActivity game = new Discord.Game("work", Discord.ActivityType.Listening,
            (Discord.ActivityProperties)4, "detail");
        var converted = Assert.IsType<FluxerFramework.Game>(game.ToFluxer());
        Assert.Equal("work", converted.Name);
        Assert.Equal(FluxerFramework.ActivityType.Listening, converted.Type);
        Assert.Equal((FluxerFramework.ActivityProperties)4, converted.Flags);
        Assert.Equal("detail", converted.Details);

        Discord.Game streaming = new Discord.StreamingGame("stream", "https://example.com/");
        Assert.Equal("https://example.com/", Assert.IsType<FluxerFramework.StreamingGame>(streaming.ToFluxer()).Url);
        Discord.IActivity custom = new Discord.CustomStatusGame("hello");
        Assert.Equal("hello", Assert.IsType<FluxerFramework.CustomStatusGame>(custom.ToFluxer()).State);
    }

    [Fact]
    public void OptionalPreservesUnspecifiedAndSpecifiedNull()
    {
        var calls = 0;
        var unspecified = default(Discord.Optional<string>);
        var converted = unspecified.ToFluxer<string, string>(value => { calls++; return value; });
        Assert.False(converted.IsSpecified);
        Assert.Equal(0, calls);

        var explicitNull = new Discord.Optional<string>(null);
        converted = explicitNull.ToFluxer<string, string>(value => { calls++; return value; });
        Assert.True(converted.IsSpecified);
        Assert.Null(converted.Value);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void ConversionRejectsSubclassesWithPotentialAdditionalState()
    {
        var original = new DerivedEmbedBuilder();
        Assert.Throws<NotSupportedException>(() => original.ToFluxer());
        var unknown = Substitute.For<Discord.IMessageComponentBuilder>();
        Assert.Throws<NotSupportedException>(() => unknown.ToFluxer());
    }

    [Fact]
    public void ComponentBuildersPreserveUninitializedAndMutatedCollectionsIndependently()
    {
        var empty = new Discord.ComponentBuilder();
        Assert.Null(empty.ActionRows);
        Assert.Null(empty.ToFluxer().ActionRows);

        var original = new Discord.ComponentBuilder { ActionRows = new List<Discord.ActionRowBuilder>() };
        for (var i = 0; i < 6; i++)
            original.ActionRows.Add(new Discord.ActionRowBuilder(new Discord.ButtonBuilder { CustomId = "button-" + i }));
        var converted = original.ToFluxer();
        Assert.Equal(6, converted.ActionRows.Count);
        var button = Assert.IsType<FluxerFramework.ButtonBuilder>(converted.ActionRows[0].Components[0]);
        Assert.Equal("button-0", button.CustomId);
        ((Discord.ButtonBuilder)original.ActionRows[0].Components[0]).CustomId = "changed";
        original.ActionRows.Clear();
        Assert.Equal(6, converted.ActionRows.Count);
        Assert.Equal("button-0", button.CustomId);
    }

    [Fact]
    public void TextInputPreservesValueWhenLengthConstraintsChangedAfterAssignment()
    {
        var input = new Discord.TextInputBuilder { CustomId = "input", Value = "hello" };
        input.MaxLength = 2;
        var converted = input.ToFluxer();
        Assert.Equal("hello", converted.Value);
        Assert.Equal(2, converted.MaxLength);
    }

    [Fact]
    public void ComponentV2NestedValuesAreCopiedAndCyclesAreRejected()
    {
        var sourceText = new Discord.TextDisplayBuilder { Content = "before", Id = 10 };
        var sourceSection = new Discord.SectionBuilder
        {
            Accessory = new Discord.ThumbnailBuilder { Media = new Discord.UnfurledMediaItemProperties("https://example.com/media") },
            Components = new List<Discord.IMessageComponentBuilder> { sourceText }
        };
        var sourceContainer = new Discord.ContainerBuilder
        {
            AccentColor = new Discord.Color(0x123456),
            Components = new List<Discord.IMessageComponentBuilder> { sourceSection }
        };
        var source = new Discord.ComponentBuilderV2
        {
            Components = new List<Discord.IMessageComponentBuilder> { sourceContainer }
        };
        var converted = source.ToFluxer();
        var convertedContainer = Assert.IsType<FluxerFramework.ContainerBuilder>(converted.Components[0]);
        var convertedSection = Assert.IsType<FluxerFramework.SectionBuilder>(convertedContainer.Components[0]);
        var convertedText = Assert.IsType<FluxerFramework.TextDisplayBuilder>(convertedSection.Components[0]);
        var thumbnail = Assert.IsType<FluxerFramework.ThumbnailBuilder>(convertedSection.Accessory);
        Assert.Equal("https://example.com/media", thumbnail.Media.Url);
        Assert.Equal((uint)0x123456, convertedContainer.AccentColor.Value.RawValue);
        sourceText.Content = "after";
        Assert.Equal("before", convertedText.Content);

        sourceContainer.Components.Add(sourceContainer);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
    }

    [Fact]
    public void DetachedValuesPreserveAllPublicFieldsAndCopyMutablePayloads()
    {
        var colors = new Discord.RoleColors(new Discord.Color(1), new Discord.Color(2), new Discord.Color(3)).ToFluxer();
        Assert.Equal((uint)1, colors.PrimaryColor.RawValue);
        Assert.Equal((uint)2, colors.SecondaryColor.Value.RawValue);
        Assert.Equal((uint)3, colors.TertiaryColor.Value.RawValue);
        var timestamp = new Discord.TimestampTag(DateTimeOffset.FromUnixTimeSeconds(42), Discord.TimestampTagStyles.Relative).ToFluxer();
        Assert.Equal(42L, timestamp.Time.ToUnixTimeSeconds());
        Assert.Equal(FluxerFramework.TimestampTagStyles.Relative, timestamp.Style);
        var bytes = new byte[] { 1, 2, 3 };
        var frame = new Discord.Audio.RTPFrame(7, 8, bytes, false).ToFluxer();
        bytes[0] = 9;
        Assert.Equal((ushort)7, frame.Sequence);
        Assert.Equal((uint)8, frame.Timestamp);
        Assert.Equal((byte)1, frame.Payload[0]);
        Assert.False(frame.Missed);
    }

    [Fact]
    public void GroupBuilderCopiesOptionsBeyondSetterLimitAndPreservesNull()
    {
        var source = new Discord.CheckboxGroupBuilder { CustomId = "group" };
        for (int i = 0; i < 11; i++)
            source.Options.Add(new Discord.CheckboxGroupOptionProperties("v" + i, "l" + i));
        var converted = source.ToFluxer();
        Assert.Equal(11, converted.Options.Count);
        source.Options.Clear();
        Assert.Equal(11, converted.Options.Count);
        source.Options = null;
        Assert.Null(source.ToFluxer().Options);
    }

    [Fact]
    public async Task MappedEntitiesAreResolvedByExplicitIds()
    {
        var client = Substitute.For<FluxerFramework.IDiscordClient>();
        var sourceGuild = Substitute.For<Discord.IGuild>();
        var targetGuild = Substitute.For<FluxerFramework.IGuild>();
        sourceGuild.Id.Returns(11UL);
        targetGuild.Id.Returns(101UL);
        client.GetGuildAsync(101UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult(targetGuild));

        var sourceUser = Substitute.For<Discord.IUser>();
        var targetUser = Substitute.For<FluxerFramework.IUser>();
        sourceUser.Id.Returns(13UL);
        targetUser.Id.Returns(103UL);
        client.GetUserAsync(103UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult(targetUser));

        var sourceChannel = Substitute.For<Discord.ITextChannel>();
        sourceChannel.Id.Returns(12UL);
        sourceChannel.GuildId.Returns(11UL);
        sourceChannel.ChannelType.Returns(Discord.ChannelType.Text);
        var targetChannel = Substitute.For<FluxerFramework.ITextChannel>();
        targetChannel.Id.Returns(102UL);
        targetChannel.GuildId.Returns(101UL);
        targetChannel.ChannelType.Returns(FluxerFramework.ChannelType.Text);
        client.GetChannelAsync(102UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult<FluxerFramework.IChannel>(targetChannel));

        var sourceMessage = Substitute.For<Discord.IUserMessage>();
        sourceMessage.Id.Returns(14UL);
        sourceMessage.Channel.Returns(sourceChannel);
        var targetMessage = Substitute.For<FluxerFramework.IUserMessage>();
        targetMessage.Id.Returns(104UL);
        targetMessage.Channel.Returns(targetChannel);
        targetChannel.GetMessageAsync(104UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult<FluxerFramework.IMessage>(targetMessage));

        var sourceRole = Substitute.For<Discord.IRole>();
        sourceRole.Id.Returns(15UL);
        sourceRole.Guild.Returns(sourceGuild);
        var targetRole = Substitute.For<FluxerFramework.IRole>();
        targetRole.Id.Returns(105UL);
        targetRole.Guild.Returns(targetGuild);
        targetGuild.GetRole(105UL).Returns(targetRole);

        var map = CreateMap();
        Assert.Same(targetGuild, await sourceGuild.ToFluxer(client, map));
        Assert.Same(targetUser, await sourceUser.ToFluxer(client, map));
        FluxerFramework.ITextChannel resolvedChannel = await sourceChannel.ToFluxer(client, map);
        Assert.Same(targetChannel, resolvedChannel);
        Assert.Same(targetMessage, await sourceMessage.ToFluxer(client, map));
        Assert.Same(targetRole, await sourceRole.ToFluxer(client, map));
    }

    [Fact]
    public async Task CustomStickerUsesScopedMappingAndChecksTargetGuild()
    {
        var client = Substitute.For<FluxerFramework.IDiscordClient>();
        var sourceGuild = Substitute.For<Discord.IGuild>();
        sourceGuild.Id.Returns(11UL);
        var sourceSticker = Substitute.For<Discord.ICustomSticker>();
        sourceSticker.Guild.Returns(sourceGuild);
        sourceSticker.Id.Returns(16UL);
        var targetGuild = Substitute.For<FluxerFramework.IGuild>();
        targetGuild.Id.Returns(101UL);
        var targetSticker = Substitute.For<FluxerFramework.ICustomSticker>();
        targetSticker.Id.Returns(106UL);
        targetSticker.Guild.Returns(targetGuild);
        client.GetGuildAsync(101UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult(targetGuild));
        targetGuild.GetStickerAsync(106UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult(targetSticker));
        var map = new FluxerIdMap(new Dictionary<ulong, ulong>(), new Dictionary<ulong, ulong> { [11] = 101 },
            new Dictionary<ulong, ulong>(), new Dictionary<(ulong, ulong), ulong>(),
            stickers: new Dictionary<(ulong, ulong), ulong> { [(11, 16)] = 106 });
        Assert.Same(targetSticker, await sourceSticker.ToFluxer(client, map));
        Assert.Null(await map.MapStickerAsync(12, 16));

        var otherGuild = Substitute.For<FluxerFramework.IGuild>();
        otherGuild.Id.Returns(999UL);
        targetSticker.Guild.Returns(otherGuild);
        await Assert.ThrowsAsync<FluxerMappingException>(() => sourceSticker.ToFluxer(client, map));
    }

    [Fact]
    public async Task MissingMappingFailsBeforeClientLookup()
    {
        var client = Substitute.For<FluxerFramework.IDiscordClient>();
        var source = Substitute.For<Discord.IUser>();
        source.Id.Returns(99UL);

        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(client, CreateMap()));
        _ = client.DidNotReceive().GetUserAsync(Arg.Any<ulong>(), Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>());
    }

    [Fact]
    public async Task ChannelTypeAndGuildMustMatchMappedEntity()
    {
        var client = Substitute.For<FluxerFramework.IDiscordClient>();
        var source = Substitute.For<Discord.ITextChannel>();
        source.Id.Returns(12UL);
        source.GuildId.Returns(11UL);
        source.ChannelType.Returns(Discord.ChannelType.Text);

        var wrongType = Substitute.For<FluxerFramework.ICategoryChannel>();
        wrongType.Id.Returns(102UL);
        wrongType.ChannelType.Returns(FluxerFramework.ChannelType.Category);
        client.GetChannelAsync(102UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult<FluxerFramework.IChannel>(wrongType));
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(client, CreateMap()));

        var wrongGuild = Substitute.For<FluxerFramework.ITextChannel>();
        wrongGuild.Id.Returns(102UL);
        wrongGuild.ChannelType.Returns(FluxerFramework.ChannelType.Text);
        wrongGuild.GuildId.Returns(999UL);
        client.GetChannelAsync(102UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult<FluxerFramework.IChannel>(wrongGuild));
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(client, CreateMap()));
    }

    [Fact]
    public async Task MessageIdsAreScopedToTheSourceChannel()
    {
        var client = Substitute.For<FluxerFramework.IDiscordClient>();
        var sourceChannel = Substitute.For<Discord.ITextChannel>();
        sourceChannel.Id.Returns(12UL);
        sourceChannel.GuildId.Returns(11UL);
        sourceChannel.ChannelType.Returns(Discord.ChannelType.Text);
        var targetChannel = Substitute.For<FluxerFramework.ITextChannel>();
        targetChannel.Id.Returns(102UL);
        targetChannel.GuildId.Returns(101UL);
        targetChannel.ChannelType.Returns(FluxerFramework.ChannelType.Text);
        client.GetChannelAsync(102UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult<FluxerFramework.IChannel>(targetChannel));
        var sourceMessage = Substitute.For<Discord.IUserMessage>();
        sourceMessage.Id.Returns(999UL);
        sourceMessage.Channel.Returns(sourceChannel);

        await Assert.ThrowsAsync<FluxerMappingException>(() => sourceMessage.ToFluxer(client, CreateMap()));
        _ = targetChannel.DidNotReceive().GetMessageAsync(Arg.Any<ulong>(), Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>());
    }

    [Fact]
    public async Task RoleMustBelongToMappedGuild()
    {
        var client = Substitute.For<FluxerFramework.IDiscordClient>();
        var sourceGuild = Substitute.For<Discord.IGuild>();
        sourceGuild.Id.Returns(11UL);
        var sourceRole = Substitute.For<Discord.IRole>();
        sourceRole.Id.Returns(15UL);
        sourceRole.Guild.Returns(sourceGuild);
        var targetGuild = Substitute.For<FluxerFramework.IGuild>();
        targetGuild.Id.Returns(101UL);
        var otherGuild = Substitute.For<FluxerFramework.IGuild>();
        otherGuild.Id.Returns(999UL);
        var targetRole = Substitute.For<FluxerFramework.IRole>();
        targetRole.Id.Returns(105UL);
        targetRole.Guild.Returns(otherGuild);
        targetGuild.GetRole(105UL).Returns(targetRole);
        client.GetGuildAsync(101UL, FluxerFramework.CacheMode.AllowDownload, null).Returns(Task.FromResult(targetGuild));

        await Assert.ThrowsAsync<FluxerMappingException>(() => sourceRole.ToFluxer(client, CreateMap()));
    }

    [Fact]
    public async Task MappingHonorsCancellationAndSnapshotsInputDictionaries()
    {
        var users = new Dictionary<ulong, ulong> { [13] = 103 };
        var map = new FluxerIdMap(users, new Dictionary<ulong, ulong>(), new Dictionary<ulong, ulong>(),
            new Dictionary<(ulong, ulong), ulong>());
        users[13] = 999;
        Assert.Equal((ulong?)103UL, await map.MapUserAsync(13));
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var source = Substitute.For<Discord.IUser>();
        source.Id.Returns(13UL);
        var client = Substitute.For<FluxerFramework.IDiscordClient>();
        var options = new FluxerFramework.RequestOptions { CancelToken = cancellation.Token };
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => source.ToFluxer(client, map, options: options));
        _ = client.DidNotReceive().GetUserAsync(Arg.Any<ulong>(), Arg.Any<FluxerFramework.CacheMode>(), Arg.Any<FluxerFramework.RequestOptions>());
    }

    private static FluxerIdMap CreateMap() => new(
        new Dictionary<ulong, ulong> { [13] = 103 },
        new Dictionary<ulong, ulong> { [11] = 101 },
        new Dictionary<ulong, ulong> { [12] = 102 },
        new Dictionary<(ulong, ulong), ulong> { [(12, 14)] = 104 },
        new Dictionary<(ulong, ulong), ulong> { [(11, 15)] = 105 });

    private sealed class DerivedEmbedBuilder : Discord.EmbedBuilder { }
}
