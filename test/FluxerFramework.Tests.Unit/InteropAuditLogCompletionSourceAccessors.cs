#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using D = Discord.WebSocket;
using F = FluxerFramework.WebSocket;
using DR = Discord.Rest;
using FR = FluxerFramework.Rest;

namespace FluxerFramework.Tests;

// All source fixture types and members are pinned static signatures. No reflection
// or original client download is used to construct or inspect these snapshots.
internal static class InteropAuditLogCompletionSourceAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketAutoModBlockedMessageAuditLogData NewSocketAutoModBlockedMessageAuditLogData(ulong channelId, string autoModRuleName, Discord.AutoModTriggerType autoModRuleTriggerType);

    internal static D.SocketAutoModBlockedMessageAuditLogData FixtureSocketAutoModBlockedMessageAuditLogData() => NewSocketAutoModBlockedMessageAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketAutoModBlockedMessageAuditLogDataChannelId(D.SocketAutoModBlockedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleName>k__BackingField")]
    internal static extern ref string SourceSocketAutoModBlockedMessageAuditLogDataAutoModRuleName(D.SocketAutoModBlockedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleTriggerType>k__BackingField")]
    internal static extern ref Discord.AutoModTriggerType SourceSocketAutoModBlockedMessageAuditLogDataAutoModRuleTriggerType(D.SocketAutoModBlockedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketAutoModFlaggedMessageAuditLogData NewSocketAutoModFlaggedMessageAuditLogData(ulong? channelId, string autoModRuleName, Discord.AutoModTriggerType autoModRuleTriggerType);

    internal static D.SocketAutoModFlaggedMessageAuditLogData FixtureSocketAutoModFlaggedMessageAuditLogData() => NewSocketAutoModFlaggedMessageAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketAutoModFlaggedMessageAuditLogDataChannelId(D.SocketAutoModFlaggedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleName>k__BackingField")]
    internal static extern ref string SourceSocketAutoModFlaggedMessageAuditLogDataAutoModRuleName(D.SocketAutoModFlaggedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleTriggerType>k__BackingField")]
    internal static extern ref Discord.AutoModTriggerType SourceSocketAutoModFlaggedMessageAuditLogDataAutoModRuleTriggerType(D.SocketAutoModFlaggedMessageAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketAutoModRuleCreatedAuditLogData NewSocketAutoModRuleCreatedAuditLogData(Discord.WebSocket.SocketAutoModRuleInfo data);

    internal static D.SocketAutoModRuleCreatedAuditLogData FixtureSocketAutoModRuleCreatedAuditLogData() => NewSocketAutoModRuleCreatedAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketAutoModRuleInfo SourceSocketAutoModRuleCreatedAuditLogDataData(D.SocketAutoModRuleCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketAutoModRuleDeletedAuditLogData NewSocketAutoModRuleDeletedAuditLogData(Discord.WebSocket.SocketAutoModRuleInfo data);

    internal static D.SocketAutoModRuleDeletedAuditLogData FixtureSocketAutoModRuleDeletedAuditLogData() => NewSocketAutoModRuleDeletedAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketAutoModRuleInfo SourceSocketAutoModRuleDeletedAuditLogDataData(D.SocketAutoModRuleDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketAutoModRuleInfo NewSocketAutoModRuleInfo([UnsafeAccessorType("Discord.API.AuditLogs.AutoModRuleInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketAutoModRuleInfo FixtureSocketAutoModRuleInfo() => NewSocketAutoModRuleInfo(ModelAutoModRuleInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketAutoModRuleInfoName(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EventType>k__BackingField")]
    internal static extern ref Discord.AutoModEventType? SourceSocketAutoModRuleInfoEventType(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TriggerType>k__BackingField")]
    internal static extern ref Discord.AutoModTriggerType? SourceSocketAutoModRuleInfoTriggerType(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Enabled>k__BackingField")]
    internal static extern ref bool? SourceSocketAutoModRuleInfoEnabled(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExemptRoles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> SourceSocketAutoModRuleInfoExemptRoles(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExemptChannels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> SourceSocketAutoModRuleInfoExemptChannels(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<KeywordFilter>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string> SourceSocketAutoModRuleInfoKeywordFilter(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RegexPatterns>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string> SourceSocketAutoModRuleInfoRegexPatterns(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AllowList>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string> SourceSocketAutoModRuleInfoAllowList(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Presets>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.KeywordPresetTypes> SourceSocketAutoModRuleInfoPresets(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MentionTotalLimit>k__BackingField")]
    internal static extern ref int? SourceSocketAutoModRuleInfoMentionTotalLimit(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Actions>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.AutoModRuleAction> SourceSocketAutoModRuleInfoActions(D.SocketAutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.AutoModRuleUpdatedAuditLogData NewAutoModRuleUpdatedAuditLogData(Discord.WebSocket.SocketAutoModRuleInfo before, Discord.WebSocket.SocketAutoModRuleInfo after);

    internal static D.AutoModRuleUpdatedAuditLogData FixtureAutoModRuleUpdatedAuditLogData() => NewAutoModRuleUpdatedAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketAutoModRuleInfo SourceAutoModRuleUpdatedAuditLogDataBefore(D.AutoModRuleUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketAutoModRuleInfo SourceAutoModRuleUpdatedAuditLogDataAfter(D.AutoModRuleUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketAutoModTimeoutUserAuditLogData NewSocketAutoModTimeoutUserAuditLogData(ulong channelId, string autoModRuleName, Discord.AutoModTriggerType autoModRuleTriggerType);

    internal static D.SocketAutoModTimeoutUserAuditLogData FixtureSocketAutoModTimeoutUserAuditLogData() => NewSocketAutoModTimeoutUserAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketAutoModTimeoutUserAuditLogDataChannelId(D.SocketAutoModTimeoutUserAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleName>k__BackingField")]
    internal static extern ref string SourceSocketAutoModTimeoutUserAuditLogDataAutoModRuleName(D.SocketAutoModTimeoutUserAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoModRuleTriggerType>k__BackingField")]
    internal static extern ref Discord.AutoModTriggerType SourceSocketAutoModTimeoutUserAuditLogDataAutoModRuleTriggerType(D.SocketAutoModTimeoutUserAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketBanAuditLogData NewSocketBanAuditLogData(Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> user);

    internal static D.SocketBanAuditLogData FixtureSocketBanAuditLogData() => NewSocketBanAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> SourceSocketBanAuditLogDataTarget(D.SocketBanAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketBotAddAuditLogData NewSocketBotAddAuditLogData(Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> bot);

    internal static D.SocketBotAddAuditLogData FixtureSocketBotAddAuditLogData() => NewSocketBotAddAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> SourceSocketBotAddAuditLogDataTarget(D.SocketBotAddAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketChannelCreateAuditLogData NewSocketChannelCreateAuditLogData([UnsafeAccessorType("Discord.API.AuditLogs.ChannelInfoAuditLogModel, Discord.Net.Rest")] object model, [UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object entry);

    internal static D.SocketChannelCreateAuditLogData FixtureSocketChannelCreateAuditLogData() => NewSocketChannelCreateAuditLogData(ModelChannelInfoAuditLogModel(), ModelAuditLogEntry());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketChannelCreateAuditLogDataChannelId(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelName>k__BackingField")]
    internal static extern ref string SourceSocketChannelCreateAuditLogDataChannelName(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref Discord.ChannelType SourceSocketChannelCreateAuditLogDataChannelType(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketChannelCreateAuditLogDataSlowModeInterval(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? SourceSocketChannelCreateAuditLogDataIsNsfw(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? SourceSocketChannelCreateAuditLogDataBitrate(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? SourceSocketChannelCreateAuditLogDataAutoArchiveDuration(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultAutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? SourceSocketChannelCreateAuditLogDataDefaultAutoArchiveDuration(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketChannelCreateAuditLogDataDefaultSlowModeInterval(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string SourceSocketChannelCreateAuditLogDataTopic(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AvailableTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.ForumTag> SourceSocketChannelCreateAuditLogDataAvailableTags(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref Discord.IEmote SourceSocketChannelCreateAuditLogDataDefaultReactionEmoji(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? SourceSocketChannelCreateAuditLogDataUserLimit(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref Discord.VideoQualityMode? SourceSocketChannelCreateAuditLogDataVideoQualityMode(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string SourceSocketChannelCreateAuditLogDataRtcRegion(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? SourceSocketChannelCreateAuditLogDataFlags(D.SocketChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketChannelDeleteAuditLogData NewSocketChannelDeleteAuditLogData([UnsafeAccessorType("Discord.API.AuditLogs.ChannelInfoAuditLogModel, Discord.Net.Rest")] object model, [UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object entry);

    internal static D.SocketChannelDeleteAuditLogData FixtureSocketChannelDeleteAuditLogData() => NewSocketChannelDeleteAuditLogData(ModelChannelInfoAuditLogModel(), ModelAuditLogEntry());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketChannelDeleteAuditLogDataChannelId(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelName>k__BackingField")]
    internal static extern ref string SourceSocketChannelDeleteAuditLogDataChannelName(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref Discord.ChannelType? SourceSocketChannelDeleteAuditLogDataChannelType(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketChannelDeleteAuditLogDataSlowModeInterval(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? SourceSocketChannelDeleteAuditLogDataIsNsfw(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? SourceSocketChannelDeleteAuditLogDataBitrate(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrites>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.Overwrite> SourceSocketChannelDeleteAuditLogDataOverwrites(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? SourceSocketChannelDeleteAuditLogDataUserLimit(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref Discord.VideoQualityMode? SourceSocketChannelDeleteAuditLogDataVideoQualityMode(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string SourceSocketChannelDeleteAuditLogDataRtcRegion(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? SourceSocketChannelDeleteAuditLogDataFlags(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? SourceSocketChannelDeleteAuditLogDataAutoArchiveDuration(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketChannelDeleteAuditLogDataDefaultSlowModeInterval(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? SourceSocketChannelDeleteAuditLogDataDefaultArchiveDuration(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ForumTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.ForumTag> SourceSocketChannelDeleteAuditLogDataForumTags(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string SourceSocketChannelDeleteAuditLogDataTopic(D.SocketChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref Discord.IEmote SourceSocketChannelDeleteAuditLogDataDefaultReactionEmoji(D.SocketChannelDeleteAuditLogData value);

    internal static D.SocketChannelInfo FixtureSocketChannelInfo() => default;

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketChannelInfoName(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string SourceSocketChannelInfoTopic(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketChannelInfoSlowModeInterval(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? SourceSocketChannelInfoIsNsfw(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? SourceSocketChannelInfoBitrate(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref Discord.ChannelType? SourceSocketChannelInfoChannelType(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? SourceSocketChannelInfoDefaultArchiveDuration(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ForumTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.ForumTag> SourceSocketChannelInfoForumTags(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref Discord.IEmote SourceSocketChannelInfoDefaultReactionEmoji(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? SourceSocketChannelInfoUserLimit(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref Discord.VideoQualityMode? SourceSocketChannelInfoVideoQualityMode(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RTCRegion>k__BackingField")]
    internal static extern ref string SourceSocketChannelInfoRTCRegion(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? SourceSocketChannelInfoFlags(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? SourceSocketChannelInfoAutoArchiveDuration(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketChannelInfoDefaultSlowModeInterval(ref D.SocketChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketChannelUpdateAuditLogData NewSocketChannelUpdateAuditLogData(ulong id, Discord.WebSocket.SocketChannelInfo before, Discord.WebSocket.SocketChannelInfo after);

    internal static D.SocketChannelUpdateAuditLogData FixtureSocketChannelUpdateAuditLogData() => NewSocketChannelUpdateAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketChannelUpdateAuditLogDataChannelId(D.SocketChannelUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketChannelInfo SourceSocketChannelUpdateAuditLogDataBefore(D.SocketChannelUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketChannelInfo SourceSocketChannelUpdateAuditLogDataAfter(D.SocketChannelUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketCommandPermissionUpdateAuditLogData NewSocketCommandPermissionUpdateAuditLogData(IReadOnlyCollection<Discord.ApplicationCommandPermission> before, IReadOnlyCollection<Discord.ApplicationCommandPermission> after, ulong commandId, ulong appId);

    internal static D.SocketCommandPermissionUpdateAuditLogData FixtureSocketCommandPermissionUpdateAuditLogData() => NewSocketCommandPermissionUpdateAuditLogData(default!, default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ApplicationId>k__BackingField")]
    internal static extern ref ulong SourceSocketCommandPermissionUpdateAuditLogDataApplicationId(D.SocketCommandPermissionUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandId>k__BackingField")]
    internal static extern ref ulong SourceSocketCommandPermissionUpdateAuditLogDataCommandId(D.SocketCommandPermissionUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.ApplicationCommandPermission> SourceSocketCommandPermissionUpdateAuditLogDataBefore(D.SocketCommandPermissionUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.ApplicationCommandPermission> SourceSocketCommandPermissionUpdateAuditLogDataAfter(D.SocketCommandPermissionUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketEmoteCreateAuditLogData NewSocketEmoteCreateAuditLogData(ulong id, string name);

    internal static D.SocketEmoteCreateAuditLogData FixtureSocketEmoteCreateAuditLogData() => NewSocketEmoteCreateAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmoteId>k__BackingField")]
    internal static extern ref ulong SourceSocketEmoteCreateAuditLogDataEmoteId(D.SocketEmoteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketEmoteCreateAuditLogDataName(D.SocketEmoteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketEmoteDeleteAuditLogData NewSocketEmoteDeleteAuditLogData(ulong id, string name);

    internal static D.SocketEmoteDeleteAuditLogData FixtureSocketEmoteDeleteAuditLogData() => NewSocketEmoteDeleteAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmoteId>k__BackingField")]
    internal static extern ref ulong SourceSocketEmoteDeleteAuditLogDataEmoteId(D.SocketEmoteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketEmoteDeleteAuditLogDataName(D.SocketEmoteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketEmoteUpdateAuditLogData NewSocketEmoteUpdateAuditLogData(ulong id, string oldName, string newName);

    internal static D.SocketEmoteUpdateAuditLogData FixtureSocketEmoteUpdateAuditLogData() => NewSocketEmoteUpdateAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmoteId>k__BackingField")]
    internal static extern ref ulong SourceSocketEmoteUpdateAuditLogDataEmoteId(D.SocketEmoteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<NewName>k__BackingField")]
    internal static extern ref string SourceSocketEmoteUpdateAuditLogDataNewName(D.SocketEmoteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OldName>k__BackingField")]
    internal static extern ref string SourceSocketEmoteUpdateAuditLogDataOldName(D.SocketEmoteUpdateAuditLogData value);

    internal static D.SocketGuildInfo FixtureSocketGuildInfo() => new D.SocketGuildInfo();

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoName(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AfkTimeout>k__BackingField")]
    internal static extern ref int? SourceSocketGuildInfoAfkTimeout(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsEmbeddable>k__BackingField")]
    internal static extern ref bool? SourceSocketGuildInfoIsEmbeddable(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultMessageNotifications>k__BackingField")]
    internal static extern ref Discord.DefaultMessageNotifications? SourceSocketGuildInfoDefaultMessageNotifications(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MfaLevel>k__BackingField")]
    internal static extern ref Discord.MfaLevel? SourceSocketGuildInfoMfaLevel(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VerificationLevel>k__BackingField")]
    internal static extern ref Discord.VerificationLevel? SourceSocketGuildInfoVerificationLevel(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExplicitContentFilter>k__BackingField")]
    internal static extern ref Discord.ExplicitContentFilterLevel? SourceSocketGuildInfoExplicitContentFilter(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IconHash>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoIconHash(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SplashId>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoSplashId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DiscoverySplashId>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoDiscoverySplashId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AfkChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketGuildInfoAfkChannelId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmbedChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketGuildInfoEmbedChannelId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SystemChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketGuildInfoSystemChannelId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RulesChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketGuildInfoRulesChannelId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PublicUpdatesChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketGuildInfoPublicUpdatesChannelId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OwnerId>k__BackingField")]
    internal static extern ref ulong? SourceSocketGuildInfoOwnerId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ApplicationId>k__BackingField")]
    internal static extern ref ulong? SourceSocketGuildInfoApplicationId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RegionId>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoRegionId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<BannerId>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoBannerId(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VanityURLCode>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoVanityURLCode(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SystemChannelFlags>k__BackingField")]
    internal static extern ref Discord.SystemChannelMessageDeny? SourceSocketGuildInfoSystemChannelFlags(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoDescription(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PreferredLocale>k__BackingField")]
    internal static extern ref string SourceSocketGuildInfoPreferredLocale(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<NsfwLevel>k__BackingField")]
    internal static extern ref Discord.NsfwLevel? SourceSocketGuildInfoNsfwLevel(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsBoostProgressBarEnabled>k__BackingField")]
    internal static extern ref bool? SourceSocketGuildInfoIsBoostProgressBarEnabled(D.SocketGuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketGuildUpdateAuditLogData NewSocketGuildUpdateAuditLogData(Discord.WebSocket.SocketGuildInfo before, Discord.WebSocket.SocketGuildInfo after);

    internal static D.SocketGuildUpdateAuditLogData FixtureSocketGuildUpdateAuditLogData() => NewSocketGuildUpdateAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketGuildInfo SourceSocketGuildUpdateAuditLogDataBefore(D.SocketGuildUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketGuildInfo SourceSocketGuildUpdateAuditLogDataAfter(D.SocketGuildUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketIntegrationCreatedAuditLogData NewSocketIntegrationCreatedAuditLogData(Discord.WebSocket.SocketIntegrationInfo info);

    internal static D.SocketIntegrationCreatedAuditLogData FixtureSocketIntegrationCreatedAuditLogData() => NewSocketIntegrationCreatedAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketIntegrationInfo SourceSocketIntegrationCreatedAuditLogDataData(D.SocketIntegrationCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketIntegrationDeletedAuditLogData NewSocketIntegrationDeletedAuditLogData(Discord.WebSocket.SocketIntegrationInfo info);

    internal static D.SocketIntegrationDeletedAuditLogData FixtureSocketIntegrationDeletedAuditLogData() => NewSocketIntegrationDeletedAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketIntegrationInfo SourceSocketIntegrationDeletedAuditLogDataData(D.SocketIntegrationDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketIntegrationInfo NewSocketIntegrationInfo([UnsafeAccessorType("Discord.API.AuditLogs.IntegrationInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketIntegrationInfo FixtureSocketIntegrationInfo() => NewSocketIntegrationInfo(ModelIntegrationInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketIntegrationInfoName(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref string SourceSocketIntegrationInfoType(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Enabled>k__BackingField")]
    internal static extern ref bool? SourceSocketIntegrationInfoEnabled(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Syncing>k__BackingField")]
    internal static extern ref bool? SourceSocketIntegrationInfoSyncing(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong? SourceSocketIntegrationInfoRoleId(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EnableEmojis>k__BackingField")]
    internal static extern ref bool? SourceSocketIntegrationInfoEnableEmojis(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExpireBehavior>k__BackingField")]
    internal static extern ref Discord.IntegrationExpireBehavior? SourceSocketIntegrationInfoExpireBehavior(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExpireGracePeriod>k__BackingField")]
    internal static extern ref int? SourceSocketIntegrationInfoExpireGracePeriod(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Scopes>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string> SourceSocketIntegrationInfoScopes(D.SocketIntegrationInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketIntegrationUpdatedAuditLogData NewSocketIntegrationUpdatedAuditLogData(Discord.WebSocket.SocketIntegrationInfo before, Discord.WebSocket.SocketIntegrationInfo after);

    internal static D.SocketIntegrationUpdatedAuditLogData FixtureSocketIntegrationUpdatedAuditLogData() => NewSocketIntegrationUpdatedAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketIntegrationInfo SourceSocketIntegrationUpdatedAuditLogDataBefore(D.SocketIntegrationUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketIntegrationInfo SourceSocketIntegrationUpdatedAuditLogDataAfter(D.SocketIntegrationUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketInviteCreateAuditLogData NewSocketInviteCreateAuditLogData([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong>? inviter);

    internal static D.SocketInviteCreateAuditLogData FixtureSocketInviteCreateAuditLogData() => NewSocketInviteCreateAuditLogData(ModelInviteInfoAuditLogModel(), default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxAge>k__BackingField")]
    internal static extern ref int SourceSocketInviteCreateAuditLogDataMaxAge(D.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Code>k__BackingField")]
    internal static extern ref string SourceSocketInviteCreateAuditLogDataCode(D.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Temporary>k__BackingField")]
    internal static extern ref bool SourceSocketInviteCreateAuditLogDataTemporary(D.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Creator>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong>? SourceSocketInviteCreateAuditLogDataCreator(D.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketInviteCreateAuditLogDataChannelId(D.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Uses>k__BackingField")]
    internal static extern ref int SourceSocketInviteCreateAuditLogDataUses(D.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxUses>k__BackingField")]
    internal static extern ref int SourceSocketInviteCreateAuditLogDataMaxUses(D.SocketInviteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketInviteDeleteAuditLogData NewSocketInviteDeleteAuditLogData([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object model, Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong>? inviter);

    internal static D.SocketInviteDeleteAuditLogData FixtureSocketInviteDeleteAuditLogData() => NewSocketInviteDeleteAuditLogData(ModelInviteInfoAuditLogModel(), default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxAge>k__BackingField")]
    internal static extern ref int SourceSocketInviteDeleteAuditLogDataMaxAge(D.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Code>k__BackingField")]
    internal static extern ref string SourceSocketInviteDeleteAuditLogDataCode(D.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Temporary>k__BackingField")]
    internal static extern ref bool SourceSocketInviteDeleteAuditLogDataTemporary(D.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Creator>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong>? SourceSocketInviteDeleteAuditLogDataCreator(D.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketInviteDeleteAuditLogDataChannelId(D.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Uses>k__BackingField")]
    internal static extern ref int SourceSocketInviteDeleteAuditLogDataUses(D.SocketInviteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxUses>k__BackingField")]
    internal static extern ref int SourceSocketInviteDeleteAuditLogDataMaxUses(D.SocketInviteDeleteAuditLogData value);

    internal static D.SocketInviteInfo FixtureSocketInviteInfo() => default;

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxAge>k__BackingField")]
    internal static extern ref int? SourceSocketInviteInfoMaxAge(ref D.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Code>k__BackingField")]
    internal static extern ref string SourceSocketInviteInfoCode(ref D.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Temporary>k__BackingField")]
    internal static extern ref bool? SourceSocketInviteInfoTemporary(ref D.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketInviteInfoChannelId(ref D.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxUses>k__BackingField")]
    internal static extern ref int? SourceSocketInviteInfoMaxUses(ref D.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CreatorId>k__BackingField")]
    internal static extern ref ulong? SourceSocketInviteInfoCreatorId(ref D.SocketInviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketInviteUpdateAuditLogData NewSocketInviteUpdateAuditLogData(Discord.WebSocket.SocketInviteInfo before, Discord.WebSocket.SocketInviteInfo after);

    internal static D.SocketInviteUpdateAuditLogData FixtureSocketInviteUpdateAuditLogData() => NewSocketInviteUpdateAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketInviteInfo SourceSocketInviteUpdateAuditLogDataBefore(D.SocketInviteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketInviteInfo SourceSocketInviteUpdateAuditLogDataAfter(D.SocketInviteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketKickAuditLogData NewSocketKickAuditLogData(Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> user, string integrationType);

    internal static D.SocketKickAuditLogData FixtureSocketKickAuditLogData() => NewSocketKickAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> SourceSocketKickAuditLogDataTarget(D.SocketKickAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IntegrationType>k__BackingField")]
    internal static extern ref string SourceSocketKickAuditLogDataIntegrationType(D.SocketKickAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketMemberDisconnectAuditLogData NewSocketMemberDisconnectAuditLogData(int count);

    internal static D.SocketMemberDisconnectAuditLogData FixtureSocketMemberDisconnectAuditLogData() => NewSocketMemberDisconnectAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MemberCount>k__BackingField")]
    internal static extern ref int SourceSocketMemberDisconnectAuditLogDataMemberCount(D.SocketMemberDisconnectAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketMemberMoveAuditLogData NewSocketMemberMoveAuditLogData(ulong channelId, int count);

    internal static D.SocketMemberMoveAuditLogData FixtureSocketMemberMoveAuditLogData() => NewSocketMemberMoveAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketMemberMoveAuditLogDataChannelId(D.SocketMemberMoveAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MemberCount>k__BackingField")]
    internal static extern ref int SourceSocketMemberMoveAuditLogDataMemberCount(D.SocketMemberMoveAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketMemberRoleAuditLogData NewSocketMemberRoleAuditLogData(IReadOnlyCollection<Discord.WebSocket.SocketMemberRoleEditInfo> roles, Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> target, string integrationType);

    internal static D.SocketMemberRoleAuditLogData FixtureSocketMemberRoleAuditLogData() => NewSocketMemberRoleAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.WebSocket.SocketMemberRoleEditInfo> SourceSocketMemberRoleAuditLogDataRoles(D.SocketMemberRoleAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> SourceSocketMemberRoleAuditLogDataTarget(D.SocketMemberRoleAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IntegrationType>k__BackingField")]
    internal static extern ref string SourceSocketMemberRoleAuditLogDataIntegrationType(D.SocketMemberRoleAuditLogData value);

    internal static D.SocketMemberRoleEditInfo FixtureSocketMemberRoleEditInfo() => default;

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketMemberRoleEditInfoName(ref D.SocketMemberRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong SourceSocketMemberRoleEditInfoRoleId(ref D.SocketMemberRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Added>k__BackingField")]
    internal static extern ref bool SourceSocketMemberRoleEditInfoAdded(ref D.SocketMemberRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Removed>k__BackingField")]
    internal static extern ref bool SourceSocketMemberRoleEditInfoRemoved(ref D.SocketMemberRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketMemberUpdateAuditLogData NewSocketMemberUpdateAuditLogData(Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> target, Discord.Rest.MemberInfo before, Discord.Rest.MemberInfo after);

    internal static D.SocketMemberUpdateAuditLogData FixtureSocketMemberUpdateAuditLogData() => NewSocketMemberUpdateAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> SourceSocketMemberUpdateAuditLogDataTarget(D.SocketMemberUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.Rest.MemberInfo SourceSocketMemberUpdateAuditLogDataBefore(D.SocketMemberUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.Rest.MemberInfo SourceSocketMemberUpdateAuditLogDataAfter(D.SocketMemberUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketMessageBulkDeleteAuditLogData NewSocketMessageBulkDeleteAuditLogData(ulong channelId, int count);

    internal static D.SocketMessageBulkDeleteAuditLogData FixtureSocketMessageBulkDeleteAuditLogData() => NewSocketMessageBulkDeleteAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketMessageBulkDeleteAuditLogDataChannelId(D.SocketMessageBulkDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageCount>k__BackingField")]
    internal static extern ref int SourceSocketMessageBulkDeleteAuditLogDataMessageCount(D.SocketMessageBulkDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketMessageDeleteAuditLogData NewSocketMessageDeleteAuditLogData(ulong channelId, int count, Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> user);

    internal static D.SocketMessageDeleteAuditLogData FixtureSocketMessageDeleteAuditLogData() => NewSocketMessageDeleteAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageCount>k__BackingField")]
    internal static extern ref int SourceSocketMessageDeleteAuditLogDataMessageCount(D.SocketMessageDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketMessageDeleteAuditLogDataChannelId(D.SocketMessageDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> SourceSocketMessageDeleteAuditLogDataTarget(D.SocketMessageDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketMessagePinAuditLogData NewSocketMessagePinAuditLogData(ulong messageId, ulong channelId, Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong>? user);

    internal static D.SocketMessagePinAuditLogData FixtureSocketMessagePinAuditLogData() => NewSocketMessagePinAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageId>k__BackingField")]
    internal static extern ref ulong SourceSocketMessagePinAuditLogDataMessageId(D.SocketMessagePinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketMessagePinAuditLogDataChannelId(D.SocketMessagePinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong>? SourceSocketMessagePinAuditLogDataTarget(D.SocketMessagePinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketMessageUnpinAuditLogData NewSocketMessageUnpinAuditLogData(ulong messageId, ulong channelId, Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong>? user);

    internal static D.SocketMessageUnpinAuditLogData FixtureSocketMessageUnpinAuditLogData() => NewSocketMessageUnpinAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MessageId>k__BackingField")]
    internal static extern ref ulong SourceSocketMessageUnpinAuditLogDataMessageId(D.SocketMessageUnpinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketMessageUnpinAuditLogDataChannelId(D.SocketMessageUnpinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong>? SourceSocketMessageUnpinAuditLogDataTarget(D.SocketMessageUnpinAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketOnboardingInfo NewSocketOnboardingInfo([UnsafeAccessorType("Discord.API.AuditLogs.OnboardingAuditLogModel, Discord.Net.Rest")] object model, Discord.WebSocket.DiscordSocketClient discord);

    internal static D.SocketOnboardingInfo FixtureSocketOnboardingInfo() => NewSocketOnboardingInfo(ModelOnboardingAuditLogModel(), default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Prompts>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.IGuildOnboardingPrompt> SourceSocketOnboardingInfoPrompts(D.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultChannelIds>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> SourceSocketOnboardingInfoDefaultChannelIds(D.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsEnabled>k__BackingField")]
    internal static extern ref bool? SourceSocketOnboardingInfoIsEnabled(D.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketOnboardingPromptCreatedAuditLogData NewSocketOnboardingPromptCreatedAuditLogData(Discord.WebSocket.SocketOnboardingPromptInfo data);

    internal static D.SocketOnboardingPromptCreatedAuditLogData FixtureSocketOnboardingPromptCreatedAuditLogData() => NewSocketOnboardingPromptCreatedAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketOnboardingPromptInfo SourceSocketOnboardingPromptCreatedAuditLogDataData(D.SocketOnboardingPromptCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketOnboardingPromptInfo NewSocketOnboardingPromptInfo([UnsafeAccessorType("Discord.API.AuditLogs.OnboardingPromptAuditLogModel, Discord.Net.Rest")] object model, Discord.WebSocket.DiscordSocketClient discord);

    internal static D.SocketOnboardingPromptInfo FixtureSocketOnboardingPromptInfo() => NewSocketOnboardingPromptInfo(ModelOnboardingPromptAuditLogModel(), default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Title>k__BackingField")]
    internal static extern ref string SourceSocketOnboardingPromptInfoTitle(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsSingleSelect>k__BackingField")]
    internal static extern ref bool? SourceSocketOnboardingPromptInfoIsSingleSelect(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsRequired>k__BackingField")]
    internal static extern ref bool? SourceSocketOnboardingPromptInfoIsRequired(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsInOnboarding>k__BackingField")]
    internal static extern ref bool? SourceSocketOnboardingPromptInfoIsInOnboarding(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref Discord.GuildOnboardingPromptType? SourceSocketOnboardingPromptInfoType(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.IGuildOnboardingPromptOption> SourceSocketOnboardingPromptInfoOptions(D.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketOnboardingPromptUpdatedAuditLogData NewSocketOnboardingPromptUpdatedAuditLogData(Discord.WebSocket.SocketOnboardingPromptInfo before, Discord.WebSocket.SocketOnboardingPromptInfo after);

    internal static D.SocketOnboardingPromptUpdatedAuditLogData FixtureSocketOnboardingPromptUpdatedAuditLogData() => NewSocketOnboardingPromptUpdatedAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketOnboardingPromptInfo SourceSocketOnboardingPromptUpdatedAuditLogDataAfter(D.SocketOnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketOnboardingPromptInfo SourceSocketOnboardingPromptUpdatedAuditLogDataBefore(D.SocketOnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketOnboardingUpdatedAuditLogData NewSocketOnboardingUpdatedAuditLogData(Discord.WebSocket.SocketOnboardingInfo before, Discord.WebSocket.SocketOnboardingInfo after);

    internal static D.SocketOnboardingUpdatedAuditLogData FixtureSocketOnboardingUpdatedAuditLogData() => NewSocketOnboardingUpdatedAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketOnboardingInfo SourceSocketOnboardingUpdatedAuditLogDataAfter(D.SocketOnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketOnboardingInfo SourceSocketOnboardingUpdatedAuditLogDataBefore(D.SocketOnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketOverwriteCreateAuditLogData NewSocketOverwriteCreateAuditLogData(ulong channelId, Discord.Overwrite overwrite);

    internal static D.SocketOverwriteCreateAuditLogData FixtureSocketOverwriteCreateAuditLogData() => NewSocketOverwriteCreateAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketOverwriteCreateAuditLogDataChannelId(D.SocketOverwriteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrite>k__BackingField")]
    internal static extern ref Discord.Overwrite SourceSocketOverwriteCreateAuditLogDataOverwrite(D.SocketOverwriteCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketOverwriteDeleteAuditLogData NewSocketOverwriteDeleteAuditLogData(ulong channelId, Discord.Overwrite deletedOverwrite);

    internal static D.SocketOverwriteDeleteAuditLogData FixtureSocketOverwriteDeleteAuditLogData() => NewSocketOverwriteDeleteAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketOverwriteDeleteAuditLogDataChannelId(D.SocketOverwriteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrite>k__BackingField")]
    internal static extern ref Discord.Overwrite SourceSocketOverwriteDeleteAuditLogDataOverwrite(D.SocketOverwriteDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketOverwriteUpdateAuditLogData NewSocketOverwriteUpdateAuditLogData(ulong channelId, Discord.OverwritePermissions before, Discord.OverwritePermissions after, ulong targetId, Discord.PermissionTarget targetType);

    internal static D.SocketOverwriteUpdateAuditLogData FixtureSocketOverwriteUpdateAuditLogData() => NewSocketOverwriteUpdateAuditLogData(default!, default!, default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketOverwriteUpdateAuditLogDataChannelId(D.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OldPermissions>k__BackingField")]
    internal static extern ref Discord.OverwritePermissions SourceSocketOverwriteUpdateAuditLogDataOldPermissions(D.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<NewPermissions>k__BackingField")]
    internal static extern ref Discord.OverwritePermissions SourceSocketOverwriteUpdateAuditLogDataNewPermissions(D.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OverwriteTargetId>k__BackingField")]
    internal static extern ref ulong SourceSocketOverwriteUpdateAuditLogDataOverwriteTargetId(D.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OverwriteType>k__BackingField")]
    internal static extern ref Discord.PermissionTarget SourceSocketOverwriteUpdateAuditLogDataOverwriteType(D.SocketOverwriteUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketPruneAuditLogData NewSocketPruneAuditLogData(int pruneDays, int membersRemoved);

    internal static D.SocketPruneAuditLogData FixtureSocketPruneAuditLogData() => NewSocketPruneAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PruneDays>k__BackingField")]
    internal static extern ref int SourceSocketPruneAuditLogDataPruneDays(D.SocketPruneAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MembersRemoved>k__BackingField")]
    internal static extern ref int SourceSocketPruneAuditLogDataMembersRemoved(D.SocketPruneAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketRoleCreateAuditLogData NewSocketRoleCreateAuditLogData(ulong id, Discord.WebSocket.SocketRoleEditInfo props);

    internal static D.SocketRoleCreateAuditLogData FixtureSocketRoleCreateAuditLogData() => NewSocketRoleCreateAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong SourceSocketRoleCreateAuditLogDataRoleId(D.SocketRoleCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Properties>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketRoleEditInfo SourceSocketRoleCreateAuditLogDataProperties(D.SocketRoleCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketRoleDeleteAuditLogData NewSocketRoleDeleteAuditLogData(ulong id, Discord.WebSocket.SocketRoleEditInfo props);

    internal static D.SocketRoleDeleteAuditLogData FixtureSocketRoleDeleteAuditLogData() => NewSocketRoleDeleteAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong SourceSocketRoleDeleteAuditLogDataRoleId(D.SocketRoleDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Properties>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketRoleEditInfo SourceSocketRoleDeleteAuditLogDataProperties(D.SocketRoleDeleteAuditLogData value);

    internal static D.SocketRoleEditInfo FixtureSocketRoleEditInfo() => default;

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Colors>k__BackingField")]
    internal static extern ref Discord.RoleColors? SourceSocketRoleEditInfoColors(ref D.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Mentionable>k__BackingField")]
    internal static extern ref bool? SourceSocketRoleEditInfoMentionable(ref D.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Hoist>k__BackingField")]
    internal static extern ref bool? SourceSocketRoleEditInfoHoist(ref D.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketRoleEditInfoName(ref D.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Permissions>k__BackingField")]
    internal static extern ref Discord.GuildPermissions? SourceSocketRoleEditInfoPermissions(ref D.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IconId>k__BackingField")]
    internal static extern ref string SourceSocketRoleEditInfoIconId(ref D.SocketRoleEditInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketRoleUpdateAuditLogData NewSocketRoleUpdateAuditLogData(ulong id, Discord.WebSocket.SocketRoleEditInfo oldProps, Discord.WebSocket.SocketRoleEditInfo newProps);

    internal static D.SocketRoleUpdateAuditLogData FixtureSocketRoleUpdateAuditLogData() => NewSocketRoleUpdateAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RoleId>k__BackingField")]
    internal static extern ref ulong SourceSocketRoleUpdateAuditLogDataRoleId(D.SocketRoleUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketRoleEditInfo SourceSocketRoleUpdateAuditLogDataBefore(D.SocketRoleUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketRoleEditInfo SourceSocketRoleUpdateAuditLogDataAfter(D.SocketRoleUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketScheduledEventCreateAuditLogData NewSocketScheduledEventCreateAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketScheduledEventCreateAuditLogData FixtureSocketScheduledEventCreateAuditLogData() => NewSocketScheduledEventCreateAuditLogData(default!, ModelScheduledEventInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Id>k__BackingField")]
    internal static extern ref ulong SourceSocketScheduledEventCreateAuditLogDataId(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketScheduledEventCreateAuditLogDataChannelId(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventCreateAuditLogDataName(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventCreateAuditLogDataDescription(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledStartTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SourceSocketScheduledEventCreateAuditLogDataScheduledStartTime(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledEndTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SourceSocketScheduledEventCreateAuditLogDataScheduledEndTime(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventPrivacyLevel SourceSocketScheduledEventCreateAuditLogDataPrivacyLevel(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventStatus SourceSocketScheduledEventCreateAuditLogDataStatus(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityType>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventType SourceSocketScheduledEventCreateAuditLogDataEntityType(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityId>k__BackingField")]
    internal static extern ref ulong? SourceSocketScheduledEventCreateAuditLogDataEntityId(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Location>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventCreateAuditLogDataLocation(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Image>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventCreateAuditLogDataImage(D.SocketScheduledEventCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketScheduledEventDeleteAuditLogData NewSocketScheduledEventDeleteAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketScheduledEventDeleteAuditLogData FixtureSocketScheduledEventDeleteAuditLogData() => NewSocketScheduledEventDeleteAuditLogData(default!, ModelScheduledEventInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Id>k__BackingField")]
    internal static extern ref ulong SourceSocketScheduledEventDeleteAuditLogDataId(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketScheduledEventDeleteAuditLogDataChannelId(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventDeleteAuditLogDataName(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventDeleteAuditLogDataDescription(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledStartTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SourceSocketScheduledEventDeleteAuditLogDataScheduledStartTime(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledEndTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SourceSocketScheduledEventDeleteAuditLogDataScheduledEndTime(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventPrivacyLevel? SourceSocketScheduledEventDeleteAuditLogDataPrivacyLevel(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventStatus? SourceSocketScheduledEventDeleteAuditLogDataStatus(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityType>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventType? SourceSocketScheduledEventDeleteAuditLogDataEntityType(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityId>k__BackingField")]
    internal static extern ref ulong? SourceSocketScheduledEventDeleteAuditLogDataEntityId(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Location>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventDeleteAuditLogDataLocation(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Image>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventDeleteAuditLogDataImage(D.SocketScheduledEventDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketScheduledEventInfo NewSocketScheduledEventInfo([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketScheduledEventInfo FixtureSocketScheduledEventInfo() => NewSocketScheduledEventInfo(ModelScheduledEventInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketScheduledEventInfoChannelId(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventInfoName(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventInfoDescription(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledStartTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SourceSocketScheduledEventInfoScheduledStartTime(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ScheduledEndTime>k__BackingField")]
    internal static extern ref DateTimeOffset? SourceSocketScheduledEventInfoScheduledEndTime(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventPrivacyLevel? SourceSocketScheduledEventInfoPrivacyLevel(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventStatus? SourceSocketScheduledEventInfoStatus(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityType>k__BackingField")]
    internal static extern ref Discord.GuildScheduledEventType? SourceSocketScheduledEventInfoEntityType(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EntityId>k__BackingField")]
    internal static extern ref ulong? SourceSocketScheduledEventInfoEntityId(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Location>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventInfoLocation(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Image>k__BackingField")]
    internal static extern ref string SourceSocketScheduledEventInfoImage(D.SocketScheduledEventInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketScheduledEventUpdateAuditLogData NewSocketScheduledEventUpdateAuditLogData(ulong id, Discord.WebSocket.SocketScheduledEventInfo before, Discord.WebSocket.SocketScheduledEventInfo after);

    internal static D.SocketScheduledEventUpdateAuditLogData FixtureSocketScheduledEventUpdateAuditLogData() => NewSocketScheduledEventUpdateAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Id>k__BackingField")]
    internal static extern ref ulong SourceSocketScheduledEventUpdateAuditLogDataId(D.SocketScheduledEventUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketScheduledEventInfo SourceSocketScheduledEventUpdateAuditLogDataBefore(D.SocketScheduledEventUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketScheduledEventInfo SourceSocketScheduledEventUpdateAuditLogDataAfter(D.SocketScheduledEventUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketStageInfo NewSocketStageInfo(Discord.StagePrivacyLevel? level, string topic);

    internal static D.SocketStageInfo FixtureSocketStageInfo() => NewSocketStageInfo(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string SourceSocketStageInfoTopic(D.SocketStageInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref Discord.StagePrivacyLevel? SourceSocketStageInfoPrivacyLevel(D.SocketStageInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketStageInstanceCreateAuditLogData NewSocketStageInstanceCreateAuditLogData(string topic, Discord.StagePrivacyLevel privacyLevel, ulong channelId);

    internal static D.SocketStageInstanceCreateAuditLogData FixtureSocketStageInstanceCreateAuditLogData() => NewSocketStageInstanceCreateAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string SourceSocketStageInstanceCreateAuditLogDataTopic(D.SocketStageInstanceCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref Discord.StagePrivacyLevel SourceSocketStageInstanceCreateAuditLogDataPrivacyLevel(D.SocketStageInstanceCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StageChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketStageInstanceCreateAuditLogDataStageChannelId(D.SocketStageInstanceCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketStageInstanceDeleteAuditLogData NewSocketStageInstanceDeleteAuditLogData(string topic, Discord.StagePrivacyLevel privacyLevel, ulong channelId);

    internal static D.SocketStageInstanceDeleteAuditLogData FixtureSocketStageInstanceDeleteAuditLogData() => NewSocketStageInstanceDeleteAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string SourceSocketStageInstanceDeleteAuditLogDataTopic(D.SocketStageInstanceDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PrivacyLevel>k__BackingField")]
    internal static extern ref Discord.StagePrivacyLevel SourceSocketStageInstanceDeleteAuditLogDataPrivacyLevel(D.SocketStageInstanceDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StageChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketStageInstanceDeleteAuditLogDataStageChannelId(D.SocketStageInstanceDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketStageInstanceUpdatedAuditLogData NewSocketStageInstanceUpdatedAuditLogData(ulong channelId, Discord.WebSocket.SocketStageInfo before, Discord.WebSocket.SocketStageInfo after);

    internal static D.SocketStageInstanceUpdatedAuditLogData FixtureSocketStageInstanceUpdatedAuditLogData() => NewSocketStageInstanceUpdatedAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StageChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketStageInstanceUpdatedAuditLogDataStageChannelId(D.SocketStageInstanceUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketStageInfo SourceSocketStageInstanceUpdatedAuditLogDataBefore(D.SocketStageInstanceUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketStageInfo SourceSocketStageInstanceUpdatedAuditLogDataAfter(D.SocketStageInstanceUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketStickerCreatedAuditLogData NewSocketStickerCreatedAuditLogData(ulong id, Discord.WebSocket.SocketStickerInfo data);

    internal static D.SocketStickerCreatedAuditLogData FixtureSocketStickerCreatedAuditLogData() => NewSocketStickerCreatedAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StickerId>k__BackingField")]
    internal static extern ref ulong SourceSocketStickerCreatedAuditLogDataStickerId(D.SocketStickerCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketStickerInfo SourceSocketStickerCreatedAuditLogDataData(D.SocketStickerCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketStickerDeletedAuditLogData NewSocketStickerDeletedAuditLogData(ulong id, Discord.WebSocket.SocketStickerInfo data);

    internal static D.SocketStickerDeletedAuditLogData FixtureSocketStickerDeletedAuditLogData() => NewSocketStickerDeletedAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StickerId>k__BackingField")]
    internal static extern ref ulong SourceSocketStickerDeletedAuditLogDataStickerId(D.SocketStickerDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketStickerInfo SourceSocketStickerDeletedAuditLogDataData(D.SocketStickerDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketStickerInfo NewSocketStickerInfo([UnsafeAccessorType("Discord.API.AuditLogs.StickerInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketStickerInfo FixtureSocketStickerInfo() => NewSocketStickerInfo(ModelStickerInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketStickerInfoName(D.SocketStickerInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Tags>k__BackingField")]
    internal static extern ref string SourceSocketStickerInfoTags(D.SocketStickerInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string SourceSocketStickerInfoDescription(D.SocketStickerInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketStickerUpdatedAuditLogData NewSocketStickerUpdatedAuditLogData(ulong id, Discord.WebSocket.SocketStickerInfo before, Discord.WebSocket.SocketStickerInfo after);

    internal static D.SocketStickerUpdatedAuditLogData FixtureSocketStickerUpdatedAuditLogData() => NewSocketStickerUpdatedAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<StickerId>k__BackingField")]
    internal static extern ref ulong SourceSocketStickerUpdatedAuditLogDataStickerId(D.SocketStickerUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketStickerInfo SourceSocketStickerUpdatedAuditLogDataBefore(D.SocketStickerUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketStickerInfo SourceSocketStickerUpdatedAuditLogDataAfter(D.SocketStickerUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketThreadCreateAuditLogData NewSocketThreadCreateAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketThreadCreateAuditLogData FixtureSocketThreadCreateAuditLogData() => NewSocketThreadCreateAuditLogData(default!, ModelThreadInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadId>k__BackingField")]
    internal static extern ref ulong SourceSocketThreadCreateAuditLogDataThreadId(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadName>k__BackingField")]
    internal static extern ref string SourceSocketThreadCreateAuditLogDataThreadName(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadType>k__BackingField")]
    internal static extern ref Discord.ThreadType SourceSocketThreadCreateAuditLogDataThreadType(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsArchived>k__BackingField")]
    internal static extern ref bool SourceSocketThreadCreateAuditLogDataIsArchived(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration SourceSocketThreadCreateAuditLogDataAutoArchiveDuration(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsLocked>k__BackingField")]
    internal static extern ref bool SourceSocketThreadCreateAuditLogDataIsLocked(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketThreadCreateAuditLogDataSlowModeInterval(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AppliedTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> SourceSocketThreadCreateAuditLogDataAppliedTags(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? SourceSocketThreadCreateAuditLogDataFlags(D.SocketThreadCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketThreadDeleteAuditLogData NewSocketThreadDeleteAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketThreadDeleteAuditLogData FixtureSocketThreadDeleteAuditLogData() => NewSocketThreadDeleteAuditLogData(default!, ModelThreadInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadId>k__BackingField")]
    internal static extern ref ulong SourceSocketThreadDeleteAuditLogDataThreadId(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadName>k__BackingField")]
    internal static extern ref string SourceSocketThreadDeleteAuditLogDataThreadName(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadType>k__BackingField")]
    internal static extern ref Discord.ThreadType SourceSocketThreadDeleteAuditLogDataThreadType(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsArchived>k__BackingField")]
    internal static extern ref bool SourceSocketThreadDeleteAuditLogDataIsArchived(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration SourceSocketThreadDeleteAuditLogDataAutoArchiveDuration(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsLocked>k__BackingField")]
    internal static extern ref bool SourceSocketThreadDeleteAuditLogDataIsLocked(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketThreadDeleteAuditLogDataSlowModeInterval(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AppliedTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> SourceSocketThreadDeleteAuditLogDataAppliedTags(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? SourceSocketThreadDeleteAuditLogDataFlags(D.SocketThreadDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketThreadInfo NewSocketThreadInfo([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketThreadInfo FixtureSocketThreadInfo() => NewSocketThreadInfo(ModelThreadInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketThreadInfoName(D.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsArchived>k__BackingField")]
    internal static extern ref bool? SourceSocketThreadInfoIsArchived(D.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? SourceSocketThreadInfoAutoArchiveDuration(D.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsLocked>k__BackingField")]
    internal static extern ref bool? SourceSocketThreadInfoIsLocked(D.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? SourceSocketThreadInfoSlowModeInterval(D.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AppliedTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> SourceSocketThreadInfoAppliedTags(D.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? SourceSocketThreadInfoFlags(D.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref Discord.ThreadType SourceSocketThreadInfoType(D.SocketThreadInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketThreadUpdateAuditLogData NewSocketThreadUpdateAuditLogData(Discord.ThreadType type, Discord.Rest.ThreadInfo before, Discord.Rest.ThreadInfo after);

    internal static D.SocketThreadUpdateAuditLogData FixtureSocketThreadUpdateAuditLogData() => NewSocketThreadUpdateAuditLogData(default!, default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ThreadType>k__BackingField")]
    internal static extern ref Discord.ThreadType SourceSocketThreadUpdateAuditLogDataThreadType(D.SocketThreadUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.Rest.ThreadInfo SourceSocketThreadUpdateAuditLogDataBefore(D.SocketThreadUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.Rest.ThreadInfo SourceSocketThreadUpdateAuditLogDataAfter(D.SocketThreadUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketUnbanAuditLogData NewSocketUnbanAuditLogData(Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> user);

    internal static D.SocketUnbanAuditLogData FixtureSocketUnbanAuditLogData() => NewSocketUnbanAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Target>k__BackingField")]
    internal static extern ref Discord.Cacheable<Discord.WebSocket.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> SourceSocketUnbanAuditLogDataTarget(D.SocketUnbanAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketVoiceChannelStatusDeleteAuditLogData NewSocketVoiceChannelStatusDeleteAuditLogData(ulong channelId);

    internal static D.SocketVoiceChannelStatusDeleteAuditLogData FixtureSocketVoiceChannelStatusDeleteAuditLogData() => NewSocketVoiceChannelStatusDeleteAuditLogData(default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketVoiceChannelStatusDeleteAuditLogDataChannelId(D.SocketVoiceChannelStatusDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketVoiceChannelStatusUpdatedAuditLogData NewSocketVoiceChannelStatusUpdatedAuditLogData(string status, ulong channelId);

    internal static D.SocketVoiceChannelStatusUpdatedAuditLogData FixtureSocketVoiceChannelStatusUpdatedAuditLogData() => NewSocketVoiceChannelStatusUpdatedAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref string SourceSocketVoiceChannelStatusUpdatedAuditLogDataStatus(D.SocketVoiceChannelStatusUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketVoiceChannelStatusUpdatedAuditLogDataChannelId(D.SocketVoiceChannelStatusUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketWebhookCreateAuditLogData NewSocketWebhookCreateAuditLogData(ulong webhookId, [UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketWebhookCreateAuditLogData FixtureSocketWebhookCreateAuditLogData() => NewSocketWebhookCreateAuditLogData(default!, ModelWebhookInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<WebhookId>k__BackingField")]
    internal static extern ref ulong SourceSocketWebhookCreateAuditLogDataWebhookId(D.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref Discord.WebhookType SourceSocketWebhookCreateAuditLogDataType(D.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketWebhookCreateAuditLogDataName(D.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketWebhookCreateAuditLogDataChannelId(D.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Avatar>k__BackingField")]
    internal static extern ref string SourceSocketWebhookCreateAuditLogDataAvatar(D.SocketWebhookCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketWebhookDeletedAuditLogData NewSocketWebhookDeletedAuditLogData(ulong id, [UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object model);

    internal static D.SocketWebhookDeletedAuditLogData FixtureSocketWebhookDeletedAuditLogData() => NewSocketWebhookDeletedAuditLogData(default!, ModelWebhookInfoAuditLogModel());

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<WebhookId>k__BackingField")]
    internal static extern ref ulong SourceSocketWebhookDeletedAuditLogDataWebhookId(D.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong SourceSocketWebhookDeletedAuditLogDataChannelId(D.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref Discord.WebhookType SourceSocketWebhookDeletedAuditLogDataType(D.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketWebhookDeletedAuditLogDataName(D.SocketWebhookDeletedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Avatar>k__BackingField")]
    internal static extern ref string SourceSocketWebhookDeletedAuditLogDataAvatar(D.SocketWebhookDeletedAuditLogData value);

    internal static D.SocketWebhookInfo FixtureSocketWebhookInfo() => default;

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string SourceSocketWebhookInfoName(ref D.SocketWebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? SourceSocketWebhookInfoChannelId(ref D.SocketWebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Avatar>k__BackingField")]
    internal static extern ref string SourceSocketWebhookInfoAvatar(ref D.SocketWebhookInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketWebhookUpdateAuditLogData NewSocketWebhookUpdateAuditLogData(Discord.WebSocket.SocketWebhookInfo before, Discord.WebSocket.SocketWebhookInfo after);

    internal static D.SocketWebhookUpdateAuditLogData FixtureSocketWebhookUpdateAuditLogData() => NewSocketWebhookUpdateAuditLogData(default!, default!);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Before>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketWebhookInfo SourceSocketWebhookUpdateAuditLogDataBefore(D.SocketWebhookUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<After>k__BackingField")]
    internal static extern ref Discord.WebSocket.SocketWebhookInfo SourceSocketWebhookUpdateAuditLogDataAfter(D.SocketWebhookUpdateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string RestChannelInfoName(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string RestChannelInfoTopic(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? RestChannelInfoSlowModeInterval(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? RestChannelInfoIsNsfw(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? RestChannelInfoBitrate(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref Discord.ChannelType? RestChannelInfoChannelType(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? RestChannelInfoDefaultArchiveDuration(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ForumTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.ForumTag> RestChannelInfoForumTags(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref Discord.IEmote RestChannelInfoDefaultReactionEmoji(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? RestChannelInfoUserLimit(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref Discord.VideoQualityMode? RestChannelInfoVideoQualityMode(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string RestChannelInfoRtcRegion(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? RestChannelInfoFlags(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? RestChannelInfoAutoArchiveDuration(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? RestChannelInfoDefaultSlowModeInterval(ref DR.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DiscoverySplashId>k__BackingField")]
    internal static extern ref string RestGuildInfoDiscoverySplashId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SplashId>k__BackingField")]
    internal static extern ref string RestGuildInfoSplashId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RulesChannelId>k__BackingField")]
    internal static extern ref ulong? RestGuildInfoRulesChannelId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PublicUpdatesChannelId>k__BackingField")]
    internal static extern ref ulong? RestGuildInfoPublicUpdatesChannelId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OwnerId>k__BackingField")]
    internal static extern ref ulong? RestGuildInfoOwnerId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ApplicationId>k__BackingField")]
    internal static extern ref ulong? RestGuildInfoApplicationId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<BannerId>k__BackingField")]
    internal static extern ref string RestGuildInfoBannerId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VanityURLCode>k__BackingField")]
    internal static extern ref string RestGuildInfoVanityURLCode(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SystemChannelFlags>k__BackingField")]
    internal static extern ref Discord.SystemChannelMessageDeny? RestGuildInfoSystemChannelFlags(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string RestGuildInfoDescription(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PreferredLocale>k__BackingField")]
    internal static extern ref string RestGuildInfoPreferredLocale(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<NsfwLevel>k__BackingField")]
    internal static extern ref Discord.NsfwLevel? RestGuildInfoNsfwLevel(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsBoostProgressBarEnabled>k__BackingField")]
    internal static extern ref bool? RestGuildInfoIsBoostProgressBarEnabled(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AfkTimeout>k__BackingField")]
    internal static extern ref int? RestGuildInfoAfkTimeout(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultMessageNotifications>k__BackingField")]
    internal static extern ref Discord.DefaultMessageNotifications? RestGuildInfoDefaultMessageNotifications(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AfkChannelId>k__BackingField")]
    internal static extern ref ulong? RestGuildInfoAfkChannelId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string RestGuildInfoName(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RegionId>k__BackingField")]
    internal static extern ref string RestGuildInfoRegionId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IconHash>k__BackingField")]
    internal static extern ref string RestGuildInfoIconHash(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VerificationLevel>k__BackingField")]
    internal static extern ref Discord.VerificationLevel? RestGuildInfoVerificationLevel(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Owner>k__BackingField")]
    internal static extern ref Discord.IUser RestGuildInfoOwner(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MfaLevel>k__BackingField")]
    internal static extern ref Discord.MfaLevel? RestGuildInfoMfaLevel(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExplicitContentFilter>k__BackingField")]
    internal static extern ref Discord.ExplicitContentFilterLevel? RestGuildInfoExplicitContentFilter(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SystemChannelId>k__BackingField")]
    internal static extern ref ulong? RestGuildInfoSystemChannelId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmbedChannelId>k__BackingField")]
    internal static extern ref ulong? RestGuildInfoEmbedChannelId(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsEmbeddable>k__BackingField")]
    internal static extern ref bool? RestGuildInfoIsEmbeddable(ref DR.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string RestAutoModRuleInfoName(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EventType>k__BackingField")]
    internal static extern ref Discord.AutoModEventType? RestAutoModRuleInfoEventType(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TriggerType>k__BackingField")]
    internal static extern ref Discord.AutoModTriggerType? RestAutoModRuleInfoTriggerType(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Enabled>k__BackingField")]
    internal static extern ref bool? RestAutoModRuleInfoEnabled(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExemptRoles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> RestAutoModRuleInfoExemptRoles(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExemptChannels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> RestAutoModRuleInfoExemptChannels(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<KeywordFilter>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string> RestAutoModRuleInfoKeywordFilter(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RegexPatterns>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string> RestAutoModRuleInfoRegexPatterns(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AllowList>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string> RestAutoModRuleInfoAllowList(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Presets>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.KeywordPresetTypes> RestAutoModRuleInfoPresets(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MentionTotalLimit>k__BackingField")]
    internal static extern ref int? RestAutoModRuleInfoMentionTotalLimit(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Actions>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.AutoModRuleAction> RestAutoModRuleInfoActions(DR.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.AutoModRuleInfo NewRestAutoModRuleInfo([UnsafeAccessorType("Discord.API.AuditLogs.AutoModRuleInfoAuditLogModel, Discord.Net.Rest")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Prompts>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.IGuildOnboardingPrompt> RestOnboardingInfoPrompts(DR.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultChannelIds>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong> RestOnboardingInfoDefaultChannelIds(DR.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsEnabled>k__BackingField")]
    internal static extern ref bool? RestOnboardingInfoIsEnabled(DR.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.OnboardingInfo NewRestOnboardingInfo([UnsafeAccessorType("Discord.API.AuditLogs.OnboardingAuditLogModel, Discord.Net.Rest")] object model, DR.BaseDiscordClient? client);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Title>k__BackingField")]
    internal static extern ref string RestOnboardingPromptInfoTitle(DR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsSingleSelect>k__BackingField")]
    internal static extern ref bool? RestOnboardingPromptInfoIsSingleSelect(DR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsRequired>k__BackingField")]
    internal static extern ref bool? RestOnboardingPromptInfoIsRequired(DR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsInOnboarding>k__BackingField")]
    internal static extern ref bool? RestOnboardingPromptInfoIsInOnboarding(DR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref Discord.GuildOnboardingPromptType? RestOnboardingPromptInfoType(DR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.IGuildOnboardingPromptOption> RestOnboardingPromptInfoOptions(DR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.OnboardingPromptInfo NewRestOnboardingPromptInfo([UnsafeAccessorType("Discord.API.AuditLogs.OnboardingPromptAuditLogModel, Discord.Net.Rest")] object model, DR.BaseDiscordClient? client);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong RestChannelCreateAuditLogDataChannelId(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelName>k__BackingField")]
    internal static extern ref string RestChannelCreateAuditLogDataChannelName(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref Discord.ChannelType RestChannelCreateAuditLogDataChannelType(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? RestChannelCreateAuditLogDataSlowModeInterval(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? RestChannelCreateAuditLogDataIsNsfw(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? RestChannelCreateAuditLogDataBitrate(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrites>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.Overwrite> RestChannelCreateAuditLogDataOverwrites(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? RestChannelCreateAuditLogDataAutoArchiveDuration(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultAutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? RestChannelCreateAuditLogDataDefaultAutoArchiveDuration(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? RestChannelCreateAuditLogDataDefaultSlowModeInterval(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string RestChannelCreateAuditLogDataTopic(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AvailableTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.ForumTag> RestChannelCreateAuditLogDataAvailableTags(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref Discord.IEmote RestChannelCreateAuditLogDataDefaultReactionEmoji(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? RestChannelCreateAuditLogDataUserLimit(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref Discord.VideoQualityMode? RestChannelCreateAuditLogDataVideoQualityMode(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string RestChannelCreateAuditLogDataRtcRegion(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? RestChannelCreateAuditLogDataFlags(DR.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.ChannelCreateAuditLogData NewRestChannelCreateAuditLogData([UnsafeAccessorType("Discord.API.AuditLogs.ChannelInfoAuditLogModel, Discord.Net.Rest")] object model, [UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object entry);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong RestChannelDeleteAuditLogDataChannelId(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelName>k__BackingField")]
    internal static extern ref string RestChannelDeleteAuditLogDataChannelName(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref Discord.ChannelType RestChannelDeleteAuditLogDataChannelType(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? RestChannelDeleteAuditLogDataSlowModeInterval(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? RestChannelDeleteAuditLogDataIsNsfw(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? RestChannelDeleteAuditLogDataBitrate(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrites>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.Overwrite> RestChannelDeleteAuditLogDataOverwrites(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? RestChannelDeleteAuditLogDataUserLimit(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref Discord.VideoQualityMode? RestChannelDeleteAuditLogDataVideoQualityMode(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string RestChannelDeleteAuditLogDataRtcRegion(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref Discord.ChannelFlags? RestChannelDeleteAuditLogDataFlags(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? RestChannelDeleteAuditLogDataAutoArchiveDuration(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? RestChannelDeleteAuditLogDataDefaultSlowModeInterval(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultArchiveDuration>k__BackingField")]
    internal static extern ref Discord.ThreadArchiveDuration? RestChannelDeleteAuditLogDataDefaultArchiveDuration(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ForumTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Discord.ForumTag> RestChannelDeleteAuditLogDataForumTags(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string RestChannelDeleteAuditLogDataTopic(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref Discord.IEmote RestChannelDeleteAuditLogDataDefaultReactionEmoji(DR.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.ChannelDeleteAuditLogData NewRestChannelDeleteAuditLogData([UnsafeAccessorType("Discord.API.AuditLogs.ChannelInfoAuditLogModel, Discord.Net.Rest")] object model, [UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object entry);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.ChannelUpdateAuditLogData NewRestChannelUpdateAuditLogData(ulong id, DR.ChannelInfo before, DR.ChannelInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.GuildUpdateAuditLogData NewRestGuildUpdateAuditLogData(DR.GuildInfo before, DR.GuildInfo after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.AutoModRuleCreatedAuditLogData NewRestAutoModRuleCreatedAuditLogData(DR.AutoModRuleInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.AutoModRuleDeletedAuditLogData NewRestAutoModRuleDeletedAuditLogData(DR.AutoModRuleInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.AutoModRuleUpdatedAuditLogData NewRestAutoModRuleUpdatedAuditLogData(DR.AutoModRuleInfo? before, DR.AutoModRuleInfo? after, Discord.IAutoModRule? rule);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.OnboardingPromptCreatedAuditLogData NewRestOnboardingPromptCreatedAuditLogData(DR.OnboardingPromptInfo? data);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.OnboardingPromptUpdatedAuditLogData NewRestOnboardingPromptUpdatedAuditLogData(DR.OnboardingPromptInfo? before, DR.OnboardingPromptInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.OnboardingUpdatedAuditLogData NewRestOnboardingUpdatedAuditLogData(DR.OnboardingInfo? before, DR.OnboardingInfo? after);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Data")]
    internal static extern FR.OnboardingPromptInfo? TargetRestOnboardingPromptCreatedAuditLogDataData(FR.OnboardingPromptCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Before")]
    internal static extern FR.OnboardingPromptInfo? TargetRestOnboardingPromptUpdatedAuditLogDataBefore(FR.OnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_After")]
    internal static extern FR.OnboardingPromptInfo? TargetRestOnboardingPromptUpdatedAuditLogDataAfter(FR.OnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Before")]
    internal static extern FR.OnboardingInfo? TargetRestOnboardingUpdatedAuditLogDataBefore(FR.OnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_After")]
    internal static extern FR.OnboardingInfo? TargetRestOnboardingUpdatedAuditLogDataAfter(FR.OnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Prompts")]
    internal static extern IReadOnlyCollection<FluxerFramework.IGuildOnboardingPrompt> TargetRestOnboardingInfoPrompts(FR.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_DefaultChannelIds")]
    internal static extern IReadOnlyCollection<ulong> TargetRestOnboardingInfoDefaultChannelIds(FR.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsEnabled")]
    internal static extern bool? TargetRestOnboardingInfoIsEnabled(FR.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Title")]
    internal static extern string TargetRestOnboardingPromptInfoTitle(FR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsSingleSelect")]
    internal static extern bool? TargetRestOnboardingPromptInfoIsSingleSelect(FR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsRequired")]
    internal static extern bool? TargetRestOnboardingPromptInfoIsRequired(FR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsInOnboarding")]
    internal static extern bool? TargetRestOnboardingPromptInfoIsInOnboarding(FR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Type")]
    internal static extern FluxerFramework.GuildOnboardingPromptType? TargetRestOnboardingPromptInfoType(FR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Options")]
    internal static extern IReadOnlyCollection<FluxerFramework.IGuildOnboardingPromptOption> TargetRestOnboardingPromptInfoOptions(FR.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.AutoModRuleInfoAuditLogModel, Discord.Net.Rest")]
    private static extern object RawAutoModRuleInfoAuditLogModel();

    internal static object ModelAutoModRuleInfoAuditLogModel() { var value = RawAutoModRuleInfoAuditLogModel();  return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.ChannelInfoAuditLogModel, Discord.Net.Rest")]
    private static extern object RawChannelInfoAuditLogModel();

    internal static object ModelChannelInfoAuditLogModel() { var value = RawChannelInfoAuditLogModel(); SetChannelType(value, 0); return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")]
    private static extern object RawAuditLogEntry();

    internal static object ModelAuditLogEntry() { var value = RawAuditLogEntry(); SetEntryTarget(value, 0UL); return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.IntegrationInfoAuditLogModel, Discord.Net.Rest")]
    private static extern object RawIntegrationInfoAuditLogModel();

    internal static object ModelIntegrationInfoAuditLogModel() { var value = RawIntegrationInfoAuditLogModel();  return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")]
    private static extern object RawInviteInfoAuditLogModel();

    internal static object ModelInviteInfoAuditLogModel() { var value = RawInviteInfoAuditLogModel(); SetInviteMaxAge(value, 0); SetInviteMaxUses(value, 0); SetInviteUses(value, 0); SetInviteChannel(value, 0); SetInviteTemporary(value, false); return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.OnboardingAuditLogModel, Discord.Net.Rest")]
    private static extern object RawOnboardingAuditLogModel();

    internal static object ModelOnboardingAuditLogModel() { var value = RawOnboardingAuditLogModel();  return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.OnboardingPromptAuditLogModel, Discord.Net.Rest")]
    private static extern object RawOnboardingPromptAuditLogModel();

    internal static object ModelOnboardingPromptAuditLogModel() { var value = RawOnboardingPromptAuditLogModel();  return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")]
    private static extern object RawScheduledEventInfoAuditLogModel();

    internal static object ModelScheduledEventInfoAuditLogModel() { var value = RawScheduledEventInfoAuditLogModel(); SetEventPrivacy(value, 0); SetEventStatus(value, 0); SetEventType(value, 0); return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.StickerInfoAuditLogModel, Discord.Net.Rest")]
    private static extern object RawStickerInfoAuditLogModel();

    internal static object ModelStickerInfoAuditLogModel() { var value = RawStickerInfoAuditLogModel();  return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")]
    private static extern object RawThreadInfoAuditLogModel();

    internal static object ModelThreadInfoAuditLogModel() { var value = RawThreadInfoAuditLogModel(); SetThreadArchived(value, false); SetThreadLocked(value, false); SetThreadArchiveDuration(value, 0); return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")]
    private static extern object RawWebhookInfoAuditLogModel();

    internal static object ModelWebhookInfoAuditLogModel() { var value = RawWebhookInfoAuditLogModel(); SetWebhookType(value, 0); SetWebhookChannel(value, 0UL); return value; }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_TargetId")]
    private static extern void SetEntryTarget([UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object value, ulong? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    private static extern void SetChannelType([UnsafeAccessorType("Discord.API.AuditLogs.ChannelInfoAuditLogModel, Discord.Net.Rest")] object value, Discord.ChannelType? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsArchived")]
    private static extern void SetThreadArchived([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object value, bool? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsLocked")]
    private static extern void SetThreadLocked([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object value, bool? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ArchiveDuration")]
    private static extern void SetThreadArchiveDuration([UnsafeAccessorType("Discord.API.AuditLogs.ThreadInfoAuditLogModel, Discord.Net.Rest")] object value, Discord.ThreadArchiveDuration? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_PrivacyLevel")]
    private static extern void SetEventPrivacy([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object value, Discord.GuildScheduledEventPrivacyLevel? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_EventStatus")]
    private static extern void SetEventStatus([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object value, Discord.GuildScheduledEventStatus? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_EventType")]
    private static extern void SetEventType([UnsafeAccessorType("Discord.API.AuditLogs.ScheduledEventInfoAuditLogModel, Discord.Net.Rest")] object value, Discord.GuildScheduledEventType? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    private static extern void SetWebhookType([UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object value, Discord.WebhookType? field);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelId")]
    private static extern void SetWebhookChannel([UnsafeAccessorType("Discord.API.AuditLogs.WebhookInfoAuditLogModel, Discord.Net.Rest")] object value, ulong? field);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketUnknownUser User(D.DiscordSocketClient? client, ulong id);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.RestAuditLogEntry RestEntry(DR.BaseDiscordClient? client,
        [UnsafeAccessorType("Discord.API.AuditLog, Discord.Net.Rest")] object fullLog,
        [UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object entry, Discord.IUser? user);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.AuditLog, Discord.Net.Rest")]
    internal static extern object FullLog();

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern D.SocketAuditLogEntry SocketEntry(D.DiscordSocketClient client,
        [UnsafeAccessorType("Discord.API.Gateway.AuditLogCreatedEvent, Discord.Net.WebSocket")] object model);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.Gateway.AuditLogCreatedEvent, Discord.Net.WebSocket")]
    internal static extern object SocketEntryModel();

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Id")]
    internal static extern void EntryId([UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object model, ulong value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Action")]
    internal static extern void EntryAction([UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object model, Discord.ActionType value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Reason")]
    internal static extern void EntryReason([UnsafeAccessorType("Discord.API.AuditLogEntry, Discord.Net.Rest")] object model, string? value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref Discord.IAuditLogData? RestEntryData(DR.RestAuditLogEntry value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Data>k__BackingField")]
    internal static extern ref D.ISocketAuditLogData? SocketEntryData(D.SocketAuditLogEntry value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<User>k__BackingField")]
    internal static extern ref D.SocketUser? SocketEntryUser(D.SocketAuditLogEntry value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Prompts")]
    internal static extern IReadOnlyCollection<FluxerFramework.IGuildOnboardingPrompt> TargetSocketOnboardingInfoPrompts(F.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_DefaultChannelIds")]
    internal static extern IReadOnlyCollection<ulong> TargetSocketOnboardingInfoDefaultChannelIds(F.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsEnabled")]
    internal static extern bool? TargetSocketOnboardingInfoIsEnabled(F.SocketOnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Data")]
    internal static extern FluxerFramework.WebSocket.SocketOnboardingPromptInfo TargetSocketOnboardingPromptCreatedAuditLogDataData(F.SocketOnboardingPromptCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Title")]
    internal static extern string TargetSocketOnboardingPromptInfoTitle(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsSingleSelect")]
    internal static extern bool? TargetSocketOnboardingPromptInfoIsSingleSelect(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsRequired")]
    internal static extern bool? TargetSocketOnboardingPromptInfoIsRequired(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsInOnboarding")]
    internal static extern bool? TargetSocketOnboardingPromptInfoIsInOnboarding(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Type")]
    internal static extern FluxerFramework.GuildOnboardingPromptType? TargetSocketOnboardingPromptInfoType(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Options")]
    internal static extern IReadOnlyCollection<FluxerFramework.IGuildOnboardingPromptOption> TargetSocketOnboardingPromptInfoOptions(F.SocketOnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_After")]
    internal static extern FluxerFramework.WebSocket.SocketOnboardingPromptInfo TargetSocketOnboardingPromptUpdatedAuditLogDataAfter(F.SocketOnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Before")]
    internal static extern FluxerFramework.WebSocket.SocketOnboardingPromptInfo TargetSocketOnboardingPromptUpdatedAuditLogDataBefore(F.SocketOnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_After")]
    internal static extern FluxerFramework.WebSocket.SocketOnboardingInfo TargetSocketOnboardingUpdatedAuditLogDataAfter(F.SocketOnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Before")]
    internal static extern FluxerFramework.WebSocket.SocketOnboardingInfo TargetSocketOnboardingUpdatedAuditLogDataBefore(F.SocketOnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern Discord.AutoModRuleAction AutoModAction(Discord.AutoModActionType type, ulong? channel, int? seconds, string? message);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TimeoutDuration>k__BackingField")]
    internal static extern ref TimeSpan? ActionTimeout(Discord.AutoModRuleAction value);


    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxAge")]
    private static extern void SetInviteMaxAge([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxUses")]
    private static extern void SetInviteMaxUses([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Uses")]
    private static extern void SetInviteUses([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelId")]
    private static extern void SetInviteChannel([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object value, ulong? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Temporary")]
    private static extern void SetInviteTemporary([UnsafeAccessorType("Discord.API.AuditLogs.InviteInfoAuditLogModel, Discord.Net.Rest")] object value, bool? field);
}

