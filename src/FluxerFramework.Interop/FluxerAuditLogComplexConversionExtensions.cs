using D = Discord.Rest;
using F = FluxerFramework.Rest;
using M = FluxerFramework.API.AuditLogs;

namespace FluxerFramework.Interop;

public static partial class FluxerAuditLogDataConversionExtensions
{
    internal static FluxerFramework.AutoModRuleAction CopyAuditAutoModAction(Discord.AutoModRuleAction value)
    {
        ConversionGuard.Exact(value);
        var target = new FluxerFramework.AutoModRuleAction(value.Type.ToFluxer(), value.ChannelId, null, null);
        FluxerAuditLogDataAccessors.AutoModActionTimeout(target) = value.TimeoutDuration;
        target.CustomMessage = value.CustomMessage.ToFluxer(static message => message);
        return target;
    }

    public static F.ChannelInfo ToFluxer(this D.ChannelInfo value, FluxerAuditLogDataMapping? mapping = null)
    {
        F.ChannelInfo target = default;
        FluxerAuditLogDataAccessors.ChannelInfoName(ref target) = value.Name;
        FluxerAuditLogDataAccessors.ChannelInfoTopic(ref target) = value.Topic;
        FluxerAuditLogDataAccessors.ChannelInfoSlowModeInterval(ref target) = value.SlowModeInterval;
        FluxerAuditLogDataAccessors.ChannelInfoIsNsfw(ref target) = value.IsNsfw;
        FluxerAuditLogDataAccessors.ChannelInfoBitrate(ref target) = value.Bitrate;
        FluxerAuditLogDataAccessors.ChannelInfoChannelType(ref target) = value.ChannelType?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelInfoDefaultArchiveDuration(ref target) = value.DefaultArchiveDuration?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelInfoForumTags(ref target) = Copy(value.ForumTags, static item => item.ToFluxer());
        FluxerAuditLogDataAccessors.ChannelInfoDefaultReactionEmoji(ref target) = ConvertAuditEmote(value.DefaultReactionEmoji, mapping);
        FluxerAuditLogDataAccessors.ChannelInfoUserLimit(ref target) = value.UserLimit;
        FluxerAuditLogDataAccessors.ChannelInfoVideoQualityMode(ref target) = value.VideoQualityMode?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelInfoRtcRegion(ref target) = value.RtcRegion;
        FluxerAuditLogDataAccessors.ChannelInfoFlags(ref target) = value.Flags?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelInfoAutoArchiveDuration(ref target) = value.AutoArchiveDuration?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelInfoDefaultSlowModeInterval(ref target) = value.DefaultSlowModeInterval;
        return target;
    }

    public static F.GuildInfo ToFluxer(this D.GuildInfo value, FluxerAuditLogDataMapping? mapping = null)
    {
        F.GuildInfo target = default;
        FluxerAuditLogDataAccessors.GuildInfoDiscoverySplashId(ref target) = value.DiscoverySplashId;
        FluxerAuditLogDataAccessors.GuildInfoSplashId(ref target) = value.SplashId;
        FluxerAuditLogDataAccessors.GuildInfoRulesChannelId(ref target) = value.RulesChannelId;
        FluxerAuditLogDataAccessors.GuildInfoPublicUpdatesChannelId(ref target) = value.PublicUpdatesChannelId;
        FluxerAuditLogDataAccessors.GuildInfoOwnerId(ref target) = value.OwnerId;
        FluxerAuditLogDataAccessors.GuildInfoApplicationId(ref target) = value.ApplicationId;
        FluxerAuditLogDataAccessors.GuildInfoBannerId(ref target) = value.BannerId;
        FluxerAuditLogDataAccessors.GuildInfoVanityURLCode(ref target) = value.VanityURLCode;
        FluxerAuditLogDataAccessors.GuildInfoSystemChannelFlags(ref target) = value.SystemChannelFlags?.ToFluxer();
        FluxerAuditLogDataAccessors.GuildInfoDescription(ref target) = value.Description;
        FluxerAuditLogDataAccessors.GuildInfoPreferredLocale(ref target) = value.PreferredLocale;
        FluxerAuditLogDataAccessors.GuildInfoNsfwLevel(ref target) = value.NsfwLevel?.ToFluxer();
        FluxerAuditLogDataAccessors.GuildInfoIsBoostProgressBarEnabled(ref target) = value.IsBoostProgressBarEnabled;
        FluxerAuditLogDataAccessors.GuildInfoAfkTimeout(ref target) = value.AfkTimeout;
        FluxerAuditLogDataAccessors.GuildInfoDefaultMessageNotifications(ref target) = value.DefaultMessageNotifications?.ToFluxer();
        FluxerAuditLogDataAccessors.GuildInfoAfkChannelId(ref target) = value.AfkChannelId;
        FluxerAuditLogDataAccessors.GuildInfoName(ref target) = value.Name;
        FluxerAuditLogDataAccessors.GuildInfoRegionId(ref target) = value.RegionId;
        FluxerAuditLogDataAccessors.GuildInfoIconHash(ref target) = value.IconHash;
        FluxerAuditLogDataAccessors.GuildInfoVerificationLevel(ref target) = value.VerificationLevel?.ToFluxer();
        FluxerAuditLogDataAccessors.GuildInfoOwner(ref target) = Map(value.Owner, mapping?.User);
        FluxerAuditLogDataAccessors.GuildInfoMfaLevel(ref target) = value.MfaLevel?.ToFluxer();
        FluxerAuditLogDataAccessors.GuildInfoExplicitContentFilter(ref target) = value.ExplicitContentFilter?.ToFluxer();
        FluxerAuditLogDataAccessors.GuildInfoSystemChannelId(ref target) = value.SystemChannelId;
        FluxerAuditLogDataAccessors.GuildInfoEmbedChannelId(ref target) = value.EmbedChannelId;
        FluxerAuditLogDataAccessors.GuildInfoIsEmbeddable(ref target) = value.IsEmbeddable;
        return target;
    }

    public static F.AutoModRuleInfo ToFluxer(this D.AutoModRuleInfo value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = new F.AutoModRuleInfo(new M.AutoModRuleInfoAuditLogModel());
        FluxerAuditLogDataAccessors.AutoModRuleInfoName(target) = value.Name;
        FluxerAuditLogDataAccessors.AutoModRuleInfoEventType(target) = value.EventType?.ToFluxer();
        FluxerAuditLogDataAccessors.AutoModRuleInfoTriggerType(target) = value.TriggerType?.ToFluxer();
        FluxerAuditLogDataAccessors.AutoModRuleInfoEnabled(target) = value.Enabled;
        FluxerAuditLogDataAccessors.AutoModRuleInfoExemptRoles(target) = value.ExemptRoles?.ToArray();
        FluxerAuditLogDataAccessors.AutoModRuleInfoExemptChannels(target) = value.ExemptChannels?.ToArray();
        FluxerAuditLogDataAccessors.AutoModRuleInfoKeywordFilter(target) = value.KeywordFilter?.ToArray();
        FluxerAuditLogDataAccessors.AutoModRuleInfoRegexPatterns(target) = value.RegexPatterns?.ToArray();
        FluxerAuditLogDataAccessors.AutoModRuleInfoAllowList(target) = value.AllowList?.ToArray();
        FluxerAuditLogDataAccessors.AutoModRuleInfoPresets(target) = Copy(value.Presets, static item => item.ToFluxer());
        FluxerAuditLogDataAccessors.AutoModRuleInfoMentionTotalLimit(target) = value.MentionTotalLimit;
        FluxerAuditLogDataAccessors.AutoModRuleInfoActions(target) = Copy(value.Actions, static item => item is null ? null! : CopyAuditAutoModAction(item));
        return target;
    }

    public static F.OnboardingInfo ToFluxer(this D.OnboardingInfo value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = new F.OnboardingInfo(new M.OnboardingAuditLogModel(), null);
        FluxerAuditLogDataAccessors.OnboardingInfoPrompts(target) = Copy(FluxerAuditLogDataAccessors.SourceOnboardingInfoPrompts(value), item => item is null ? null! : Map(item, mapping?.OnboardingPrompt)!);
        FluxerAuditLogDataAccessors.OnboardingInfoDefaultChannelIds(target) = FluxerAuditLogDataAccessors.SourceOnboardingInfoDefaultChannelIds(value)?.ToArray();
        FluxerAuditLogDataAccessors.OnboardingInfoIsEnabled(target) = FluxerAuditLogDataAccessors.SourceOnboardingInfoIsEnabled(value);
        return target;
    }

    public static F.OnboardingPromptInfo ToFluxer(this D.OnboardingPromptInfo value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = new F.OnboardingPromptInfo(new M.OnboardingPromptAuditLogModel(), null);
        FluxerAuditLogDataAccessors.OnboardingPromptInfoTitle(target) = FluxerAuditLogDataAccessors.SourceOnboardingPromptInfoTitle(value);
        FluxerAuditLogDataAccessors.OnboardingPromptInfoIsSingleSelect(target) = FluxerAuditLogDataAccessors.SourceOnboardingPromptInfoIsSingleSelect(value);
        FluxerAuditLogDataAccessors.OnboardingPromptInfoIsRequired(target) = FluxerAuditLogDataAccessors.SourceOnboardingPromptInfoIsRequired(value);
        FluxerAuditLogDataAccessors.OnboardingPromptInfoIsInOnboarding(target) = FluxerAuditLogDataAccessors.SourceOnboardingPromptInfoIsInOnboarding(value);
        FluxerAuditLogDataAccessors.OnboardingPromptInfoType(target) = FluxerAuditLogDataAccessors.SourceOnboardingPromptInfoType(value)?.ToFluxer();
        FluxerAuditLogDataAccessors.OnboardingPromptInfoOptions(target) = Copy(FluxerAuditLogDataAccessors.SourceOnboardingPromptInfoOptions(value), item => item is null ? null! : Map(item, mapping?.OnboardingOption)!);
        return target;
    }

    public static F.ChannelCreateAuditLogData ToFluxer(this D.ChannelCreateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerAuditLogDataAccessors.CreateChannel(new M.ChannelInfoAuditLogModel { Type = value.ChannelType.ToFluxer() }, new FluxerFramework.API.AuditLogEntry { TargetId = value.ChannelId });
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataChannelId(target) = value.ChannelId;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataChannelName(target) = value.ChannelName;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataChannelType(target) = value.ChannelType.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataSlowModeInterval(target) = value.SlowModeInterval;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataIsNsfw(target) = value.IsNsfw;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataBitrate(target) = value.Bitrate;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataOverwrites(target) = Copy(value.Overwrites, static item => item.ToFluxer());
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataAutoArchiveDuration(target) = value.AutoArchiveDuration?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataDefaultAutoArchiveDuration(target) = value.DefaultAutoArchiveDuration?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataDefaultSlowModeInterval(target) = value.DefaultSlowModeInterval;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataTopic(target) = value.Topic;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataAvailableTags(target) = Copy(value.AvailableTags, static item => item.ToFluxer());
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataDefaultReactionEmoji(target) = ConvertAuditEmote(value.DefaultReactionEmoji, mapping);
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataUserLimit(target) = value.UserLimit;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataVideoQualityMode(target) = value.VideoQualityMode?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataRtcRegion(target) = value.RtcRegion;
        FluxerAuditLogDataAccessors.ChannelCreateAuditLogDataFlags(target) = value.Flags?.ToFluxer();
        return target;
    }

    public static F.ChannelDeleteAuditLogData ToFluxer(this D.ChannelDeleteAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerAuditLogDataAccessors.DeleteChannel(new M.ChannelInfoAuditLogModel { Type = value.ChannelType.ToFluxer() }, new FluxerFramework.API.AuditLogEntry { TargetId = value.ChannelId });
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataChannelId(target) = value.ChannelId;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataChannelName(target) = value.ChannelName;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataChannelType(target) = value.ChannelType.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataSlowModeInterval(target) = value.SlowModeInterval;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataIsNsfw(target) = value.IsNsfw;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataBitrate(target) = value.Bitrate;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataOverwrites(target) = Copy(value.Overwrites, static item => item.ToFluxer());
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataUserLimit(target) = value.UserLimit;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataVideoQualityMode(target) = value.VideoQualityMode?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataRtcRegion(target) = value.RtcRegion;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataFlags(target) = value.Flags?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataAutoArchiveDuration(target) = value.AutoArchiveDuration?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataDefaultSlowModeInterval(target) = value.DefaultSlowModeInterval;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataDefaultArchiveDuration(target) = value.DefaultArchiveDuration?.ToFluxer();
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataForumTags(target) = Copy(value.ForumTags, static item => item.ToFluxer());
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataTopic(target) = value.Topic;
        FluxerAuditLogDataAccessors.ChannelDeleteAuditLogDataDefaultReactionEmoji(target) = ConvertAuditEmote(value.DefaultReactionEmoji, mapping);
        return target;
    }

    public static F.ChannelUpdateAuditLogData ToFluxer(this D.ChannelUpdateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.UpdateChannel(value.ChannelId, value.Before.ToFluxer(mapping), value.After.ToFluxer(mapping));
    }

    public static F.GuildUpdateAuditLogData ToFluxer(this D.GuildUpdateAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.UpdateGuild(value.Before.ToFluxer(mapping), value.After.ToFluxer(mapping));
    }

    public static F.AutoModRuleCreatedAuditLogData ToFluxer(this D.AutoModRuleCreatedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.CreateRule(value.Data?.ToFluxer(mapping));
    }

    public static F.AutoModRuleDeletedAuditLogData ToFluxer(this D.AutoModRuleDeletedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.DeleteRule(value.Data?.ToFluxer(mapping));
    }

    public static F.AutoModRuleUpdatedAuditLogData ToFluxer(this D.AutoModRuleUpdatedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return FluxerAuditLogDataAccessors.UpdateRule(value.Before?.ToFluxer(mapping), value.After?.ToFluxer(mapping), Map(value.Rule, mapping?.AutoModRule));
    }

    public static F.OnboardingPromptCreatedAuditLogData ToFluxer(this D.OnboardingPromptCreatedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return new F.OnboardingPromptCreatedAuditLogData(FluxerAuditLogDataAccessors.SourceOnboardingPromptCreatedAuditLogDataData(value)?.ToFluxer(mapping));
    }

    public static F.OnboardingPromptUpdatedAuditLogData ToFluxer(this D.OnboardingPromptUpdatedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return new F.OnboardingPromptUpdatedAuditLogData(FluxerAuditLogDataAccessors.SourceOnboardingPromptUpdatedAuditLogDataBefore(value)?.ToFluxer(mapping), FluxerAuditLogDataAccessors.SourceOnboardingPromptUpdatedAuditLogDataAfter(value)?.ToFluxer(mapping));
    }

    public static F.OnboardingUpdatedAuditLogData ToFluxer(this D.OnboardingUpdatedAuditLogData value, FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        return new F.OnboardingUpdatedAuditLogData(FluxerAuditLogDataAccessors.SourceOnboardingUpdatedAuditLogDataBefore(value)?.ToFluxer(mapping), FluxerAuditLogDataAccessors.SourceOnboardingUpdatedAuditLogDataAfter(value)?.ToFluxer(mapping));
    }

    internal static FluxerFramework.IEmote? ConvertAuditEmote(Discord.IEmote? value, FluxerAuditLogDataMapping? mapping)
        => value is null ? null : mapping?.Emote is not null ? Map(value, mapping.Emote) : value.ToFluxer();
}

