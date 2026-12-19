using System.Runtime.CompilerServices;
using D = Discord.Rest;
using F = FluxerFramework.Rest;
using M = FluxerFramework.API.AuditLogs;

namespace FluxerFramework.Interop;

internal static partial class FluxerAuditLogDataAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? ChannelInfoName(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? ChannelInfoTopic(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? ChannelInfoSlowModeInterval(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? ChannelInfoIsNsfw(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? ChannelInfoBitrate(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelType? ChannelInfoChannelType(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? ChannelInfoDefaultArchiveDuration(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ForumTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ForumTag>? ChannelInfoForumTags(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref FluxerFramework.IEmote? ChannelInfoDefaultReactionEmoji(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? ChannelInfoUserLimit(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref FluxerFramework.VideoQualityMode? ChannelInfoVideoQualityMode(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string? ChannelInfoRtcRegion(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? ChannelInfoFlags(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? ChannelInfoAutoArchiveDuration(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? ChannelInfoDefaultSlowModeInterval(ref F.ChannelInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DiscoverySplashId>k__BackingField")]
    internal static extern ref string? GuildInfoDiscoverySplashId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SplashId>k__BackingField")]
    internal static extern ref string? GuildInfoSplashId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RulesChannelId>k__BackingField")]
    internal static extern ref ulong? GuildInfoRulesChannelId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PublicUpdatesChannelId>k__BackingField")]
    internal static extern ref ulong? GuildInfoPublicUpdatesChannelId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OwnerId>k__BackingField")]
    internal static extern ref ulong? GuildInfoOwnerId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ApplicationId>k__BackingField")]
    internal static extern ref ulong? GuildInfoApplicationId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<BannerId>k__BackingField")]
    internal static extern ref string? GuildInfoBannerId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VanityURLCode>k__BackingField")]
    internal static extern ref string? GuildInfoVanityURLCode(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SystemChannelFlags>k__BackingField")]
    internal static extern ref FluxerFramework.SystemChannelMessageDeny? GuildInfoSystemChannelFlags(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Description>k__BackingField")]
    internal static extern ref string? GuildInfoDescription(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<PreferredLocale>k__BackingField")]
    internal static extern ref string? GuildInfoPreferredLocale(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<NsfwLevel>k__BackingField")]
    internal static extern ref FluxerFramework.NsfwLevel? GuildInfoNsfwLevel(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsBoostProgressBarEnabled>k__BackingField")]
    internal static extern ref bool? GuildInfoIsBoostProgressBarEnabled(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AfkTimeout>k__BackingField")]
    internal static extern ref int? GuildInfoAfkTimeout(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultMessageNotifications>k__BackingField")]
    internal static extern ref FluxerFramework.DefaultMessageNotifications? GuildInfoDefaultMessageNotifications(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AfkChannelId>k__BackingField")]
    internal static extern ref ulong? GuildInfoAfkChannelId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? GuildInfoName(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RegionId>k__BackingField")]
    internal static extern ref string? GuildInfoRegionId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IconHash>k__BackingField")]
    internal static extern ref string? GuildInfoIconHash(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VerificationLevel>k__BackingField")]
    internal static extern ref FluxerFramework.VerificationLevel? GuildInfoVerificationLevel(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Owner>k__BackingField")]
    internal static extern ref FluxerFramework.IUser? GuildInfoOwner(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MfaLevel>k__BackingField")]
    internal static extern ref FluxerFramework.MfaLevel? GuildInfoMfaLevel(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExplicitContentFilter>k__BackingField")]
    internal static extern ref FluxerFramework.ExplicitContentFilterLevel? GuildInfoExplicitContentFilter(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SystemChannelId>k__BackingField")]
    internal static extern ref ulong? GuildInfoSystemChannelId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EmbedChannelId>k__BackingField")]
    internal static extern ref ulong? GuildInfoEmbedChannelId(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsEmbeddable>k__BackingField")]
    internal static extern ref bool? GuildInfoIsEmbeddable(ref F.GuildInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string? AutoModRuleInfoName(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<EventType>k__BackingField")]
    internal static extern ref FluxerFramework.AutoModEventType? AutoModRuleInfoEventType(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TriggerType>k__BackingField")]
    internal static extern ref FluxerFramework.AutoModTriggerType? AutoModRuleInfoTriggerType(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Enabled>k__BackingField")]
    internal static extern ref bool? AutoModRuleInfoEnabled(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExemptRoles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? AutoModRuleInfoExemptRoles(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ExemptChannels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? AutoModRuleInfoExemptChannels(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<KeywordFilter>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? AutoModRuleInfoKeywordFilter(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RegexPatterns>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? AutoModRuleInfoRegexPatterns(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AllowList>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? AutoModRuleInfoAllowList(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Presets>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.KeywordPresetTypes>? AutoModRuleInfoPresets(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MentionTotalLimit>k__BackingField")]
    internal static extern ref int? AutoModRuleInfoMentionTotalLimit(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Actions>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.AutoModRuleAction>? AutoModRuleInfoActions(F.AutoModRuleInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Prompts>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.IGuildOnboardingPrompt>? OnboardingInfoPrompts(F.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Prompts")]
    internal static extern IReadOnlyCollection<Discord.IGuildOnboardingPrompt>? SourceOnboardingInfoPrompts(D.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultChannelIds>k__BackingField")]
    internal static extern ref IReadOnlyCollection<ulong>? OnboardingInfoDefaultChannelIds(F.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_DefaultChannelIds")]
    internal static extern IReadOnlyCollection<ulong>? SourceOnboardingInfoDefaultChannelIds(D.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsEnabled>k__BackingField")]
    internal static extern ref bool? OnboardingInfoIsEnabled(F.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsEnabled")]
    internal static extern bool? SourceOnboardingInfoIsEnabled(D.OnboardingInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Title>k__BackingField")]
    internal static extern ref string? OnboardingPromptInfoTitle(F.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Title")]
    internal static extern string? SourceOnboardingPromptInfoTitle(D.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsSingleSelect>k__BackingField")]
    internal static extern ref bool? OnboardingPromptInfoIsSingleSelect(F.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsSingleSelect")]
    internal static extern bool? SourceOnboardingPromptInfoIsSingleSelect(D.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsRequired>k__BackingField")]
    internal static extern ref bool? OnboardingPromptInfoIsRequired(F.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsRequired")]
    internal static extern bool? SourceOnboardingPromptInfoIsRequired(D.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsInOnboarding>k__BackingField")]
    internal static extern ref bool? OnboardingPromptInfoIsInOnboarding(F.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsInOnboarding")]
    internal static extern bool? SourceOnboardingPromptInfoIsInOnboarding(D.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref FluxerFramework.GuildOnboardingPromptType? OnboardingPromptInfoType(F.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Type")]
    internal static extern Discord.GuildOnboardingPromptType? SourceOnboardingPromptInfoType(D.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.IGuildOnboardingPromptOption>? OnboardingPromptInfoOptions(F.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Options")]
    internal static extern IReadOnlyCollection<Discord.IGuildOnboardingPromptOption>? SourceOnboardingPromptInfoOptions(D.OnboardingPromptInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong ChannelCreateAuditLogDataChannelId(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelName>k__BackingField")]
    internal static extern ref string? ChannelCreateAuditLogDataChannelName(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelType ChannelCreateAuditLogDataChannelType(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? ChannelCreateAuditLogDataSlowModeInterval(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? ChannelCreateAuditLogDataIsNsfw(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? ChannelCreateAuditLogDataBitrate(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrites>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.Overwrite>? ChannelCreateAuditLogDataOverwrites(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? ChannelCreateAuditLogDataAutoArchiveDuration(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultAutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? ChannelCreateAuditLogDataDefaultAutoArchiveDuration(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? ChannelCreateAuditLogDataDefaultSlowModeInterval(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? ChannelCreateAuditLogDataTopic(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AvailableTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ForumTag>? ChannelCreateAuditLogDataAvailableTags(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref FluxerFramework.IEmote? ChannelCreateAuditLogDataDefaultReactionEmoji(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? ChannelCreateAuditLogDataUserLimit(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref FluxerFramework.VideoQualityMode? ChannelCreateAuditLogDataVideoQualityMode(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string? ChannelCreateAuditLogDataRtcRegion(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? ChannelCreateAuditLogDataFlags(F.ChannelCreateAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong ChannelDeleteAuditLogDataChannelId(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelName>k__BackingField")]
    internal static extern ref string? ChannelDeleteAuditLogDataChannelName(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelType>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelType ChannelDeleteAuditLogDataChannelType(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<SlowModeInterval>k__BackingField")]
    internal static extern ref int? ChannelDeleteAuditLogDataSlowModeInterval(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsNsfw>k__BackingField")]
    internal static extern ref bool? ChannelDeleteAuditLogDataIsNsfw(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bitrate>k__BackingField")]
    internal static extern ref int? ChannelDeleteAuditLogDataBitrate(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Overwrites>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.Overwrite>? ChannelDeleteAuditLogDataOverwrites(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<UserLimit>k__BackingField")]
    internal static extern ref int? ChannelDeleteAuditLogDataUserLimit(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VideoQualityMode>k__BackingField")]
    internal static extern ref FluxerFramework.VideoQualityMode? ChannelDeleteAuditLogDataVideoQualityMode(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RtcRegion>k__BackingField")]
    internal static extern ref string? ChannelDeleteAuditLogDataRtcRegion(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Flags>k__BackingField")]
    internal static extern ref FluxerFramework.ChannelFlags? ChannelDeleteAuditLogDataFlags(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<AutoArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? ChannelDeleteAuditLogDataAutoArchiveDuration(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultSlowModeInterval>k__BackingField")]
    internal static extern ref int? ChannelDeleteAuditLogDataDefaultSlowModeInterval(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultArchiveDuration>k__BackingField")]
    internal static extern ref FluxerFramework.ThreadArchiveDuration? ChannelDeleteAuditLogDataDefaultArchiveDuration(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ForumTags>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ForumTag>? ChannelDeleteAuditLogDataForumTags(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Topic>k__BackingField")]
    internal static extern ref string? ChannelDeleteAuditLogDataTopic(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<DefaultReactionEmoji>k__BackingField")]
    internal static extern ref FluxerFramework.IEmote? ChannelDeleteAuditLogDataDefaultReactionEmoji(F.ChannelDeleteAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TimeoutDuration>k__BackingField")]
    internal static extern ref TimeSpan? AutoModActionTimeout(FluxerFramework.AutoModRuleAction value);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ChannelCreateAuditLogData CreateChannel(M.ChannelInfoAuditLogModel model, FluxerFramework.API.AuditLogEntry entry);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ChannelDeleteAuditLogData DeleteChannel(M.ChannelInfoAuditLogModel model, FluxerFramework.API.AuditLogEntry entry);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.ChannelUpdateAuditLogData UpdateChannel(ulong id, F.ChannelInfo before, F.ChannelInfo after);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.GuildUpdateAuditLogData UpdateGuild(F.GuildInfo before, F.GuildInfo after);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.AutoModRuleCreatedAuditLogData CreateRule(F.AutoModRuleInfo? data);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.AutoModRuleDeletedAuditLogData DeleteRule(F.AutoModRuleInfo? data);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern F.AutoModRuleUpdatedAuditLogData UpdateRule(F.AutoModRuleInfo? before, F.AutoModRuleInfo? after, FluxerFramework.IAutoModRule? rule);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Data")]
    internal static extern D.OnboardingPromptInfo? SourceOnboardingPromptCreatedAuditLogDataData(D.OnboardingPromptCreatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Before")]
    internal static extern D.OnboardingPromptInfo? SourceOnboardingPromptUpdatedAuditLogDataBefore(D.OnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_After")]
    internal static extern D.OnboardingPromptInfo? SourceOnboardingPromptUpdatedAuditLogDataAfter(D.OnboardingPromptUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Before")]
    internal static extern D.OnboardingInfo? SourceOnboardingUpdatedAuditLogDataBefore(D.OnboardingUpdatedAuditLogData value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_After")]
    internal static extern D.OnboardingInfo? SourceOnboardingUpdatedAuditLogDataAfter(D.OnboardingUpdatedAuditLogData value);

}

