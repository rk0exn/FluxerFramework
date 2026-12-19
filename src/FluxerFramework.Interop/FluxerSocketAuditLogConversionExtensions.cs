using D = Discord.WebSocket;
using F = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>Copies Socket audit snapshots using target-owned cache references and download delegates.</summary>
public static class FluxerSocketAuditLogConversionExtensions
{
    public static F.SocketAutoModBlockedMessageAuditLogData ToFluxer(this D.SocketAutoModBlockedMessageAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketAutoModBlockedMessageAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketAutoModBlockedMessageAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketAutoModBlockedMessageAuditLogDataAutoModRuleName(target) = value.AutoModRuleName;
        FluxerSocketAuditLogAccessors.SocketAutoModBlockedMessageAuditLogDataAutoModRuleTriggerType(target) = value.AutoModRuleTriggerType.ToFluxer();
        return target;
    }

    public static F.SocketAutoModFlaggedMessageAuditLogData ToFluxer(this D.SocketAutoModFlaggedMessageAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketAutoModFlaggedMessageAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketAutoModFlaggedMessageAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketAutoModFlaggedMessageAuditLogDataAutoModRuleName(target) = value.AutoModRuleName;
        FluxerSocketAuditLogAccessors.SocketAutoModFlaggedMessageAuditLogDataAutoModRuleTriggerType(target) = value.AutoModRuleTriggerType.ToFluxer();
        return target;
    }

    public static F.SocketAutoModRuleCreatedAuditLogData ToFluxer(this D.SocketAutoModRuleCreatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketAutoModRuleCreatedAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketAutoModRuleCreatedAuditLogDataData(target) = value.Data?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketAutoModRuleDeletedAuditLogData ToFluxer(this D.SocketAutoModRuleDeletedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketAutoModRuleDeletedAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketAutoModRuleDeletedAuditLogDataData(target) = value.Data?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketAutoModRuleInfo ToFluxer(this D.SocketAutoModRuleInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketAutoModRuleInfo(new FluxerFramework.API.AuditLogs.AutoModRuleInfoAuditLogModel {  });
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoEventType(target) = value.EventType?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoTriggerType(target) = value.TriggerType?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoEnabled(target) = value.Enabled;
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoExemptRoles(target) = value.ExemptRoles?.ToArray();
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoExemptChannels(target) = value.ExemptChannels?.ToArray();
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoKeywordFilter(target) = value.KeywordFilter?.ToArray();
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoRegexPatterns(target) = value.RegexPatterns?.ToArray();
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoAllowList(target) = value.AllowList?.ToArray();
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoPresets(target) = Copy(value.Presets, static item => item.ToFluxer());
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoMentionTotalLimit(target) = value.MentionTotalLimit;
        FluxerSocketAuditLogAccessors.SocketAutoModRuleInfoActions(target) = Copy(value.Actions, static item => item is null ? null! : FluxerAuditLogDataConversionExtensions.CopyAuditAutoModAction(item));
        return target;
    }

    public static F.AutoModRuleUpdatedAuditLogData ToFluxer(this D.AutoModRuleUpdatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateAutoModRuleUpdatedAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.AutoModRuleUpdatedAuditLogDataBefore(target) = value.Before?.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.AutoModRuleUpdatedAuditLogDataAfter(target) = value.After?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketAutoModTimeoutUserAuditLogData ToFluxer(this D.SocketAutoModTimeoutUserAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketAutoModTimeoutUserAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketAutoModTimeoutUserAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketAutoModTimeoutUserAuditLogDataAutoModRuleName(target) = value.AutoModRuleName;
        FluxerSocketAuditLogAccessors.SocketAutoModTimeoutUserAuditLogDataAutoModRuleTriggerType(target) = value.AutoModRuleTriggerType.ToFluxer();
        return target;
    }

    public static F.SocketBanAuditLogData ToFluxer(this D.SocketBanAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketBanAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketBanAuditLogDataTarget(target) = MapUserCache(value.Target, mapping);
        return target;
    }

    public static F.SocketBotAddAuditLogData ToFluxer(this D.SocketBotAddAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketBotAddAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketBotAddAuditLogDataTarget(target) = MapUserCache(value.Target, mapping);
        return target;
    }

    public static F.SocketChannelCreateAuditLogData ToFluxer(this D.SocketChannelCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketChannelCreateAuditLogData(new FluxerFramework.API.AuditLogs.ChannelInfoAuditLogModel { Type = 0 }, new FluxerFramework.API.AuditLogEntry { TargetId = 0UL });
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataChannelName(target) = value.ChannelName;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataChannelType(target) = value.ChannelType.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataSlowModeInterval(target) = value.SlowModeInterval;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataIsNsfw(target) = value.IsNsfw;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataBitrate(target) = value.Bitrate;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataAutoArchiveDuration(target) = value.AutoArchiveDuration?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataDefaultAutoArchiveDuration(target) = value.DefaultAutoArchiveDuration?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataDefaultSlowModeInterval(target) = value.DefaultSlowModeInterval;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataTopic(target) = value.Topic;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataAvailableTags(target) = Copy(value.AvailableTags, static item => item.ToFluxer());
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataDefaultReactionEmoji(target) = FluxerAuditLogDataConversionExtensions.ConvertAuditEmote(value.DefaultReactionEmoji, mapping?.Rest);
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataUserLimit(target) = value.UserLimit;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataVideoQualityMode(target) = value.VideoQualityMode?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataRtcRegion(target) = value.RtcRegion;
        FluxerSocketAuditLogAccessors.SocketChannelCreateAuditLogDataFlags(target) = value.Flags?.ToFluxer();
        return target;
    }

    public static F.SocketChannelDeleteAuditLogData ToFluxer(this D.SocketChannelDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketChannelDeleteAuditLogData(new FluxerFramework.API.AuditLogs.ChannelInfoAuditLogModel { Type = 0 }, new FluxerFramework.API.AuditLogEntry { TargetId = 0UL });
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataChannelName(target) = value.ChannelName;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataChannelType(target) = value.ChannelType?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataSlowModeInterval(target) = value.SlowModeInterval;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataIsNsfw(target) = value.IsNsfw;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataBitrate(target) = value.Bitrate;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataOverwrites(target) = Copy(value.Overwrites, static item => item.ToFluxer());
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataUserLimit(target) = value.UserLimit;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataVideoQualityMode(target) = value.VideoQualityMode?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataRtcRegion(target) = value.RtcRegion;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataFlags(target) = value.Flags?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataAutoArchiveDuration(target) = value.AutoArchiveDuration?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataDefaultSlowModeInterval(target) = value.DefaultSlowModeInterval;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataDefaultArchiveDuration(target) = value.DefaultArchiveDuration?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataForumTags(target) = Copy(value.ForumTags, static item => item.ToFluxer());
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataTopic(target) = value.Topic;
        FluxerSocketAuditLogAccessors.SocketChannelDeleteAuditLogDataDefaultReactionEmoji(target) = FluxerAuditLogDataConversionExtensions.ConvertAuditEmote(value.DefaultReactionEmoji, mapping?.Rest);
        return target;
    }

    public static F.SocketChannelInfo ToFluxer(this D.SocketChannelInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        F.SocketChannelInfo target = default;
        FluxerSocketAuditLogAccessors.SocketChannelInfoName(ref target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketChannelInfoTopic(ref target) = value.Topic;
        FluxerSocketAuditLogAccessors.SocketChannelInfoSlowModeInterval(ref target) = value.SlowModeInterval;
        FluxerSocketAuditLogAccessors.SocketChannelInfoIsNsfw(ref target) = value.IsNsfw;
        FluxerSocketAuditLogAccessors.SocketChannelInfoBitrate(ref target) = value.Bitrate;
        FluxerSocketAuditLogAccessors.SocketChannelInfoChannelType(ref target) = value.ChannelType?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelInfoDefaultArchiveDuration(ref target) = value.DefaultArchiveDuration?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelInfoForumTags(ref target) = Copy(value.ForumTags, static item => item.ToFluxer());
        FluxerSocketAuditLogAccessors.SocketChannelInfoDefaultReactionEmoji(ref target) = FluxerAuditLogDataConversionExtensions.ConvertAuditEmote(value.DefaultReactionEmoji, mapping?.Rest);
        FluxerSocketAuditLogAccessors.SocketChannelInfoUserLimit(ref target) = value.UserLimit;
        FluxerSocketAuditLogAccessors.SocketChannelInfoVideoQualityMode(ref target) = value.VideoQualityMode?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelInfoRTCRegion(ref target) = value.RTCRegion;
        FluxerSocketAuditLogAccessors.SocketChannelInfoFlags(ref target) = value.Flags?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelInfoAutoArchiveDuration(ref target) = value.AutoArchiveDuration?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketChannelInfoDefaultSlowModeInterval(ref target) = value.DefaultSlowModeInterval;
        return target;
    }

    public static F.SocketChannelUpdateAuditLogData ToFluxer(this D.SocketChannelUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketChannelUpdateAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketChannelUpdateAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketChannelUpdateAuditLogDataBefore(target) = value.Before.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketChannelUpdateAuditLogDataAfter(target) = value.After.ToFluxer(mapping);
        return target;
    }

    public static F.SocketCommandPermissionUpdateAuditLogData ToFluxer(this D.SocketCommandPermissionUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketCommandPermissionUpdateAuditLogData(default!, default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketCommandPermissionUpdateAuditLogDataApplicationId(target) = value.ApplicationId;
        FluxerSocketAuditLogAccessors.SocketCommandPermissionUpdateAuditLogDataCommandId(target) = value.CommandId;
        FluxerSocketAuditLogAccessors.SocketCommandPermissionUpdateAuditLogDataBefore(target) = Copy(value.Before, static item => item is null ? null! : item.ToFluxer());
        FluxerSocketAuditLogAccessors.SocketCommandPermissionUpdateAuditLogDataAfter(target) = Copy(value.After, static item => item is null ? null! : item.ToFluxer());
        return target;
    }

    public static F.SocketEmoteCreateAuditLogData ToFluxer(this D.SocketEmoteCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketEmoteCreateAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketEmoteCreateAuditLogDataEmoteId(target) = value.EmoteId;
        FluxerSocketAuditLogAccessors.SocketEmoteCreateAuditLogDataName(target) = value.Name;
        return target;
    }

    public static F.SocketEmoteDeleteAuditLogData ToFluxer(this D.SocketEmoteDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketEmoteDeleteAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketEmoteDeleteAuditLogDataEmoteId(target) = value.EmoteId;
        FluxerSocketAuditLogAccessors.SocketEmoteDeleteAuditLogDataName(target) = value.Name;
        return target;
    }

    public static F.SocketEmoteUpdateAuditLogData ToFluxer(this D.SocketEmoteUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketEmoteUpdateAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketEmoteUpdateAuditLogDataEmoteId(target) = value.EmoteId;
        FluxerSocketAuditLogAccessors.SocketEmoteUpdateAuditLogDataNewName(target) = value.NewName;
        FluxerSocketAuditLogAccessors.SocketEmoteUpdateAuditLogDataOldName(target) = value.OldName;
        return target;
    }

    public static F.SocketGuildInfo ToFluxer(this D.SocketGuildInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = new F.SocketGuildInfo();
        FluxerSocketAuditLogAccessors.SocketGuildInfoName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketGuildInfoAfkTimeout(target) = value.AfkTimeout;
        FluxerSocketAuditLogAccessors.SocketGuildInfoIsEmbeddable(target) = value.IsEmbeddable;
        FluxerSocketAuditLogAccessors.SocketGuildInfoDefaultMessageNotifications(target) = value.DefaultMessageNotifications?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketGuildInfoMfaLevel(target) = value.MfaLevel?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketGuildInfoVerificationLevel(target) = value.VerificationLevel?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketGuildInfoExplicitContentFilter(target) = value.ExplicitContentFilter?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketGuildInfoIconHash(target) = value.IconHash;
        FluxerSocketAuditLogAccessors.SocketGuildInfoSplashId(target) = value.SplashId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoDiscoverySplashId(target) = value.DiscoverySplashId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoAfkChannelId(target) = value.AfkChannelId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoEmbedChannelId(target) = value.EmbedChannelId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoSystemChannelId(target) = value.SystemChannelId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoRulesChannelId(target) = value.RulesChannelId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoPublicUpdatesChannelId(target) = value.PublicUpdatesChannelId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoOwnerId(target) = value.OwnerId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoApplicationId(target) = value.ApplicationId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoRegionId(target) = value.RegionId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoBannerId(target) = value.BannerId;
        FluxerSocketAuditLogAccessors.SocketGuildInfoVanityURLCode(target) = value.VanityURLCode;
        FluxerSocketAuditLogAccessors.SocketGuildInfoSystemChannelFlags(target) = value.SystemChannelFlags?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketGuildInfoDescription(target) = value.Description;
        FluxerSocketAuditLogAccessors.SocketGuildInfoPreferredLocale(target) = value.PreferredLocale;
        FluxerSocketAuditLogAccessors.SocketGuildInfoNsfwLevel(target) = value.NsfwLevel?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketGuildInfoIsBoostProgressBarEnabled(target) = value.IsBoostProgressBarEnabled;
        return target;
    }

    public static F.SocketGuildUpdateAuditLogData ToFluxer(this D.SocketGuildUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketGuildUpdateAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketGuildUpdateAuditLogDataBefore(target) = value.Before?.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketGuildUpdateAuditLogDataAfter(target) = value.After?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketIntegrationCreatedAuditLogData ToFluxer(this D.SocketIntegrationCreatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketIntegrationCreatedAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketIntegrationCreatedAuditLogDataData(target) = value.Data?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketIntegrationDeletedAuditLogData ToFluxer(this D.SocketIntegrationDeletedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketIntegrationDeletedAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketIntegrationDeletedAuditLogDataData(target) = value.Data?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketIntegrationInfo ToFluxer(this D.SocketIntegrationInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketIntegrationInfo(new FluxerFramework.API.AuditLogs.IntegrationInfoAuditLogModel {  });
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoType(target) = value.Type;
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoEnabled(target) = value.Enabled;
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoSyncing(target) = value.Syncing;
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoRoleId(target) = value.RoleId;
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoEnableEmojis(target) = value.EnableEmojis;
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoExpireBehavior(target) = value.ExpireBehavior?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoExpireGracePeriod(target) = value.ExpireGracePeriod;
        FluxerSocketAuditLogAccessors.SocketIntegrationInfoScopes(target) = value.Scopes?.ToArray();
        return target;
    }

    public static F.SocketIntegrationUpdatedAuditLogData ToFluxer(this D.SocketIntegrationUpdatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketIntegrationUpdatedAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketIntegrationUpdatedAuditLogDataBefore(target) = value.Before?.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketIntegrationUpdatedAuditLogDataAfter(target) = value.After?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketInviteCreateAuditLogData ToFluxer(this D.SocketInviteCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketInviteCreateAuditLogData(new FluxerFramework.API.AuditLogs.InviteInfoAuditLogModel {  }, default!);
        FluxerSocketAuditLogAccessors.SocketInviteCreateAuditLogDataMaxAge(target) = value.MaxAge;
        FluxerSocketAuditLogAccessors.SocketInviteCreateAuditLogDataCode(target) = value.Code;
        FluxerSocketAuditLogAccessors.SocketInviteCreateAuditLogDataTemporary(target) = value.Temporary;
        FluxerSocketAuditLogAccessors.SocketInviteCreateAuditLogDataCreator(target) = value.Creator.HasValue ? MapUserCache(value.Creator.Value, mapping) : null;
        FluxerSocketAuditLogAccessors.SocketInviteCreateAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketInviteCreateAuditLogDataUses(target) = value.Uses;
        FluxerSocketAuditLogAccessors.SocketInviteCreateAuditLogDataMaxUses(target) = value.MaxUses;
        return target;
    }

    public static F.SocketInviteDeleteAuditLogData ToFluxer(this D.SocketInviteDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketInviteDeleteAuditLogData(new FluxerFramework.API.AuditLogs.InviteInfoAuditLogModel {  }, default!);
        FluxerSocketAuditLogAccessors.SocketInviteDeleteAuditLogDataMaxAge(target) = value.MaxAge;
        FluxerSocketAuditLogAccessors.SocketInviteDeleteAuditLogDataCode(target) = value.Code;
        FluxerSocketAuditLogAccessors.SocketInviteDeleteAuditLogDataTemporary(target) = value.Temporary;
        FluxerSocketAuditLogAccessors.SocketInviteDeleteAuditLogDataCreator(target) = value.Creator.HasValue ? MapUserCache(value.Creator.Value, mapping) : null;
        FluxerSocketAuditLogAccessors.SocketInviteDeleteAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketInviteDeleteAuditLogDataUses(target) = value.Uses;
        FluxerSocketAuditLogAccessors.SocketInviteDeleteAuditLogDataMaxUses(target) = value.MaxUses;
        return target;
    }

    public static F.SocketInviteInfo ToFluxer(this D.SocketInviteInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        F.SocketInviteInfo target = default;
        FluxerSocketAuditLogAccessors.SocketInviteInfoMaxAge(ref target) = value.MaxAge;
        FluxerSocketAuditLogAccessors.SocketInviteInfoCode(ref target) = value.Code;
        FluxerSocketAuditLogAccessors.SocketInviteInfoTemporary(ref target) = value.Temporary;
        FluxerSocketAuditLogAccessors.SocketInviteInfoChannelId(ref target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketInviteInfoMaxUses(ref target) = value.MaxUses;
        FluxerSocketAuditLogAccessors.SocketInviteInfoCreatorId(ref target) = value.CreatorId;
        return target;
    }

    public static F.SocketInviteUpdateAuditLogData ToFluxer(this D.SocketInviteUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketInviteUpdateAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketInviteUpdateAuditLogDataBefore(target) = value.Before.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketInviteUpdateAuditLogDataAfter(target) = value.After.ToFluxer(mapping);
        return target;
    }

    public static F.SocketKickAuditLogData ToFluxer(this D.SocketKickAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketKickAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketKickAuditLogDataTarget(target) = MapUserCache(value.Target, mapping);
        FluxerSocketAuditLogAccessors.SocketKickAuditLogDataIntegrationType(target) = value.IntegrationType;
        return target;
    }

    public static F.SocketMemberDisconnectAuditLogData ToFluxer(this D.SocketMemberDisconnectAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketMemberDisconnectAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketMemberDisconnectAuditLogDataMemberCount(target) = value.MemberCount;
        return target;
    }

    public static F.SocketMemberMoveAuditLogData ToFluxer(this D.SocketMemberMoveAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketMemberMoveAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketMemberMoveAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketMemberMoveAuditLogDataMemberCount(target) = value.MemberCount;
        return target;
    }

    public static F.SocketMemberRoleAuditLogData ToFluxer(this D.SocketMemberRoleAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketMemberRoleAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketMemberRoleAuditLogDataRoles(target) = Copy(value.Roles, item => item.ToFluxer(mapping));
        FluxerSocketAuditLogAccessors.SocketMemberRoleAuditLogDataTarget(target) = MapUserCache(value.Target, mapping);
        FluxerSocketAuditLogAccessors.SocketMemberRoleAuditLogDataIntegrationType(target) = value.IntegrationType;
        return target;
    }

    public static F.SocketMemberRoleEditInfo ToFluxer(this D.SocketMemberRoleEditInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        F.SocketMemberRoleEditInfo target = default;
        FluxerSocketAuditLogAccessors.SocketMemberRoleEditInfoName(ref target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketMemberRoleEditInfoRoleId(ref target) = value.RoleId;
        FluxerSocketAuditLogAccessors.SocketMemberRoleEditInfoAdded(ref target) = value.Added;
        FluxerSocketAuditLogAccessors.SocketMemberRoleEditInfoRemoved(ref target) = value.Removed;
        return target;
    }

    public static F.SocketMemberUpdateAuditLogData ToFluxer(this D.SocketMemberUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketMemberUpdateAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketMemberUpdateAuditLogDataTarget(target) = MapUserCache(value.Target, mapping);
        FluxerSocketAuditLogAccessors.SocketMemberUpdateAuditLogDataBefore(target) = value.Before.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketMemberUpdateAuditLogDataAfter(target) = value.After.ToFluxer();
        return target;
    }

    public static F.SocketMessageBulkDeleteAuditLogData ToFluxer(this D.SocketMessageBulkDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketMessageBulkDeleteAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketMessageBulkDeleteAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketMessageBulkDeleteAuditLogDataMessageCount(target) = value.MessageCount;
        return target;
    }

    public static F.SocketMessageDeleteAuditLogData ToFluxer(this D.SocketMessageDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketMessageDeleteAuditLogData(default!, default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketMessageDeleteAuditLogDataMessageId(target) = null;
        FluxerSocketAuditLogAccessors.SocketMessageDeleteAuditLogDataMessageCount(target) = value.MessageCount;
        FluxerSocketAuditLogAccessors.SocketMessageDeleteAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketMessageDeleteAuditLogDataTarget(target) = MapUserCache(value.Target, mapping);
        return target;
    }

    public static F.SocketMessagePinAuditLogData ToFluxer(this D.SocketMessagePinAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketMessagePinAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketMessagePinAuditLogDataMessageId(target) = value.MessageId;
        FluxerSocketAuditLogAccessors.SocketMessagePinAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketMessagePinAuditLogDataTarget(target) = value.Target.HasValue ? MapUserCache(value.Target.Value, mapping) : null;
        return target;
    }

    public static F.SocketMessageUnpinAuditLogData ToFluxer(this D.SocketMessageUnpinAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketMessageUnpinAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketMessageUnpinAuditLogDataMessageId(target) = value.MessageId;
        FluxerSocketAuditLogAccessors.SocketMessageUnpinAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketMessageUnpinAuditLogDataTarget(target) = value.Target.HasValue ? MapUserCache(value.Target.Value, mapping) : null;
        return target;
    }

    public static F.SocketOnboardingInfo ToFluxer(this D.SocketOnboardingInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketOnboardingInfo(new FluxerFramework.API.AuditLogs.OnboardingAuditLogModel {  }, default!);
        FluxerSocketAuditLogAccessors.SocketOnboardingInfoPrompts(target) = Copy(FluxerSocketAuditLogAccessors.SourceSocketOnboardingInfoPrompts(value), item => item is null ? null! : Map(item, mapping?.Rest?.OnboardingPrompt)!);
        FluxerSocketAuditLogAccessors.SocketOnboardingInfoDefaultChannelIds(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingInfoDefaultChannelIds(value)?.ToArray();
        FluxerSocketAuditLogAccessors.SocketOnboardingInfoIsEnabled(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingInfoIsEnabled(value);
        return target;
    }

    public static F.SocketOnboardingPromptCreatedAuditLogData ToFluxer(this D.SocketOnboardingPromptCreatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketOnboardingPromptCreatedAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptCreatedAuditLogDataData(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptCreatedAuditLogDataData(value)?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketOnboardingPromptInfo ToFluxer(this D.SocketOnboardingPromptInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketOnboardingPromptInfo(new FluxerFramework.API.AuditLogs.OnboardingPromptAuditLogModel {  }, default!);
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptInfoTitle(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptInfoTitle(value);
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptInfoIsSingleSelect(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptInfoIsSingleSelect(value);
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptInfoIsRequired(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptInfoIsRequired(value);
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptInfoIsInOnboarding(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptInfoIsInOnboarding(value);
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptInfoType(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptInfoType(value)?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptInfoOptions(target) = Copy(FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptInfoOptions(value), item => item is null ? null! : Map(item, mapping?.Rest?.OnboardingOption)!);
        return target;
    }

    public static F.SocketOnboardingPromptUpdatedAuditLogData ToFluxer(this D.SocketOnboardingPromptUpdatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketOnboardingPromptUpdatedAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptUpdatedAuditLogDataAfter(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptUpdatedAuditLogDataAfter(value)?.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketOnboardingPromptUpdatedAuditLogDataBefore(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingPromptUpdatedAuditLogDataBefore(value)?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketOnboardingUpdatedAuditLogData ToFluxer(this D.SocketOnboardingUpdatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketOnboardingUpdatedAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketOnboardingUpdatedAuditLogDataAfter(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingUpdatedAuditLogDataAfter(value)?.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketOnboardingUpdatedAuditLogDataBefore(target) = FluxerSocketAuditLogAccessors.SourceSocketOnboardingUpdatedAuditLogDataBefore(value)?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketOverwriteCreateAuditLogData ToFluxer(this D.SocketOverwriteCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketOverwriteCreateAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketOverwriteCreateAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketOverwriteCreateAuditLogDataOverwrite(target) = value.Overwrite.ToFluxer();
        return target;
    }

    public static F.SocketOverwriteDeleteAuditLogData ToFluxer(this D.SocketOverwriteDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketOverwriteDeleteAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketOverwriteDeleteAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketOverwriteDeleteAuditLogDataOverwrite(target) = value.Overwrite.ToFluxer();
        return target;
    }

    public static F.SocketOverwriteUpdateAuditLogData ToFluxer(this D.SocketOverwriteUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketOverwriteUpdateAuditLogData(default!, default!, default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketOverwriteUpdateAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketOverwriteUpdateAuditLogDataOldPermissions(target) = value.OldPermissions.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketOverwriteUpdateAuditLogDataNewPermissions(target) = value.NewPermissions.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketOverwriteUpdateAuditLogDataOverwriteTargetId(target) = value.OverwriteTargetId;
        FluxerSocketAuditLogAccessors.SocketOverwriteUpdateAuditLogDataOverwriteType(target) = value.OverwriteType.ToFluxer();
        return target;
    }

    public static F.SocketPruneAuditLogData ToFluxer(this D.SocketPruneAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketPruneAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketPruneAuditLogDataPruneDays(target) = value.PruneDays;
        FluxerSocketAuditLogAccessors.SocketPruneAuditLogDataMembersRemoved(target) = value.MembersRemoved;
        return target;
    }

    public static F.SocketRoleCreateAuditLogData ToFluxer(this D.SocketRoleCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketRoleCreateAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketRoleCreateAuditLogDataRoleId(target) = value.RoleId;
        FluxerSocketAuditLogAccessors.SocketRoleCreateAuditLogDataProperties(target) = value.Properties.ToFluxer(mapping);
        return target;
    }

    public static F.SocketRoleDeleteAuditLogData ToFluxer(this D.SocketRoleDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketRoleDeleteAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketRoleDeleteAuditLogDataRoleId(target) = value.RoleId;
        FluxerSocketAuditLogAccessors.SocketRoleDeleteAuditLogDataProperties(target) = value.Properties.ToFluxer(mapping);
        return target;
    }

    public static F.SocketRoleEditInfo ToFluxer(this D.SocketRoleEditInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        F.SocketRoleEditInfo target = default;
        FluxerSocketAuditLogAccessors.SocketRoleEditInfoColors(ref target) = value.Colors?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketRoleEditInfoMentionable(ref target) = value.Mentionable;
        FluxerSocketAuditLogAccessors.SocketRoleEditInfoHoist(ref target) = value.Hoist;
        FluxerSocketAuditLogAccessors.SocketRoleEditInfoName(ref target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketRoleEditInfoPermissions(ref target) = value.Permissions?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketRoleEditInfoIconId(ref target) = value.IconId;
        return target;
    }

    public static F.SocketRoleUpdateAuditLogData ToFluxer(this D.SocketRoleUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketRoleUpdateAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketRoleUpdateAuditLogDataRoleId(target) = value.RoleId;
        FluxerSocketAuditLogAccessors.SocketRoleUpdateAuditLogDataBefore(target) = value.Before.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketRoleUpdateAuditLogDataAfter(target) = value.After.ToFluxer(mapping);
        return target;
    }

    public static F.SocketScheduledEventCreateAuditLogData ToFluxer(this D.SocketScheduledEventCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketScheduledEventCreateAuditLogData(default!, new FluxerFramework.API.AuditLogs.ScheduledEventInfoAuditLogModel { PrivacyLevel = 0, EventStatus = 0, EventType = 0 });
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataId(target) = value.Id;
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataDescription(target) = value.Description;
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataScheduledStartTime(target) = value.ScheduledStartTime;
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataScheduledEndTime(target) = value.ScheduledEndTime;
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataPrivacyLevel(target) = value.PrivacyLevel.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataStatus(target) = value.Status.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataEntityType(target) = value.EntityType.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataEntityId(target) = value.EntityId;
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataLocation(target) = value.Location;
        FluxerSocketAuditLogAccessors.SocketScheduledEventCreateAuditLogDataImage(target) = value.Image;
        return target;
    }

    public static F.SocketScheduledEventDeleteAuditLogData ToFluxer(this D.SocketScheduledEventDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketScheduledEventDeleteAuditLogData(default!, new FluxerFramework.API.AuditLogs.ScheduledEventInfoAuditLogModel { PrivacyLevel = 0, EventStatus = 0, EventType = 0 });
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataId(target) = value.Id;
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataDescription(target) = value.Description;
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataScheduledStartTime(target) = value.ScheduledStartTime;
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataScheduledEndTime(target) = value.ScheduledEndTime;
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataPrivacyLevel(target) = value.PrivacyLevel?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataStatus(target) = value.Status?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataEntityType(target) = value.EntityType?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataEntityId(target) = value.EntityId;
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataLocation(target) = value.Location;
        FluxerSocketAuditLogAccessors.SocketScheduledEventDeleteAuditLogDataImage(target) = value.Image;
        return target;
    }

    public static F.SocketScheduledEventInfo ToFluxer(this D.SocketScheduledEventInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketScheduledEventInfo(new FluxerFramework.API.AuditLogs.ScheduledEventInfoAuditLogModel { PrivacyLevel = 0, EventStatus = 0, EventType = 0 });
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoDescription(target) = value.Description;
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoScheduledStartTime(target) = value.ScheduledStartTime;
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoScheduledEndTime(target) = value.ScheduledEndTime;
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoPrivacyLevel(target) = value.PrivacyLevel?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoStatus(target) = value.Status?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoEntityType(target) = value.EntityType?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoEntityId(target) = value.EntityId;
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoLocation(target) = value.Location;
        FluxerSocketAuditLogAccessors.SocketScheduledEventInfoImage(target) = value.Image;
        return target;
    }

    public static F.SocketScheduledEventUpdateAuditLogData ToFluxer(this D.SocketScheduledEventUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketScheduledEventUpdateAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketScheduledEventUpdateAuditLogDataId(target) = value.Id;
        FluxerSocketAuditLogAccessors.SocketScheduledEventUpdateAuditLogDataBefore(target) = value.Before?.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketScheduledEventUpdateAuditLogDataAfter(target) = value.After?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketStageInfo ToFluxer(this D.SocketStageInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketStageInfo(default!, default!);
        FluxerSocketAuditLogAccessors.SocketStageInfoTopic(target) = value.Topic;
        FluxerSocketAuditLogAccessors.SocketStageInfoPrivacyLevel(target) = value.PrivacyLevel?.ToFluxer();
        return target;
    }

    public static F.SocketStageInstanceCreateAuditLogData ToFluxer(this D.SocketStageInstanceCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketStageInstanceCreateAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketStageInstanceCreateAuditLogDataTopic(target) = value.Topic;
        FluxerSocketAuditLogAccessors.SocketStageInstanceCreateAuditLogDataPrivacyLevel(target) = value.PrivacyLevel.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketStageInstanceCreateAuditLogDataStageChannelId(target) = value.StageChannelId;
        return target;
    }

    public static F.SocketStageInstanceDeleteAuditLogData ToFluxer(this D.SocketStageInstanceDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketStageInstanceDeleteAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketStageInstanceDeleteAuditLogDataTopic(target) = value.Topic;
        FluxerSocketAuditLogAccessors.SocketStageInstanceDeleteAuditLogDataPrivacyLevel(target) = value.PrivacyLevel.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketStageInstanceDeleteAuditLogDataStageChannelId(target) = value.StageChannelId;
        return target;
    }

    public static F.SocketStageInstanceUpdatedAuditLogData ToFluxer(this D.SocketStageInstanceUpdatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketStageInstanceUpdatedAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketStageInstanceUpdatedAuditLogDataStageChannelId(target) = value.StageChannelId;
        FluxerSocketAuditLogAccessors.SocketStageInstanceUpdatedAuditLogDataBefore(target) = value.Before?.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketStageInstanceUpdatedAuditLogDataAfter(target) = value.After?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketStickerCreatedAuditLogData ToFluxer(this D.SocketStickerCreatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketStickerCreatedAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketStickerCreatedAuditLogDataStickerId(target) = value.StickerId;
        FluxerSocketAuditLogAccessors.SocketStickerCreatedAuditLogDataData(target) = value.Data?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketStickerDeletedAuditLogData ToFluxer(this D.SocketStickerDeletedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketStickerDeletedAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketStickerDeletedAuditLogDataStickerId(target) = value.StickerId;
        FluxerSocketAuditLogAccessors.SocketStickerDeletedAuditLogDataData(target) = value.Data?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketStickerInfo ToFluxer(this D.SocketStickerInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketStickerInfo(new FluxerFramework.API.AuditLogs.StickerInfoAuditLogModel {  });
        FluxerSocketAuditLogAccessors.SocketStickerInfoName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketStickerInfoTags(target) = value.Tags;
        FluxerSocketAuditLogAccessors.SocketStickerInfoDescription(target) = value.Description;
        return target;
    }

    public static F.SocketStickerUpdatedAuditLogData ToFluxer(this D.SocketStickerUpdatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketStickerUpdatedAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketStickerUpdatedAuditLogDataStickerId(target) = value.StickerId;
        FluxerSocketAuditLogAccessors.SocketStickerUpdatedAuditLogDataBefore(target) = value.Before?.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketStickerUpdatedAuditLogDataAfter(target) = value.After?.ToFluxer(mapping);
        return target;
    }

    public static F.SocketThreadCreateAuditLogData ToFluxer(this D.SocketThreadCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketThreadCreateAuditLogData(default!, new FluxerFramework.API.AuditLogs.ThreadInfoAuditLogModel { IsArchived = false, IsLocked = false, ArchiveDuration = 0 });
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataThreadId(target) = value.ThreadId;
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataThreadName(target) = value.ThreadName;
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataThreadType(target) = value.ThreadType.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataIsArchived(target) = value.IsArchived;
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataAutoArchiveDuration(target) = value.AutoArchiveDuration.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataIsLocked(target) = value.IsLocked;
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataSlowModeInterval(target) = value.SlowModeInterval;
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataAppliedTags(target) = value.AppliedTags?.ToArray();
        FluxerSocketAuditLogAccessors.SocketThreadCreateAuditLogDataFlags(target) = value.Flags?.ToFluxer();
        return target;
    }

    public static F.SocketThreadDeleteAuditLogData ToFluxer(this D.SocketThreadDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketThreadDeleteAuditLogData(default!, new FluxerFramework.API.AuditLogs.ThreadInfoAuditLogModel { IsArchived = false, IsLocked = false, ArchiveDuration = 0 });
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataThreadId(target) = value.ThreadId;
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataThreadName(target) = value.ThreadName;
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataThreadType(target) = value.ThreadType.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataIsArchived(target) = value.IsArchived;
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataAutoArchiveDuration(target) = value.AutoArchiveDuration.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataIsLocked(target) = value.IsLocked;
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataSlowModeInterval(target) = value.SlowModeInterval;
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataAppliedTags(target) = value.AppliedTags?.ToArray();
        FluxerSocketAuditLogAccessors.SocketThreadDeleteAuditLogDataFlags(target) = value.Flags?.ToFluxer();
        return target;
    }

    public static F.SocketThreadInfo ToFluxer(this D.SocketThreadInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketThreadInfo(new FluxerFramework.API.AuditLogs.ThreadInfoAuditLogModel { IsArchived = false, IsLocked = false, ArchiveDuration = 0 });
        FluxerSocketAuditLogAccessors.SocketThreadInfoName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketThreadInfoIsArchived(target) = value.IsArchived;
        FluxerSocketAuditLogAccessors.SocketThreadInfoAutoArchiveDuration(target) = value.AutoArchiveDuration?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketThreadInfoIsLocked(target) = value.IsLocked;
        FluxerSocketAuditLogAccessors.SocketThreadInfoSlowModeInterval(target) = value.SlowModeInterval;
        FluxerSocketAuditLogAccessors.SocketThreadInfoAppliedTags(target) = value.AppliedTags?.ToArray();
        FluxerSocketAuditLogAccessors.SocketThreadInfoFlags(target) = value.Flags?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketThreadInfoType(target) = value.Type.ToFluxer();
        return target;
    }

    public static F.SocketThreadUpdateAuditLogData ToFluxer(this D.SocketThreadUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketThreadUpdateAuditLogData(default!, default!, default!);
        FluxerSocketAuditLogAccessors.SocketThreadUpdateAuditLogDataThreadType(target) = value.ThreadType.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketThreadUpdateAuditLogDataBefore(target) = value.Before?.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketThreadUpdateAuditLogDataAfter(target) = value.After?.ToFluxer();
        return target;
    }

    public static F.SocketUnbanAuditLogData ToFluxer(this D.SocketUnbanAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketUnbanAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketUnbanAuditLogDataTarget(target) = MapUserCache(value.Target, mapping);
        return target;
    }

    public static F.SocketVoiceChannelStatusDeleteAuditLogData ToFluxer(this D.SocketVoiceChannelStatusDeleteAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketVoiceChannelStatusDeleteAuditLogData(default!);
        FluxerSocketAuditLogAccessors.SocketVoiceChannelStatusDeleteAuditLogDataChannelId(target) = value.ChannelId;
        return target;
    }

    public static F.SocketVoiceChannelStatusUpdatedAuditLogData ToFluxer(this D.SocketVoiceChannelStatusUpdatedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketVoiceChannelStatusUpdatedAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketVoiceChannelStatusUpdatedAuditLogDataStatus(target) = value.Status;
        FluxerSocketAuditLogAccessors.SocketVoiceChannelStatusUpdatedAuditLogDataChannelId(target) = value.ChannelId;
        return target;
    }

    public static F.SocketWebhookCreateAuditLogData ToFluxer(this D.SocketWebhookCreateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketWebhookCreateAuditLogData(default!, new FluxerFramework.API.AuditLogs.WebhookInfoAuditLogModel { Type = 0, ChannelId = 0UL });
        FluxerSocketAuditLogAccessors.SocketWebhookCreateAuditLogDataWebhookId(target) = value.WebhookId;
        FluxerSocketAuditLogAccessors.SocketWebhookCreateAuditLogDataType(target) = value.Type.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketWebhookCreateAuditLogDataName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketWebhookCreateAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketWebhookCreateAuditLogDataAvatar(target) = value.Avatar;
        return target;
    }

    public static F.SocketWebhookDeletedAuditLogData ToFluxer(this D.SocketWebhookDeletedAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketWebhookDeletedAuditLogData(default!, new FluxerFramework.API.AuditLogs.WebhookInfoAuditLogModel { Type = 0, ChannelId = 0UL });
        FluxerSocketAuditLogAccessors.SocketWebhookDeletedAuditLogDataWebhookId(target) = value.WebhookId;
        FluxerSocketAuditLogAccessors.SocketWebhookDeletedAuditLogDataChannelId(target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketWebhookDeletedAuditLogDataType(target) = value.Type.ToFluxer();
        FluxerSocketAuditLogAccessors.SocketWebhookDeletedAuditLogDataName(target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketWebhookDeletedAuditLogDataAvatar(target) = value.Avatar;
        return target;
    }

    public static F.SocketWebhookInfo ToFluxer(this D.SocketWebhookInfo value, FluxerSocketAuditLogMapping? mapping = null)
    {
        F.SocketWebhookInfo target = default;
        FluxerSocketAuditLogAccessors.SocketWebhookInfoName(ref target) = value.Name;
        FluxerSocketAuditLogAccessors.SocketWebhookInfoChannelId(ref target) = value.ChannelId;
        FluxerSocketAuditLogAccessors.SocketWebhookInfoAvatar(ref target) = value.Avatar;
        return target;
    }

    public static F.SocketWebhookUpdateAuditLogData ToFluxer(this D.SocketWebhookUpdateAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var target = FluxerSocketAuditLogAccessors.CreateSocketWebhookUpdateAuditLogData(default!, default!);
        FluxerSocketAuditLogAccessors.SocketWebhookUpdateAuditLogDataBefore(target) = value.Before.ToFluxer(mapping);
        FluxerSocketAuditLogAccessors.SocketWebhookUpdateAuditLogDataAfter(target) = value.After.ToFluxer(mapping);
        return target;
    }

    public static F.ISocketAuditLogData ToFluxer(this D.ISocketAuditLogData value, FluxerSocketAuditLogMapping? mapping = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            D.SocketAutoModBlockedMessageAuditLogData data when value.GetType() == typeof(D.SocketAutoModBlockedMessageAuditLogData) => data.ToFluxer(mapping),
            D.SocketAutoModFlaggedMessageAuditLogData data when value.GetType() == typeof(D.SocketAutoModFlaggedMessageAuditLogData) => data.ToFluxer(mapping),
            D.SocketAutoModRuleCreatedAuditLogData data when value.GetType() == typeof(D.SocketAutoModRuleCreatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketAutoModRuleDeletedAuditLogData data when value.GetType() == typeof(D.SocketAutoModRuleDeletedAuditLogData) => data.ToFluxer(mapping),
            D.AutoModRuleUpdatedAuditLogData data when value.GetType() == typeof(D.AutoModRuleUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketAutoModTimeoutUserAuditLogData data when value.GetType() == typeof(D.SocketAutoModTimeoutUserAuditLogData) => data.ToFluxer(mapping),
            D.SocketBanAuditLogData data when value.GetType() == typeof(D.SocketBanAuditLogData) => data.ToFluxer(mapping),
            D.SocketBotAddAuditLogData data when value.GetType() == typeof(D.SocketBotAddAuditLogData) => data.ToFluxer(mapping),
            D.SocketChannelCreateAuditLogData data when value.GetType() == typeof(D.SocketChannelCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketChannelDeleteAuditLogData data when value.GetType() == typeof(D.SocketChannelDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketChannelUpdateAuditLogData data when value.GetType() == typeof(D.SocketChannelUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketCommandPermissionUpdateAuditLogData data when value.GetType() == typeof(D.SocketCommandPermissionUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketEmoteCreateAuditLogData data when value.GetType() == typeof(D.SocketEmoteCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketEmoteDeleteAuditLogData data when value.GetType() == typeof(D.SocketEmoteDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketEmoteUpdateAuditLogData data when value.GetType() == typeof(D.SocketEmoteUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketGuildUpdateAuditLogData data when value.GetType() == typeof(D.SocketGuildUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketIntegrationCreatedAuditLogData data when value.GetType() == typeof(D.SocketIntegrationCreatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketIntegrationDeletedAuditLogData data when value.GetType() == typeof(D.SocketIntegrationDeletedAuditLogData) => data.ToFluxer(mapping),
            D.SocketIntegrationUpdatedAuditLogData data when value.GetType() == typeof(D.SocketIntegrationUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketInviteCreateAuditLogData data when value.GetType() == typeof(D.SocketInviteCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketInviteDeleteAuditLogData data when value.GetType() == typeof(D.SocketInviteDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketInviteUpdateAuditLogData data when value.GetType() == typeof(D.SocketInviteUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketKickAuditLogData data when value.GetType() == typeof(D.SocketKickAuditLogData) => data.ToFluxer(mapping),
            D.SocketMemberDisconnectAuditLogData data when value.GetType() == typeof(D.SocketMemberDisconnectAuditLogData) => data.ToFluxer(mapping),
            D.SocketMemberMoveAuditLogData data when value.GetType() == typeof(D.SocketMemberMoveAuditLogData) => data.ToFluxer(mapping),
            D.SocketMemberRoleAuditLogData data when value.GetType() == typeof(D.SocketMemberRoleAuditLogData) => data.ToFluxer(mapping),
            D.SocketMemberUpdateAuditLogData data when value.GetType() == typeof(D.SocketMemberUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketMessageBulkDeleteAuditLogData data when value.GetType() == typeof(D.SocketMessageBulkDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketMessageDeleteAuditLogData data when value.GetType() == typeof(D.SocketMessageDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketMessagePinAuditLogData data when value.GetType() == typeof(D.SocketMessagePinAuditLogData) => data.ToFluxer(mapping),
            D.SocketMessageUnpinAuditLogData data when value.GetType() == typeof(D.SocketMessageUnpinAuditLogData) => data.ToFluxer(mapping),
            D.SocketOnboardingPromptCreatedAuditLogData data when value.GetType() == typeof(D.SocketOnboardingPromptCreatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketOnboardingPromptUpdatedAuditLogData data when value.GetType() == typeof(D.SocketOnboardingPromptUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketOnboardingUpdatedAuditLogData data when value.GetType() == typeof(D.SocketOnboardingUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketOverwriteCreateAuditLogData data when value.GetType() == typeof(D.SocketOverwriteCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketOverwriteDeleteAuditLogData data when value.GetType() == typeof(D.SocketOverwriteDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketOverwriteUpdateAuditLogData data when value.GetType() == typeof(D.SocketOverwriteUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketPruneAuditLogData data when value.GetType() == typeof(D.SocketPruneAuditLogData) => data.ToFluxer(mapping),
            D.SocketRoleCreateAuditLogData data when value.GetType() == typeof(D.SocketRoleCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketRoleDeleteAuditLogData data when value.GetType() == typeof(D.SocketRoleDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketRoleUpdateAuditLogData data when value.GetType() == typeof(D.SocketRoleUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketScheduledEventCreateAuditLogData data when value.GetType() == typeof(D.SocketScheduledEventCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketScheduledEventDeleteAuditLogData data when value.GetType() == typeof(D.SocketScheduledEventDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketScheduledEventUpdateAuditLogData data when value.GetType() == typeof(D.SocketScheduledEventUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketStageInstanceCreateAuditLogData data when value.GetType() == typeof(D.SocketStageInstanceCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketStageInstanceDeleteAuditLogData data when value.GetType() == typeof(D.SocketStageInstanceDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketStageInstanceUpdatedAuditLogData data when value.GetType() == typeof(D.SocketStageInstanceUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketStickerCreatedAuditLogData data when value.GetType() == typeof(D.SocketStickerCreatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketStickerDeletedAuditLogData data when value.GetType() == typeof(D.SocketStickerDeletedAuditLogData) => data.ToFluxer(mapping),
            D.SocketStickerUpdatedAuditLogData data when value.GetType() == typeof(D.SocketStickerUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketThreadCreateAuditLogData data when value.GetType() == typeof(D.SocketThreadCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketThreadDeleteAuditLogData data when value.GetType() == typeof(D.SocketThreadDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketThreadUpdateAuditLogData data when value.GetType() == typeof(D.SocketThreadUpdateAuditLogData) => data.ToFluxer(mapping),
            D.SocketUnbanAuditLogData data when value.GetType() == typeof(D.SocketUnbanAuditLogData) => data.ToFluxer(mapping),
            D.SocketVoiceChannelStatusDeleteAuditLogData data when value.GetType() == typeof(D.SocketVoiceChannelStatusDeleteAuditLogData) => data.ToFluxer(mapping),
            D.SocketVoiceChannelStatusUpdatedAuditLogData data when value.GetType() == typeof(D.SocketVoiceChannelStatusUpdatedAuditLogData) => data.ToFluxer(mapping),
            D.SocketWebhookCreateAuditLogData data when value.GetType() == typeof(D.SocketWebhookCreateAuditLogData) => data.ToFluxer(mapping),
            D.SocketWebhookDeletedAuditLogData data when value.GetType() == typeof(D.SocketWebhookDeletedAuditLogData) => data.ToFluxer(mapping),
            D.SocketWebhookUpdateAuditLogData data when value.GetType() == typeof(D.SocketWebhookUpdateAuditLogData) => data.ToFluxer(mapping),
            _ => mapping?.CustomData is not null
                ? mapping.CustomData(value) ?? throw new FluxerMappingException("The custom Socket audit-data mapper returned null.")
                : throw new NotSupportedException($"An explicit mapper is required for Socket audit data {value.GetType().FullName}.")
        };
    }

    internal static bool IsStandardData(D.ISocketAuditLogData value) => value switch
    {
        D.SocketAutoModBlockedMessageAuditLogData when value.GetType() == typeof(D.SocketAutoModBlockedMessageAuditLogData) => true,
        D.SocketAutoModFlaggedMessageAuditLogData when value.GetType() == typeof(D.SocketAutoModFlaggedMessageAuditLogData) => true,
        D.SocketAutoModRuleCreatedAuditLogData when value.GetType() == typeof(D.SocketAutoModRuleCreatedAuditLogData) => true,
        D.SocketAutoModRuleDeletedAuditLogData when value.GetType() == typeof(D.SocketAutoModRuleDeletedAuditLogData) => true,
        D.AutoModRuleUpdatedAuditLogData when value.GetType() == typeof(D.AutoModRuleUpdatedAuditLogData) => true,
        D.SocketAutoModTimeoutUserAuditLogData when value.GetType() == typeof(D.SocketAutoModTimeoutUserAuditLogData) => true,
        D.SocketBanAuditLogData when value.GetType() == typeof(D.SocketBanAuditLogData) => true,
        D.SocketBotAddAuditLogData when value.GetType() == typeof(D.SocketBotAddAuditLogData) => true,
        D.SocketChannelCreateAuditLogData when value.GetType() == typeof(D.SocketChannelCreateAuditLogData) => true,
        D.SocketChannelDeleteAuditLogData when value.GetType() == typeof(D.SocketChannelDeleteAuditLogData) => true,
        D.SocketChannelUpdateAuditLogData when value.GetType() == typeof(D.SocketChannelUpdateAuditLogData) => true,
        D.SocketCommandPermissionUpdateAuditLogData when value.GetType() == typeof(D.SocketCommandPermissionUpdateAuditLogData) => true,
        D.SocketEmoteCreateAuditLogData when value.GetType() == typeof(D.SocketEmoteCreateAuditLogData) => true,
        D.SocketEmoteDeleteAuditLogData when value.GetType() == typeof(D.SocketEmoteDeleteAuditLogData) => true,
        D.SocketEmoteUpdateAuditLogData when value.GetType() == typeof(D.SocketEmoteUpdateAuditLogData) => true,
        D.SocketGuildUpdateAuditLogData when value.GetType() == typeof(D.SocketGuildUpdateAuditLogData) => true,
        D.SocketIntegrationCreatedAuditLogData when value.GetType() == typeof(D.SocketIntegrationCreatedAuditLogData) => true,
        D.SocketIntegrationDeletedAuditLogData when value.GetType() == typeof(D.SocketIntegrationDeletedAuditLogData) => true,
        D.SocketIntegrationUpdatedAuditLogData when value.GetType() == typeof(D.SocketIntegrationUpdatedAuditLogData) => true,
        D.SocketInviteCreateAuditLogData when value.GetType() == typeof(D.SocketInviteCreateAuditLogData) => true,
        D.SocketInviteDeleteAuditLogData when value.GetType() == typeof(D.SocketInviteDeleteAuditLogData) => true,
        D.SocketInviteUpdateAuditLogData when value.GetType() == typeof(D.SocketInviteUpdateAuditLogData) => true,
        D.SocketKickAuditLogData when value.GetType() == typeof(D.SocketKickAuditLogData) => true,
        D.SocketMemberDisconnectAuditLogData when value.GetType() == typeof(D.SocketMemberDisconnectAuditLogData) => true,
        D.SocketMemberMoveAuditLogData when value.GetType() == typeof(D.SocketMemberMoveAuditLogData) => true,
        D.SocketMemberRoleAuditLogData when value.GetType() == typeof(D.SocketMemberRoleAuditLogData) => true,
        D.SocketMemberUpdateAuditLogData when value.GetType() == typeof(D.SocketMemberUpdateAuditLogData) => true,
        D.SocketMessageBulkDeleteAuditLogData when value.GetType() == typeof(D.SocketMessageBulkDeleteAuditLogData) => true,
        D.SocketMessageDeleteAuditLogData when value.GetType() == typeof(D.SocketMessageDeleteAuditLogData) => true,
        D.SocketMessagePinAuditLogData when value.GetType() == typeof(D.SocketMessagePinAuditLogData) => true,
        D.SocketMessageUnpinAuditLogData when value.GetType() == typeof(D.SocketMessageUnpinAuditLogData) => true,
        D.SocketOnboardingPromptCreatedAuditLogData when value.GetType() == typeof(D.SocketOnboardingPromptCreatedAuditLogData) => true,
        D.SocketOnboardingPromptUpdatedAuditLogData when value.GetType() == typeof(D.SocketOnboardingPromptUpdatedAuditLogData) => true,
        D.SocketOnboardingUpdatedAuditLogData when value.GetType() == typeof(D.SocketOnboardingUpdatedAuditLogData) => true,
        D.SocketOverwriteCreateAuditLogData when value.GetType() == typeof(D.SocketOverwriteCreateAuditLogData) => true,
        D.SocketOverwriteDeleteAuditLogData when value.GetType() == typeof(D.SocketOverwriteDeleteAuditLogData) => true,
        D.SocketOverwriteUpdateAuditLogData when value.GetType() == typeof(D.SocketOverwriteUpdateAuditLogData) => true,
        D.SocketPruneAuditLogData when value.GetType() == typeof(D.SocketPruneAuditLogData) => true,
        D.SocketRoleCreateAuditLogData when value.GetType() == typeof(D.SocketRoleCreateAuditLogData) => true,
        D.SocketRoleDeleteAuditLogData when value.GetType() == typeof(D.SocketRoleDeleteAuditLogData) => true,
        D.SocketRoleUpdateAuditLogData when value.GetType() == typeof(D.SocketRoleUpdateAuditLogData) => true,
        D.SocketScheduledEventCreateAuditLogData when value.GetType() == typeof(D.SocketScheduledEventCreateAuditLogData) => true,
        D.SocketScheduledEventDeleteAuditLogData when value.GetType() == typeof(D.SocketScheduledEventDeleteAuditLogData) => true,
        D.SocketScheduledEventUpdateAuditLogData when value.GetType() == typeof(D.SocketScheduledEventUpdateAuditLogData) => true,
        D.SocketStageInstanceCreateAuditLogData when value.GetType() == typeof(D.SocketStageInstanceCreateAuditLogData) => true,
        D.SocketStageInstanceDeleteAuditLogData when value.GetType() == typeof(D.SocketStageInstanceDeleteAuditLogData) => true,
        D.SocketStageInstanceUpdatedAuditLogData when value.GetType() == typeof(D.SocketStageInstanceUpdatedAuditLogData) => true,
        D.SocketStickerCreatedAuditLogData when value.GetType() == typeof(D.SocketStickerCreatedAuditLogData) => true,
        D.SocketStickerDeletedAuditLogData when value.GetType() == typeof(D.SocketStickerDeletedAuditLogData) => true,
        D.SocketStickerUpdatedAuditLogData when value.GetType() == typeof(D.SocketStickerUpdatedAuditLogData) => true,
        D.SocketThreadCreateAuditLogData when value.GetType() == typeof(D.SocketThreadCreateAuditLogData) => true,
        D.SocketThreadDeleteAuditLogData when value.GetType() == typeof(D.SocketThreadDeleteAuditLogData) => true,
        D.SocketThreadUpdateAuditLogData when value.GetType() == typeof(D.SocketThreadUpdateAuditLogData) => true,
        D.SocketUnbanAuditLogData when value.GetType() == typeof(D.SocketUnbanAuditLogData) => true,
        D.SocketVoiceChannelStatusDeleteAuditLogData when value.GetType() == typeof(D.SocketVoiceChannelStatusDeleteAuditLogData) => true,
        D.SocketVoiceChannelStatusUpdatedAuditLogData when value.GetType() == typeof(D.SocketVoiceChannelStatusUpdatedAuditLogData) => true,
        D.SocketWebhookCreateAuditLogData when value.GetType() == typeof(D.SocketWebhookCreateAuditLogData) => true,
        D.SocketWebhookDeletedAuditLogData when value.GetType() == typeof(D.SocketWebhookDeletedAuditLogData) => true,
        D.SocketWebhookUpdateAuditLogData when value.GetType() == typeof(D.SocketWebhookUpdateAuditLogData) => true,
        _ => false
    };

    private static FluxerFramework.Cacheable<F.SocketUser, FluxerFramework.Rest.RestUser, FluxerFramework.IUser, ulong> MapUserCache(
        Discord.Cacheable<D.SocketUser, Discord.Rest.RestUser, Discord.IUser, ulong> value,
        FluxerSocketAuditLogMapping? mapping)
    {
        if (mapping?.UserId is null || mapping.DownloadUser is null)
            throw new NotSupportedException("Socket audit user caches require explicit target ID and target download mappings.");
        ulong id = mapping.UserId(value.Id);
        var cached = Map(value.Value, mapping.CachedUser);
        if (cached is not null && cached.Id != id)
            throw new FluxerMappingException("The mapped cached user ID does not match the target cache ID.");
        var download = mapping.DownloadUser;
        // Capture only target state: never call or retain the original wrapper's downloader.
        return new(cached!, id, value.HasValue, async () =>
        {
            var target = await download(id).ConfigureAwait(false);
            return target is not null && target.Id == id ? target
                : throw new FluxerMappingException("The downloaded user is null or does not match the target cache ID.");
        });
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
}

