namespace FluxerFramework.Interop;

/// <summary>Converts public request settings and bridges rate-limit callbacks.</summary>
public static class FluxerRequestOptionsConversionExtensions
{
    /// <summary>
    /// Copies public request settings. Internal Discord request state such as
    /// bucket IDs and private headers is not transferable between clients.
    /// </summary>
    public static FluxerFramework.RequestOptions ToFluxer(this Discord.RequestOptions value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.RequestOptions
        {
            Timeout = value.Timeout,
            CancelToken = value.CancelToken,
            RetryMode = value.RetryMode?.ToFluxer(),
            HeaderOnly = value.HeaderOnly,
            AuditLogReason = value.AuditLogReason,
            UseSystemClock = value.UseSystemClock,
            RatelimitCallback = ConvertCallback(value.RatelimitCallback)
        };
    }

    /// <summary>Wraps a Discord rate-limit observation without changing its values.</summary>
    public static FluxerFramework.IRateLimitInfo ToFluxer(this Discord.IRateLimitInfo value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value is Discord.Net.RateLimitInfo standard) return standard.ToFluxer();
        return new FluxerRateLimitInfo(value);
    }

    /// <summary>Copies the observed values exactly without parsing headers again or recalculating clock lag.</summary>
    public static FluxerFramework.Net.RateLimitInfo ToFluxer(this Discord.Net.RateLimitInfo value)
        => new(value.IsGlobal, value.Limit, value.Remaining, value.RetryAfter, value.Reset,
            value.ResetAfter, value.Bucket, value.Lag, value.Endpoint);

    internal static Func<FluxerFramework.IRateLimitInfo, Task> ConvertCallback(Func<Discord.IRateLimitInfo, Task>? callback)
        => callback is null ? null! : info => callback(info is null ? null! : new DiscordRateLimitInfo(info));

    private sealed class FluxerRateLimitInfo(Discord.IRateLimitInfo source) : FluxerFramework.IRateLimitInfo
    {
        public bool IsGlobal => source.IsGlobal;
        public int? Limit => source.Limit;
        public int? Remaining => source.Remaining;
        public int? RetryAfter => source.RetryAfter;
        public DateTimeOffset? Reset => source.Reset;
        public TimeSpan? ResetAfter => source.ResetAfter;
        public string Bucket => source.Bucket;
        public TimeSpan? Lag => source.Lag;
        public string Endpoint => source.Endpoint;
    }

    private sealed class DiscordRateLimitInfo(FluxerFramework.IRateLimitInfo source) : Discord.IRateLimitInfo
    {
        public bool IsGlobal => source.IsGlobal;
        public int? Limit => source.Limit;
        public int? Remaining => source.Remaining;
        public int? RetryAfter => source.RetryAfter;
        public DateTimeOffset? Reset => source.Reset;
        public TimeSpan? ResetAfter => source.ResetAfter;
        public string Bucket => source.Bucket;
        public TimeSpan? Lag => source.Lag;
        public string Endpoint => source.Endpoint;
    }
}
