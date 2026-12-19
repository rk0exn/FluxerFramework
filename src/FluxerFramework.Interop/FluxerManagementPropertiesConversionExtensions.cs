namespace FluxerFramework.Interop;

/// <summary>Copies detached management properties. Live object references require a caller-provided mapper.</summary>
public static class FluxerManagementPropertiesConversionExtensions
{
    public static FluxerFramework.RoleProperties ToFluxer(this Discord.RoleProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Name = value.Name.ToFluxer(static name => name),
            Permissions = value.Permissions.ToFluxer(),
            Position = value.Position.ToFluxer(static position => position),
            Color = value.Color.ToFluxer(),
            Colors = value.Colors.ToFluxer(static colors => colors.ToFluxer()),
            Hoist = value.Hoist.ToFluxer(static hoist => hoist),
            Emoji = value.Emoji.ToFluxer(static emoji => emoji?.ToFluxer()!),
            Mentionable = value.Mentionable.ToFluxer(static mentionable => mentionable),
            Icon = value.Icon.ToFluxer(static icon => icon?.ToFluxer())
        };
    }

    public static FluxerFramework.RoleTags ToFluxer(this Discord.RoleTags value)
    {
        ConversionGuard.Exact(value);
        return new(value.BotId, value.IntegrationId, value.IsPremiumSubscriberRole, value.SubscriptionListingId,
            value.IsAvailableForPurchase, value.IsGuildConnection);
    }

    public static FluxerFramework.StickerProperties ToFluxer(this Discord.StickerProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Name = value.Name.ToFluxer(static name => name),
            Description = value.Description.ToFluxer(static description => description),
            Tags = value.Tags.ToFluxer(static tags => (IEnumerable<string>)tags?.ToArray()!)
        };
    }

    public static FluxerFramework.EmoteProperties ToFluxer(this Discord.EmoteProperties value, Func<Discord.IRole, FluxerFramework.IRole>? mapRole = null)
    {
        ConversionGuard.Exact(value);
        return new() { Name = value.Name.ToFluxer(static name => name), Roles = MapRoles(value.Roles, mapRole) };
    }

    public static FluxerFramework.ApplicationEmoteProperties ToFluxer(this Discord.ApplicationEmoteProperties value)
    {
        ConversionGuard.Exact(value);
        return new() { Name = value.Name };
    }

    public static FluxerFramework.AddGuildUserProperties ToFluxer(this Discord.AddGuildUserProperties value, Func<Discord.IRole, FluxerFramework.IRole>? mapRole = null)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Nickname = value.Nickname.ToFluxer(static name => name),
            Mute = value.Mute.ToFluxer(static mute => mute),
            Deaf = value.Deaf.ToFluxer(static deaf => deaf),
            Roles = MapRoles(value.Roles, mapRole),
            RoleIds = value.RoleIds.ToFluxer(static ids => (IEnumerable<ulong>)ids?.ToArray()!)
        };
    }

    public static FluxerFramework.GuildUserProperties ToFluxer(this Discord.GuildUserProperties value,
        Func<Discord.IRole, FluxerFramework.IRole>? mapRole = null, Func<Discord.IVoiceChannel, FluxerFramework.IVoiceChannel>? mapChannel = null)
    {
        if (value is Discord.SelfGuildUserProperties self)
            return self.ToFluxer(mapRole, mapChannel);

        ConversionGuard.Exact(value);
        var target = new FluxerFramework.GuildUserProperties();
        CopyGuildUserProperties(value, target, mapRole, mapChannel);
        return target;
    }

    public static FluxerFramework.SelfGuildUserProperties ToFluxer(this Discord.SelfGuildUserProperties value,
        Func<Discord.IRole, FluxerFramework.IRole>? mapRole = null, Func<Discord.IVoiceChannel, FluxerFramework.IVoiceChannel>? mapChannel = null)
    {
        ConversionGuard.Exact(value);
        var target = new FluxerFramework.SelfGuildUserProperties { Bio = value.Bio.ToFluxer(static bio => bio) };
        CopyGuildUserProperties(value, target, mapRole, mapChannel);
        (target.Avatar, target.Banner) = CopyImagePair(value.Avatar, value.Banner);
        return target;
    }

    public static FluxerFramework.SelfUserProperties ToFluxer(this Discord.SelfUserProperties value)
    {
        ConversionGuard.Exact(value);
        var target = new FluxerFramework.SelfUserProperties { Username = value.Username.ToFluxer(static name => name) };
        (target.Avatar, target.Banner) = CopyImagePair(value.Avatar, value.Banner);
        return target;
    }

    public static FluxerFramework.WebhookProperties ToFluxer(this Discord.WebhookProperties value, Func<Discord.ITextChannel, FluxerFramework.ITextChannel>? mapChannel = null)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Name = value.Name.ToFluxer(static name => name),
            Channel = value.Channel.ToFluxer(channel => MapReference(channel, mapChannel)),
            ChannelId = value.ChannelId.ToFluxer(static id => id),
            Image = value.Image.ToFluxer(static image => image?.ToFluxer())
        };
    }

    public static FluxerFramework.GuildIncidentsData ToFluxer(this Discord.GuildIncidentsData value)
    {
        ConversionGuard.Exact(value);
        return new() { InvitesDisabledUntil = value.InvitesDisabledUntil, DmsDisabledUntil = value.DmsDisabledUntil };
    }

    public static FluxerFramework.GuildIncidentsDataProperties ToFluxer(this Discord.GuildIncidentsDataProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            InvitesDisabledUntil = value.InvitesDisabledUntil.ToFluxer(static time => time),
            DmsDisabledUntil = value.DmsDisabledUntil.ToFluxer(static time => time)
        };
    }

    public static FluxerFramework.BulkBanResult ToFluxer(this Discord.BulkBanResult value)
        => new(value.BannedUsers?.ToArray()!, value.FailedUsers?.ToArray()!);

    public static FluxerFramework.RecurrenceRuleByNWeekday ToFluxer(this Discord.RecurrenceRuleByNWeekday value)
        => new(value.Week, value.Day.ToFluxer());

    public static FluxerFramework.GuildScheduledEventRecurrenceRule ToFluxer(this Discord.GuildScheduledEventRecurrenceRule value)
        => new(value.StartsAt, value.EndsAt, value.Frequency.ToFluxer(), value.Interval,
            value.ByWeekday?.Select(static day => day.ToFluxer()).ToArray()!,
            value.ByNWeekday?.Select(static day => day.ToFluxer()).ToArray()!,
            value.ByMonth?.Select(static month => month.ToFluxer()).ToArray()!,
            value.ByMonthDay?.ToArray()!, value.ByYearDay?.ToArray()!, value.Count);

    public static FluxerFramework.GuildScheduledEventRecurrenceRuleProperties ToFluxer(this Discord.GuildScheduledEventRecurrenceRuleProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            StartsAt = value.StartsAt,
            Frequency = value.Frequency.ToFluxer(),
            Interval = value.Interval,
            ByWeekday = value.ByWeekday?.Select(static day => day.ToFluxer()).ToHashSet()!,
            ByNWeekday = value.ByNWeekday?.Select(static day => day.ToFluxer()).ToList()!,
            ByMonth = value.ByMonth?.Select(static month => month.ToFluxer()).ToHashSet()!,
            ByMonthDay = value.ByMonthDay?.ToHashSet()!
        };
    }

    public static FluxerFramework.GuildScheduledEventsProperties ToFluxer(this Discord.GuildScheduledEventsProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            ChannelId = value.ChannelId.ToFluxer(static id => id),
            Location = value.Location.ToFluxer(static location => location),
            Name = value.Name.ToFluxer(static name => name),
            PrivacyLevel = value.PrivacyLevel.ToFluxer(static level => level.ToFluxer()),
            StartTime = value.StartTime.ToFluxer(static time => time),
            EndTime = value.EndTime.ToFluxer(static time => time),
            Description = value.Description.ToFluxer(static description => description),
            Type = value.Type.ToFluxer(static type => type.ToFluxer()),
            Status = value.Status.ToFluxer(static status => status.ToFluxer()),
            RecurrenceRule = value.RecurrenceRule.ToFluxer(static rule => rule?.ToFluxer()!),
            CoverImage = value.CoverImage.ToFluxer(static image => image?.ToFluxer())
        };
    }

    private static void CopyGuildUserProperties(Discord.GuildUserProperties value, FluxerFramework.GuildUserProperties target,
        Func<Discord.IRole, FluxerFramework.IRole>? mapRole, Func<Discord.IVoiceChannel, FluxerFramework.IVoiceChannel>? mapChannel)
    {
        target.Mute = value.Mute.ToFluxer(static mute => mute);
        target.Deaf = value.Deaf.ToFluxer(static deaf => deaf);
        target.Nickname = value.Nickname.ToFluxer(static name => name);
        target.Roles = MapRoles(value.Roles, mapRole);
        target.RoleIds = value.RoleIds.ToFluxer(static ids => (IEnumerable<ulong>)ids?.ToArray()!);
        target.Channel = value.Channel.ToFluxer(channel => MapReference(channel, mapChannel));
        target.ChannelId = value.ChannelId.ToFluxer(static id => id);
        target.TimedOutUntil = value.TimedOutUntil.ToFluxer(static time => time);
        target.Flags = value.Flags.ToFluxer(static flags => flags.ToFluxer());
    }

    private static FluxerFramework.Optional<IEnumerable<FluxerFramework.IRole>> MapRoles(Discord.Optional<IEnumerable<Discord.IRole>> roles,
        Func<Discord.IRole, FluxerFramework.IRole>? mapRole)
        => roles.ToFluxer(items => (IEnumerable<FluxerFramework.IRole>)items?.Select(role => MapReference(role, mapRole)).ToArray()!);

    internal static TTarget MapReference<TSource, TTarget>(TSource value, Func<TSource, TTarget>? map)
        where TSource : class where TTarget : class
    {
        if (value is null)
            return null!;
        if (map is null)
            throw new NotSupportedException($"An explicit mapper is required for live {typeof(TSource).Name} references.");
        return map(value) ?? throw new InvalidOperationException("The resource mapper returned null for a specified reference.");
    }

    internal static (FluxerFramework.Optional<FluxerFramework.Image?> First, FluxerFramework.Optional<FluxerFramework.Image?> Second) CopyImagePair(
        Discord.Optional<Discord.Image?> first, Discord.Optional<Discord.Image?> second)
    {
        var convertedFirst = first.ToFluxer(static image => image?.ToFluxer());
        try
        {
            return (convertedFirst, second.ToFluxer(static image => image?.ToFluxer()));
        }
        catch
        {
            if (convertedFirst.IsSpecified)
                convertedFirst.Value?.Dispose();
            throw;
        }
    }
}
