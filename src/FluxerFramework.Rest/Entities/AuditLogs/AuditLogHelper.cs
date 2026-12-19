using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;

using AuditLogChange = FluxerFramework.API.AuditLogChange;
using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

internal static class AuditLogHelper
{
    private static readonly Dictionary<ActionType, Func<BaseDiscordClient, EntryModel, Model,  IAuditLogData>> CreateMapping
        = new ()
        {
            [ActionType.GuildUpdated] = GuildUpdateAuditLogData.Create, // log
            [ActionType.ChannelCreated] = ChannelCreateAuditLogData.Create,
            [ActionType.ChannelUpdated] = ChannelUpdateAuditLogData.Create,
            [ActionType.ChannelDeleted] = ChannelDeleteAuditLogData.Create,

            [ActionType.OverwriteCreated] = OverwriteCreateAuditLogData.Create,
            [ActionType.OverwriteUpdated] = OverwriteUpdateAuditLogData.Create,
            [ActionType.OverwriteDeleted] = OverwriteDeleteAuditLogData.Create,

            [ActionType.Kick] = KickAuditLogData.Create,
            [ActionType.Prune] = PruneAuditLogData.Create,
            [ActionType.Ban] = BanAuditLogData.Create,
            [ActionType.Unban] = UnbanAuditLogData.Create,
            [ActionType.MemberUpdated] = MemberUpdateAuditLogData.Create,
            [ActionType.MemberRoleUpdated] = MemberRoleAuditLogData.Create,
            [ActionType.MemberMoved] = MemberMoveAuditLogData.Create,
            [ActionType.MemberDisconnected] = MemberDisconnectAuditLogData.Create,
            [ActionType.BotAdded] = BotAddAuditLogData.Create,

            [ActionType.RoleCreated] = RoleCreateAuditLogData.Create,
            [ActionType.RoleUpdated] = RoleUpdateAuditLogData.Create,
            [ActionType.RoleDeleted] = RoleDeleteAuditLogData.Create,

            [ActionType.InviteCreated] = InviteCreateAuditLogData.Create,
            [ActionType.InviteUpdated] = InviteUpdateAuditLogData.Create,
            [ActionType.InviteDeleted] = InviteDeleteAuditLogData.Create,

            [ActionType.WebhookCreated] = WebhookCreateAuditLogData.Create,
            [ActionType.WebhookUpdated] = WebhookUpdateAuditLogData.Create,
            [ActionType.WebhookDeleted] = WebhookDeleteAuditLogData.Create,

            [ActionType.EmojiCreated] = EmoteCreateAuditLogData.Create,
            [ActionType.EmojiUpdated] = EmoteUpdateAuditLogData.Create,
            [ActionType.EmojiDeleted] = EmoteDeleteAuditLogData.Create,

            [ActionType.MessageDeleted] = MessageDeleteAuditLogData.Create,
            [ActionType.MessageBulkDeleted] = MessageBulkDeleteAuditLogData.Create,
            [ActionType.MessagePinned] = MessagePinAuditLogData.Create,
            [ActionType.MessageUnpinned] = MessageUnpinAuditLogData.Create,

            [ActionType.EventCreate] = ScheduledEventCreateAuditLogData.Create,
            [ActionType.EventUpdate] = ScheduledEventUpdateAuditLogData.Create,
            [ActionType.EventDelete] = ScheduledEventDeleteAuditLogData.Create,

            [ActionType.ThreadCreate] = ThreadCreateAuditLogData.Create,
            [ActionType.ThreadUpdate] = ThreadUpdateAuditLogData.Create,
            [ActionType.ThreadDelete] = ThreadDeleteAuditLogData.Create,

            [ActionType.ApplicationCommandPermissionUpdate] = CommandPermissionUpdateAuditLogData.Create,

            [ActionType.IntegrationCreated] = IntegrationCreatedAuditLogData.Create,
            [ActionType.IntegrationUpdated] = IntegrationUpdatedAuditLogData.Create,
            [ActionType.IntegrationDeleted] = IntegrationDeletedAuditLogData.Create,

            [ActionType.StageInstanceCreated] = StageInstanceCreateAuditLogData.Create,
            [ActionType.StageInstanceUpdated] = StageInstanceUpdatedAuditLogData.Create,
            [ActionType.StageInstanceDeleted] = StageInstanceDeleteAuditLogData.Create,

            [ActionType.StickerCreated] = StickerCreatedAuditLogData.Create,
            [ActionType.StickerUpdated] = StickerUpdatedAuditLogData.Create,
            [ActionType.StickerDeleted] = StickerDeletedAuditLogData.Create,

            [ActionType.AutoModerationRuleCreate] = AutoModRuleCreatedAuditLogData.Create,
            [ActionType.AutoModerationRuleUpdate] = AutoModRuleUpdatedAuditLogData.Create,
            [ActionType.AutoModerationRuleDelete] = AutoModRuleDeletedAuditLogData.Create,

            [ActionType.AutoModerationBlockMessage] = AutoModBlockedMessageAuditLogData.Create,
            [ActionType.AutoModerationFlagToChannel] = AutoModFlaggedMessageAuditLogData.Create,
            [ActionType.AutoModerationUserCommunicationDisabled] = AutoModTimeoutUserAuditLogData.Create,

            [ActionType.OnboardingQuestionCreated] = OnboardingPromptCreatedAuditLogData.Create,
            [ActionType.OnboardingQuestionUpdated] = OnboardingPromptUpdatedAuditLogData.Create,
            [ActionType.OnboardingUpdated] = OnboardingUpdatedAuditLogData.Create,

            [ActionType.VoiceChannelStatusUpdated] = VoiceChannelStatusUpdateAuditLogData.Create,
            [ActionType.VoiceChannelStatusDeleted] = VoiceChannelStatusDeletedAuditLogData.Create
        };

    public static IAuditLogData CreateData(BaseDiscordClient discord, EntryModel entry, Model log = null)
    {
        if (CreateMapping.TryGetValue(entry.Action, out var func))
            return func(discord, entry, log);

        return null;
    }

    internal static IReadOnlyCollection<MemberRoleEditInfo> GetMemberRoleChanges(EntryModel entry)
    {
        var result = new List<MemberRoleEditInfo>();
        foreach (var change in entry.Changes ?? Array.Empty<AuditLogChange>())
        {
            if (change.ChangedProperty == "$add" || change.ChangedProperty == "$remove")
            {
                bool added = change.ChangedProperty == "$add";
                foreach (var role in ReadRoles(change.NewValue ?? change.OldValue))
                    result.Add(new MemberRoleEditInfo(role.Value, role.Key, added, !added));
            }
            else if (change.ChangedProperty == "roles")
            {
                var previous = ReadRoles(change.OldValue);
                var current = ReadRoles(change.NewValue);
                foreach (var role in previous)
                    if (!current.ContainsKey(role.Key))
                        result.Add(new MemberRoleEditInfo(role.Value, role.Key, false, true));
                foreach (var role in current)
                    if (!previous.ContainsKey(role.Key))
                        result.Add(new MemberRoleEditInfo(role.Value, role.Key, true, false));
            }
        }

        // Fluxer records one role change per entry, with its historical name in
        // options instead of an object next to each ID. Do not assign one name
        // to several IDs if a different server returns a larger change set.
        if (result.Count == 1 && result[0].Name == null && entry.Options?.OverwriteRoleName != null)
        {
            var role = result[0];
            result[0] = new MemberRoleEditInfo(entry.Options.OverwriteRoleName, role.RoleId, role.Added, role.Removed);
        }
        return result.AsReadOnly();
    }

    private static Dictionary<ulong, string> ReadRoles(JToken value)
    {
        var roles = new Dictionary<ulong, string>();
        if (value is not JArray array)
            return roles;
        foreach (var item in array)
        {
            var id = item is JObject obj ? obj["id"] : item;
            if (ulong.TryParse(id?.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var roleId))
                roles[roleId] = item is JObject role ? role["name"]?.Value<string>() : null;
        }
        return roles;
    }

    internal static (API.AuditLogs.InviteInfoAuditLogModel Before, API.AuditLogs.InviteInfoAuditLogModel After) GetInviteChanges(EntryModel entry)
    {
        var before = new API.AuditLogs.InviteInfoAuditLogModel();
        var after = new API.AuditLogs.InviteInfoAuditLogModel();
        foreach (var change in entry.Changes ?? Array.Empty<AuditLogChange>())
        {
            SetInviteChange(before, change.ChangedProperty, change.OldValue);
            SetInviteChange(after, change.ChangedProperty, change.NewValue);
        }
        ApplyInviteMetadata(before, entry);
        ApplyInviteMetadata(after, entry);
        return (before, after);
    }

    private static void SetInviteChange(API.AuditLogs.InviteInfoAuditLogModel model, string field, JToken value)
    {
        if (value == null || value.Type == JTokenType.Null)
            return;
        switch (field)
        {
            case "code": model.Code = value.Value<string>(); break;
            case "channel_id": model.ChannelId = value.Value<ulong?>(); break;
            case "inviter_id": model.InviterId = value.Value<ulong?>(); break;
            case "uses": model.Uses = value.Value<int?>(); break;
            case "max_uses": model.MaxUses = value.Value<int?>(); break;
            case "max_age": model.MaxAge = value.Value<int?>(); break;
            case "temporary": model.Temporary = value.Value<bool?>(); break;
        }
    }

    private static void ApplyInviteMetadata(API.AuditLogs.InviteInfoAuditLogModel model, EntryModel entry)
    {
        model.Code ??= entry.RawTargetId;
        model.ChannelId ??= entry.Options?.ChannelId;
        model.InviterId ??= entry.Options?.InviterId;
        model.MaxAge ??= entry.Options?.InviteMaxAge;
        model.MaxUses ??= entry.Options?.InviteMaxUses;
        model.Uses ??= entry.Options?.InviteUses;
        model.Temporary ??= entry.Options?.IsTemporary;
    }

    internal static (T, T) CreateAuditLogEntityInfo<T>(AuditLogChange[] changes, BaseDiscordClient discord) where T : IAuditLogInfoModel
    {
        var oldModel = (T)Activator.CreateInstance(typeof(T))!;
        var newModel = (T)Activator.CreateInstance(typeof(T))!;

        var props = typeof(T).GetProperties();

        foreach (var property in props)
        {
            if (property.GetCustomAttributes(typeof(JsonFieldAttribute), true).FirstOrDefault() is not JsonFieldAttribute jsonAttr)
                continue;
            
            var change = changes.FirstOrDefault(x => x.ChangedProperty == jsonAttr.FieldName);

            if (change is null)
                continue;
            
            property.SetValue(oldModel, change.OldValue?.ToObject(property.PropertyType, discord.ApiClient.Serializer));
            property.SetValue(newModel, change.NewValue?.ToObject(property.PropertyType, discord.ApiClient.Serializer));
        }

        return (oldModel, newModel);
    }
}
