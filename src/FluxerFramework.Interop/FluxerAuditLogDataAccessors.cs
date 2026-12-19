using System.Runtime.CompilerServices;
using F = FluxerFramework.Rest;
using M = FluxerFramework.API.AuditLogs;

namespace FluxerFramework.Interop;

// These declarations bind statically to the pinned target constructors; no
// original transport, API model, runtime reflection or generated delegate is used.
internal static partial class FluxerAuditLogDataAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.EmoteCreateAuditLogData EmoteCreateAuditLogData(ulong id, string? name);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.EmoteDeleteAuditLogData EmoteDeleteAuditLogData(ulong id, string? name);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.EmoteUpdateAuditLogData EmoteUpdateAuditLogData(ulong id, string? oldName, string? newName);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.MemberMoveAuditLogData MemberMoveAuditLogData(ulong channelId, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.MemberDisconnectAuditLogData MemberDisconnectAuditLogData(int count);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.PruneAuditLogData PruneAuditLogData(int days, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.MessageBulkDeleteAuditLogData MessageBulkDeleteAuditLogData(ulong channelId, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.MessagePinAuditLogData MessagePinAuditLogData(ulong messageId, ulong channelId, FluxerFramework.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.MessageUnpinAuditLogData MessageUnpinAuditLogData(ulong messageId, ulong channelId, FluxerFramework.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.BanAuditLogData BanAuditLogData(FluxerFramework.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.BotAddAuditLogData BotAddAuditLogData(FluxerFramework.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.UnbanAuditLogData UnbanAuditLogData(FluxerFramework.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.OverwriteCreateAuditLogData OverwriteCreateAuditLogData(ulong channelId, FluxerFramework.Overwrite overwrite);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.OverwriteDeleteAuditLogData OverwriteDeleteAuditLogData(ulong channelId, FluxerFramework.Overwrite overwrite);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.OverwriteUpdateAuditLogData OverwriteUpdateAuditLogData(ulong channelId, FluxerFramework.OverwritePermissions before, FluxerFramework.OverwritePermissions after, ulong targetId, FluxerFramework.PermissionTarget targetType);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.VoiceChannelStatusDeletedAuditLogData VoiceChannelStatusDeletedAuditLogData(ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.VoiceChannelStatusUpdateAuditLogData VoiceChannelStatusUpdateAuditLogData(string? status, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.AutoModBlockedMessageAuditLogData AutoModBlockedMessageAuditLogData(ulong channelId, string? name, FluxerFramework.AutoModTriggerType trigger);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.AutoModFlaggedMessageAuditLogData AutoModFlaggedMessageAuditLogData(ulong? channelId, string? name, FluxerFramework.AutoModTriggerType trigger);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.AutoModTimeoutUserAuditLogData AutoModTimeoutUserAuditLogData(ulong channelId, string? name, FluxerFramework.AutoModTriggerType trigger);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.MemberRoleAuditLogData MemberRoleAuditLogData(IReadOnlyCollection<F.MemberRoleEditInfo>? roles, FluxerFramework.IUser? user, string? integrationType);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.MemberUpdateAuditLogData MemberUpdateAuditLogData(FluxerFramework.IUser? user, F.MemberInfo before, F.MemberInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.RoleCreateAuditLogData RoleCreateAuditLogData(ulong id, F.RoleEditInfo data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.RoleDeleteAuditLogData RoleDeleteAuditLogData(ulong id, F.RoleEditInfo data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.RoleUpdateAuditLogData RoleUpdateAuditLogData(ulong id, F.RoleEditInfo before, F.RoleEditInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.StageInstanceCreateAuditLogData StageInstanceCreateAuditLogData(string? topic, FluxerFramework.StagePrivacyLevel level, FluxerFramework.IUser? user, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.StageInstanceDeleteAuditLogData StageInstanceDeleteAuditLogData(string? topic, FluxerFramework.StagePrivacyLevel level, FluxerFramework.IUser? user, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.StageInstanceUpdatedAuditLogData StageInstanceUpdatedAuditLogData(ulong channelId, F.StageInfo? before, F.StageInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.StickerCreatedAuditLogData StickerCreatedAuditLogData(ulong id, F.StickerInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.StickerDeletedAuditLogData StickerDeletedAuditLogData(ulong id, F.StickerInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.StickerUpdatedAuditLogData StickerUpdatedAuditLogData(ulong id, F.StickerInfo? before, F.StickerInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.IntegrationCreatedAuditLogData IntegrationCreatedAuditLogData(F.IntegrationInfo? data, FluxerFramework.IIntegration? integration);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.IntegrationDeletedAuditLogData IntegrationDeletedAuditLogData(F.IntegrationInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.IntegrationUpdatedAuditLogData IntegrationUpdatedAuditLogData(F.IntegrationInfo? before, F.IntegrationInfo? after, FluxerFramework.IIntegration? integration);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.InviteCreateAuditLogData InviteCreateAuditLogData(M.InviteInfoAuditLogModel model, FluxerFramework.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.InviteDeleteAuditLogData InviteDeleteAuditLogData(M.InviteInfoAuditLogModel model, FluxerFramework.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.InviteUpdateAuditLogData InviteUpdateAuditLogData(F.InviteInfo before, F.InviteInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.CommandPermissionUpdateAuditLogData CommandPermissionUpdateAuditLogData(IReadOnlyCollection<FluxerFramework.ApplicationCommandPermission>? before, IReadOnlyCollection<FluxerFramework.ApplicationCommandPermission>? after, FluxerFramework.IApplicationCommand? command, ulong applicationId);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ThreadCreateAuditLogData ThreadCreateAuditLogData(FluxerFramework.IThreadChannel? thread, ulong id, M.ThreadInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ThreadDeleteAuditLogData ThreadDeleteAuditLogData(ulong id, M.ThreadInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ThreadUpdateAuditLogData ThreadUpdateAuditLogData(FluxerFramework.IThreadChannel? thread, FluxerFramework.ThreadType type, F.ThreadInfo? before, F.ThreadInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ScheduledEventCreateAuditLogData ScheduledEventCreateAuditLogData(ulong id, M.ScheduledEventInfoAuditLogModel model, FluxerFramework.IGuildScheduledEvent? scheduledEvent);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ScheduledEventDeleteAuditLogData ScheduledEventDeleteAuditLogData(ulong id, M.ScheduledEventInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ScheduledEventUpdateAuditLogData ScheduledEventUpdateAuditLogData(ulong id, F.ScheduledEventInfo? before, F.ScheduledEventInfo? after, FluxerFramework.IGuildScheduledEvent? scheduledEvent);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.WebhookCreateAuditLogData WebhookCreateAuditLogData(FluxerFramework.IWebhook? webhook, ulong id, M.WebhookInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.WebhookDeleteAuditLogData WebhookDeleteAuditLogData(ulong id, M.WebhookInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.WebhookUpdateAuditLogData WebhookUpdateAuditLogData(FluxerFramework.IWebhook? webhook, F.WebhookInfo before, F.WebhookInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.MessageDeleteAuditLogData MessageDelete(ulong channelId, int count, ulong? messageId);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.IUser? MessageDeleteTarget(F.MessageDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.KickAuditLogData Kick(F.RestUser? user, string? integrationType);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.IUser? KickTarget(F.KickAuditLogData value);
}

