using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using D = Discord.WebSocket;
using F = FluxerFramework.WebSocket;
using DR = Discord.Rest;
using FR = FluxerFramework.Rest;
using A = FluxerFramework.Tests.InteropAuditLogCompletionSourceAccessors;
using B = FluxerFramework.Tests.InteropAuditLogDataSourceAccessors;

namespace FluxerFramework.Tests;

public sealed class InteropAuditLogCompletionTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SocketAuditDownloadRejectsNullOrMismatchedTargetUsers(bool returnNull)
    {
        var originalCalls = 0;
        var targetCalls = 0;
        var cache = new Discord.Cacheable<D.SocketUser, DR.RestUser, Discord.IUser, ulong>(null, 7, false,
            () => { originalCalls++; throw new InvalidOperationException("The source downloader must not run."); });
        var source = A.NewSocketBanAuditLogData(cache);
        var target = source.ToFluxer(new FluxerSocketAuditLogMapping
        {
            UserId = id => { Assert.Equal(7UL, id); return 70; },
            DownloadUser = id =>
            {
                Assert.Equal(70UL, id);
                targetCalls++;
                return Task.FromResult(returnNull ? null : new FR.RestUser(null, 999));
            }
        });
        await Assert.ThrowsAsync<FluxerMappingException>(() => target.Target.DownloadAsync());
        Assert.Equal(0, originalCalls);
        Assert.Equal(1, targetCalls);
    }

    [Fact]
    public void EveryStandardSocketDataBindsItsSnapshotAndPreservesInterfaceDispatchKind()
    {
        var mapping = EmptySocketMapping();
        Assert.IsType<F.SocketAutoModBlockedMessageAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketAutoModBlockedMessageAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketAutoModFlaggedMessageAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketAutoModFlaggedMessageAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketAutoModRuleCreatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketAutoModRuleCreatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketAutoModRuleDeletedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketAutoModRuleDeletedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.AutoModRuleUpdatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureAutoModRuleUpdatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketAutoModTimeoutUserAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketAutoModTimeoutUserAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketBanAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketBanAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketBotAddAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketBotAddAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketChannelCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketChannelCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketChannelDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketChannelDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketChannelUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketChannelUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketCommandPermissionUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketCommandPermissionUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketEmoteCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketEmoteCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketEmoteDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketEmoteDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketEmoteUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketEmoteUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketGuildUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketGuildUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketIntegrationCreatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketIntegrationCreatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketIntegrationDeletedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketIntegrationDeletedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketIntegrationUpdatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketIntegrationUpdatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketInviteCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketInviteCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketInviteDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketInviteDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketInviteUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketInviteUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketKickAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketKickAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketMemberDisconnectAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketMemberDisconnectAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketMemberMoveAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketMemberMoveAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketMemberRoleAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketMemberRoleAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketMemberUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketMemberUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketMessageBulkDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketMessageBulkDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketMessageDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketMessageDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketMessagePinAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketMessagePinAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketMessageUnpinAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketMessageUnpinAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketOnboardingPromptCreatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketOnboardingPromptCreatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketOnboardingPromptUpdatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketOnboardingPromptUpdatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketOnboardingUpdatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketOnboardingUpdatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketOverwriteCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketOverwriteCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketOverwriteDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketOverwriteDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketOverwriteUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketOverwriteUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketPruneAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketPruneAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketRoleCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketRoleCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketRoleDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketRoleDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketRoleUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketRoleUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketScheduledEventCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketScheduledEventCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketScheduledEventDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketScheduledEventDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketScheduledEventUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketScheduledEventUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketStageInstanceCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketStageInstanceCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketStageInstanceDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketStageInstanceDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketStageInstanceUpdatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketStageInstanceUpdatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketStickerCreatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketStickerCreatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketStickerDeletedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketStickerDeletedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketStickerUpdatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketStickerUpdatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketThreadCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketThreadCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketThreadDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketThreadDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketThreadUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketThreadUpdateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketUnbanAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketUnbanAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketVoiceChannelStatusDeleteAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketVoiceChannelStatusDeleteAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketVoiceChannelStatusUpdatedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketVoiceChannelStatusUpdatedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketWebhookCreateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketWebhookCreateAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketWebhookDeletedAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketWebhookDeletedAuditLogData()).ToFluxer(mapping));
        Assert.IsType<F.SocketWebhookUpdateAuditLogData>(((D.ISocketAuditLogData)A.FixtureSocketWebhookUpdateAuditLogData()).ToFluxer(mapping));
    }

    [Fact]
    public void EverySocketInfoShapeBindsItsPublicAndPrivateSnapshotFields()
    {
        var mapping = EmptySocketMapping();
        Assert.IsType<F.SocketAutoModRuleInfo>(A.FixtureSocketAutoModRuleInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketChannelInfo>(A.FixtureSocketChannelInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketGuildInfo>(A.FixtureSocketGuildInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketIntegrationInfo>(A.FixtureSocketIntegrationInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketInviteInfo>(A.FixtureSocketInviteInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketMemberRoleEditInfo>(A.FixtureSocketMemberRoleEditInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketOnboardingInfo>(A.FixtureSocketOnboardingInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketOnboardingPromptInfo>(A.FixtureSocketOnboardingPromptInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketRoleEditInfo>(A.FixtureSocketRoleEditInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketScheduledEventInfo>(A.FixtureSocketScheduledEventInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketStageInfo>(A.FixtureSocketStageInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketStickerInfo>(A.FixtureSocketStickerInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketThreadInfo>(A.FixtureSocketThreadInfo().ToFluxer(mapping));
        Assert.IsType<F.SocketWebhookInfo>(A.FixtureSocketWebhookInfo().ToFluxer(mapping));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SocketUserCacheUsesOnlyTargetDownloaderAndPreservesIndependentCacheFlag(bool cached)
    {
        var sourceUser = A.User(null, 10);
        var targetUser = new F.SocketUnknownUser(null, 110);
        var downloaded = new FR.RestUser(null, 110);
        int originalDownloads = 0, targetDownloads = 0, idMappings = 0;
        var cache = new Discord.Cacheable<D.SocketUser, DR.RestUser, Discord.IUser, ulong>(sourceUser, 10, cached, () =>
        {
            originalDownloads++;
            throw new InvalidOperationException("Original transport must not be invoked.");
        });
        var source = A.FixtureSocketMessageDeleteAuditLogData();
        A.SourceSocketMessageDeleteAuditLogDataTarget(source) = cache;
        A.SourceSocketMessageDeleteAuditLogDataChannelId(source) = ulong.MaxValue;
        A.SourceSocketMessageDeleteAuditLogDataMessageCount(source) = 4;
        var mapping = new FluxerSocketAuditLogMapping
        {
            UserId = id => { idMappings++; Assert.Equal(10UL, id); return 110; },
            CachedUser = user => { Assert.Same(sourceUser, user); return targetUser; },
            DownloadUser = id => { targetDownloads++; Assert.Equal(110UL, id); return Task.FromResult(downloaded); }
        };
        var target = source.ToFluxer(mapping);
        Assert.Equal(1, idMappings);
        Assert.Equal(0, originalDownloads);
        Assert.Equal(0, targetDownloads);
        Assert.Equal(cached, target.Target.HasValue);
        Assert.Same(targetUser, target.Target.Value);
        Assert.Equal(110UL, target.Target.Id);
        Assert.Equal(ulong.MaxValue, target.ChannelId);
        Assert.Equal(4, target.MessageCount);
        Assert.Null(target.MessageId);
        Assert.Same(cached ? (IUser)targetUser : downloaded, await target.Target.GetOrDownloadAsync());
        Assert.Equal(cached ? 0 : 1, targetDownloads);
        Assert.Same(downloaded, await target.Target.DownloadAsync());
        Assert.Equal(cached ? 1 : 2, targetDownloads);
        Assert.Equal(0, originalDownloads);
    }

    [Fact]
    public void SocketCachesRejectMissingComponentsNullUsersAndWrongMappedCacheIdentity()
    {
        var source = A.FixtureSocketBanAuditLogData();
        var user = A.User(null, 10);
        A.SourceSocketBanAuditLogDataTarget(source) =
            new Discord.Cacheable<D.SocketUser, DR.RestUser, Discord.IUser, ulong>(user, 10, true, () => throw new Exception());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(new FluxerSocketAuditLogMapping { UserId = id => id }));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(EmptySocketMapping()));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerSocketAuditLogMapping
        {
            UserId = _ => 20, DownloadUser = _ => Task.FromResult<FR.RestUser>(null),
            CachedUser = _ => null
        }));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerSocketAuditLogMapping
        {
            UserId = _ => 20, DownloadUser = _ => Task.FromResult<FR.RestUser>(null),
            CachedUser = _ => new F.SocketUnknownUser(null, 21)
        }));
        var noCache = A.FixtureSocketBanAuditLogData().ToFluxer(new FluxerSocketAuditLogMapping
        {
            UserId = _ => 0, DownloadUser = _ => Task.FromResult<FR.RestUser>(null),
            CachedUser = _ => throw new InvalidOperationException("Must not map null.")
        });
        Assert.False(noCache.Target.HasValue);
        Assert.Null(noCache.Target.Value);
    }

    [Fact]
    public void NullableSocketUserCachesKeepNullDistinctFromPresentUncachedZero()
    {
        var source = A.FixtureSocketMessagePinAuditLogData();
        Assert.Null(source.ToFluxer().Target);
        A.SourceSocketMessagePinAuditLogDataTarget(source) =
            new Discord.Cacheable<D.SocketUser, DR.RestUser, Discord.IUser, ulong>(null, 0, false, () => throw new Exception());
        var target = source.ToFluxer(EmptySocketMapping());
        Assert.True(target.Target.HasValue);
        Assert.False(target.Target.Value.HasValue);
        Assert.Equal(0UL, target.Target.Value.Id);
        Assert.Null(target.Target.Value.Value);
    }

    [Fact]
    public void RestChannelSnapshotsKeepEmojiDetailsTagsPermissionsAndNullableSettings()
    {
        var source = A.NewRestChannelCreateAuditLogData(A.ModelChannelInfoAuditLogModel(), A.ModelAuditLogEntry());
        var emoji = new Discord.Emote(9, "animated-name", true);
        var tags = new List<Discord.ForumTag> { NewForumTag(7, "tag", null, "🔥", true) };
        var overwrites = new List<Discord.Overwrite> { new(8, Discord.PermissionTarget.User,
            new Discord.OverwritePermissions(1UL << 63, 1UL << 54)) };
        A.RestChannelCreateAuditLogDataChannelId(source) = 20;
        A.RestChannelCreateAuditLogDataChannelName(source) = "";
        A.RestChannelCreateAuditLogDataDefaultReactionEmoji(source) = emoji;
        A.RestChannelCreateAuditLogDataAvailableTags(source) = tags;
        A.RestChannelCreateAuditLogDataOverwrites(source) = overwrites;
        A.RestChannelCreateAuditLogDataIsNsfw(source) = false;
        A.RestChannelCreateAuditLogDataBitrate(source) = null;
        A.RestChannelCreateAuditLogDataDefaultSlowModeInterval(source) = 0;
        A.RestChannelCreateAuditLogDataFlags(source) = (Discord.ChannelFlags)123;
        var target = Assert.IsType<FR.ChannelCreateAuditLogData>(((Discord.IAuditLogData)source).ToFluxer());
        tags.Clear(); overwrites.Clear();
        Assert.Equal(20UL, target.ChannelId);
        Assert.Equal("", target.ChannelName);
        Assert.Equal(false, target.IsNsfw);
        Assert.Null(target.Bitrate);
        Assert.Equal(0, target.DefaultSlowModeInterval);
        Assert.Equal((ChannelFlags)123, target.Flags);
        var copiedEmoji = Assert.IsType<Emote>(target.DefaultReactionEmoji);
        Assert.Equal("animated-name", copiedEmoji.Name);
        Assert.True(copiedEmoji.Animated);
        Assert.Equal(7UL, Assert.Single(target.AvailableTags).Id);
        Assert.Equal(1UL << 63, Assert.Single(target.Overwrites).Permissions.AllowValue);

        var deleted = A.NewRestChannelDeleteAuditLogData(A.ModelChannelInfoAuditLogModel(), A.ModelAuditLogEntry());
        A.RestChannelDeleteAuditLogDataForumTags(deleted) = Array.Empty<Discord.ForumTag>();
        Assert.Empty(deleted.ToFluxer().ForumTags);
        Assert.Null(deleted.ToFluxer().Overwrites);
        DR.ChannelInfo info = default;
        A.RestChannelInfoTopic(ref info) = "";
        A.RestChannelInfoRtcRegion(ref info) = "region";
        A.RestChannelInfoDefaultArchiveDuration(ref info) = null;
        var updated = A.NewRestChannelUpdateAuditLogData(11, default, info).ToFluxer();
        Assert.Equal(11UL, updated.ChannelId);
        Assert.Equal("", updated.After.Topic);
        Assert.Equal("region", updated.After.RtcRegion);
        Assert.Null(updated.After.DefaultArchiveDuration);
        Assert.Null(updated.Before.ChannelType);
    }

    [Fact]
    public void RestGuildInfoKeepsNullAfkTimeoutAndRequiresExplicitOwnerReference()
    {
        DR.GuildInfo info = default;
        var sourceOwner = Substitute.For<Discord.IUser>();
        var targetOwner = Substitute.For<IUser>();
        A.RestGuildInfoOwner(ref info) = sourceOwner;
        A.RestGuildInfoOwnerId(ref info) = 77;
        A.RestGuildInfoAfkTimeout(ref info) = null;
        A.RestGuildInfoIsEmbeddable(ref info) = false;
        A.RestGuildInfoPreferredLocale(ref info) = "";
        A.RestGuildInfoSystemChannelFlags(ref info) = (Discord.SystemChannelMessageDeny)99;
        Assert.Throws<NotSupportedException>(() => info.ToFluxer());
        var source = A.NewRestGuildUpdateAuditLogData(default, info);
        var target = Assert.IsType<FR.GuildUpdateAuditLogData>(((Discord.IAuditLogData)source).ToFluxer(
            new FluxerAuditLogDataMapping { User = _ => targetOwner }));
        Assert.Null(target.After.AfkTimeout);
        Assert.Equal(false, target.After.IsEmbeddable);
        Assert.Equal("", target.After.PreferredLocale);
        Assert.Equal((SystemChannelMessageDeny)99, target.After.SystemChannelFlags);
        Assert.Equal((ulong?)77UL, target.After.OwnerId);
        Assert.Same(targetOwner, target.After.Owner);
        Assert.Null(target.Before.Owner);
    }

    [Fact]
    public void RestAutoModGroupsCloneAllCollectionsAndExactActionTimeSpan()
    {
        var info = A.NewRestAutoModRuleInfo(A.ModelAutoModRuleInfoAuditLogModel());
        var keywords = new List<string> { "", null };
        var roles = new List<ulong> { ulong.MaxValue };
        var action = A.AutoModAction((Discord.AutoModActionType)99, 44, null, null);
        var timeout = TimeSpan.FromTicks(123456789);
        A.ActionTimeout(action) = timeout;
        action.CustomMessage = default;
        A.RestAutoModRuleInfoKeywordFilter(info) = keywords;
        A.RestAutoModRuleInfoRegexPatterns(info) = Array.Empty<string>();
        A.RestAutoModRuleInfoAllowList(info) = null;
        A.RestAutoModRuleInfoExemptRoles(info) = roles;
        A.RestAutoModRuleInfoPresets(info) = new[] { (Discord.KeywordPresetTypes)99 };
        A.RestAutoModRuleInfoEventType(info) = null;
        A.RestAutoModRuleInfoEnabled(info) = false;
        A.RestAutoModRuleInfoActions(info) = new[] { action, null };
        var created = A.NewRestAutoModRuleCreatedAuditLogData(info).ToFluxer();
        var deleted = A.NewRestAutoModRuleDeletedAuditLogData(info).ToFluxer();
        var sourceRule = Substitute.For<Discord.IAutoModRule>();
        var targetRule = Substitute.For<IAutoModRule>();
        var update = A.NewRestAutoModRuleUpdatedAuditLogData(info, info, sourceRule);
        Assert.Throws<NotSupportedException>(() => update.ToFluxer());
        var target = update.ToFluxer(new FluxerAuditLogDataMapping { AutoModRule = _ => targetRule });
        keywords.Clear(); roles.Clear();
        action.CustomMessage = "changed";
        Assert.Equal(new[] { "", null }, created.Data.KeywordFilter);
        Assert.Equal(new[] { ulong.MaxValue }, deleted.Data.ExemptRoles);
        Assert.Empty(created.Data.RegexPatterns);
        Assert.Null(created.Data.AllowList);
        Assert.Null(created.Data.EventType);
        Assert.Equal(false, created.Data.Enabled);
        Assert.Equal((KeywordPresetTypes)99, Assert.Single(created.Data.Presets));
        Assert.NotSame(target.Before, target.After);
        Assert.Same(targetRule, target.Rule);
        var copied = created.Data.Actions.First();
        Assert.NotSame(action, copied);
        Assert.Equal(timeout, copied.TimeoutDuration);
        Assert.False(copied.CustomMessage.IsSpecified);
        Assert.Null(created.Data.Actions.Last());
    }

    [Fact]
    public void RestOnboardingCopiesHiddenStateAndMapsOnlyItsLiveComponents()
    {
        var prompt = Substitute.For<Discord.IGuildOnboardingPrompt>();
        var targetPrompt = Substitute.For<IGuildOnboardingPrompt>();
        var option = Substitute.For<Discord.IGuildOnboardingPromptOption>();
        var targetOption = Substitute.For<IGuildOnboardingPromptOption>();
        var prompts = new List<Discord.IGuildOnboardingPrompt> { prompt, null };
        var channels = new List<ulong> { 11, 12 };
        var info = A.NewRestOnboardingInfo(A.ModelOnboardingAuditLogModel(), null);
        A.RestOnboardingInfoPrompts(info) = prompts;
        A.RestOnboardingInfoDefaultChannelIds(info) = channels;
        A.RestOnboardingInfoIsEnabled(info) = false;
        var promptInfo = A.NewRestOnboardingPromptInfo(A.ModelOnboardingPromptAuditLogModel(), null);
        A.RestOnboardingPromptInfoTitle(promptInfo) = "";
        A.RestOnboardingPromptInfoIsRequired(promptInfo) = null;
        A.RestOnboardingPromptInfoIsSingleSelect(promptInfo) = false;
        A.RestOnboardingPromptInfoType(promptInfo) = (Discord.GuildOnboardingPromptType)99;
        A.RestOnboardingPromptInfoOptions(promptInfo) = new[] { option, null };
        Assert.Throws<NotSupportedException>(() => info.ToFluxer());
        Assert.Throws<NotSupportedException>(() => promptInfo.ToFluxer());
        var mapping = new FluxerAuditLogDataMapping
        {
            OnboardingPrompt = value => { Assert.Same(prompt, value); return targetPrompt; },
            OnboardingOption = value => { Assert.Same(option, value); return targetOption; }
        };
        var update = A.NewRestOnboardingUpdatedAuditLogData(info, info).ToFluxer(mapping);
        var created = A.NewRestOnboardingPromptCreatedAuditLogData(promptInfo).ToFluxer(mapping);
        var promptUpdate = A.NewRestOnboardingPromptUpdatedAuditLogData(promptInfo, null).ToFluxer(mapping);
        prompts.Clear(); channels.Clear();
        var before = A.TargetRestOnboardingUpdatedAuditLogDataBefore(update);
        var after = A.TargetRestOnboardingUpdatedAuditLogDataAfter(update);
        Assert.NotSame(before, after);
        Assert.Equal(false, A.TargetRestOnboardingInfoIsEnabled(before));
        Assert.Equal(new[] { 11UL, 12UL }, A.TargetRestOnboardingInfoDefaultChannelIds(before));
        Assert.Same(targetPrompt, A.TargetRestOnboardingInfoPrompts(before).First());
        Assert.Null(A.TargetRestOnboardingInfoPrompts(before).Last());
        var copied = A.TargetRestOnboardingPromptCreatedAuditLogDataData(created);
        Assert.Equal("", A.TargetRestOnboardingPromptInfoTitle(copied));
        Assert.Null(A.TargetRestOnboardingPromptInfoIsRequired(copied));
        Assert.Equal(false, A.TargetRestOnboardingPromptInfoIsSingleSelect(copied));
        Assert.Equal((GuildOnboardingPromptType)99, A.TargetRestOnboardingPromptInfoType(copied));
        Assert.Same(targetOption, A.TargetRestOnboardingPromptInfoOptions(copied).First());
        Assert.Null(A.TargetRestOnboardingPromptInfoOptions(copied).Last());
        Assert.Null(A.TargetRestOnboardingPromptUpdatedAuditLogDataAfter(promptUpdate));
    }

    [Fact]
    public void SocketNestedSnapshotsAreIndependentAndRejectDerivedInfoStateLoss()
    {
        var source = A.FixtureSocketIntegrationInfo();
        var scopes = new List<string> { "scope", null };
        source.Name = ""; source.Enabled = false; source.Scopes = scopes;
        var update = A.FixtureSocketIntegrationUpdatedAuditLogData();
        A.SourceSocketIntegrationUpdatedAuditLogDataBefore(update) = source;
        A.SourceSocketIntegrationUpdatedAuditLogDataAfter(update) = source;
        var target = update.ToFluxer();
        scopes.Clear(); source.Name = "changed";
        Assert.NotSame(target.Before, target.After);
        Assert.Equal("", target.Before.Name);
        Assert.Equal(false, target.After.Enabled);
        Assert.Equal(new[] { "scope", null }, target.After.Scopes);
        Assert.Throws<NotSupportedException>(() => new DerivedGuildInfo().ToFluxer());

        D.SocketChannelInfo channel = default;
        A.SourceSocketChannelInfoRTCRegion(ref channel) = "region";
        A.SourceSocketChannelInfoDefaultReactionEmoji(ref channel) = new Discord.Emote(77, "name", true);
        var copiedChannel = channel.ToFluxer();
        Assert.Equal("region", copiedChannel.RTCRegion);
        Assert.Equal("name", Assert.IsType<Emote>(copiedChannel.DefaultReactionEmoji).Name);
        Assert.True(Assert.IsType<Emote>(copiedChannel.DefaultReactionEmoji).Animated);
    }

    [Fact]
    public void SocketOnboardingPreservesHiddenStateAndMappedCollections()
    {
        var source = A.FixtureSocketOnboardingInfo();
        var prompt = Substitute.For<Discord.IGuildOnboardingPrompt>();
        var mapped = Substitute.For<IGuildOnboardingPrompt>();
        var prompts = new List<Discord.IGuildOnboardingPrompt> { prompt };
        A.SourceSocketOnboardingInfoPrompts(source) = prompts;
        A.SourceSocketOnboardingInfoDefaultChannelIds(source) = Array.Empty<ulong>();
        A.SourceSocketOnboardingInfoIsEnabled(source) = false;
        var action = A.FixtureSocketOnboardingUpdatedAuditLogData();
        A.SourceSocketOnboardingUpdatedAuditLogDataBefore(action) = source;
        var target = action.ToFluxer(new FluxerSocketAuditLogMapping
        {
            Rest = new FluxerAuditLogDataMapping { OnboardingPrompt = _ => mapped }
        });
        prompts.Clear();
        var before = A.TargetSocketOnboardingUpdatedAuditLogDataBefore(target);
        Assert.Same(mapped, Assert.Single(A.TargetSocketOnboardingInfoPrompts(before)));
        Assert.Empty(A.TargetSocketOnboardingInfoDefaultChannelIds(before));
        Assert.Equal(false, A.TargetSocketOnboardingInfoIsEnabled(before));
        Assert.Null(A.TargetSocketOnboardingUpdatedAuditLogDataAfter(target));
    }

    [Fact]
    public void RestEntryCopiesEveryExposedValueOntoOnlyTheSuppliedTargetClient()
    {
        using var targetClient = new FR.DiscordRestClient();
        var model = A.ModelAuditLogEntry();
        A.EntryId(model, 1234567);
        A.EntryAction(model, (Discord.ActionType)12345);
        A.EntryReason(model, "");
        var sourceActor = Substitute.For<Discord.IUser>();
        var targetActor = Substitute.For<IUser>();
        var source = A.RestEntry(null, A.FullLog(), model, sourceActor);
        A.RestEntryData(source) = B.EmoteCreateAuditLogData(77, "historical");
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(targetClient));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(targetClient,
            new FluxerAuditLogDataMapping { User = _ => null }));
        var mapping = new FluxerAuditLogDataMapping { User = _ => targetActor };
        var target = Assert.IsType<FR.RestAuditLogEntry>(((Discord.IAuditLogEntry)source).ToFluxer(targetClient,
            new FluxerAuditLogEntryMapping { Data = mapping }));
        Assert.Same(targetClient, target.Fluxer);
        Assert.Equal(source.Id, target.Id);
        Assert.Equal(source.CreatedAt, target.CreatedAt);
        Assert.Equal((ActionType)12345, target.Action);
        Assert.Equal("", target.Reason);
        Assert.Same(targetActor, target.User);
        Assert.Equal(77UL, Assert.IsType<FR.EmoteCreateAuditLogData>(target.Data).EmoteId);
        Assert.NotSame(source.Data, target.Data);
        Assert.Null(target.RawTargetId);
        Assert.Throws<ArgumentNullException>(() => source.ToFluxer(null, mapping));
    }

    [Fact]
    public void SocketEntryPreservesSocketDataKindActorAndTargetClientBoundary()
    {
        using var originalClient = new D.DiscordSocketClient();
        using var targetClient = new F.DiscordSocketClient();
        using var wrongTarget = new FR.DiscordRestClient();
        var model = A.SocketEntryModel();
        A.EntryId(model, 98765);
        A.EntryAction(model, (Discord.ActionType)12345);
        A.EntryReason(model, null);
        var source = A.SocketEntry(originalClient, model);
        var sourceActor = A.User(originalClient, 77);
        var targetActor = new F.SocketUnknownUser(targetClient, 177);
        A.SocketEntryUser(source) = sourceActor;
        var sourceData = A.FixtureSocketEmoteCreateAuditLogData();
        A.SourceSocketEmoteCreateAuditLogDataEmoteId(sourceData) = 22;
        A.SourceSocketEmoteCreateAuditLogDataName(sourceData) = "historical";
        A.SocketEntryData(source) = sourceData;
        var mapping = new FluxerSocketAuditLogMapping { CachedUser = actor =>
        {
            Assert.Same(sourceActor, actor);
            return targetActor;
        } };
        var entryMapping = new FluxerAuditLogEntryMapping { Socket = mapping };
        var target = Assert.IsType<F.SocketAuditLogEntry>(((Discord.IAuditLogEntry)source).ToFluxer(targetClient, entryMapping));
        Assert.Same(targetClient, target.Fluxer);
        Assert.Same(targetActor, target.User);
        Assert.Same(targetActor, ((IAuditLogEntry)target).User);
        Assert.Equal(source.Id, target.Id);
        Assert.Equal((ActionType)12345, target.Action);
        Assert.Null(target.Reason);
        Assert.Null(target.RawTargetId);
        Assert.Equal(22UL, Assert.IsType<F.SocketEmoteCreateAuditLogData>(target.Data).EmoteId);
        Assert.Throws<FluxerMappingException>(() => ((Discord.IAuditLogEntry)source).ToFluxer(wrongTarget, entryMapping));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(targetClient));
    }

    [Fact]
    public void EmptyInfoMarkerRequiresItsApplicationMapperAndNeverClaimsAutomaticFieldCopy()
    {
        var source = new CustomInfo(7);
        var target = new TargetInfo(7);
        Assert.Same(target, ((Discord.IAuditLogInfoModel)source).ToFluxer(value =>
        {
            Assert.Same(source, value);
            return target;
        }));
        Assert.Throws<ArgumentNullException>(() => ((Discord.IAuditLogInfoModel)source).ToFluxer(null));
        Assert.Throws<FluxerMappingException>(() => ((Discord.IAuditLogInfoModel)source).ToFluxer(_ => null));
    }

    [Fact]
    public void CustomSocketDataAndEntriesRequireExplicitStateMappings()
    {
        var sourceData = new CustomSocketData(17);
        var targetData = new TargetSocketData(17);
        Assert.Throws<NotSupportedException>(() => ((D.ISocketAuditLogData)sourceData).ToFluxer());
        var socketMapping = new FluxerSocketAuditLogMapping { CustomData = value =>
        {
            Assert.Same(sourceData, value);
            return targetData;
        } };
        Assert.Same(targetData, ((D.ISocketAuditLogData)sourceData).ToFluxer(socketMapping));
        Assert.Same(targetData, ((Discord.IAuditLogData)sourceData).ToFluxer(
            new FluxerAuditLogDataMapping { Socket = socketMapping }));
        Assert.Throws<FluxerMappingException>(() => ((D.ISocketAuditLogData)sourceData).ToFluxer(
            new FluxerSocketAuditLogMapping { CustomData = _ => null }));

        using var targetClient = new FR.DiscordRestClient();
        var sourceEntry = new CustomEntry(23);
        var targetEntry = new TargetEntry(23);
        Assert.Throws<NotSupportedException>(() => ((Discord.IAuditLogEntry)sourceEntry).ToFluxer(targetClient));
        Assert.Same(targetEntry, ((Discord.IAuditLogEntry)sourceEntry).ToFluxer(targetClient,
            new FluxerAuditLogEntryMapping { CustomEntry = value =>
            {
                Assert.Same(sourceEntry, value);
                return targetEntry;
            } }));
        Assert.Equal(23, targetEntry.Token);
        Assert.Throws<FluxerMappingException>(() => ((Discord.IAuditLogEntry)sourceEntry).ToFluxer(targetClient,
            new FluxerAuditLogEntryMapping { CustomEntry = _ => null }));
    }

    private static FluxerSocketAuditLogMapping EmptySocketMapping() => new()
    {
        UserId = id => id,
        DownloadUser = _ => Task.FromResult<FR.RestUser>(null)
    };

    private sealed class DerivedGuildInfo : D.SocketGuildInfo { public int AdditionalState => 77; }
    private sealed class CustomInfo(int token) : Discord.IAuditLogInfoModel { public int Token { get; } = token; }
    private sealed class TargetInfo(int token) : IAuditLogInfoModel { public int Token { get; } = token; }
    private sealed class CustomSocketData(int token) : D.ISocketAuditLogData { public int Token { get; } = token; }
    private sealed class TargetSocketData(int token) : F.ISocketAuditLogData { public int Token { get; } = token; }
    private sealed class CustomEntry(int token) : Discord.IAuditLogEntry
    {
        public int Token { get; } = token;
        public ulong Id => 1;
        public DateTimeOffset CreatedAt => DateTimeOffset.UnixEpoch;
        public Discord.ActionType Action => default;
        public Discord.IAuditLogData Data => null;
        public Discord.IUser User => null;
        public string Reason => null;
    }
    private sealed class TargetEntry(int token) : IAuditLogEntry
    {
        public int Token { get; } = token;
        public ulong Id => 1;
        public DateTimeOffset CreatedAt => DateTimeOffset.UnixEpoch;
        public ActionType Action => default;
        public IAuditLogData Data => null;
        public IUser User => null;
        public string Reason => null;
    }
    [System.Runtime.CompilerServices.UnsafeAccessor(System.Runtime.CompilerServices.UnsafeAccessorKind.Constructor)]
    private static extern Discord.ForumTag NewForumTag(ulong id, string name, ulong? emojiId, string emojiName, bool moderated);
}

