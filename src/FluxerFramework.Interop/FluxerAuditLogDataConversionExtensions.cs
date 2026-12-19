using D = Discord.Rest;
using F = FluxerFramework.Rest;
using M = FluxerFramework.API.AuditLogs;

namespace FluxerFramework.Interop;

/// <summary>
/// Copies historical audit-log snapshots without retaining the original client.
/// Live entity references require explicit target mappings.
/// </summary>
public static partial class FluxerAuditLogDataConversionExtensions
{
    public static F.MemberRoleEditInfo ToFluxer(this D.MemberRoleEditInfo value)
        => new(value.Name, value.RoleId, value.Added, value.Removed);

    public static F.InviteInfo ToFluxer(this D.InviteInfo value)
        => new(new M.InviteInfoAuditLogModel
        {
            MaxAge = value.MaxAge, Code = value.Code, Temporary = value.Temporary,
            ChannelId = value.ChannelId, MaxUses = value.MaxUses, InviterId = value.CreatorId
        });

    public static F.MemberInfo ToFluxer(this D.MemberInfo value)
        => new(new M.MemberInfoAuditLogModel
        {
            Nickname = value.Nickname, IsDeafened = value.Deaf, IsMuted = value.Mute,
            TimeOutUntil = value.TimedOutUntil
        });

    public static F.RoleEditInfo ToFluxer(this D.RoleEditInfo value)
        => new(new M.RoleInfoAuditLogModel
        {
            Name = value.Name, Hoist = value.Hoist, IsMentionable = value.Mentionable,
            Permissions = value.Permissions?.RawValue, IconHash = value.IconId,
            Colors = value.Colors is { } colors ? new FluxerFramework.API.RoleColors
            {
                PrimaryColor = colors.PrimaryColor.RawValue,
                SecondaryColor = colors.SecondaryColor?.RawValue,
                TertiaryColor = colors.TertiaryColor?.RawValue
            } : null
        });

    public static F.StickerInfo ToFluxer(this D.StickerInfo value)
    {
        ConversionGuard.Exact(value);
        return new(new M.StickerInfoAuditLogModel { Name = value.Name, Tags = value.Tags, Description = value.Description });
    }

    public static F.IntegrationInfo ToFluxer(this D.IntegrationInfo value)
    {
        ConversionGuard.Exact(value);
        return new(new M.IntegrationInfoAuditLogModel())
        {
            Name = value.Name, Type = value.Type, Enabled = value.Enabled, Syncing = value.Syncing,
            RoleId = value.RoleId, EnableEmojis = value.EnableEmojis,
            ExpireBehavior = value.ExpireBehavior?.ToFluxer(), ExpireGracePeriod = value.ExpireGracePeriod,
            Scopes = value.Scopes is null ? null : value.Scopes.ToArray()
        };
    }

    public static F.StageInfo ToFluxer(this D.StageInfo value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return new(Map(value.User, mapping?.User), value.PrivacyLevel?.ToFluxer(), value.Topic);
    }

    public static F.ThreadInfo ToFluxer(this D.ThreadInfo value)
    {
        ConversionGuard.Exact(value);
        return new(ToThreadModel(value.Name, value.Type, value.IsArchived, value.AutoArchiveDuration,
            value.IsLocked, value.SlowModeInterval, value.AppliedTags, value.Flags));
    }

    public static F.ScheduledEventInfo ToFluxer(this D.ScheduledEventInfo value)
    {
        ConversionGuard.Exact(value);
        return new(ToScheduledModel(value.ChannelId, value.Name, value.Description, value.ScheduledStartTime,
            value.ScheduledEndTime, value.PrivacyLevel, value.Status, value.EntityType, value.EntityId, value.Location, value.Image));
    }

    public static F.WebhookInfo ToFluxer(this D.WebhookInfo value)
        => new(new M.WebhookInfoAuditLogModel { Name = value.Name, ChannelId = value.ChannelId, AvatarHash = value.Avatar });

    public static F.EmoteCreateAuditLogData ToFluxer(this D.EmoteCreateAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.EmoteCreateAuditLogData(value.EmoteId, value.Name);
    }

    public static F.EmoteDeleteAuditLogData ToFluxer(this D.EmoteDeleteAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.EmoteDeleteAuditLogData(value.EmoteId, value.Name);
    }

    public static F.EmoteUpdateAuditLogData ToFluxer(this D.EmoteUpdateAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.EmoteUpdateAuditLogData(value.EmoteId, value.OldName, value.NewName);
    }

    public static F.MemberMoveAuditLogData ToFluxer(this D.MemberMoveAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.MemberMoveAuditLogData(value.ChannelId, value.MemberCount);
    }

    public static F.MemberDisconnectAuditLogData ToFluxer(this D.MemberDisconnectAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.MemberDisconnectAuditLogData(value.MemberCount);
    }

    public static F.PruneAuditLogData ToFluxer(this D.PruneAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.PruneAuditLogData(value.PruneDays, value.MembersRemoved);
    }

    public static F.MessageBulkDeleteAuditLogData ToFluxer(this D.MessageBulkDeleteAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.MessageBulkDeleteAuditLogData(value.ChannelId, value.MessageCount);
    }

    public static F.MessagePinAuditLogData ToFluxer(this D.MessagePinAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.MessagePinAuditLogData(value.MessageId, value.ChannelId, Map(value.Target, mapping?.User));
    }

    public static F.MessageUnpinAuditLogData ToFluxer(this D.MessageUnpinAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.MessageUnpinAuditLogData(value.MessageId, value.ChannelId, Map(value.Target, mapping?.User));
    }

    public static F.BanAuditLogData ToFluxer(this D.BanAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.BanAuditLogData(Map(value.Target, mapping?.User));
    }

    public static F.BotAddAuditLogData ToFluxer(this D.BotAddAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.BotAddAuditLogData(Map(value.Target, mapping?.User));
    }

    public static F.UnbanAuditLogData ToFluxer(this D.UnbanAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.UnbanAuditLogData(Map(value.Target, mapping?.User));
    }

    public static F.OverwriteCreateAuditLogData ToFluxer(this D.OverwriteCreateAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.OverwriteCreateAuditLogData(value.ChannelId, value.Overwrite.ToFluxer());
    }

    public static F.OverwriteDeleteAuditLogData ToFluxer(this D.OverwriteDeleteAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.OverwriteDeleteAuditLogData(value.ChannelId, value.Overwrite.ToFluxer());
    }

    public static F.OverwriteUpdateAuditLogData ToFluxer(this D.OverwriteUpdateAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.OverwriteUpdateAuditLogData(value.ChannelId, value.OldPermissions.ToFluxer(), value.NewPermissions.ToFluxer(), value.OverwriteTargetId, value.OverwriteType.ToFluxer());
    }

    public static F.VoiceChannelStatusDeletedAuditLogData ToFluxer(this D.VoiceChannelStatusDeletedAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.VoiceChannelStatusDeletedAuditLogData(value.ChannelId);
    }

    public static F.VoiceChannelStatusUpdateAuditLogData ToFluxer(this D.VoiceChannelStatusUpdateAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.VoiceChannelStatusUpdateAuditLogData(value.Status, value.ChannelId);
    }

    public static F.AutoModBlockedMessageAuditLogData ToFluxer(this D.AutoModBlockedMessageAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.AutoModBlockedMessageAuditLogData(value.ChannelId, value.AutoModRuleName, value.AutoModRuleTriggerType.ToFluxer());
    }

    public static F.AutoModFlaggedMessageAuditLogData ToFluxer(this D.AutoModFlaggedMessageAuditLogData value)
    {
        ConversionGuard.Exact(value);
        var target = FluxerAuditLogDataAccessors.AutoModFlaggedMessageAuditLogData(value.ChannelId, value.AutoModRuleName, value.AutoModRuleTriggerType.ToFluxer());
        target.ChannelId = value.ChannelId;
        return target;
    }

    public static F.AutoModTimeoutUserAuditLogData ToFluxer(this D.AutoModTimeoutUserAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.AutoModTimeoutUserAuditLogData(value.ChannelId, value.AutoModRuleName, value.AutoModRuleTriggerType.ToFluxer());
    }

    public static F.MemberRoleAuditLogData ToFluxer(this D.MemberRoleAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.MemberRoleAuditLogData(Copy(value.Roles, static role => role.ToFluxer()), Map(value.Target, mapping?.User), value.IntegrationType);
    }

    public static F.MemberUpdateAuditLogData ToFluxer(this D.MemberUpdateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.MemberUpdateAuditLogData(Map(value.Target, mapping?.User), value.Before.ToFluxer(), value.After.ToFluxer());
    }

    public static F.RoleCreateAuditLogData ToFluxer(this D.RoleCreateAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.RoleCreateAuditLogData(value.RoleId, value.Properties.ToFluxer());
    }

    public static F.RoleDeleteAuditLogData ToFluxer(this D.RoleDeleteAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.RoleDeleteAuditLogData(value.RoleId, value.Properties.ToFluxer());
    }

    public static F.RoleUpdateAuditLogData ToFluxer(this D.RoleUpdateAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.RoleUpdateAuditLogData(value.RoleId, value.Before.ToFluxer(), value.After.ToFluxer());
    }

    public static F.StageInstanceCreateAuditLogData ToFluxer(this D.StageInstanceCreateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.StageInstanceCreateAuditLogData(value.Topic, value.PrivacyLevel.ToFluxer(), Map(value.User, mapping?.User), value.StageChannelId);
    }

    public static F.StageInstanceDeleteAuditLogData ToFluxer(this D.StageInstanceDeleteAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.StageInstanceDeleteAuditLogData(value.Topic, value.PrivacyLevel.ToFluxer(), Map(value.User, mapping?.User), value.StageChannelId);
    }

    public static F.StageInstanceUpdatedAuditLogData ToFluxer(this D.StageInstanceUpdatedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.StageInstanceUpdatedAuditLogData(value.StageChannelId, value.Before?.ToFluxer(mapping), value.After?.ToFluxer(mapping));
    }

    public static F.StickerCreatedAuditLogData ToFluxer(this D.StickerCreatedAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.StickerCreatedAuditLogData(value.StickerId, value.Data?.ToFluxer());
    }

    public static F.StickerDeletedAuditLogData ToFluxer(this D.StickerDeletedAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.StickerDeletedAuditLogData(value.StickerId, value.Data?.ToFluxer());
    }

    public static F.StickerUpdatedAuditLogData ToFluxer(this D.StickerUpdatedAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.StickerUpdatedAuditLogData(value.StickerId, value.Before?.ToFluxer(), value.After?.ToFluxer());
    }

    public static F.IntegrationCreatedAuditLogData ToFluxer(this D.IntegrationCreatedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.IntegrationCreatedAuditLogData(value.Data?.ToFluxer(), Map(value.Integration, mapping?.Integration));
    }

    public static F.IntegrationDeletedAuditLogData ToFluxer(this D.IntegrationDeletedAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.IntegrationDeletedAuditLogData(value.Data?.ToFluxer());
    }

    public static F.IntegrationUpdatedAuditLogData ToFluxer(this D.IntegrationUpdatedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.IntegrationUpdatedAuditLogData(value.Before?.ToFluxer(), value.After?.ToFluxer(), Map(value.Integration, mapping?.Integration));
    }

    public static F.InviteCreateAuditLogData ToFluxer(this D.InviteCreateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.InviteCreateAuditLogData(new M.InviteInfoAuditLogModel { MaxAge = value.MaxAge, Code = value.Code, Temporary = value.Temporary, ChannelId = value.ChannelId, MaxUses = value.MaxUses, Uses = value.Uses }, Map(value.Creator, mapping?.User));
    }

    public static F.InviteDeleteAuditLogData ToFluxer(this D.InviteDeleteAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.InviteDeleteAuditLogData(new M.InviteInfoAuditLogModel { MaxAge = value.MaxAge, Code = value.Code, Temporary = value.Temporary, ChannelId = value.ChannelId, MaxUses = value.MaxUses, Uses = value.Uses }, Map(value.Creator, mapping?.User));
    }

    public static F.InviteUpdateAuditLogData ToFluxer(this D.InviteUpdateAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.InviteUpdateAuditLogData(value.Before.ToFluxer(), value.After.ToFluxer());
    }

    public static F.CommandPermissionUpdateAuditLogData ToFluxer(this D.CommandPermissionUpdateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.CommandPermissionUpdateAuditLogData(Copy(value.Before, static permission => permission is null ? null! : permission.ToFluxer()), Copy(value.After, static permission => permission is null ? null! : permission.ToFluxer()), Map(value.ApplicationCommand, mapping?.ApplicationCommand), value.ApplicationId);
    }

    public static F.ThreadCreateAuditLogData ToFluxer(this D.ThreadCreateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.ThreadCreateAuditLogData(Map(value.Thread, mapping?.Thread), value.ThreadId, ToThreadModel(value.ThreadName, value.ThreadType, value.IsArchived, value.AutoArchiveDuration, value.IsLocked, value.SlowModeInterval, value.AppliedTags, value.Flags));
    }

    public static F.ThreadDeleteAuditLogData ToFluxer(this D.ThreadDeleteAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.ThreadDeleteAuditLogData(value.ThreadId, ToThreadModel(value.ThreadName, value.ThreadType, value.IsArchived, value.AutoArchiveDuration, value.IsLocked, value.SlowModeInterval, value.AppliedTags, value.Flags));
    }

    public static F.ThreadUpdateAuditLogData ToFluxer(this D.ThreadUpdateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.ThreadUpdateAuditLogData(Map(value.Thread, mapping?.Thread), value.ThreadType.ToFluxer(), value.Before?.ToFluxer(), value.After?.ToFluxer());
    }

    public static F.ScheduledEventCreateAuditLogData ToFluxer(this D.ScheduledEventCreateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.ScheduledEventCreateAuditLogData(value.Id, ToScheduledModel(value.ChannelId, value.Name, value.Description, value.ScheduledStartTime, value.ScheduledEndTime, value.PrivacyLevel, value.Status, value.EntityType, value.EntityId, value.Location, value.Image), Map(value.ScheduledEvent, mapping?.ScheduledEvent));
    }

    public static F.ScheduledEventDeleteAuditLogData ToFluxer(this D.ScheduledEventDeleteAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.ScheduledEventDeleteAuditLogData(value.Id, ToScheduledModel(value.ChannelId, value.Name, value.Description, value.ScheduledStartTime, value.ScheduledEndTime, value.PrivacyLevel, value.Status, value.EntityType, value.EntityId, value.Location, value.Image));
    }

    public static F.ScheduledEventUpdateAuditLogData ToFluxer(this D.ScheduledEventUpdateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.ScheduledEventUpdateAuditLogData(value.Id, value.Before?.ToFluxer(), value.After?.ToFluxer(), Map(value.ScheduledEvent, mapping?.ScheduledEvent));
    }

    public static F.WebhookCreateAuditLogData ToFluxer(this D.WebhookCreateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.WebhookCreateAuditLogData(Map(value.Webhook, mapping?.Webhook), value.WebhookId, new M.WebhookInfoAuditLogModel { Name = value.Name, ChannelId = value.ChannelId, AvatarHash = value.Avatar, Type = value.Type.ToFluxer() });
    }

    public static F.WebhookDeleteAuditLogData ToFluxer(this D.WebhookDeleteAuditLogData value)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.WebhookDeleteAuditLogData(value.WebhookId, new M.WebhookInfoAuditLogModel { Name = value.Name, ChannelId = value.ChannelId, AvatarHash = value.Avatar, Type = value.Type.ToFluxer() });
    }

    public static F.WebhookUpdateAuditLogData ToFluxer(this D.WebhookUpdateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.WebhookUpdateAuditLogData(Map(value.Webhook, mapping?.Webhook), value.Before.ToFluxer(), value.After.ToFluxer());
    }

    /// <summary>
    /// Preserves the original author snapshot. The original result does not identify a deleted message,
    /// so MessageId remains null rather than treating the author's ID as a message ID.
    /// </summary>
    public static F.MessageDeleteAuditLogData ToFluxer(this D.MessageDeleteAuditLogData value,
        FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var user = Map(value.Target, mapping?.User);
        var target = FluxerAuditLogDataAccessors.MessageDelete(value.ChannelId, value.MessageCount, null);
        FluxerAuditLogDataAccessors.MessageDeleteTarget(target) = user;
        return target;
    }

    public static F.KickAuditLogData ToFluxer(this D.KickAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var user = Map(value.Target, mapping?.User);
        var target = FluxerAuditLogDataAccessors.Kick(null, value.IntegrationType);
        FluxerAuditLogDataAccessors.KickTarget(target) = user;
        return target;
    }

    /// <summary>
    /// Copies supported standard audit-data kinds. Unknown kinds and derived classes require CustomData.
    /// </summary>
    public static FluxerFramework.IAuditLogData ToFluxer(this Discord.IAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            Discord.WebSocket.ISocketAuditLogData socket when FluxerSocketAuditLogConversionExtensions.IsStandardData(socket)
                || mapping?.Socket?.CustomData is not null => socket.ToFluxer(mapping?.Socket),
            D.EmoteCreateAuditLogData data when value.GetType() == typeof(D.EmoteCreateAuditLogData) => data.ToFluxer(),
            D.EmoteDeleteAuditLogData data when value.GetType() == typeof(D.EmoteDeleteAuditLogData) => data.ToFluxer(),
            D.EmoteUpdateAuditLogData data when value.GetType() == typeof(D.EmoteUpdateAuditLogData) => data.ToFluxer(),
            D.MemberMoveAuditLogData data when value.GetType() == typeof(D.MemberMoveAuditLogData) => data.ToFluxer(),
            D.MemberDisconnectAuditLogData data when value.GetType() == typeof(D.MemberDisconnectAuditLogData) => data.ToFluxer(),
            D.PruneAuditLogData data when value.GetType() == typeof(D.PruneAuditLogData) => data.ToFluxer(),
            D.MessageBulkDeleteAuditLogData data when value.GetType() == typeof(D.MessageBulkDeleteAuditLogData) => data.ToFluxer(),
            D.MessagePinAuditLogData data when value.GetType() == typeof(D.MessagePinAuditLogData) => data.ToFluxer(mapping),
            D.MessageUnpinAuditLogData data when value.GetType() == typeof(D.MessageUnpinAuditLogData) => data.ToFluxer(mapping),
            D.BanAuditLogData data when value.GetType() == typeof(D.BanAuditLogData) => data.ToFluxer(mapping),
            D.BotAddAuditLogData data when value.GetType() == typeof(D.BotAddAuditLogData) => data.ToFluxer(mapping),
            D.UnbanAuditLogData data when value.GetType() == typeof(D.UnbanAuditLogData) => data.ToFluxer(mapping),
            D.OverwriteCreateAuditLogData data when value.GetType() == typeof(D.OverwriteCreateAuditLogData) => data.ToFluxer(),
            D.OverwriteDeleteAuditLogData data when value.GetType() == typeof(D.OverwriteDeleteAuditLogData) => data.ToFluxer(),
            D.OverwriteUpdateAuditLogData data when value.GetType() == typeof(D.OverwriteUpdateAuditLogData) => data.ToFluxer(),
            D.VoiceChannelStatusDeletedAuditLogData data when value.GetType() == typeof(D.VoiceChannelStatusDeletedAuditLogData) => data.ToFluxer(),
            D.VoiceChannelStatusUpdateAuditLogData data when value.GetType() == typeof(D.VoiceChannelStatusUpdateAuditLogData) => data.ToFluxer(),
            D.AutoModBlockedMessageAuditLogData data when value.GetType() == typeof(D.AutoModBlockedMessageAuditLogData) => data.ToFluxer(),
            D.AutoModFlaggedMessageAuditLogData data when value.GetType() == typeof(D.AutoModFlaggedMessageAuditLogData) => data.ToFluxer(),
            D.AutoModTimeoutUserAuditLogData data when value.GetType() == typeof(D.AutoModTimeoutUserAuditLogData) => data.ToFluxer(),
            D.MemberRoleAuditLogData data when value.GetType() == typeof(D.MemberRoleAuditLogData) => data.ToFluxer(mapping),
            D.MemberUpdateAuditLogData data when value.GetType() == typeof(D.MemberUpdateAuditLogData) => data.ToFluxer(mapping),
            D.RoleCreateAuditLogData data when value.GetType() == typeof(D.RoleCreateAuditLogData) => data.ToFluxer(),
            D.RoleDeleteAuditLogData data when value.GetType() == typeof(D.RoleDeleteAuditLogData) => data.ToFluxer(),
            D.RoleUpdateAuditLogData data when value.GetType() == typeof(D.RoleUpdateAuditLogData) => data.ToFluxer(),
            D.StageInstanceCreateAuditLogData data when value.GetType() == typeof(D.StageInstanceCreateAuditLogData) => data.ToFluxer(mapping),
            D.StageInstanceDeleteAuditLogData data when value.GetType() == typeof(D.StageInstanceDeleteAuditLogData) => data.ToFluxer(mapping),
            D.StageInstanceUpdatedAuditLogData data when value.GetType() == typeof(D.StageInstanceUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.StickerCreatedAuditLogData data when value.GetType() == typeof(D.StickerCreatedAuditLogData) => data.ToFluxer(),
            D.StickerDeletedAuditLogData data when value.GetType() == typeof(D.StickerDeletedAuditLogData) => data.ToFluxer(),
            D.StickerUpdatedAuditLogData data when value.GetType() == typeof(D.StickerUpdatedAuditLogData) => data.ToFluxer(),
            D.IntegrationCreatedAuditLogData data when value.GetType() == typeof(D.IntegrationCreatedAuditLogData) => data.ToFluxer(mapping),
            D.IntegrationDeletedAuditLogData data when value.GetType() == typeof(D.IntegrationDeletedAuditLogData) => data.ToFluxer(),
            D.IntegrationUpdatedAuditLogData data when value.GetType() == typeof(D.IntegrationUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.InviteCreateAuditLogData data when value.GetType() == typeof(D.InviteCreateAuditLogData) => data.ToFluxer(mapping),
            D.InviteDeleteAuditLogData data when value.GetType() == typeof(D.InviteDeleteAuditLogData) => data.ToFluxer(mapping),
            D.InviteUpdateAuditLogData data when value.GetType() == typeof(D.InviteUpdateAuditLogData) => data.ToFluxer(),
            D.CommandPermissionUpdateAuditLogData data when value.GetType() == typeof(D.CommandPermissionUpdateAuditLogData) => data.ToFluxer(mapping),
            D.ThreadCreateAuditLogData data when value.GetType() == typeof(D.ThreadCreateAuditLogData) => data.ToFluxer(mapping),
            D.ThreadDeleteAuditLogData data when value.GetType() == typeof(D.ThreadDeleteAuditLogData) => data.ToFluxer(),
            D.ThreadUpdateAuditLogData data when value.GetType() == typeof(D.ThreadUpdateAuditLogData) => data.ToFluxer(mapping),
            D.ScheduledEventCreateAuditLogData data when value.GetType() == typeof(D.ScheduledEventCreateAuditLogData) => data.ToFluxer(mapping),
            D.ScheduledEventDeleteAuditLogData data when value.GetType() == typeof(D.ScheduledEventDeleteAuditLogData) => data.ToFluxer(),
            D.ScheduledEventUpdateAuditLogData data when value.GetType() == typeof(D.ScheduledEventUpdateAuditLogData) => data.ToFluxer(mapping),
            D.WebhookCreateAuditLogData data when value.GetType() == typeof(D.WebhookCreateAuditLogData) => data.ToFluxer(mapping),
            D.WebhookDeleteAuditLogData data when value.GetType() == typeof(D.WebhookDeleteAuditLogData) => data.ToFluxer(),
            D.WebhookUpdateAuditLogData data when value.GetType() == typeof(D.WebhookUpdateAuditLogData) => data.ToFluxer(mapping),
            D.MessageDeleteAuditLogData data when value.GetType() == typeof(D.MessageDeleteAuditLogData) => data.ToFluxer(mapping),
            D.KickAuditLogData data when value.GetType() == typeof(D.KickAuditLogData) => data.ToFluxer(mapping),
            D.ChannelCreateAuditLogData data when value.GetType() == typeof(D.ChannelCreateAuditLogData) => data.ToFluxer(mapping),
            D.ChannelDeleteAuditLogData data when value.GetType() == typeof(D.ChannelDeleteAuditLogData) => data.ToFluxer(mapping),
            D.ChannelUpdateAuditLogData data when value.GetType() == typeof(D.ChannelUpdateAuditLogData) => data.ToFluxer(mapping),
            D.GuildUpdateAuditLogData data when value.GetType() == typeof(D.GuildUpdateAuditLogData) => data.ToFluxer(mapping),
            D.AutoModRuleCreatedAuditLogData data when value.GetType() == typeof(D.AutoModRuleCreatedAuditLogData) => data.ToFluxer(mapping),
            D.AutoModRuleDeletedAuditLogData data when value.GetType() == typeof(D.AutoModRuleDeletedAuditLogData) => data.ToFluxer(mapping),
            D.AutoModRuleUpdatedAuditLogData data when value.GetType() == typeof(D.AutoModRuleUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.OnboardingPromptCreatedAuditLogData data when value.GetType() == typeof(D.OnboardingPromptCreatedAuditLogData) => data.ToFluxer(mapping),
            D.OnboardingPromptUpdatedAuditLogData data when value.GetType() == typeof(D.OnboardingPromptUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.OnboardingUpdatedAuditLogData data when value.GetType() == typeof(D.OnboardingUpdatedAuditLogData) => data.ToFluxer(mapping),
            _ => mapping?.CustomData is not null
                ? mapping.CustomData(value) ?? throw new FluxerMappingException("The custom audit-data mapper returned null.")
                : throw new NotSupportedException($"An explicit mapper is required for audit data {value.GetType().FullName}.")
        };
    }

    private static TTarget? Map<TSource, TTarget>(TSource? value, Func<TSource, TTarget>? map)
        where TSource : class where TTarget : class
    {
        if (value is null) return null;
        if (map is null)
            throw new NotSupportedException($"An explicit mapper is required for audit-log {typeof(TSource).Name} references.");
        return map(value) ?? throw new FluxerMappingException("The audit-log reference mapper returned null for a non-null source.");
    }

    private static IReadOnlyCollection<TTarget>? Copy<TSource, TTarget>(IReadOnlyCollection<TSource>? values, Func<TSource, TTarget> map)
        => values is null ? null : values.Select(map).ToArray();

    private static M.ThreadInfoAuditLogModel ToThreadModel(string? name, Discord.ThreadType type, bool? archived,
        Discord.ThreadArchiveDuration? archiveDuration, bool? locked, int? slowMode,
        IReadOnlyCollection<ulong>? tags, Discord.ChannelFlags? flags)
        => new()
        {
            Name = name, Type = type.ToFluxer(), IsArchived = archived, ArchiveDuration = archiveDuration?.ToFluxer(),
            IsLocked = locked, SlowModeInterval = slowMode, AppliedTags = tags?.ToArray(), ChannelFlags = flags?.ToFluxer()
        };

    private static M.ScheduledEventInfoAuditLogModel ToScheduledModel(ulong? channelId, string? name, string? description,
        DateTimeOffset? start, DateTimeOffset? end, Discord.GuildScheduledEventPrivacyLevel? privacy,
        Discord.GuildScheduledEventStatus? status, Discord.GuildScheduledEventType? entityType,
        ulong? entityId, string? location, string? image)
        => new()
        {
            ChannelId = channelId, Name = name, Description = description, StartTime = start, EndTime = end,
            PrivacyLevel = privacy?.ToFluxer(), EventStatus = status?.ToFluxer(), EventType = entityType?.ToFluxer(),
            EntityId = entityId, Location = location, Image = image
        };
}

