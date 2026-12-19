namespace FluxerFramework.Interop;

/// <summary>
/// Copies channel modification values. IDs and permission bits are copied verbatim
/// and must be mapped by the application when they refer to another service.
/// </summary>
public static class FluxerChannelPropertiesConversionExtensions
{
    public static FluxerFramework.GuildChannelProperties ToFluxer(this Discord.GuildChannelProperties value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            Discord.ForumChannelProperties forum => forum.ToFluxer(),
            Discord.VoiceChannelProperties voice => voice.ToFluxer(),
            Discord.ThreadChannelProperties thread => thread.ToFluxer(),
            Discord.TextChannelProperties text => text.ToFluxer(),
            _ => CopyExactGuild(value)
        };
    }

    public static FluxerFramework.TextChannelProperties ToFluxer(this Discord.TextChannelProperties value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            Discord.ForumChannelProperties forum => forum.ToFluxer(),
            Discord.VoiceChannelProperties voice => voice.ToFluxer(),
            Discord.ThreadChannelProperties thread => thread.ToFluxer(),
            _ => CopyExactText(value)
        };
    }

    public static FluxerFramework.VoiceChannelProperties ToFluxer(this Discord.VoiceChannelProperties value)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.VoiceChannelProperties
        {
            Bitrate = Copy(value.Bitrate),
            UserLimit = Copy(value.UserLimit),
            RTCRegion = Copy(value.RTCRegion),
            VideoQualityMode = value.VideoQualityMode.ToFluxer(static mode => mode.ToFluxer())
        };
        // The derived class hides Topic with a read-only property; preserve the
        // independently mutable base-class state through an explicit base cast.
        CopyText(value, result);
        return result;
    }

    public static FluxerFramework.ThreadChannelProperties ToFluxer(this Discord.ThreadChannelProperties value)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.ThreadChannelProperties
        {
            AppliedTags = value.AppliedTags.ToFluxer<IEnumerable<ulong>, IEnumerable<ulong>>(static tags => tags?.ToArray()!),
            Locked = Copy(value.Locked),
            Archived = Copy(value.Archived)
        };
        CopyText(value, result);
        return result;
    }

    public static FluxerFramework.ForumChannelProperties ToFluxer(this Discord.ForumChannelProperties value)
        => value.ToFluxer(static tag => tag.ToFluxer(), static emoji => emoji.ToFluxer());

    /// <summary>Copies forum settings with explicit mappers for external tag and emote implementations.</summary>
    public static FluxerFramework.ForumChannelProperties ToFluxer(this Discord.ForumChannelProperties value,
        Func<Discord.IForumTag, FluxerFramework.IForumTag> mapTag, Func<Discord.IEmote, FluxerFramework.IEmote> mapEmote)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapTag);
        ArgumentNullException.ThrowIfNull(mapEmote);
        var result = new FluxerFramework.ForumChannelProperties
        {
            ThreadCreationInterval = Copy(value.ThreadCreationInterval),
            Tags = value.Tags.ToFluxer<IEnumerable<Discord.IForumTag>, IEnumerable<FluxerFramework.IForumTag>>(
                tags => tags?.Select(tag => tag is null ? null! : mapTag(tag) ??
                    throw new FluxerMappingException("The forum tag mapper returned null.")).ToArray()!),
            DefaultReactionEmoji = value.DefaultReactionEmoji.ToFluxer(emoji => emoji is null ? null! : mapEmote(emoji) ??
                throw new FluxerMappingException("The forum emote mapper returned null.")),
            DefaultSortOrder = value.DefaultSortOrder.ToFluxer(static order => order.ToFluxer()),
            DefaultLayout = value.DefaultLayout.ToFluxer(static layout => layout.ToFluxer())
        };
        // ForumChannelProperties hides SlowModeInterval; copy base state separately.
        CopyText(value, result);
        return result;
    }

    public static FluxerFramework.AudioChannelProperties ToFluxer(this Discord.AudioChannelProperties value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.AudioChannelProperties { SelfMute = Copy(value.SelfMute), SelfDeaf = Copy(value.SelfDeaf) };
    }

    public static FluxerFramework.StageInstanceProperties ToFluxer(this Discord.StageInstanceProperties value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.StageInstanceProperties
        {
            Topic = Copy(value.Topic),
            PrivacyLevel = value.PrivacyLevel.ToFluxer(static level => level.ToFluxer())
        };
    }

    private static FluxerFramework.GuildChannelProperties CopyExactGuild(Discord.GuildChannelProperties value)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.GuildChannelProperties();
        CopyGuild(value, result);
        return result;
    }

    private static FluxerFramework.TextChannelProperties CopyExactText(Discord.TextChannelProperties value)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.TextChannelProperties();
        CopyText(value, result);
        return result;
    }

    private static void CopyGuild(Discord.GuildChannelProperties source, FluxerFramework.GuildChannelProperties target)
    {
        target.Name = Copy(source.Name);
        target.Position = Copy(source.Position);
        target.CategoryId = Copy(source.CategoryId);
        target.Flags = source.Flags.ToFluxer(static flags => flags.ToFluxer());
        target.PermissionOverwrites = source.PermissionOverwrites.ToFluxer<IEnumerable<Discord.Overwrite>, IEnumerable<FluxerFramework.Overwrite>>(
            static overwrites => overwrites?.Select(static overwrite => overwrite.ToFluxer()).ToArray()!);
    }

    private static void CopyText(Discord.TextChannelProperties source, FluxerFramework.TextChannelProperties target)
    {
        CopyGuild(source, target);
        target.Topic = Copy(source.Topic);
        target.IsNsfw = Copy(source.IsNsfw);
        target.SlowModeInterval = Copy(source.SlowModeInterval);
        target.AutoArchiveDuration = source.AutoArchiveDuration.ToFluxer(static duration => duration.ToFluxer());
        target.DefaultSlowModeInterval = Copy(source.DefaultSlowModeInterval);
        target.ChannelType = source.ChannelType.ToFluxer(static type => type.ToFluxer());
    }

    private static FluxerFramework.Optional<T> Copy<T>(Discord.Optional<T> value)
        => value.IsSpecified ? new FluxerFramework.Optional<T>(value.Value) : default;
}
