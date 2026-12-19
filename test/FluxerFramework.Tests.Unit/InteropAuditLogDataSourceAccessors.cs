#nullable enable

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using D = Discord.Rest;

namespace FluxerFramework.Tests;

// Original 3.20.2 fixture construction is fixed to its exact signatures. .NET 10
// UnsafeAccessorType binds inaccessible model types; no reflection or client is used.
internal static class InteropAuditLogDataSourceAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.EmoteCreateAuditLogData EmoteCreateAuditLogData(ulong id, string name);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.EmoteDeleteAuditLogData EmoteDeleteAuditLogData(ulong id, string name);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.EmoteUpdateAuditLogData EmoteUpdateAuditLogData(ulong id, string oldName, string newName);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MemberMoveAuditLogData MemberMoveAuditLogData(ulong channelId, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MemberDisconnectAuditLogData MemberDisconnectAuditLogData(int count);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.PruneAuditLogData PruneAuditLogData(int days, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MessageBulkDeleteAuditLogData MessageBulkDeleteAuditLogData(ulong channelId, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MessagePinAuditLogData MessagePinAuditLogData(ulong messageId, ulong channelId, Discord.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MessageUnpinAuditLogData MessageUnpinAuditLogData(ulong messageId, ulong channelId, Discord.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.BanAuditLogData BanAuditLogData(Discord.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.BotAddAuditLogData BotAddAuditLogData(Discord.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.UnbanAuditLogData UnbanAuditLogData(Discord.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.OverwriteCreateAuditLogData OverwriteCreateAuditLogData(ulong channelId, Discord.Overwrite overwrite);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.OverwriteDeleteAuditLogData OverwriteDeleteAuditLogData(ulong channelId, Discord.Overwrite overwrite);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.OverwriteUpdateAuditLogData OverwriteUpdateAuditLogData(ulong channelId, Discord.OverwritePermissions before, Discord.OverwritePermissions after, ulong targetId, Discord.PermissionTarget targetType);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.VoiceChannelStatusDeletedAuditLogData VoiceChannelStatusDeletedAuditLogData(ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.VoiceChannelStatusUpdateAuditLogData VoiceChannelStatusUpdateAuditLogData(string status, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.AutoModBlockedMessageAuditLogData AutoModBlockedMessageAuditLogData(ulong channelId, string name, Discord.AutoModTriggerType trigger);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.AutoModFlaggedMessageAuditLogData AutoModFlaggedMessageAuditLogData(ulong? channelId, string name, Discord.AutoModTriggerType trigger);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.AutoModTimeoutUserAuditLogData AutoModTimeoutUserAuditLogData(ulong channelId, string name, Discord.AutoModTriggerType trigger);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MemberRoleAuditLogData MemberRoleAuditLogData(IReadOnlyCollection<D.MemberRoleEditInfo>? roles, Discord.IUser? user, string integrationType);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MemberUpdateAuditLogData MemberUpdateAuditLogData(Discord.IUser? user, D.MemberInfo before, D.MemberInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.RoleCreateAuditLogData RoleCreateAuditLogData(ulong id, D.RoleEditInfo data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.RoleDeleteAuditLogData RoleDeleteAuditLogData(ulong id, D.RoleEditInfo data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.RoleUpdateAuditLogData RoleUpdateAuditLogData(ulong id, D.RoleEditInfo before, D.RoleEditInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.StageInstanceCreateAuditLogData StageInstanceCreateAuditLogData(string topic, Discord.StagePrivacyLevel level, Discord.IUser? user, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.StageInstanceDeleteAuditLogData StageInstanceDeleteAuditLogData(string topic, Discord.StagePrivacyLevel level, Discord.IUser? user, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.StageInstanceUpdatedAuditLogData StageInstanceUpdatedAuditLogData(ulong channelId, D.StageInfo? before, D.StageInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.StickerCreatedAuditLogData StickerCreatedAuditLogData(ulong id, D.StickerInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.StickerDeletedAuditLogData StickerDeletedAuditLogData(ulong id, D.StickerInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.StickerUpdatedAuditLogData StickerUpdatedAuditLogData(ulong id, D.StickerInfo? before, D.StickerInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.IntegrationCreatedAuditLogData IntegrationCreatedAuditLogData(D.IntegrationInfo? data, Discord.IIntegration? integration);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.IntegrationDeletedAuditLogData IntegrationDeletedAuditLogData(D.IntegrationInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.IntegrationUpdatedAuditLogData IntegrationUpdatedAuditLogData(D.IntegrationInfo? before, D.IntegrationInfo? after, Discord.IIntegration? integration);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.InviteCreateAuditLogData InviteCreateAuditLogData([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.InviteDeleteAuditLogData InviteDeleteAuditLogData([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.InviteUpdateAuditLogData InviteUpdateAuditLogData(D.InviteInfo before, D.InviteInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.CommandPermissionUpdateAuditLogData CommandPermissionUpdateAuditLogData(IReadOnlyCollection<Discord.ApplicationCommandPermission>? before, IReadOnlyCollection<Discord.ApplicationCommandPermission>? after, Discord.IApplicationCommand? command, ulong applicationId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.ThreadCreateAuditLogData ThreadCreateAuditLogData(Discord.IThreadChannel? thread, ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.ThreadDeleteAuditLogData ThreadDeleteAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.ThreadUpdateAuditLogData ThreadUpdateAuditLogData(Discord.IThreadChannel? thread, Discord.ThreadType type, D.ThreadInfo? before, D.ThreadInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.ScheduledEventCreateAuditLogData ScheduledEventCreateAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.IGuildScheduledEvent? scheduledEvent);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.ScheduledEventDeleteAuditLogData ScheduledEventDeleteAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.ScheduledEventUpdateAuditLogData ScheduledEventUpdateAuditLogData(ulong id, D.ScheduledEventInfo? before, D.ScheduledEventInfo? after, Discord.IGuildScheduledEvent? scheduledEvent);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.WebhookCreateAuditLogData WebhookCreateAuditLogData(Discord.IWebhook? webhook, ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.WebhookDeleteAuditLogData WebhookDeleteAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.WebhookUpdateAuditLogData WebhookUpdateAuditLogData(Discord.IWebhook? webhook, D.WebhookInfo before, D.WebhookInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MessageDeleteAuditLogData MessageDelete(ulong channelId, int count, Discord.IUser user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.KickAuditLogData Kick(D.RestUser user, string integrationType);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.RestUser RestUser(D.BaseDiscordClient client, ulong id);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.StageInfo StageInfo(Discord.IUser user, Discord.StagePrivacyLevel? level, string topic);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.MemberRoleEditInfo MemberRoleEditInfo(string name, ulong id, bool added, bool removed);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")]
    internal static extern object InviteInfoAuditLogModel();

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")]
    internal static extern object ThreadInfoAuditLogModel();

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")]
    internal static extern object ScheduledEventInfoAuditLogModel();

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")]
    internal static extern object WebhookInfoAuditLogModel();

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.StickerInfoAuditLogModel, Discord.Net.Rest")]
    internal static extern object StickerInfoAuditLogModel();

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.IntegrationInfoAuditLogModel, Discord.Net.Rest")]
    internal static extern object IntegrationInfoAuditLogModel();

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.StickerInfo StickerInfo([UnsafeAccessorType("Discord.API.AuditLogs.StickerInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.IntegrationInfo IntegrationInfo([UnsafeAccessorType("Discord.API.AuditLogs.IntegrationInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.ThreadInfo ThreadInfo([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.ScheduledEventInfo ScheduledEventInfo([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxAge>k__BackingField")]
    internal static extern ref int? InviteInfoMaxAge(ref D.InviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Code>k__BackingField")]
    internal static extern ref string InviteInfoCode(ref D.InviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Temporary>k__BackingField")]
    internal static extern ref bool? InviteInfoTemporary(ref D.InviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? InviteInfoChannelId(ref D.InviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxUses>k__BackingField")]
    internal static extern ref int? InviteInfoMaxUses(ref D.InviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CreatorId>k__BackingField")]
    internal static extern ref ulong? InviteInfoCreatorId(ref D.InviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Nickname>k__BackingField")]
    internal static extern ref string MemberInfoNickname(ref D.MemberInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Deaf>k__BackingField")]
    internal static extern ref bool? MemberInfoDeaf(ref D.MemberInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Mute>k__BackingField")]
    internal static extern ref bool? MemberInfoMute(ref D.MemberInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TimedOutUntil>k__BackingField")]
    internal static extern ref DateTimeOffset? MemberInfoTimedOutUntil(ref D.MemberInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Colors>k__BackingField")]
    internal static extern ref Discord.RoleColors? RoleEditInfoColors(ref D.RoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Mentionable>k__BackingField")]
    internal static extern ref bool? RoleEditInfoMentionable(ref D.RoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Hoist>k__BackingField")]
    internal static extern ref bool? RoleEditInfoHoist(ref D.RoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string RoleEditInfoName(ref D.RoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Permissions>k__BackingField")]
    internal static extern ref Discord.GuildPermissions? RoleEditInfoPermissions(ref D.RoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IconId>k__BackingField")]
    internal static extern ref string RoleEditInfoIconId(ref D.RoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string WebhookInfoName(ref D.WebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? WebhookInfoChannelId(ref D.WebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Avatar>k__BackingField")]
    internal static extern ref string WebhookInfoAvatar(ref D.WebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Code")]
    internal static extern void InviteInfoAuditLogModelCode([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, string value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelId")]
    internal static extern void InviteInfoAuditLogModelChannelId([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, ulong? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_InviterId")]
    internal static extern void InviteInfoAuditLogModelInviterId([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, ulong? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Uses")]
    internal static extern void InviteInfoAuditLogModelUses([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, int? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxUses")]
    internal static extern void InviteInfoAuditLogModelMaxUses([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, int? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxAge")]
    internal static extern void InviteInfoAuditLogModelMaxAge([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, int? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Temporary")]
    internal static extern void InviteInfoAuditLogModelTemporary([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, bool? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void ThreadInfoAuditLogModelName([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model, string value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void ThreadInfoAuditLogModelType([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.ThreadType value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsArchived")]
    internal static extern void ThreadInfoAuditLogModelIsArchived([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model, bool? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsLocked")]
    internal static extern void ThreadInfoAuditLogModelIsLocked([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model, bool? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ArchiveDuration")]
    internal static extern void ThreadInfoAuditLogModelArchiveDuration([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.ThreadArchiveDuration? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_SlowModeInterval")]
    internal static extern void ThreadInfoAuditLogModelSlowModeInterval([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model, int? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelFlags")]
    internal static extern void ThreadInfoAuditLogModelChannelFlags([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.ChannelFlags? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_AppliedTags")]
    internal static extern void ThreadInfoAuditLogModelAppliedTags([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model, ulong[] value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelId")]
    internal static extern void ScheduledEventInfoAuditLogModelChannelId([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, ulong? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void ScheduledEventInfoAuditLogModelName([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, string value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Description")]
    internal static extern void ScheduledEventInfoAuditLogModelDescription([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, string value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_StartTime")]
    internal static extern void ScheduledEventInfoAuditLogModelStartTime([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, DateTimeOffset? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_EndTime")]
    internal static extern void ScheduledEventInfoAuditLogModelEndTime([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, DateTimeOffset? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_PrivacyLevel")]
    internal static extern void ScheduledEventInfoAuditLogModelPrivacyLevel([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.GuildScheduledEventPrivacyLevel? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_EventStatus")]
    internal static extern void ScheduledEventInfoAuditLogModelEventStatus([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.GuildScheduledEventStatus? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_EventType")]
    internal static extern void ScheduledEventInfoAuditLogModelEventType([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.GuildScheduledEventType? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_EntityId")]
    internal static extern void ScheduledEventInfoAuditLogModelEntityId([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, ulong? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Location")]
    internal static extern void ScheduledEventInfoAuditLogModelLocation([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, string value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Image")]
    internal static extern void ScheduledEventInfoAuditLogModelImage([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model, string value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void WebhookInfoAuditLogModelName([UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object model, string value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelId")]
    internal static extern void WebhookInfoAuditLogModelChannelId([UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object model, ulong? value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_AvatarHash")]
    internal static extern void WebhookInfoAuditLogModelAvatarHash([UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object model, string value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void WebhookInfoAuditLogModelType([UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.WebhookType? value);

}

