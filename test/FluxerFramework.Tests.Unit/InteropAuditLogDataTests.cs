using System;
using System.Collections.Generic;
using System.Linq;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using D = Discord.Rest;
using F = FluxerFramework.Rest;
using A = FluxerFramework.Tests.InteropAuditLogDataSourceAccessors;

namespace FluxerFramework.Tests;

public sealed class InteropAuditLogDataTests
{
    [Fact]
    public void PrimitiveActionsKeepIdsCountsNamesAndConcreteKinds()
    {
        var created = Convert<F.EmoteCreateAuditLogData>(A.EmoteCreateAuditLogData(ulong.MaxValue, null));
        var deleted = Convert<F.EmoteDeleteAuditLogData>(A.EmoteDeleteAuditLogData(7, ""));
        var updated = Convert<F.EmoteUpdateAuditLogData>(A.EmoteUpdateAuditLogData(8, "before", "after"));
        Assert.Equal(ulong.MaxValue, created.EmoteId);
        Assert.Null(created.Name);
        Assert.Equal(7UL, deleted.EmoteId);
        Assert.Equal("", deleted.Name);
        Assert.Equal(8UL, updated.EmoteId);
        Assert.Equal("before", updated.OldName);
        Assert.Equal("after", updated.NewName);
        var moved = Convert<F.MemberMoveAuditLogData>(A.MemberMoveAuditLogData(ulong.MaxValue, -3));
        var disconnected = Convert<F.MemberDisconnectAuditLogData>(A.MemberDisconnectAuditLogData(0));
        var pruned = Convert<F.PruneAuditLogData>(A.PruneAuditLogData(-1, int.MaxValue));
        var bulk = Convert<F.MessageBulkDeleteAuditLogData>(A.MessageBulkDeleteAuditLogData(19, 5));
        Assert.Equal(ulong.MaxValue, moved.ChannelId);
        Assert.Equal(-3, moved.MemberCount);
        Assert.Equal(0, disconnected.MemberCount);
        Assert.Equal(-1, pruned.PruneDays);
        Assert.Equal(int.MaxValue, pruned.MembersRemoved);
        Assert.Equal(19UL, bulk.ChannelId);
        Assert.Equal(5, bulk.MessageCount);
        var status = Convert<F.VoiceChannelStatusUpdateAuditLogData>(A.VoiceChannelStatusUpdateAuditLogData("", 22));
        var statusDeleted = Convert<F.VoiceChannelStatusDeletedAuditLogData>(A.VoiceChannelStatusDeletedAuditLogData(23));
        Assert.Equal("", status.Status);
        Assert.Equal(22UL, status.ChannelId);
        Assert.Equal(23UL, statusDeleted.ChannelId);
    }

    [Fact]
    public void OverwriteActionsPreserveIndependentAllowDenyBitsAndHistoricalTargets()
    {
        var permissions = new Discord.OverwritePermissions(1UL << 54, 1UL << 63);
        var overwrite = new Discord.Overwrite(ulong.MaxValue, (Discord.PermissionTarget)19, permissions);
        var created = Convert<F.OverwriteCreateAuditLogData>(A.OverwriteCreateAuditLogData(11, overwrite));
        var deleted = Convert<F.OverwriteDeleteAuditLogData>(A.OverwriteDeleteAuditLogData(12, overwrite));
        var changed = Convert<F.OverwriteUpdateAuditLogData>(A.OverwriteUpdateAuditLogData(13, permissions,
            new Discord.OverwritePermissions(0, ulong.MaxValue), 14, Discord.PermissionTarget.User));
        Assert.Equal(11UL, created.ChannelId);
        Assert.Equal(12UL, deleted.ChannelId);
        Assert.Equal(ulong.MaxValue, created.Overwrite.TargetId);
        Assert.Equal((PermissionTarget)19, created.Overwrite.TargetType);
        Assert.Equal(1UL << 54, created.Overwrite.Permissions.AllowValue);
        Assert.Equal(1UL << 63, deleted.Overwrite.Permissions.DenyValue);
        Assert.Equal(13UL, changed.ChannelId);
        Assert.Equal(14UL, changed.OverwriteTargetId);
        Assert.Equal(PermissionTarget.User, changed.OverwriteType);
        Assert.Equal(1UL << 63, changed.OldPermissions.DenyValue);
        Assert.Equal(0UL, changed.NewPermissions.AllowValue);
        Assert.Equal(ulong.MaxValue, changed.NewPermissions.DenyValue);
    }

    [Fact]
    public void UserActionsRequireExplicitReferencesAndKeepSourceSpecificMetadata()
    {
        var sourceUser = Substitute.For<Discord.IUser>();
        var targetUser = Substitute.For<IUser>();
        var mapping = new FluxerAuditLogDataMapping { User = _ => targetUser };
        Assert.Same(targetUser, Convert<F.BanAuditLogData>(A.BanAuditLogData(sourceUser), mapping).Target);
        Assert.Same(targetUser, Convert<F.BotAddAuditLogData>(A.BotAddAuditLogData(sourceUser), mapping).Target);
        Assert.Same(targetUser, Convert<F.UnbanAuditLogData>(A.UnbanAuditLogData(sourceUser), mapping).Target);
        var pinned = Convert<F.MessagePinAuditLogData>(A.MessagePinAuditLogData(51, 52, sourceUser), mapping);
        var unpinned = Convert<F.MessageUnpinAuditLogData>(A.MessageUnpinAuditLogData(53, 54, sourceUser), mapping);
        Assert.Same(targetUser, pinned.Target);
        Assert.Equal(51UL, pinned.MessageId);
        Assert.Equal(52UL, pinned.ChannelId);
        Assert.Same(targetUser, unpinned.Target);
        Assert.Equal(53UL, unpinned.MessageId);
        Assert.Equal(54UL, unpinned.ChannelId);
        var kicked = Convert<F.KickAuditLogData>(A.Kick(A.RestUser(null, 55), "historical integration"), mapping);
        Assert.Same(targetUser, kicked.Target);
        Assert.Equal("historical integration", kicked.IntegrationType);
    }

    [Fact]
    public void MissingOrNullLiveMappingsFailAndAbsentReferencesDoNotInvokeMappers()
    {
        var source = A.BanAuditLogData(Substitute.For<Discord.IUser>());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerAuditLogDataMapping { User = _ => null }));
        var absent = A.BanAuditLogData(null).ToFluxer(new FluxerAuditLogDataMapping
            { User = _ => throw new InvalidOperationException("must not map null") });
        Assert.Null(absent.Target);
        Assert.Null(A.MessagePinAuditLogData(1, 2, null).ToFluxer().Target);
        Assert.Null(A.MessageUnpinAuditLogData(1, 2, null).ToFluxer().Target);
        Assert.Null(A.Kick(null, null).ToFluxer().Target);
    }

    [Fact]
    public void MessageDeletionKeepsOriginalAuthorWithoutInventingAMessageId()
    {
        var sourceUser = Substitute.For<Discord.IUser>();
        sourceUser.Id.Returns(999UL);
        var targetUser = Substitute.For<IUser>();
        var source = A.MessageDelete(123, 4, sourceUser);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var target = Convert<F.MessageDeleteAuditLogData>(source, new FluxerAuditLogDataMapping { User = user =>
        {
            Assert.Same(sourceUser, user);
            return targetUser;
        } });
        Assert.Equal(123UL, target.ChannelId);
        Assert.Equal(4, target.MessageCount);
        Assert.Same(targetUser, target.Target);
        Assert.Null(target.MessageId);
        Assert.Null(A.MessageDelete(1, 2, null).ToFluxer().Target);
    }

    [Fact]
    public void MemberRoleEditsCopyCollectionsAndKeepEveryHistoricalFlag()
    {
        var first = A.MemberRoleEditInfo(null, ulong.MaxValue, true, true);
        var second = A.MemberRoleEditInfo("", 0, false, false);
        var roles = new List<D.MemberRoleEditInfo> { first, second };
        var sourceUser = Substitute.For<Discord.IUser>();
        var targetUser = Substitute.For<IUser>();
        var source = A.MemberRoleAuditLogData(roles, sourceUser, "");
        var target = Convert<F.MemberRoleAuditLogData>(source, new FluxerAuditLogDataMapping { User = _ => targetUser });
        roles.Clear();
        Assert.Same(targetUser, target.Target);
        Assert.Equal("", target.IntegrationType);
        Assert.Collection(target.Roles,
            role => { Assert.Null(role.Name); Assert.Equal(ulong.MaxValue, role.RoleId); Assert.True(role.Added); Assert.True(role.Removed); },
            role => { Assert.Equal("", role.Name); Assert.Equal(0UL, role.RoleId); Assert.False(role.Added); Assert.False(role.Removed); });
        Assert.Null(A.MemberRoleAuditLogData(null, null, null).ToFluxer().Roles);
        Assert.Empty(A.MemberRoleAuditLogData(Array.Empty<D.MemberRoleEditInfo>(), null, null).ToFluxer().Roles);
    }

    [Fact]
    public void MemberInfoKeepsNullableFalseValuesAndTimestampOffset()
    {
        D.MemberInfo before = default;
        A.MemberInfoNickname(ref before) = "";
        A.MemberInfoDeaf(ref before) = false;
        A.MemberInfoMute(ref before) = null;
        var timeout = new DateTimeOffset(2026, 11, 7, 12, 34, 56, TimeSpan.FromHours(9)).AddTicks(7);
        A.MemberInfoTimedOutUntil(ref before) = timeout;
        var targetUser = Substitute.For<IUser>();
        var changed = Convert<F.MemberUpdateAuditLogData>(A.MemberUpdateAuditLogData(Substitute.For<Discord.IUser>(), before, default),
            new FluxerAuditLogDataMapping { User = _ => targetUser });
        Assert.Same(targetUser, changed.Target);
        Assert.Equal("", changed.Before.Nickname);
        Assert.Equal(false, changed.Before.Deaf);
        Assert.Null(changed.Before.Mute);
        Assert.Equal(timeout, changed.Before.TimedOutUntil);
        Assert.Equal(timeout.Offset, changed.Before.TimedOutUntil.Value.Offset);
        Assert.Equal(timeout.Ticks, changed.Before.TimedOutUntil.Value.Ticks);
        Assert.Null(changed.After.Nickname);
        Assert.Null(changed.After.Deaf);
        Assert.Null(changed.After.TimedOutUntil);
    }

    [Fact]
    public void RoleGroupsKeepAllColorsPermissionsAndNullableSettings()
    {
        D.RoleEditInfo info = default;
        A.RoleEditInfoColors(ref info) = new Discord.RoleColors(new Discord.Color(0), new Discord.Color(2), null);
        A.RoleEditInfoMentionable(ref info) = false;
        A.RoleEditInfoHoist(ref info) = null;
        A.RoleEditInfoName(ref info) = "";
        A.RoleEditInfoPermissions(ref info) = new Discord.GuildPermissions(1UL << 63);
        A.RoleEditInfoIconId(ref info) = "historical icon";
        var created = Convert<F.RoleCreateAuditLogData>(A.RoleCreateAuditLogData(11, info));
        var deleted = Convert<F.RoleDeleteAuditLogData>(A.RoleDeleteAuditLogData(12, info));
        var updated = Convert<F.RoleUpdateAuditLogData>(A.RoleUpdateAuditLogData(13, default, info));
        Assert.Equal(11UL, created.RoleId);
        Assert.Equal(12UL, deleted.RoleId);
        Assert.Equal(13UL, updated.RoleId);
        Assert.Equal(0U, created.Properties.Colors.Value.PrimaryColor.RawValue);
        Assert.Equal(2U, created.Properties.Colors.Value.SecondaryColor.Value.RawValue);
        Assert.Null(created.Properties.Colors.Value.TertiaryColor);
        Assert.Equal(false, created.Properties.Mentionable);
        Assert.Null(created.Properties.Hoist);
        Assert.Equal("", deleted.Properties.Name);
        Assert.Equal(1UL << 63, deleted.Properties.Permissions.Value.RawValue);
        Assert.Equal("historical icon", updated.After.IconId);
        Assert.Null(updated.Before.Colors);
        Assert.Null(updated.Before.Permissions);
    }

    [Fact]
    public void InviteInfoAndActionGroupsRetainDefaultVersusExplicitValues()
    {
        D.InviteInfo info = default;
        A.InviteInfoMaxAge(ref info) = 0;
        A.InviteInfoCode(ref info) = "";
        A.InviteInfoTemporary(ref info) = false;
        A.InviteInfoChannelId(ref info) = ulong.MaxValue;
        A.InviteInfoMaxUses(ref info) = null;
        A.InviteInfoCreatorId(ref info) = 77;
        var updated = Convert<F.InviteUpdateAuditLogData>(A.InviteUpdateAuditLogData(default, info));
        Assert.Null(updated.Before.MaxAge);
        Assert.Null(updated.Before.Code);
        Assert.Equal(0, updated.After.MaxAge);
        Assert.Equal("", updated.After.Code);
        Assert.Equal(false, updated.After.Temporary);
        Assert.Equal((ulong?)ulong.MaxValue, updated.After.ChannelId);
        Assert.Null(updated.After.MaxUses);
        Assert.Equal((ulong?)77UL, updated.After.CreatorId);
        var model = InviteModel();
        var sourceUser = Substitute.For<Discord.IUser>();
        var targetUser = Substitute.For<IUser>();
        var mapping = new FluxerAuditLogDataMapping { User = _ => targetUser };
        var created = Convert<F.InviteCreateAuditLogData>(A.InviteCreateAuditLogData(model, sourceUser), mapping);
        var deleted = Convert<F.InviteDeleteAuditLogData>(A.InviteDeleteAuditLogData(model, sourceUser), mapping);
        Assert.Equal(60, created.MaxAge);
        Assert.Equal("historical", created.Code);
        Assert.Equal(4, created.Uses);
        Assert.Equal(5, deleted.MaxUses);
        Assert.Equal(88UL, deleted.ChannelId);
        Assert.True(deleted.Temporary);
        Assert.Same(targetUser, created.Creator);
        Assert.Same(targetUser, deleted.Creator);
    }

    [Fact]
    public void StickerGroupsCopyMutableInfoObjectsAndKeepNullChildren()
    {
        var info = A.StickerInfo(A.StickerInfoAuditLogModel());
        info.Name = "before"; info.Tags = ""; info.Description = null;
        var created = Convert<F.StickerCreatedAuditLogData>(A.StickerCreatedAuditLogData(1, info));
        var deleted = Convert<F.StickerDeletedAuditLogData>(A.StickerDeletedAuditLogData(2, info));
        var updated = Convert<F.StickerUpdatedAuditLogData>(A.StickerUpdatedAuditLogData(3, info, info));
        info.Name = "after"; info.Tags = "changed";
        Assert.Equal(1UL, created.StickerId);
        Assert.Equal(2UL, deleted.StickerId);
        Assert.Equal(3UL, updated.StickerId);
        Assert.NotSame(info, created.Data);
        Assert.NotSame(updated.Before, updated.After);
        Assert.Equal("before", created.Data.Name);
        Assert.Equal("", deleted.Data.Tags);
        Assert.Null(updated.After.Description);
        updated.Before.Name = "target changed";
        Assert.Equal("before", updated.After.Name);
        Assert.Null(A.StickerCreatedAuditLogData(1, null).ToFluxer().Data);
        Assert.Null(A.StickerDeletedAuditLogData(1, null).ToFluxer().Data);
        Assert.Null(A.StickerUpdatedAuditLogData(1, null, null).ToFluxer().Before);
    }

    [Fact]
    public void IntegrationGroupsCopyMutableScopesAndMapLiveIntegrationExplicitly()
    {
        var scopes = new List<string> { "scope", null };
        var info = A.IntegrationInfo(A.IntegrationInfoAuditLogModel());
        info.Name = ""; info.Type = "type"; info.Enabled = false; info.Syncing = null;
        info.RoleId = ulong.MaxValue; info.EnableEmojis = true;
        info.ExpireBehavior = (Discord.IntegrationExpireBehavior)123;
        info.ExpireGracePeriod = 0; info.Scopes = scopes;
        var sourceLive = Substitute.For<Discord.IIntegration>();
        var targetLive = Substitute.For<IIntegration>();
        var source = A.IntegrationCreatedAuditLogData(info, sourceLive);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var mapping = new FluxerAuditLogDataMapping { Integration = _ => targetLive };
        var created = Convert<F.IntegrationCreatedAuditLogData>(source, mapping);
        var deleted = Convert<F.IntegrationDeletedAuditLogData>(A.IntegrationDeletedAuditLogData(info));
        var updated = Convert<F.IntegrationUpdatedAuditLogData>(A.IntegrationUpdatedAuditLogData(info, info, sourceLive), mapping);
        scopes.Clear(); info.Name = "changed";
        Assert.Same(targetLive, created.Integration);
        Assert.Same(targetLive, updated.Integration);
        Assert.Equal("", created.Data.Name);
        Assert.Equal("type", created.Data.Type);
        Assert.Equal(false, created.Data.Enabled);
        Assert.Null(created.Data.Syncing);
        Assert.Equal((ulong?)ulong.MaxValue, created.Data.RoleId);
        Assert.Equal(true, created.Data.EnableEmojis);
        Assert.Equal((IntegrationExpireBehavior)123, created.Data.ExpireBehavior);
        Assert.Equal(0, created.Data.ExpireGracePeriod);
        Assert.Equal(new[] { "scope", null }, deleted.Data.Scopes);
        Assert.NotSame(updated.Before, updated.After);
        Assert.Null(A.IntegrationDeletedAuditLogData(null).ToFluxer().Data);
        info.Scopes = null;
        Assert.Null(info.ToFluxer().Scopes);
        info.Scopes = Array.Empty<string>();
        Assert.Empty(info.ToFluxer().Scopes);
    }

    [Fact]
    public void StageGroupsRetainUserReferencesOnlyThroughExplicitMapping()
    {
        var sourceUser = Substitute.For<Discord.IUser>();
        var targetUser = Substitute.For<IUser>();
        var sourceInfo = A.StageInfo(sourceUser, null, "");
        Assert.Throws<NotSupportedException>(() => sourceInfo.ToFluxer());
        var mapping = new FluxerAuditLogDataMapping { User = _ => targetUser };
        var created = Convert<F.StageInstanceCreateAuditLogData>(A.StageInstanceCreateAuditLogData("created", (Discord.StagePrivacyLevel)99, sourceUser, 1), mapping);
        var deleted = Convert<F.StageInstanceDeleteAuditLogData>(A.StageInstanceDeleteAuditLogData(null, Discord.StagePrivacyLevel.GuildOnly, null, 2));
        var updated = Convert<F.StageInstanceUpdatedAuditLogData>(A.StageInstanceUpdatedAuditLogData(3, sourceInfo, null), mapping);
        Assert.Same(targetUser, created.User);
        Assert.Equal((StagePrivacyLevel)99, created.PrivacyLevel);
        Assert.Equal("created", created.Topic);
        Assert.Equal(1UL, created.StageChannelId);
        Assert.Null(deleted.User);
        Assert.Null(deleted.Topic);
        Assert.Equal(2UL, deleted.StageChannelId);
        Assert.Equal(3UL, updated.StageChannelId);
        Assert.Equal("", updated.Before.Topic);
        Assert.Null(updated.Before.PrivacyLevel);
        Assert.Same(targetUser, updated.Before.User);
        Assert.Null(updated.After);
    }

    [Fact]
    public void PermissionChangesCopyEachPermissionAndPreserveNullVersusEmptyCollections()
    {
        var permission = new Discord.ApplicationCommandPermission(11, (Discord.ApplicationCommandPermissionTarget)99, false);
        var before = new List<Discord.ApplicationCommandPermission> { permission, null };
        var after = new List<Discord.ApplicationCommandPermission>();
        var sourceCommand = Substitute.For<Discord.IApplicationCommand>();
        var targetCommand = Substitute.For<IApplicationCommand>();
        var source = A.CommandPermissionUpdateAuditLogData(before, after, sourceCommand, ulong.MaxValue);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var target = Convert<F.CommandPermissionUpdateAuditLogData>(source,
            new FluxerAuditLogDataMapping { ApplicationCommand = _ => targetCommand });
        before.Clear(); after.Add(permission); source.ApplicationId = 0;
        Assert.Equal(ulong.MaxValue, target.ApplicationId);
        Assert.Same(targetCommand, target.ApplicationCommand);
        Assert.NotSame(permission, target.Before.First());
        Assert.Equal(11UL, target.Before.First().TargetId);
        Assert.Equal((ApplicationCommandPermissionTarget)99, target.Before.First().TargetType);
        Assert.False(target.Before.First().Permission);
        Assert.Null(target.Before.Last());
        Assert.Empty(target.After);
        Assert.Null(A.CommandPermissionUpdateAuditLogData(null, null, null, 1).ToFluxer().Before);
    }

    [Fact]
    public void ThreadGroupsCopyTagsAndKeepCompleteNullableBeforeAfterState()
    {
        var tags = new[] { 11UL, ulong.MaxValue };
        var model = ThreadModel(tags);
        var info = A.ThreadInfo(model);
        var sourceThread = Substitute.For<Discord.IThreadChannel>();
        var targetThread = Substitute.For<IThreadChannel>();
        var mapping = new FluxerAuditLogDataMapping { Thread = _ => targetThread };
        var source = A.ThreadCreateAuditLogData(sourceThread, 1, model);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var created = Convert<F.ThreadCreateAuditLogData>(source, mapping);
        var deleted = Convert<F.ThreadDeleteAuditLogData>(A.ThreadDeleteAuditLogData(2, model));
        var updated = Convert<F.ThreadUpdateAuditLogData>(A.ThreadUpdateAuditLogData(sourceThread, (Discord.ThreadType)99, info, null), mapping);
        tags[0] = 999;
        Assert.Same(targetThread, created.Thread);
        Assert.Same(targetThread, updated.Thread);
        Assert.Equal(1UL, created.ThreadId);
        Assert.Equal(2UL, deleted.ThreadId);
        Assert.Equal("", created.ThreadName);
        Assert.True(created.IsArchived);
        Assert.False(created.IsLocked);
        Assert.Equal((ThreadType)99, created.ThreadType);
        Assert.Equal((ThreadArchiveDuration)123, created.AutoArchiveDuration);
        Assert.Null(created.SlowModeInterval);
        Assert.Equal((ChannelFlags)(1 << 10), deleted.Flags);
        Assert.Equal(new[] { 11UL, ulong.MaxValue }, created.AppliedTags);
        Assert.Equal(new[] { 11UL, ulong.MaxValue }, deleted.AppliedTags);
        Assert.Equal(new[] { 11UL, ulong.MaxValue }, updated.Before.AppliedTags);
        Assert.Equal((ThreadType)99, updated.ThreadType);
        Assert.Null(updated.After);
        var absent = A.ThreadInfo(A.ThreadInfoAuditLogModel()).ToFluxer();
        Assert.Null(absent.AppliedTags);
        Assert.Null(absent.IsArchived);
        Assert.Null(absent.AutoArchiveDuration);
    }

    [Fact]
    public void ScheduledEventGroupsKeepOffsetDatesNullableFieldsAndExplicitLiveReferences()
    {
        var model = ScheduledModel();
        var sourceInfo = A.ScheduledEventInfo(model);
        var sourceEvent = Substitute.For<Discord.IGuildScheduledEvent>();
        var targetEvent = Substitute.For<IGuildScheduledEvent>();
        var mapping = new FluxerAuditLogDataMapping { ScheduledEvent = _ => targetEvent };
        var source = A.ScheduledEventCreateAuditLogData(1, model, sourceEvent);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var created = Convert<F.ScheduledEventCreateAuditLogData>(source, mapping);
        var deleted = Convert<F.ScheduledEventDeleteAuditLogData>(A.ScheduledEventDeleteAuditLogData(2, model));
        var updated = Convert<F.ScheduledEventUpdateAuditLogData>(A.ScheduledEventUpdateAuditLogData(3, sourceInfo, null, sourceEvent), mapping);
        Assert.Same(targetEvent, created.ScheduledEvent);
        Assert.Same(targetEvent, updated.ScheduledEvent);
        Assert.Equal(1UL, created.Id);
        Assert.Equal(2UL, deleted.Id);
        Assert.Equal(3UL, updated.Id);
        Assert.Equal((ulong?)11UL, created.ChannelId);
        Assert.Equal("", created.Name);
        Assert.Null(created.Description);
        Assert.Equal(TimeSpan.FromHours(9), created.ScheduledStartTime.Value.Offset);
        Assert.Equal(7, created.ScheduledStartTime.Value.Ticks % TimeSpan.TicksPerSecond);
        Assert.Null(deleted.ScheduledEndTime);
        Assert.Equal((GuildScheduledEventPrivacyLevel)99, created.PrivacyLevel);
        Assert.Equal((GuildScheduledEventStatus)98, deleted.Status);
        Assert.Equal((GuildScheduledEventType)97, updated.Before.EntityType);
        Assert.Equal((ulong?)ulong.MaxValue, updated.Before.EntityId);
        Assert.Equal("location", updated.Before.Location);
        Assert.Equal("image", updated.Before.Image);
        Assert.Null(updated.After);
        var absent = A.ScheduledEventInfo(A.ScheduledEventInfoAuditLogModel()).ToFluxer();
        Assert.Null(absent.PrivacyLevel);
        Assert.Null(absent.EntityType);
        Assert.Null(absent.ScheduledStartTime);
    }

    [Fact]
    public void WebhookGroupsKeepAllSnapshotFieldsWithoutRetainingTheOriginalWebhook()
    {
        var model = A.WebhookInfoAuditLogModel();
        A.WebhookInfoAuditLogModelName(model, "");
        A.WebhookInfoAuditLogModelChannelId(model, 44);
        A.WebhookInfoAuditLogModelAvatarHash(model, null);
        A.WebhookInfoAuditLogModelType(model, (Discord.WebhookType)99);
        D.WebhookInfo info = default;
        A.WebhookInfoName(ref info) = "before";
        A.WebhookInfoChannelId(ref info) = null;
        A.WebhookInfoAvatar(ref info) = "";
        var sourceWebhook = Substitute.For<Discord.IWebhook>();
        var targetWebhook = Substitute.For<IWebhook>();
        var mapping = new FluxerAuditLogDataMapping { Webhook = _ => targetWebhook };
        var source = A.WebhookCreateAuditLogData(sourceWebhook, 1, model);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var created = Convert<F.WebhookCreateAuditLogData>(source, mapping);
        var deleted = Convert<F.WebhookDeleteAuditLogData>(A.WebhookDeleteAuditLogData(2, model));
        var updated = Convert<F.WebhookUpdateAuditLogData>(A.WebhookUpdateAuditLogData(sourceWebhook, info, default), mapping);
        Assert.Same(targetWebhook, created.Webhook);
        Assert.Same(targetWebhook, updated.Webhook);
        Assert.Equal(1UL, created.WebhookId);
        Assert.Equal(2UL, deleted.WebhookId);
        Assert.Equal(44UL, created.ChannelId);
        Assert.Equal((WebhookType)99, deleted.Type);
        Assert.Equal("", deleted.Name);
        Assert.Null(created.Avatar);
        Assert.Equal("before", updated.Before.Name);
        Assert.Null(updated.Before.ChannelId);
        Assert.Equal("", updated.Before.Avatar);
        Assert.Null(updated.After.Name);
    }

    [Fact]
    public void AutoModActionsKeepOptionalChannelAndDoNotNormalizeMutableValues()
    {
        var blockedSource = A.AutoModBlockedMessageAuditLogData(11, "", (Discord.AutoModTriggerType)99);
        var flaggedSource = A.AutoModFlaggedMessageAuditLogData(null, null, (Discord.AutoModTriggerType)98);
        flaggedSource.ChannelId = null;
        var timeoutSource = A.AutoModTimeoutUserAuditLogData(12, "rule", (Discord.AutoModTriggerType)97);
        var blocked = Convert<F.AutoModBlockedMessageAuditLogData>(blockedSource);
        var flagged = Convert<F.AutoModFlaggedMessageAuditLogData>(flaggedSource);
        var timeout = Convert<F.AutoModTimeoutUserAuditLogData>(timeoutSource);
        blockedSource.AutoModRuleName = "changed"; timeoutSource.ChannelId = 0;
        Assert.Equal(11UL, blocked.ChannelId);
        Assert.Equal("", blocked.AutoModRuleName);
        Assert.Equal((AutoModTriggerType)99, blocked.AutoModRuleTriggerType);
        Assert.Null(flagged.ChannelId);
        Assert.Null(flagged.AutoModRuleName);
        Assert.Equal((AutoModTriggerType)98, flagged.AutoModRuleTriggerType);
        Assert.Equal(12UL, timeout.ChannelId);
        Assert.Equal("rule", timeout.AutoModRuleName);
        Assert.Equal((AutoModTriggerType)97, timeout.AutoModRuleTriggerType);
    }

    [Fact]
    public void UnknownAuditDataRequiresExplicitMappingAndRejectsNullMappedState()
    {
        var source = new OriginalCustomData(17);
        Assert.Throws<NotSupportedException>(() => ((Discord.IAuditLogData)source).ToFluxer());
        var target = new TargetCustomData(17);
        var actual = ((Discord.IAuditLogData)source).ToFluxer(new FluxerAuditLogDataMapping { CustomData = value =>
        {
            Assert.Same(source, value);
            return target;
        } });
        Assert.Same(target, actual);
        Assert.Equal(17, Assert.IsType<TargetCustomData>(actual).Token);
        Assert.Throws<FluxerMappingException>(() => ((Discord.IAuditLogData)source).ToFluxer(
            new FluxerAuditLogDataMapping { CustomData = _ => null }));
        Assert.Throws<ArgumentNullException>(() => ((Discord.IAuditLogData)null).ToFluxer());
    }

    private static T Convert<T>(Discord.IAuditLogData value, FluxerAuditLogDataMapping mapping = null)
        => Assert.IsType<T>(value.ToFluxer(mapping));

    private static object InviteModel()
    {
        var model = A.InviteInfoAuditLogModel();
        A.InviteInfoAuditLogModelMaxAge(model, 60);
        A.InviteInfoAuditLogModelCode(model, "historical");
        A.InviteInfoAuditLogModelTemporary(model, true);
        A.InviteInfoAuditLogModelChannelId(model, 88);
        A.InviteInfoAuditLogModelUses(model, 4);
        A.InviteInfoAuditLogModelMaxUses(model, 5);
        return model;
    }

    private static object ThreadModel(ulong[] tags)
    {
        var model = A.ThreadInfoAuditLogModel();
        A.ThreadInfoAuditLogModelName(model, "");
        A.ThreadInfoAuditLogModelType(model, (Discord.ThreadType)99);
        A.ThreadInfoAuditLogModelIsArchived(model, true);
        A.ThreadInfoAuditLogModelIsLocked(model, false);
        A.ThreadInfoAuditLogModelArchiveDuration(model, (Discord.ThreadArchiveDuration)123);
        A.ThreadInfoAuditLogModelSlowModeInterval(model, null);
        A.ThreadInfoAuditLogModelChannelFlags(model, (Discord.ChannelFlags)(1 << 10));
        A.ThreadInfoAuditLogModelAppliedTags(model, tags);
        return model;
    }

    private static object ScheduledModel()
    {
        var model = A.ScheduledEventInfoAuditLogModel();
        A.ScheduledEventInfoAuditLogModelChannelId(model, 11);
        A.ScheduledEventInfoAuditLogModelName(model, "");
        A.ScheduledEventInfoAuditLogModelDescription(model, null);
        A.ScheduledEventInfoAuditLogModelStartTime(model, new DateTimeOffset(2026, 11, 7, 12, 34, 56, TimeSpan.FromHours(9)).AddTicks(7));
        A.ScheduledEventInfoAuditLogModelEndTime(model, null);
        A.ScheduledEventInfoAuditLogModelPrivacyLevel(model, (Discord.GuildScheduledEventPrivacyLevel)99);
        A.ScheduledEventInfoAuditLogModelEventStatus(model, (Discord.GuildScheduledEventStatus)98);
        A.ScheduledEventInfoAuditLogModelEventType(model, (Discord.GuildScheduledEventType)97);
        A.ScheduledEventInfoAuditLogModelEntityId(model, ulong.MaxValue);
        A.ScheduledEventInfoAuditLogModelLocation(model, "location");
        A.ScheduledEventInfoAuditLogModelImage(model, "image");
        return model;
    }

    private sealed class OriginalCustomData(int token) : Discord.IAuditLogData { public int Token { get; } = token; }
    private sealed class TargetCustomData(int token) : IAuditLogData { public int Token { get; } = token; }
}

