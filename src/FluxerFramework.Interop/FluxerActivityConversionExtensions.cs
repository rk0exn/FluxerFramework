namespace FluxerFramework.Interop;

/// <summary>
/// Copies supported activity values. Conversion does not imply that an instance
/// supports publishing the corresponding activity.
/// </summary>
public static class FluxerActivityConversionExtensions
{
    public static FluxerFramework.IActivity ToFluxer(this Discord.IActivity value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            Discord.CustomStatusGame status => status.ToFluxer(),
            Discord.StreamingGame stream => stream.ToFluxer(),
            Discord.RichGame rich => rich.ToFluxer(),
            Discord.SpotifyGame spotify => spotify.ToFluxer(),
            Discord.Game game => game.ToFluxer(),
            _ => throw new NotSupportedException($"Unsupported Discord activity: {value.GetType().FullName}.")
        };
    }

    public static FluxerFramework.Game ToFluxer(this Discord.Game value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value is Discord.CustomStatusGame status) return status.ToFluxer();
        if (value is Discord.StreamingGame stream) return stream.ToFluxer();
        if (value is Discord.RichGame rich) return rich.ToFluxer();
        if (value is Discord.SpotifyGame spotify) return spotify.ToFluxer();
        ConversionGuard.Exact(value);
        return new FluxerFramework.Game(value.Name, value.Type.ToFluxer(), value.Flags.ToFluxer(), value.Details);
    }

    public static FluxerFramework.StreamingGame ToFluxer(this Discord.StreamingGame value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.StreamingGame(value.Name, value.Url)
        {
            Type = value.Type.ToFluxer(), Flags = value.Flags.ToFluxer(), Details = value.Details
        };
    }

    public static FluxerFramework.CustomStatusGame ToFluxer(this Discord.CustomStatusGame value)
        => value.ToFluxer(static emote => emote.ToFluxer());

    /// <summary>Copies a custom status using an explicit mapper for its emote.</summary>
    public static FluxerFramework.CustomStatusGame ToFluxer(this Discord.CustomStatusGame value,
        Func<Discord.IEmote, FluxerFramework.IEmote> mapEmote)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapEmote);
        return new FluxerFramework.CustomStatusGame(value.State)
        {
            Name = value.Name, Type = value.Type.ToFluxer(), Flags = value.Flags.ToFluxer(),
            Details = value.Details, Emote = value.Emote is null ? null :
                mapEmote(value.Emote) ?? throw new FluxerMappingException("The custom-status emote mapper returned null."),
            CreatedAt = value.CreatedAt
        };
    }

    public static FluxerFramework.RichGame ToFluxer(this Discord.RichGame value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.RichGame
        {
            Name = value.Name, Type = value.Type.ToFluxer(), Flags = value.Flags.ToFluxer(), Details = value.Details,
            State = value.State, ApplicationId = value.ApplicationId,
            SmallAsset = value.SmallAsset?.ToFluxer(value.ApplicationId),
            LargeAsset = value.LargeAsset?.ToFluxer(value.ApplicationId),
            Party = value.Party?.ToFluxer(), Secrets = value.Secrets?.ToFluxer(), Timestamps = value.Timestamps?.ToFluxer()
        };
    }

    public static FluxerFramework.SpotifyGame ToFluxer(this Discord.SpotifyGame value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.SpotifyGame
        {
            Name = value.Name, Type = value.Type.ToFluxer(), Flags = value.Flags.ToFluxer(), Details = value.Details,
            Artists = value.Artists?.ToArray(), AlbumTitle = value.AlbumTitle, TrackTitle = value.TrackTitle,
            StartedAt = value.StartedAt, EndsAt = value.EndsAt, Duration = value.Duration, TrackId = value.TrackId,
            SessionId = value.SessionId, AlbumArtUrl = value.AlbumArtUrl, TrackUrl = value.TrackUrl
        };
    }

    /// <summary>
    /// Copies the asset, including its application ID stored by Discord.Net.Core.
    /// </summary>
    public static FluxerFramework.GameAsset ToFluxer(this Discord.GameAsset value)
    {
        ConversionGuard.Exact(value);
        return value.ToFluxer(FluxerSourceValueAccessors.ApplicationId(value));
    }

    /// <summary>
    /// Copies an asset using the explicitly supplied application ID. This does not map
    /// an application or its images between Discord and Fluxer.
    /// </summary>
    public static FluxerFramework.GameAsset ToFluxer(this Discord.GameAsset value, ulong? applicationId)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.GameAsset { ApplicationId = applicationId, ImageId = value.ImageId, Text = value.Text };
    }

    public static FluxerFramework.GameTimestamps ToFluxer(this Discord.GameTimestamps value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.GameTimestamps(value.Start, value.End);
    }

    public static FluxerFramework.GameParty ToFluxer(this Discord.GameParty value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.GameParty { Id = value.Id, Members = value.Members, Capacity = value.Capacity };
    }

    public static FluxerFramework.GameSecrets ToFluxer(this Discord.GameSecrets value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.GameSecrets(value.Match, value.Join, value.Spectate);
    }
}
