using System.Linq;

namespace FluxerFramework.Interop;

/// <summary>
/// Converts supported Discord.Net data values into separate FluxerFramework values.
/// IDs are copied verbatim; this does not map Discord resources to Fluxer resources.
/// Live clients and entities require an application-specific mapping.
/// </summary>
public static class DiscordConversionExtensions
{
    public static FluxerFramework.Color ToFluxer(this Discord.Color value) => new(value.RawValue);

    public static FluxerFramework.Emoji ToFluxer(this Discord.Emoji value)
    {
        ConversionGuard.Exact(value);
        return new(value.Name);
    }

    public static FluxerFramework.Emote ToFluxer(this Discord.Emote value)
    {
        if (value is Discord.GuildEmote guildEmote)
            return guildEmote.ToFluxer();
        ConversionGuard.Exact(value);
        if (value.User is not null)
            throw new NotSupportedException("An emote with an attached Discord user cannot be converted without a user mapping.");
        return new(value.Id, value.Name, value.Animated);
    }

    public static FluxerFramework.Emote ToFluxer(this Discord.Emote value, Func<Discord.IUser, FluxerFramework.IUser> mapUser)
    {
        ArgumentNullException.ThrowIfNull(mapUser);
        if (value is Discord.GuildEmote guildEmote)
            return guildEmote.ToFluxer();
        ConversionGuard.Exact(value);
        return new(value.Id, value.Name, value.Animated,
            FluxerManagementPropertiesConversionExtensions.MapReference(value.User, mapUser));
    }

    public static FluxerFramework.GuildEmote ToFluxer(this Discord.GuildEmote value)
    {
        ConversionGuard.Exact(value);
        // The pinned GuildEmote constructor never attaches an Emote.User.
        if (value.User is not null)
            throw new NotSupportedException("A guild emote with additional attached-user state cannot be copied.");
        return new(value.Id, value.Name, value.Animated, value.IsManaged, value.RequireColons,
            value.RoleIds?.ToArray()!, value.CreatorId, value.IsAvailable);
    }

    public static FluxerFramework.IEmote ToFluxer(this Discord.IEmote value) => value switch
    {
        Discord.Emoji emoji => emoji.ToFluxer(),
        Discord.Emote emote => emote.ToFluxer(),
        null => throw new ArgumentNullException(nameof(value)),
        _ => throw new NotSupportedException($"Unsupported Discord emote type: {value.GetType().FullName}.")
    };

    public static FluxerFramework.IEmote ToFluxer(this Discord.IEmote value, Func<Discord.IUser, FluxerFramework.IUser> mapUser)
    {
        ArgumentNullException.ThrowIfNull(mapUser);
        return value switch
        {
            Discord.Emoji emoji => emoji.ToFluxer(),
            Discord.Emote emote => emote.ToFluxer(mapUser),
            null => throw new ArgumentNullException(nameof(value)),
            _ => throw new NotSupportedException($"Unsupported Discord emote type: {value.GetType().FullName}.")
        };
    }

    public static FluxerFramework.EmbedAuthorBuilder ToFluxer(this Discord.EmbedAuthorBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { Name = value.Name, IconUrl = value.IconUrl, Url = value.Url };
    }

    public static FluxerFramework.EmbedFooterBuilder ToFluxer(this Discord.EmbedFooterBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { Text = value.Text, IconUrl = value.IconUrl };
    }

    public static FluxerFramework.EmbedFieldBuilder ToFluxer(this Discord.EmbedFieldBuilder value)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.EmbedFieldBuilder { IsInline = value.IsInline };
        // A builder can be incomplete; assigning null to these validating setters would throw.
        if (value.Name is not null) result.Name = value.Name;
        if (value.Value is not null) result.Value = value.Value;
        return result;
    }

    public static FluxerFramework.EmbedBuilder ToFluxer(this Discord.EmbedBuilder value)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.EmbedBuilder
        {
            Title = value.Title,
            Description = value.Description,
            Url = value.Url,
            Timestamp = value.Timestamp,
            Color = value.Color?.ToFluxer(),
            Author = value.Author?.ToFluxer(),
            Footer = value.Footer?.ToFluxer()
        };
        // The public source list may contain nulls or exceed the validating setter's limit.
        result.Fields.AddRange(value.Fields.Select(static field => field?.ToFluxer()!));
        // The URL getters cannot distinguish an absent image from a present image
        // whose URL is null. Preserve the underlying nullable values directly.
        FluxerSourceValueAccessors.TargetImage(result) = FluxerSourceValueAccessors.SourceImage(value)?.ToFluxer();
        FluxerSourceValueAccessors.TargetThumbnail(result) = FluxerSourceValueAccessors.SourceThumbnail(value)?.ToFluxer();
        return result;
    }

    public static FluxerFramework.AllowedMentions ToFluxer(this Discord.AllowedMentions value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            AllowedTypes = value.AllowedTypes is { } types ? (FluxerFramework.AllowedMentionTypes)(int)types : null,
            RoleIds = value.RoleIds is null ? null! : [.. value.RoleIds],
            UserIds = value.UserIds is null ? null! : [.. value.UserIds],
            MentionRepliedUser = value.MentionRepliedUser
        };
    }
}
