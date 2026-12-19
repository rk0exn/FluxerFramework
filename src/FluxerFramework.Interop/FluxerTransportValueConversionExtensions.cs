namespace FluxerFramework.Interop;

/// <summary>Copies public transport settings and observations.</summary>
public static class FluxerTransportValueConversionExtensions
{
    public static FluxerFramework.DiscordConfig ToFluxer(this Discord.DiscordConfig value)
        => value.ToFluxer(null);

    /// <summary>Copies a configuration, mapping client providers and endpoints explicitly when needed.</summary>
    public static FluxerFramework.DiscordConfig ToFluxer(this Discord.DiscordConfig value, FluxerClientConfigMapping? mapping)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value is Discord.WebSocket.DiscordSocketConfig socket)
            return socket.ToFluxer(mapping);
        if (value is Discord.Rest.DiscordRestConfig rest)
            return rest.ToFluxer(mapping);
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.DiscordConfig();
        CopyConfig(value, result);
        return result;
    }

    internal static void CopyConfig(Discord.DiscordConfig source, FluxerFramework.DiscordConfig target)
    {
        target.DefaultRetryMode = source.DefaultRetryMode.ToFluxer();
        target.DefaultRatelimitCallback = FluxerRequestOptionsConversionExtensions.ConvertCallback(source.DefaultRatelimitCallback);
        target.LogLevel = source.LogLevel.ToFluxer();
        target.UseSystemClock = source.UseSystemClock;
        target.UseInteractionSnowflakeDate = source.UseInteractionSnowflakeDate;
        target.ResponseInternalTimeCheck = source.ResponseInternalTimeCheck;
        target.FormatUsersInBidirectionalUnicode = source.FormatUsersInBidirectionalUnicode;
    }

    public static FluxerFramework.DiscordError ToFluxer(this Discord.DiscordError value)
        => new(value.Code, value.Message);

    public static FluxerFramework.DiscordJsonError ToFluxer(this Discord.DiscordJsonError value)
    {
        if (value.Path is null && value.Errors is null)
            return default;
        return new(value.Path, value.Errors?.Select(static error => error.ToFluxer()).ToArray()!);
    }

    /// <summary>Copies the observation. A Discord bucket hash describes the original Discord service.</summary>
    public static FluxerFramework.Net.BucketId ToFluxer(this Discord.Net.BucketId value)
    {
        ConversionGuard.Exact(value);
        var parameters = value.MajorParameters.ToDictionary(static entry => entry.Key, static entry => entry.Value);
        var endpointBucket = FluxerFramework.Net.BucketId.Create(value.HttpMethod, value.Endpoint ?? "/", parameters);
        return value.IsHashBucket ? FluxerFramework.Net.BucketId.Create(value.BucketHash, endpointBucket) : endpointBucket;
    }

    /// <summary>Copies a seekable response stream, preserving its current read position.</summary>
    public static FluxerFramework.Net.Rest.RestResponse ToFluxer(this Discord.Net.Rest.RestResponse value)
        => value.ToFluxer(CopyResponseStream);

    /// <summary>The stream factory returns an independent stream owned by the consumer of the converted response.</summary>
    public static FluxerFramework.Net.Rest.RestResponse ToFluxer(this Discord.Net.Rest.RestResponse value, Func<Stream, Stream> createStream)
    {
        var headers = value.Headers is null ? null! : new Dictionary<string, string>(value.Headers, value.Headers.Comparer);
        return new(value.StatusCode, headers, FluxerMessagePropertiesConversionExtensions.CreateOwnedStream(value.Stream, createStream)!);
    }

    private static Stream CopyResponseStream(Stream source)
    {
        if (!source.CanSeek)
            throw new NotSupportedException("Supply a stream factory to convert a non-seekable response.");
        long position = source.Position;
        var target = FluxerMessagePropertiesConversionExtensions.CopySeekableStream(source);
        try
        {
            target.Position = position;
            return target;
        }
        catch
        {
            target.Dispose();
            throw;
        }
    }
}
