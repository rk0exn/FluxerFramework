using System.Runtime.CompilerServices;
using D = Discord.WebSocket;
using F = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

internal static class FluxerSocketAuditLogAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketAutoModBlockedMessageAuditLogData CreateSocketAutoModBlockedMessageAuditLogData(ulong channelId, string? autoModRuleName, FluxerFramework.AutoModTriggerType autoModRuleTriggerType);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketAutoModBlockedMessageAuditLogDataChannelId(F.SocketAutoModBlockedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleName>k__BackingField")]
    internal static extern ref string? SocketAutoModBlockedMessageAuditLogDataAutoModRuleName(F.SocketAutoModBlockedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleTriggerType>k__BackingField")]
    internal static extern ref FluxerFramework.AutoModTriggerType SocketAutoModBlockedMessageAuditLogDataAutoModRuleTriggerType(F.SocketAutoModBlockedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketAutoModFlaggedMessageAuditLogData CreateSocketAutoModFlaggedMessageAuditLogData(ulong? channelId, string? autoModRuleName, FluxerFramework.AutoModTriggerType autoModRuleTriggerType);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketAutoModFlaggedMessageAuditLogDataChannelId(F.SocketAutoModFlaggedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleName>k__BackingField")]
    internal static extern ref string? SocketAutoModFlaggedMessageAuditLogDataAutoModRuleName(F.SocketAutoModFlaggedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleTriggerType>k__BackingField")]
    internal static extern ref FluxerFramework.AutoModTriggerType SocketAutoModFlaggedMessageAuditLogDataAutoModRuleTriggerType(F.SocketAutoModFlaggedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketAutoModRuleCreatedAuditLogData CreateSocketAutoModRuleCreatedAuditLogData(FluxerFramework.WebSocket.SocketAutoModRuleInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketAutoModRuleInfo? SocketAutoModRuleCreatedAuditLogDataData(F.SocketAutoModRuleCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketAutoModRuleDeletedAuditLogData CreateSocketAutoModRuleDeletedAuditLogData(FluxerFramework.WebSocket.SocketAutoModRuleInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketAutoModRuleInfo? SocketAutoModRuleDeletedAuditLogDataData(F.SocketAutoModRuleDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketAutoModRuleInfo CreateSocketAutoModRuleInfo(FluxerFramework.API.AuditLogs.AutoModRuleInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketAutoModRuleInfoName(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EventType>k__BackingField")]
    internal static extern ref FluxerFramework.AutoModEventType? SocketAutoModRuleInfoEventType(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TriggerType>k__BackingField")]
    internal static extern ref FluxerFramework.AutoModTriggerType? SocketAutoModRuleInfoTriggerType(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Enabled>k__BackingField")]
    internal static extern ref bool? SocketAutoModRuleInfoEnabled(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExemptRoles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? SocketAutoModRuleInfoExemptRoles(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExemptChannels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? SocketAutoModRuleInfoExemptChannels(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<KeywordFilter>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? SocketAutoModRuleInfoKeywordFilter(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RegexPatterns>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? SocketAutoModRuleInfoRegexPatterns(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AllowList>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? SocketAutoModRuleInfoAllowList(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Presets>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.KeywordPresetTypes>? SocketAutoModRuleInfoPresets(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MentionTotalLimit>k__BackingField")]
    internal static extern ref int? SocketAutoModRuleInfoMentionTotalLimit(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Actions>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.AutoModRuleAction>? SocketAutoModRuleInfoActions(F.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.AutoModRuleUpdatedAuditLogData CreateAutoModRuleUpdatedAuditLogData(FluxerFramework.WebSocket.SocketAutoModRuleInfo? before, FluxerFramework.WebSocket.SocketAutoModRuleInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketAutoModRuleInfo? AutoModRuleUpdatedAuditLogDataBefore(F.AutoModRuleUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketAutoModRuleInfo? AutoModRuleUpdatedAuditLogDataAfter(F.AutoModRuleUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketAutoModTimeoutUserAuditLogData CreateSocketAutoModTimeoutUserAuditLogData(ulong channelId, string? autoModRuleName, FluxerFramework.AutoModTriggerType autoModRuleTriggerType);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketAutoModTimeoutUserAuditLogDataChannelId(F.SocketAutoModTimeoutUserAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleName>k__BackingField")]
    internal static extern ref string? SocketAutoModTimeoutUserAuditLogDataAutoModRuleName(F.SocketAutoModTimeoutUserAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleTriggerType>k__BackingField")]
    internal static extern ref FluxerFramework.AutoModTriggerType SocketAutoModTimeoutUserAuditLogDataAutoModRuleTriggerType(F.SocketAutoModTimeoutUserAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketBanAuditLogData CreateSocketBanAuditLogData(FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> user);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> SocketBanAuditLogDataTarget(F.SocketBanAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketBotAddAuditLogData CreateSocketBotAddAuditLogData(FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> bot);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> SocketBotAddAuditLogDataTarget(F.SocketBotAddAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketChannelCreateAuditLogData CreateSocketChannelCreateAuditLogData(FluxerFramework.API.AuditLogs.ChannelInfoAuditLogModel model, FluxerFramework.API.AuditLogEntry entry);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketChannelCreateAuditLogDataChannelId(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelName>k__BackingField")]
    internal static extern ref string? SocketChannelCreateAuditLogDataChannelName(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelType SocketChannelCreateAuditLogDataChannelType(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketChannelCreateAuditLogDataSlowModeInterval(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? SocketChannelCreateAuditLogDataIsNsfw(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? SocketChannelCreateAuditLogDataBitrate(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? SocketChannelCreateAuditLogDataAutoArchiveDuration(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultAutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? SocketChannelCreateAuditLogDataDefaultAutoArchiveDuration(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketChannelCreateAuditLogDataDefaultSlowModeInterval(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? SocketChannelCreateAuditLogDataTopic(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AvailableTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ForumTag>? SocketChannelCreateAuditLogDataAvailableTags(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref FluxerFramework.IEmote? SocketChannelCreateAuditLogDataDefaultReactionEmoji(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? SocketChannelCreateAuditLogDataUserLimit(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref FluxerFramework.VideoQualityMode? SocketChannelCreateAuditLogDataVideoQualityMode(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string? SocketChannelCreateAuditLogDataRtcRegion(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? SocketChannelCreateAuditLogDataFlags(F.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketChannelDeleteAuditLogData CreateSocketChannelDeleteAuditLogData(FluxerFramework.API.AuditLogs.ChannelInfoAuditLogModel model, FluxerFramework.API.AuditLogEntry entry);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketChannelDeleteAuditLogDataChannelId(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelName>k__BackingField")]
    internal static extern ref string? SocketChannelDeleteAuditLogDataChannelName(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelType? SocketChannelDeleteAuditLogDataChannelType(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketChannelDeleteAuditLogDataSlowModeInterval(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? SocketChannelDeleteAuditLogDataIsNsfw(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? SocketChannelDeleteAuditLogDataBitrate(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrites>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.Overwrite>? SocketChannelDeleteAuditLogDataOverwrites(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? SocketChannelDeleteAuditLogDataUserLimit(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref FluxerFramework.VideoQualityMode? SocketChannelDeleteAuditLogDataVideoQualityMode(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string? SocketChannelDeleteAuditLogDataRtcRegion(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? SocketChannelDeleteAuditLogDataFlags(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? SocketChannelDeleteAuditLogDataAutoArchiveDuration(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketChannelDeleteAuditLogDataDefaultSlowModeInterval(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? SocketChannelDeleteAuditLogDataDefaultArchiveDuration(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ForumTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ForumTag>? SocketChannelDeleteAuditLogDataForumTags(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? SocketChannelDeleteAuditLogDataTopic(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref FluxerFramework.IEmote? SocketChannelDeleteAuditLogDataDefaultReactionEmoji(F.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketChannelInfoName(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? SocketChannelInfoTopic(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketChannelInfoSlowModeInterval(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? SocketChannelInfoIsNsfw(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? SocketChannelInfoBitrate(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelType? SocketChannelInfoChannelType(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? SocketChannelInfoDefaultArchiveDuration(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ForumTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ForumTag>? SocketChannelInfoForumTags(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref FluxerFramework.IEmote? SocketChannelInfoDefaultReactionEmoji(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? SocketChannelInfoUserLimit(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref FluxerFramework.VideoQualityMode? SocketChannelInfoVideoQualityMode(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RTCRegion>k__BackingField")]
    internal static extern ref string? SocketChannelInfoRTCRegion(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? SocketChannelInfoFlags(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? SocketChannelInfoAutoArchiveDuration(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketChannelInfoDefaultSlowModeInterval(ref F.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketChannelUpdateAuditLogData CreateSocketChannelUpdateAuditLogData(ulong id, FluxerFramework.WebSocket.SocketChannelInfo before, FluxerFramework.WebSocket.SocketChannelInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketChannelUpdateAuditLogDataChannelId(F.SocketChannelUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketChannelInfo SocketChannelUpdateAuditLogDataBefore(F.SocketChannelUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketChannelInfo SocketChannelUpdateAuditLogDataAfter(F.SocketChannelUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketCommandPermissionUpdateAuditLogData CreateSocketCommandPermissionUpdateAuditLogData(IReadOnlyCollection<FluxerFramework.ApplicationCommandPermission>? before, IReadOnlyCollection<FluxerFramework.ApplicationCommandPermission>? after, ulong commandId, ulong appId);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ApplicationId>k__BackingField")]
    internal static extern ref ulong SocketCommandPermissionUpdateAuditLogDataApplicationId(F.SocketCommandPermissionUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandId>k__BackingField")]
    internal static extern ref ulong SocketCommandPermissionUpdateAuditLogDataCommandId(F.SocketCommandPermissionUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ApplicationCommandPermission>? SocketCommandPermissionUpdateAuditLogDataBefore(F.SocketCommandPermissionUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ApplicationCommandPermission>? SocketCommandPermissionUpdateAuditLogDataAfter(F.SocketCommandPermissionUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketEmoteCreateAuditLogData CreateSocketEmoteCreateAuditLogData(ulong id, string? name);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmoteId>k__BackingField")]
    internal static extern ref ulong SocketEmoteCreateAuditLogDataEmoteId(F.SocketEmoteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketEmoteCreateAuditLogDataName(F.SocketEmoteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketEmoteDeleteAuditLogData CreateSocketEmoteDeleteAuditLogData(ulong id, string? name);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmoteId>k__BackingField")]
    internal static extern ref ulong SocketEmoteDeleteAuditLogDataEmoteId(F.SocketEmoteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketEmoteDeleteAuditLogDataName(F.SocketEmoteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketEmoteUpdateAuditLogData CreateSocketEmoteUpdateAuditLogData(ulong id, string? oldName, string? newName);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmoteId>k__BackingField")]
    internal static extern ref ulong SocketEmoteUpdateAuditLogDataEmoteId(F.SocketEmoteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<NewName>k__BackingField")]
    internal static extern ref string? SocketEmoteUpdateAuditLogDataNewName(F.SocketEmoteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OldName>k__BackingField")]
    internal static extern ref string? SocketEmoteUpdateAuditLogDataOldName(F.SocketEmoteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketGuildInfoName(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AfkTimeout>k__BackingField")]
    internal static extern ref int? SocketGuildInfoAfkTimeout(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsEmbeddable>k__BackingField")]
    internal static extern ref bool? SocketGuildInfoIsEmbeddable(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultMessageNotifications>k__BackingField")]
    internal static extern ref FluxerFramework.DefaultMessageNotifications? SocketGuildInfoDefaultMessageNotifications(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MfaLevel>k__BackingField")]
    internal static extern ref FluxerFramework.MfaLevel? SocketGuildInfoMfaLevel(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VerificationLevel>k__BackingField")]
    internal static extern ref FluxerFramework.VerificationLevel? SocketGuildInfoVerificationLevel(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExplicitContentFilter>k__BackingField")]
    internal static extern ref FluxerFramework.ExplicitContentFilterLevel? SocketGuildInfoExplicitContentFilter(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IconHash>k__BackingField")]
    internal static extern ref string? SocketGuildInfoIconHash(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SplashId>k__BackingField")]
    internal static extern ref string? SocketGuildInfoSplashId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DiscoverySplashId>k__BackingField")]
    internal static extern ref string? SocketGuildInfoDiscoverySplashId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AfkChannelId>k__BackingField")]
    internal static extern ref ulong? SocketGuildInfoAfkChannelId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmbedChannelId>k__BackingField")]
    internal static extern ref ulong? SocketGuildInfoEmbedChannelId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SystemChannelId>k__BackingField")]
    internal static extern ref ulong? SocketGuildInfoSystemChannelId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RulesChannelId>k__BackingField")]
    internal static extern ref ulong? SocketGuildInfoRulesChannelId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PublicUpdatesChannelId>k__BackingField")]
    internal static extern ref ulong? SocketGuildInfoPublicUpdatesChannelId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OwnerId>k__BackingField")]
    internal static extern ref ulong? SocketGuildInfoOwnerId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ApplicationId>k__BackingField")]
    internal static extern ref ulong? SocketGuildInfoApplicationId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RegionId>k__BackingField")]
    internal static extern ref string? SocketGuildInfoRegionId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<BannerId>k__BackingField")]
    internal static extern ref string? SocketGuildInfoBannerId(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VanityURLCode>k__BackingField")]
    internal static extern ref string? SocketGuildInfoVanityURLCode(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SystemChannelFlags>k__BackingField")]
    internal static extern ref FluxerFramework.SystemChannelMessageDeny? SocketGuildInfoSystemChannelFlags(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string? SocketGuildInfoDescription(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PreferredLocale>k__BackingField")]
    internal static extern ref string? SocketGuildInfoPreferredLocale(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<NsfwLevel>k__BackingField")]
    internal static extern ref FluxerFramework.NsfwLevel? SocketGuildInfoNsfwLevel(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsBoostProgressBarEnabled>k__BackingField")]
    internal static extern ref bool? SocketGuildInfoIsBoostProgressBarEnabled(F.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketGuildUpdateAuditLogData CreateSocketGuildUpdateAuditLogData(FluxerFramework.WebSocket.SocketGuildInfo? before, FluxerFramework.WebSocket.SocketGuildInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketGuildInfo? SocketGuildUpdateAuditLogDataBefore(F.SocketGuildUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketGuildInfo? SocketGuildUpdateAuditLogDataAfter(F.SocketGuildUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketIntegrationCreatedAuditLogData CreateSocketIntegrationCreatedAuditLogData(FluxerFramework.WebSocket.SocketIntegrationInfo? info);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketIntegrationInfo? SocketIntegrationCreatedAuditLogDataData(F.SocketIntegrationCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketIntegrationDeletedAuditLogData CreateSocketIntegrationDeletedAuditLogData(FluxerFramework.WebSocket.SocketIntegrationInfo? info);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketIntegrationInfo? SocketIntegrationDeletedAuditLogDataData(F.SocketIntegrationDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketIntegrationInfo CreateSocketIntegrationInfo(FluxerFramework.API.AuditLogs.IntegrationInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketIntegrationInfoName(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref string? SocketIntegrationInfoType(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Enabled>k__BackingField")]
    internal static extern ref bool? SocketIntegrationInfoEnabled(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Syncing>k__BackingField")]
    internal static extern ref bool? SocketIntegrationInfoSyncing(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong? SocketIntegrationInfoRoleId(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EnableEmojis>k__BackingField")]
    internal static extern ref bool? SocketIntegrationInfoEnableEmojis(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExpireBehavior>k__BackingField")]
    internal static extern ref FluxerFramework.IntegrationExpireBehavior? SocketIntegrationInfoExpireBehavior(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExpireGracePeriod>k__BackingField")]
    internal static extern ref int? SocketIntegrationInfoExpireGracePeriod(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Scopes>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? SocketIntegrationInfoScopes(F.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketIntegrationUpdatedAuditLogData CreateSocketIntegrationUpdatedAuditLogData(FluxerFramework.WebSocket.SocketIntegrationInfo? before, FluxerFramework.WebSocket.SocketIntegrationInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketIntegrationInfo? SocketIntegrationUpdatedAuditLogDataBefore(F.SocketIntegrationUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketIntegrationInfo? SocketIntegrationUpdatedAuditLogDataAfter(F.SocketIntegrationUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketInviteCreateAuditLogData CreateSocketInviteCreateAuditLogData(FluxerFramework.API.AuditLogs.InviteInfoAuditLogModel model, FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong>? inviter);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxAge>k__BackingField")]
    internal static extern ref int SocketInviteCreateAuditLogDataMaxAge(F.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Code>k__BackingField")]
    internal static extern ref string? SocketInviteCreateAuditLogDataCode(F.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Temporary>k__BackingField")]
    internal static extern ref bool SocketInviteCreateAuditLogDataTemporary(F.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Creator>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong>? SocketInviteCreateAuditLogDataCreator(F.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketInviteCreateAuditLogDataChannelId(F.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Uses>k__BackingField")]
    internal static extern ref int SocketInviteCreateAuditLogDataUses(F.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxUses>k__BackingField")]
    internal static extern ref int SocketInviteCreateAuditLogDataMaxUses(F.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketInviteDeleteAuditLogData CreateSocketInviteDeleteAuditLogData(FluxerFramework.API.AuditLogs.InviteInfoAuditLogModel model, FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong>? inviter);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxAge>k__BackingField")]
    internal static extern ref int SocketInviteDeleteAuditLogDataMaxAge(F.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Code>k__BackingField")]
    internal static extern ref string? SocketInviteDeleteAuditLogDataCode(F.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Temporary>k__BackingField")]
    internal static extern ref bool SocketInviteDeleteAuditLogDataTemporary(F.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Creator>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong>? SocketInviteDeleteAuditLogDataCreator(F.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketInviteDeleteAuditLogDataChannelId(F.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Uses>k__BackingField")]
    internal static extern ref int SocketInviteDeleteAuditLogDataUses(F.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxUses>k__BackingField")]
    internal static extern ref int SocketInviteDeleteAuditLogDataMaxUses(F.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxAge>k__BackingField")]
    internal static extern ref int? SocketInviteInfoMaxAge(ref F.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Code>k__BackingField")]
    internal static extern ref string? SocketInviteInfoCode(ref F.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Temporary>k__BackingField")]
    internal static extern ref bool? SocketInviteInfoTemporary(ref F.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SocketInviteInfoChannelId(ref F.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxUses>k__BackingField")]
    internal static extern ref int? SocketInviteInfoMaxUses(ref F.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CreatorId>k__BackingField")]
    internal static extern ref ulong? SocketInviteInfoCreatorId(ref F.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketInviteUpdateAuditLogData CreateSocketInviteUpdateAuditLogData(FluxerFramework.WebSocket.SocketInviteInfo before, FluxerFramework.WebSocket.SocketInviteInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketInviteInfo SocketInviteUpdateAuditLogDataBefore(F.SocketInviteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketInviteInfo SocketInviteUpdateAuditLogDataAfter(F.SocketInviteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketKickAuditLogData CreateSocketKickAuditLogData(FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> user, string? integrationType);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> SocketKickAuditLogDataTarget(F.SocketKickAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IntegrationType>k__BackingField")]
    internal static extern ref string? SocketKickAuditLogDataIntegrationType(F.SocketKickAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketMemberDisconnectAuditLogData CreateSocketMemberDisconnectAuditLogData(int count);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MemberCount>k__BackingField")]
    internal static extern ref int SocketMemberDisconnectAuditLogDataMemberCount(F.SocketMemberDisconnectAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketMemberMoveAuditLogData CreateSocketMemberMoveAuditLogData(ulong channelId, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketMemberMoveAuditLogDataChannelId(F.SocketMemberMoveAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MemberCount>k__BackingField")]
    internal static extern ref int SocketMemberMoveAuditLogDataMemberCount(F.SocketMemberMoveAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketMemberRoleAuditLogData CreateSocketMemberRoleAuditLogData(IReadOnlyCollection<FluxerFramework.WebSocket.SocketMemberRoleEditInfo>? roles, FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> target, string? integrationType);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.WebSocket.SocketMemberRoleEditInfo>? SocketMemberRoleAuditLogDataRoles(F.SocketMemberRoleAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> SocketMemberRoleAuditLogDataTarget(F.SocketMemberRoleAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IntegrationType>k__BackingField")]
    internal static extern ref string? SocketMemberRoleAuditLogDataIntegrationType(F.SocketMemberRoleAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketMemberRoleEditInfoName(ref F.SocketMemberRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong SocketMemberRoleEditInfoRoleId(ref F.SocketMemberRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Added>k__BackingField")]
    internal static extern ref bool SocketMemberRoleEditInfoAdded(ref F.SocketMemberRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Removed>k__BackingField")]
    internal static extern ref bool SocketMemberRoleEditInfoRemoved(ref F.SocketMemberRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketMemberUpdateAuditLogData CreateSocketMemberUpdateAuditLogData(FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> target, FluxerFramework.Rest.MemberInfo before, FluxerFramework.Rest.MemberInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> SocketMemberUpdateAuditLogDataTarget(F.SocketMemberUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.Rest.MemberInfo SocketMemberUpdateAuditLogDataBefore(F.SocketMemberUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.Rest.MemberInfo SocketMemberUpdateAuditLogDataAfter(F.SocketMemberUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketMessageBulkDeleteAuditLogData CreateSocketMessageBulkDeleteAuditLogData(ulong channelId, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketMessageBulkDeleteAuditLogDataChannelId(F.SocketMessageBulkDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageCount>k__BackingField")]
    internal static extern ref int SocketMessageBulkDeleteAuditLogDataMessageCount(F.SocketMessageBulkDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketMessageDeleteAuditLogData CreateSocketMessageDeleteAuditLogData(ulong channelId, int count, ulong? messageId, FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> user);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageId>k__BackingField")]
    internal static extern ref ulong? SocketMessageDeleteAuditLogDataMessageId(F.SocketMessageDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageCount>k__BackingField")]
    internal static extern ref int SocketMessageDeleteAuditLogDataMessageCount(F.SocketMessageDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketMessageDeleteAuditLogDataChannelId(F.SocketMessageDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> SocketMessageDeleteAuditLogDataTarget(F.SocketMessageDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketMessagePinAuditLogData CreateSocketMessagePinAuditLogData(ulong messageId, ulong channelId, FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong>? user);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageId>k__BackingField")]
    internal static extern ref ulong SocketMessagePinAuditLogDataMessageId(F.SocketMessagePinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketMessagePinAuditLogDataChannelId(F.SocketMessagePinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong>? SocketMessagePinAuditLogDataTarget(F.SocketMessagePinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketMessageUnpinAuditLogData CreateSocketMessageUnpinAuditLogData(ulong messageId, ulong channelId, FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong>? user);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageId>k__BackingField")]
    internal static extern ref ulong SocketMessageUnpinAuditLogDataMessageId(F.SocketMessageUnpinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketMessageUnpinAuditLogDataChannelId(F.SocketMessageUnpinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong>? SocketMessageUnpinAuditLogDataTarget(F.SocketMessageUnpinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketOnboardingInfo CreateSocketOnboardingInfo(FluxerFramework.API.AuditLogs.OnboardingAuditLogModel model, FluxerFramework.WebSocket.DiscordSocketClient discord);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Prompts>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.IGuildOnboardingPrompt>? SocketOnboardingInfoPrompts(F.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Prompts")]
    internal static extern IReadOnlyCollection<Discord.IGuildOnboardingPrompt>? SourceSocketOnboardingInfoPrompts(D.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultChannelIds>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? SocketOnboardingInfoDefaultChannelIds(F.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_DefaultChannelIds")]
    internal static extern IReadOnlyCollection<ulong>? SourceSocketOnboardingInfoDefaultChannelIds(D.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsEnabled>k__BackingField")]
    internal static extern ref bool? SocketOnboardingInfoIsEnabled(F.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsEnabled")]
    internal static extern bool? SourceSocketOnboardingInfoIsEnabled(D.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketOnboardingPromptCreatedAuditLogData CreateSocketOnboardingPromptCreatedAuditLogData(FluxerFramework.WebSocket.SocketOnboardingPromptInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketOnboardingPromptInfo? SocketOnboardingPromptCreatedAuditLogDataData(F.SocketOnboardingPromptCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Data")]
    internal static extern Discord.WebSocket.SocketOnboardingPromptInfo? SourceSocketOnboardingPromptCreatedAuditLogDataData(D.SocketOnboardingPromptCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketOnboardingPromptInfo CreateSocketOnboardingPromptInfo(FluxerFramework.API.AuditLogs.OnboardingPromptAuditLogModel model, FluxerFramework.WebSocket.DiscordSocketClient discord);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Title>k__BackingField")]
    internal static extern ref string? SocketOnboardingPromptInfoTitle(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Title")]
    internal static extern string? SourceSocketOnboardingPromptInfoTitle(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsSingleSelect>k__BackingField")]
    internal static extern ref bool? SocketOnboardingPromptInfoIsSingleSelect(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsSingleSelect")]
    internal static extern bool? SourceSocketOnboardingPromptInfoIsSingleSelect(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsRequired>k__BackingField")]
    internal static extern ref bool? SocketOnboardingPromptInfoIsRequired(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsRequired")]
    internal static extern bool? SourceSocketOnboardingPromptInfoIsRequired(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsInOnboarding>k__BackingField")]
    internal static extern ref bool? SocketOnboardingPromptInfoIsInOnboarding(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsInOnboarding")]
    internal static extern bool? SourceSocketOnboardingPromptInfoIsInOnboarding(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref FluxerFramework.GuildOnboardingPromptType? SocketOnboardingPromptInfoType(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Type")]
    internal static extern Discord.GuildOnboardingPromptType? SourceSocketOnboardingPromptInfoType(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.IGuildOnboardingPromptOption>? SocketOnboardingPromptInfoOptions(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Options")]
    internal static extern IReadOnlyCollection<Discord.IGuildOnboardingPromptOption>? SourceSocketOnboardingPromptInfoOptions(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketOnboardingPromptUpdatedAuditLogData CreateSocketOnboardingPromptUpdatedAuditLogData(FluxerFramework.WebSocket.SocketOnboardingPromptInfo? before, FluxerFramework.WebSocket.SocketOnboardingPromptInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketOnboardingPromptInfo? SocketOnboardingPromptUpdatedAuditLogDataAfter(F.SocketOnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_After")]
    internal static extern Discord.WebSocket.SocketOnboardingPromptInfo? SourceSocketOnboardingPromptUpdatedAuditLogDataAfter(D.SocketOnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketOnboardingPromptInfo? SocketOnboardingPromptUpdatedAuditLogDataBefore(F.SocketOnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Before")]
    internal static extern Discord.WebSocket.SocketOnboardingPromptInfo? SourceSocketOnboardingPromptUpdatedAuditLogDataBefore(D.SocketOnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketOnboardingUpdatedAuditLogData CreateSocketOnboardingUpdatedAuditLogData(FluxerFramework.WebSocket.SocketOnboardingInfo? before, FluxerFramework.WebSocket.SocketOnboardingInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketOnboardingInfo? SocketOnboardingUpdatedAuditLogDataAfter(F.SocketOnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_After")]
    internal static extern Discord.WebSocket.SocketOnboardingInfo? SourceSocketOnboardingUpdatedAuditLogDataAfter(D.SocketOnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketOnboardingInfo? SocketOnboardingUpdatedAuditLogDataBefore(F.SocketOnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Before")]
    internal static extern Discord.WebSocket.SocketOnboardingInfo? SourceSocketOnboardingUpdatedAuditLogDataBefore(D.SocketOnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketOverwriteCreateAuditLogData CreateSocketOverwriteCreateAuditLogData(ulong channelId, FluxerFramework.Overwrite overwrite);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketOverwriteCreateAuditLogDataChannelId(F.SocketOverwriteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrite>k__BackingField")]
    internal static extern ref FluxerFramework.Overwrite SocketOverwriteCreateAuditLogDataOverwrite(F.SocketOverwriteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketOverwriteDeleteAuditLogData CreateSocketOverwriteDeleteAuditLogData(ulong channelId, FluxerFramework.Overwrite deletedOverwrite);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketOverwriteDeleteAuditLogDataChannelId(F.SocketOverwriteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrite>k__BackingField")]
    internal static extern ref FluxerFramework.Overwrite SocketOverwriteDeleteAuditLogDataOverwrite(F.SocketOverwriteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketOverwriteUpdateAuditLogData CreateSocketOverwriteUpdateAuditLogData(ulong channelId, FluxerFramework.OverwritePermissions before, FluxerFramework.OverwritePermissions after, ulong targetId, FluxerFramework.PermissionTarget targetType);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketOverwriteUpdateAuditLogDataChannelId(F.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OldPermissions>k__BackingField")]
    internal static extern ref FluxerFramework.OverwritePermissions SocketOverwriteUpdateAuditLogDataOldPermissions(F.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<NewPermissions>k__BackingField")]
    internal static extern ref FluxerFramework.OverwritePermissions SocketOverwriteUpdateAuditLogDataNewPermissions(F.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OverwriteTargetId>k__BackingField")]
    internal static extern ref ulong SocketOverwriteUpdateAuditLogDataOverwriteTargetId(F.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OverwriteType>k__BackingField")]
    internal static extern ref FluxerFramework.PermissionTarget SocketOverwriteUpdateAuditLogDataOverwriteType(F.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketPruneAuditLogData CreateSocketPruneAuditLogData(int pruneDays, int membersRemoved);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PruneDays>k__BackingField")]
    internal static extern ref int SocketPruneAuditLogDataPruneDays(F.SocketPruneAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MembersRemoved>k__BackingField")]
    internal static extern ref int SocketPruneAuditLogDataMembersRemoved(F.SocketPruneAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketRoleCreateAuditLogData CreateSocketRoleCreateAuditLogData(ulong id, FluxerFramework.WebSocket.SocketRoleEditInfo props);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong SocketRoleCreateAuditLogDataRoleId(F.SocketRoleCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Properties>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketRoleEditInfo SocketRoleCreateAuditLogDataProperties(F.SocketRoleCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketRoleDeleteAuditLogData CreateSocketRoleDeleteAuditLogData(ulong id, FluxerFramework.WebSocket.SocketRoleEditInfo props);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong SocketRoleDeleteAuditLogDataRoleId(F.SocketRoleDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Properties>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketRoleEditInfo SocketRoleDeleteAuditLogDataProperties(F.SocketRoleDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Colors>k__BackingField")]
    internal static extern ref FluxerFramework.RoleColors? SocketRoleEditInfoColors(ref F.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Mentionable>k__BackingField")]
    internal static extern ref bool? SocketRoleEditInfoMentionable(ref F.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Hoist>k__BackingField")]
    internal static extern ref bool? SocketRoleEditInfoHoist(ref F.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketRoleEditInfoName(ref F.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Permissions>k__BackingField")]
    internal static extern ref FluxerFramework.GuildPermissions? SocketRoleEditInfoPermissions(ref F.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IconId>k__BackingField")]
    internal static extern ref string? SocketRoleEditInfoIconId(ref F.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketRoleUpdateAuditLogData CreateSocketRoleUpdateAuditLogData(ulong id, FluxerFramework.WebSocket.SocketRoleEditInfo oldProps, FluxerFramework.WebSocket.SocketRoleEditInfo newProps);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong SocketRoleUpdateAuditLogDataRoleId(F.SocketRoleUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketRoleEditInfo SocketRoleUpdateAuditLogDataBefore(F.SocketRoleUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketRoleEditInfo SocketRoleUpdateAuditLogDataAfter(F.SocketRoleUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketScheduledEventCreateAuditLogData CreateSocketScheduledEventCreateAuditLogData(ulong id, FluxerFramework.API.AuditLogs.ScheduledEventInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Id>k__BackingField")]
    internal static extern ref ulong SocketScheduledEventCreateAuditLogDataId(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SocketScheduledEventCreateAuditLogDataChannelId(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketScheduledEventCreateAuditLogDataName(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string? SocketScheduledEventCreateAuditLogDataDescription(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledStartTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SocketScheduledEventCreateAuditLogDataScheduledStartTime(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledEndTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SocketScheduledEventCreateAuditLogDataScheduledEndTime(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventPrivacyLevel SocketScheduledEventCreateAuditLogDataPrivacyLevel(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventStatus SocketScheduledEventCreateAuditLogDataStatus(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityType>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventType SocketScheduledEventCreateAuditLogDataEntityType(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityId>k__BackingField")]
    internal static extern ref ulong? SocketScheduledEventCreateAuditLogDataEntityId(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Location>k__BackingField")]
    internal static extern ref string? SocketScheduledEventCreateAuditLogDataLocation(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Image>k__BackingField")]
    internal static extern ref string? SocketScheduledEventCreateAuditLogDataImage(F.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketScheduledEventDeleteAuditLogData CreateSocketScheduledEventDeleteAuditLogData(ulong id, FluxerFramework.API.AuditLogs.ScheduledEventInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Id>k__BackingField")]
    internal static extern ref ulong SocketScheduledEventDeleteAuditLogDataId(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SocketScheduledEventDeleteAuditLogDataChannelId(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketScheduledEventDeleteAuditLogDataName(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string? SocketScheduledEventDeleteAuditLogDataDescription(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledStartTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SocketScheduledEventDeleteAuditLogDataScheduledStartTime(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledEndTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SocketScheduledEventDeleteAuditLogDataScheduledEndTime(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventPrivacyLevel? SocketScheduledEventDeleteAuditLogDataPrivacyLevel(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventStatus? SocketScheduledEventDeleteAuditLogDataStatus(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityType>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventType? SocketScheduledEventDeleteAuditLogDataEntityType(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityId>k__BackingField")]
    internal static extern ref ulong? SocketScheduledEventDeleteAuditLogDataEntityId(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Location>k__BackingField")]
    internal static extern ref string? SocketScheduledEventDeleteAuditLogDataLocation(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Image>k__BackingField")]
    internal static extern ref string? SocketScheduledEventDeleteAuditLogDataImage(F.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketScheduledEventInfo CreateSocketScheduledEventInfo(FluxerFramework.API.AuditLogs.ScheduledEventInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SocketScheduledEventInfoChannelId(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketScheduledEventInfoName(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string? SocketScheduledEventInfoDescription(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledStartTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SocketScheduledEventInfoScheduledStartTime(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledEndTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SocketScheduledEventInfoScheduledEndTime(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventPrivacyLevel? SocketScheduledEventInfoPrivacyLevel(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventStatus? SocketScheduledEventInfoStatus(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityType>k__BackingField")]
    internal static extern ref FluxerFramework.GuildScheduledEventType? SocketScheduledEventInfoEntityType(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityId>k__BackingField")]
    internal static extern ref ulong? SocketScheduledEventInfoEntityId(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Location>k__BackingField")]
    internal static extern ref string? SocketScheduledEventInfoLocation(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Image>k__BackingField")]
    internal static extern ref string? SocketScheduledEventInfoImage(F.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketScheduledEventUpdateAuditLogData CreateSocketScheduledEventUpdateAuditLogData(ulong id, FluxerFramework.WebSocket.SocketScheduledEventInfo? before, FluxerFramework.WebSocket.SocketScheduledEventInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Id>k__BackingField")]
    internal static extern ref ulong SocketScheduledEventUpdateAuditLogDataId(F.SocketScheduledEventUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketScheduledEventInfo? SocketScheduledEventUpdateAuditLogDataBefore(F.SocketScheduledEventUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketScheduledEventInfo? SocketScheduledEventUpdateAuditLogDataAfter(F.SocketScheduledEventUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketStageInfo CreateSocketStageInfo(FluxerFramework.StagePrivacyLevel? level, string? topic);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? SocketStageInfoTopic(F.SocketStageInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref FluxerFramework.StagePrivacyLevel? SocketStageInfoPrivacyLevel(F.SocketStageInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketStageInstanceCreateAuditLogData CreateSocketStageInstanceCreateAuditLogData(string? topic, FluxerFramework.StagePrivacyLevel privacyLevel, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? SocketStageInstanceCreateAuditLogDataTopic(F.SocketStageInstanceCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref FluxerFramework.StagePrivacyLevel SocketStageInstanceCreateAuditLogDataPrivacyLevel(F.SocketStageInstanceCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StageChannelId>k__BackingField")]
    internal static extern ref ulong SocketStageInstanceCreateAuditLogDataStageChannelId(F.SocketStageInstanceCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketStageInstanceDeleteAuditLogData CreateSocketStageInstanceDeleteAuditLogData(string? topic, FluxerFramework.StagePrivacyLevel privacyLevel, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? SocketStageInstanceDeleteAuditLogDataTopic(F.SocketStageInstanceDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref FluxerFramework.StagePrivacyLevel SocketStageInstanceDeleteAuditLogDataPrivacyLevel(F.SocketStageInstanceDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StageChannelId>k__BackingField")]
    internal static extern ref ulong SocketStageInstanceDeleteAuditLogDataStageChannelId(F.SocketStageInstanceDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketStageInstanceUpdatedAuditLogData CreateSocketStageInstanceUpdatedAuditLogData(ulong channelId, FluxerFramework.WebSocket.SocketStageInfo? before, FluxerFramework.WebSocket.SocketStageInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StageChannelId>k__BackingField")]
    internal static extern ref ulong SocketStageInstanceUpdatedAuditLogDataStageChannelId(F.SocketStageInstanceUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketStageInfo? SocketStageInstanceUpdatedAuditLogDataBefore(F.SocketStageInstanceUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketStageInfo? SocketStageInstanceUpdatedAuditLogDataAfter(F.SocketStageInstanceUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketStickerCreatedAuditLogData CreateSocketStickerCreatedAuditLogData(ulong id, FluxerFramework.WebSocket.SocketStickerInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StickerId>k__BackingField")]
    internal static extern ref ulong SocketStickerCreatedAuditLogDataStickerId(F.SocketStickerCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketStickerInfo? SocketStickerCreatedAuditLogDataData(F.SocketStickerCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketStickerDeletedAuditLogData CreateSocketStickerDeletedAuditLogData(ulong id, FluxerFramework.WebSocket.SocketStickerInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StickerId>k__BackingField")]
    internal static extern ref ulong SocketStickerDeletedAuditLogDataStickerId(F.SocketStickerDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketStickerInfo? SocketStickerDeletedAuditLogDataData(F.SocketStickerDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketStickerInfo CreateSocketStickerInfo(FluxerFramework.API.AuditLogs.StickerInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketStickerInfoName(F.SocketStickerInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Tags>k__BackingField")]
    internal static extern ref string? SocketStickerInfoTags(F.SocketStickerInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string? SocketStickerInfoDescription(F.SocketStickerInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketStickerUpdatedAuditLogData CreateSocketStickerUpdatedAuditLogData(ulong id, FluxerFramework.WebSocket.SocketStickerInfo? before, FluxerFramework.WebSocket.SocketStickerInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StickerId>k__BackingField")]
    internal static extern ref ulong SocketStickerUpdatedAuditLogDataStickerId(F.SocketStickerUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketStickerInfo? SocketStickerUpdatedAuditLogDataBefore(F.SocketStickerUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketStickerInfo? SocketStickerUpdatedAuditLogDataAfter(F.SocketStickerUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketThreadCreateAuditLogData CreateSocketThreadCreateAuditLogData(ulong id, FluxerFramework.API.AuditLogs.ThreadInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadId>k__BackingField")]
    internal static extern ref ulong SocketThreadCreateAuditLogDataThreadId(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadName>k__BackingField")]
    internal static extern ref string? SocketThreadCreateAuditLogDataThreadName(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadType>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadType SocketThreadCreateAuditLogDataThreadType(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsArchived>k__BackingField")]
    internal static extern ref bool SocketThreadCreateAuditLogDataIsArchived(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration SocketThreadCreateAuditLogDataAutoArchiveDuration(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsLocked>k__BackingField")]
    internal static extern ref bool SocketThreadCreateAuditLogDataIsLocked(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketThreadCreateAuditLogDataSlowModeInterval(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AppliedTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? SocketThreadCreateAuditLogDataAppliedTags(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? SocketThreadCreateAuditLogDataFlags(F.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketThreadDeleteAuditLogData CreateSocketThreadDeleteAuditLogData(ulong id, FluxerFramework.API.AuditLogs.ThreadInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadId>k__BackingField")]
    internal static extern ref ulong SocketThreadDeleteAuditLogDataThreadId(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadName>k__BackingField")]
    internal static extern ref string? SocketThreadDeleteAuditLogDataThreadName(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadType>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadType SocketThreadDeleteAuditLogDataThreadType(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsArchived>k__BackingField")]
    internal static extern ref bool SocketThreadDeleteAuditLogDataIsArchived(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration SocketThreadDeleteAuditLogDataAutoArchiveDuration(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsLocked>k__BackingField")]
    internal static extern ref bool SocketThreadDeleteAuditLogDataIsLocked(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketThreadDeleteAuditLogDataSlowModeInterval(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AppliedTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? SocketThreadDeleteAuditLogDataAppliedTags(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? SocketThreadDeleteAuditLogDataFlags(F.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketThreadInfo CreateSocketThreadInfo(FluxerFramework.API.AuditLogs.ThreadInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketThreadInfoName(F.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsArchived>k__BackingField")]
    internal static extern ref bool? SocketThreadInfoIsArchived(F.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? SocketThreadInfoAutoArchiveDuration(F.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsLocked>k__BackingField")]
    internal static extern ref bool? SocketThreadInfoIsLocked(F.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SocketThreadInfoSlowModeInterval(F.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AppliedTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? SocketThreadInfoAppliedTags(F.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? SocketThreadInfoFlags(F.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadType SocketThreadInfoType(F.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketThreadUpdateAuditLogData CreateSocketThreadUpdateAuditLogData(FluxerFramework.ThreadType type, FluxerFramework.Rest.ThreadInfo? before, FluxerFramework.Rest.ThreadInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadType>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadType SocketThreadUpdateAuditLogDataThreadType(F.SocketThreadUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.Rest.ThreadInfo? SocketThreadUpdateAuditLogDataBefore(F.SocketThreadUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.Rest.ThreadInfo? SocketThreadUpdateAuditLogDataAfter(F.SocketThreadUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketUnbanAuditLogData CreateSocketUnbanAuditLogData(FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> user);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref FluxerFramework.Cacheable<FluxerFramework.WebSocket.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> SocketUnbanAuditLogDataTarget(F.SocketUnbanAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketVoiceChannelStatusDeleteAuditLogData CreateSocketVoiceChannelStatusDeleteAuditLogData(ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketVoiceChannelStatusDeleteAuditLogDataChannelId(F.SocketVoiceChannelStatusDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketVoiceChannelStatusUpdatedAuditLogData CreateSocketVoiceChannelStatusUpdatedAuditLogData(string? status, ulong channelId);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref string? SocketVoiceChannelStatusUpdatedAuditLogDataStatus(F.SocketVoiceChannelStatusUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketVoiceChannelStatusUpdatedAuditLogDataChannelId(F.SocketVoiceChannelStatusUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketWebhookCreateAuditLogData CreateSocketWebhookCreateAuditLogData(ulong webhookId, FluxerFramework.API.AuditLogs.WebhookInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<WebhookId>k__BackingField")]
    internal static extern ref ulong SocketWebhookCreateAuditLogDataWebhookId(F.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref FluxerFramework.WebhookType SocketWebhookCreateAuditLogDataType(F.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketWebhookCreateAuditLogDataName(F.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketWebhookCreateAuditLogDataChannelId(F.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Avatar>k__BackingField")]
    internal static extern ref string? SocketWebhookCreateAuditLogDataAvatar(F.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketWebhookDeletedAuditLogData CreateSocketWebhookDeletedAuditLogData(ulong id, FluxerFramework.API.AuditLogs.WebhookInfoAuditLogModel model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<WebhookId>k__BackingField")]
    internal static extern ref ulong SocketWebhookDeletedAuditLogDataWebhookId(F.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SocketWebhookDeletedAuditLogDataChannelId(F.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref FluxerFramework.WebhookType SocketWebhookDeletedAuditLogDataType(F.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketWebhookDeletedAuditLogDataName(F.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Avatar>k__BackingField")]
    internal static extern ref string? SocketWebhookDeletedAuditLogDataAvatar(F.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? SocketWebhookInfoName(ref F.SocketWebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SocketWebhookInfoChannelId(ref F.SocketWebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Avatar>k__BackingField")]
    internal static extern ref string? SocketWebhookInfoAvatar(ref F.SocketWebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.SocketWebhookUpdateAuditLogData CreateSocketWebhookUpdateAuditLogData(FluxerFramework.WebSocket.SocketWebhookInfo before, FluxerFramework.WebSocket.SocketWebhookInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketWebhookInfo SocketWebhookUpdateAuditLogDataBefore(F.SocketWebhookUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref FluxerFramework.WebSocket.SocketWebhookInfo SocketWebhookUpdateAuditLogDataAfter(F.SocketWebhookUpdateAuditLogData value);

}

