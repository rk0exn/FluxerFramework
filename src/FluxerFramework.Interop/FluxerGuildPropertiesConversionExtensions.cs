using System.Globalization;
using static FluxerFramework.Interop.FluxerManagementPropertiesConversionExtensions;

namespace FluxerFramework.Interop;

/// <summary>Copies detached guild settings. Referenced entities need explicit mappers.</summary>
public static class FluxerGuildPropertiesConversionExtensions
{
    public static FluxerFramework.GuildProperties ToFluxer(this Discord.GuildProperties value,
        Func<Discord.IVoiceRegion, FluxerFramework.IVoiceRegion>? mapRegion = null,
        Func<Discord.IVoiceChannel, FluxerFramework.IVoiceChannel>? mapAfkChannel = null,
        Func<Discord.ITextChannel, FluxerFramework.ITextChannel>? mapSystemChannel = null,
        Func<Discord.IUser, FluxerFramework.IUser>? mapOwner = null)
    {
        ConversionGuard.Exact(value);
        var target = new FluxerFramework.GuildProperties
        {
            Name = value.Name.ToFluxer(static name => name),
            Region = value.Region.ToFluxer(region => MapReference(region, mapRegion)),
            RegionId = value.RegionId.ToFluxer(static id => id),
            VerificationLevel = value.VerificationLevel.ToFluxer(static level => level.ToFluxer()),
            DefaultMessageNotifications = value.DefaultMessageNotifications.ToFluxer(static mode => mode.ToFluxer()),
            AfkTimeout = value.AfkTimeout.ToFluxer(static timeout => timeout),
            AfkChannel = value.AfkChannel.ToFluxer(channel => MapReference(channel, mapAfkChannel)),
            AfkChannelId = value.AfkChannelId.ToFluxer(static id => id),
            SystemChannel = value.SystemChannel.ToFluxer(channel => MapReference(channel, mapSystemChannel)),
            SystemChannelId = value.SystemChannelId.ToFluxer(static id => id),
            Owner = value.Owner.ToFluxer(owner => MapReference(owner, mapOwner)),
            OwnerId = value.OwnerId.ToFluxer(static id => id),
            ExplicitContentFilter = value.ExplicitContentFilter.ToFluxer(static filter => filter.ToFluxer()),
            SystemChannelFlags = value.SystemChannelFlags.ToFluxer(static flags => flags.ToFluxer()),
            PreferredLocale = value.PreferredLocale.ToFluxer(static locale => locale),
            PreferredCulture = value.PreferredCulture.ToFluxer(static culture => (CultureInfo)culture?.Clone()!),
            IsBoostProgressBarEnabled = value.IsBoostProgressBarEnabled.ToFluxer(static enabled => enabled),
            Features = value.Features.ToFluxer(static features => features.ToFluxer()),
            SafetyAlertsChannelId = value.SafetyAlertsChannelId.ToFluxer(static id => id)
        };

        var splash = value.Splash.ToFluxer(static image => image?.ToFluxer());
        try
        {
            (target.Icon, target.Banner) = CopyImagePair(value.Icon, value.Banner);
            target.Splash = splash;
            return target;
        }
        catch
        {
            if (splash.IsSpecified) splash.Value?.Dispose();
            throw;
        }
    }

    public static FluxerFramework.GuildWidgetProperties ToFluxer(this Discord.GuildWidgetProperties value,
        Func<Discord.IChannel, FluxerFramework.IChannel>? mapChannel = null)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Enabled = value.Enabled.ToFluxer(static enabled => enabled),
            Channel = value.Channel.ToFluxer(channel => MapReference(channel, mapChannel)),
            ChannelId = value.ChannelId.ToFluxer(static id => id)
        };
    }

    public static FluxerFramework.GuildFeatures ToFluxer(this Discord.GuildFeatures value)
    {
        ConversionGuard.Exact(value);
        return new(value.Value.ToFluxer(), value.Experimental.ToArray());
    }

    public static FluxerFramework.GuildInventorySettings ToFluxer(this Discord.GuildInventorySettings value)
        => new(value.IsEmojiPackCollectible);

    public static FluxerFramework.GuildOnboardingProperties ToFluxer(this Discord.GuildOnboardingProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Prompts = value.Prompts.ToFluxer(static prompts => prompts?.Select(static prompt => prompt?.ToFluxer()!).ToArray()!),
            ChannelIds = value.ChannelIds.ToFluxer(static ids => ids?.ToArray()!),
            IsEnabled = value.IsEnabled.ToFluxer(static enabled => enabled),
            Mode = value.Mode.ToFluxer(static mode => mode.ToFluxer())
        };
    }

    public static FluxerFramework.GuildOnboardingPromptProperties ToFluxer(this Discord.GuildOnboardingPromptProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Id = value.Id,
            Options = value.Options?.Select(static option => option?.ToFluxer()!).ToArray()!,
            Title = value.Title,
            IsSingleSelect = value.IsSingleSelect,
            IsRequired = value.IsRequired,
            IsInOnboarding = value.IsInOnboarding,
            Type = value.Type.ToFluxer()
        };
    }

    public static FluxerFramework.GuildOnboardingPromptOptionProperties ToFluxer(this Discord.GuildOnboardingPromptOptionProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Id = value.Id,
            ChannelIds = value.ChannelIds?.ToArray()!,
            RoleIds = value.RoleIds?.ToArray()!,
            Emoji = value.Emoji.ToFluxer(static emoji => emoji?.ToFluxer()!),
            Title = value.Title,
            Description = value.Description
        };
    }

    public static FluxerFramework.AutoModRuleProperties ToFluxer(this Discord.AutoModRuleProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Name = value.Name.ToFluxer(static name => name),
            EventType = value.EventType.ToFluxer(static type => type.ToFluxer()),
            TriggerType = value.TriggerType.ToFluxer(static type => type.ToFluxer()),
            KeywordFilter = value.KeywordFilter.ToFluxer(static filter => filter?.ToArray()!),
            RegexPatterns = value.RegexPatterns.ToFluxer(static patterns => patterns?.ToArray()!),
            AllowList = value.AllowList.ToFluxer(static list => list?.ToArray()!),
            MentionLimit = value.MentionLimit.ToFluxer(static limit => limit),
            Presets = value.Presets.ToFluxer(static presets => presets?.Select(static preset => preset.ToFluxer()).ToArray()!),
            Actions = value.Actions.ToFluxer(static actions => actions?.Select(static action => action?.ToFluxer()!).ToArray()!),
            Enabled = value.Enabled.ToFluxer(static enabled => enabled),
            ExemptRoles = value.ExemptRoles.ToFluxer(static ids => ids?.ToArray()!),
            ExemptChannels = value.ExemptChannels.ToFluxer(static ids => ids?.ToArray()!),
            MentionRaidProtectionEnabled = value.MentionRaidProtectionEnabled.ToFluxer(static enabled => enabled)
        };
    }

    public static FluxerFramework.AutoModRuleActionProperties ToFluxer(this Discord.AutoModRuleActionProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Type = value.Type.ToFluxer(),
            ChannelId = value.ChannelId,
            TimeoutDuration = value.TimeoutDuration,
            CustomMessage = value.CustomMessage.ToFluxer(static message => message)
        };
    }

    public static FluxerFramework.AutoModRuleAction ToFluxer(this Discord.AutoModRuleAction value)
    {
        ConversionGuard.Exact(value);
        var target = new FluxerFramework.AutoModRuleAction(value.Type.ToFluxer(), value.ChannelId, null, null)
        {
            CustomMessage = value.CustomMessage.ToFluxer(static message => message)
        };
        AutoModDuration(target) = value.TimeoutDuration;
        return target;
    }

    [System.Runtime.CompilerServices.UnsafeAccessor(System.Runtime.CompilerServices.UnsafeAccessorKind.Field, Name = "<TimeoutDuration>k__BackingField")]
    private static extern ref TimeSpan? AutoModDuration(FluxerFramework.AutoModRuleAction value);

    public static FluxerFramework.PartialGuild ToFluxer(this Discord.PartialGuild value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Id = value.Id,
            Name = value.Name,
            Description = value.Description,
            SplashId = value.SplashId,
            BannerId = value.BannerId,
            Features = value.Features?.ToFluxer()!,
            IconId = value.IconId,
            VerificationLevel = value.VerificationLevel?.ToFluxer(),
            VanityURLCode = value.VanityURLCode,
            PremiumSubscriptionCount = value.PremiumSubscriptionCount,
            NsfwLevel = value.NsfwLevel?.ToFluxer(),
            WelcomeScreen = value.WelcomeScreen?.ToFluxer()!,
            ApproximateMemberCount = value.ApproximateMemberCount,
            ApproximatePresenceCount = value.ApproximatePresenceCount
        };
    }

    public static FluxerFramework.WelcomeScreen ToFluxer(this Discord.WelcomeScreen value)
    {
        ConversionGuard.Exact(value);
        return new(value.Description, value.Channels.Select(static channel => channel?.ToFluxer()!).ToArray());
    }

    public static FluxerFramework.WelcomeScreenChannel ToFluxer(this Discord.WelcomeScreenChannel value)
    {
        ConversionGuard.Exact(value);
        var emoji = value.Emoji?.ToFluxer();
        return new(value.Id, value.Description, emoji?.Name!, (emoji as FluxerFramework.Emote)?.Id);
    }

    public static FluxerFramework.WelcomeScreenChannelProperties ToFluxer(this Discord.WelcomeScreenChannelProperties value)
    {
        ConversionGuard.Exact(value);
        return new() { Id = value.Id, Description = value.Description, Emoji = value.Emoji?.ToFluxer()! };
    }
}
