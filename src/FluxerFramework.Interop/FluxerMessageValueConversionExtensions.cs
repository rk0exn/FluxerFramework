using System.Collections.Immutable;

namespace FluxerFramework.Interop;

/// <summary>Copies detached message data without resolving its resource IDs.</summary>
public static class FluxerMessageValueConversionExtensions
{
    public static FluxerFramework.Embed ToFluxer(this Discord.Embed value)
    {
        ConversionGuard.Exact(value);
        return new(value.Type.ToFluxer(), value.Title, value.Description, value.Url, value.Timestamp,
            value.Color?.ToFluxer(), value.Image?.ToFluxer(), value.Video?.ToFluxer(), value.Author?.ToFluxer(),
            value.Footer?.ToFluxer(), value.Provider?.ToFluxer(), value.Thumbnail?.ToFluxer(),
            value.Fields.IsDefault ? default : value.Fields.Select(static field => field.ToFluxer()).ToImmutableArray());
    }

    public static FluxerFramework.IEmbed ToFluxer(this Discord.IEmbed value) => value switch
    {
        Discord.Embed embed => embed.ToFluxer(),
        null => throw new ArgumentNullException(nameof(value)),
        _ => throw new NotSupportedException($"Unsupported Discord embed: {value.GetType().FullName}.")
    };

    public static FluxerFramework.EmbedAuthor ToFluxer(this Discord.EmbedAuthor value)
        => new(value.Name, value.Url, value.IconUrl, value.ProxyIconUrl);

    public static FluxerFramework.EmbedFooter ToFluxer(this Discord.EmbedFooter value)
        => new(value.Text, value.IconUrl, value.ProxyUrl);

    public static FluxerFramework.EmbedField ToFluxer(this Discord.EmbedField value)
        => new(value.Name, value.Value, value.Inline);

    public static FluxerFramework.EmbedImage ToFluxer(this Discord.EmbedImage value)
        => new(value.Url, value.ProxyUrl, value.Height, value.Width);

    public static FluxerFramework.EmbedThumbnail ToFluxer(this Discord.EmbedThumbnail value)
        => new(value.Url, value.ProxyUrl, value.Height, value.Width);

    public static FluxerFramework.EmbedVideo ToFluxer(this Discord.EmbedVideo value)
        => new(value.Url, value.Height, value.Width);

    public static FluxerFramework.EmbedProvider ToFluxer(this Discord.EmbedProvider value)
        => new(value.Name, value.Url);

    /// <summary>Copies a reference, preserving whether its channel ID was specified.</summary>
    public static FluxerFramework.MessageReference ToFluxer(this Discord.MessageReference value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.ToFluxer(FluxerSourceValueAccessors.ChannelId(value).IsSpecified);
    }

    /// <summary>Copies a reference with explicit channel ID presence, including a specified zero.</summary>
    public static FluxerFramework.MessageReference ToFluxer(this Discord.MessageReference value, bool channelIdSpecified)
    {
        ConversionGuard.Exact(value);
        if (!channelIdSpecified && value.ChannelId != 0)
            throw new ArgumentException("A nonzero channel ID is specified.", nameof(channelIdSpecified));

        return new()
        {
            MessageId = value.MessageId.ToFluxer(static id => id),
            InternalChannelId = channelIdSpecified ? new FluxerFramework.Optional<ulong>(value.ChannelId) : default,
            GuildId = value.GuildId.ToFluxer(static id => id),
            FailIfNotExists = value.FailIfNotExists.ToFluxer(static fail => fail),
            ReferenceType = value.ReferenceType.ToFluxer(static type => type.ToFluxer())
        };
    }

    public static FluxerFramework.MessageActivity ToFluxer(this Discord.MessageActivity value)
    {
        ConversionGuard.Exact(value);
        return new() { Type = value.Type.ToFluxer(), PartyId = value.PartyId };
    }

    public static FluxerFramework.MessageApplication ToFluxer(this Discord.MessageApplication value)
    {
        ConversionGuard.Exact(value);
        return new() { Id = value.Id, Name = value.Name, Description = value.Description, CoverImage = value.CoverImage, Icon = value.Icon };
    }

    public static FluxerFramework.MessageCallData ToFluxer(this Discord.MessageCallData value)
        => new(value.Participants?.ToArray()!, value.EndedTimestamp);

    public static FluxerFramework.MessageRoleSubscriptionData ToFluxer(this Discord.MessageRoleSubscriptionData value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.TierName, value.MonthsSubscribed, value.IsRenewal);
    }

    public static FluxerFramework.ReactionMetadata ToFluxer(this Discord.ReactionMetadata value)
        => new()
        {
            ReactionCount = value.ReactionCount, IsMe = value.IsMe, BurstCount = value.BurstCount, NormalCount = value.NormalCount,
            BurstColors = value.BurstColors?.Select(static color => color.ToFluxer()).ToArray()!
        };

    public static FluxerFramework.Poll ToFluxer(this Discord.Poll value)
        => new(value.Question.ToFluxer(), value.Answers?.Select(static answer => answer.ToFluxer()).ToArray()!,
            value.ExpiresAt, value.AllowMultiselect, value.LayoutType.ToFluxer(), value.Results?.ToFluxer());

    public static FluxerFramework.PollAnswer ToFluxer(this Discord.PollAnswer value)
        => new(value.AnswerId, value.PollMedia.ToFluxer());

    public static FluxerFramework.PollMedia ToFluxer(this Discord.PollMedia value)
        => new(value.Text, value.Emoji?.ToFluxer()!);

    public static FluxerFramework.PollResults ToFluxer(this Discord.PollResults value)
        => new(value.IsFinalized, value.AnswerCounts?.Select(static counts => counts.ToFluxer()).ToArray()!);

    public static FluxerFramework.PollAnswerCounts ToFluxer(this Discord.PollAnswerCounts value)
        => new(value.AnswerId, value.Count, value.MeVoted);
}
