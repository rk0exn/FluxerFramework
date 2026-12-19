using System.Collections;
using System.Runtime.ExceptionServices;

namespace FluxerFramework.Interop;

/// <summary>Translates exception details and retains the original exception as InnerException.</summary>
public static class FluxerExceptionConversionExtensions
{
    /// <summary>Snapshots the public request metadata without reusing the original request implementation.</summary>
    public static FluxerFramework.Net.IRequest ToFluxer(this Discord.Net.IRequest value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new RequestSnapshot(value.TimeoutAt, value.Options?.ToFluxer()!);
    }

    public static FluxerFramework.Net.HttpException ToFluxer(this Discord.Net.HttpException value)
    {
#pragma warning disable CS0618 // Keep the upstream compatibility exception subtype.
        if (value is Discord.Net.ApplicationCommandException command)
            return command.ToFluxer();
#pragma warning restore CS0618
        ConversionGuard.Exact(value);
        return CopyDetails(value, CopyHttpDetails(value, value));
    }

#pragma warning disable CS0618 // Required for conversion of the pinned upstream public type.
    public static FluxerFramework.Net.ApplicationCommandException ToFluxer(this Discord.Net.ApplicationCommandException value)
    {
        ConversionGuard.Exact(value);
        return CopyDetails(value, new FluxerFramework.Net.ApplicationCommandException(CopyHttpDetails(value, null), value));
    }
#pragma warning restore CS0618

    public static FluxerFramework.Net.RateLimitedException ToFluxer(this Discord.Net.RateLimitedException value)
    {
        ConversionGuard.Exact(value);
        return CopyDetails(value, new FluxerFramework.Net.RateLimitedException(value.Request?.ToFluxer()!, value));
    }

    public static FluxerFramework.Net.WebSocketClosedException ToFluxer(this Discord.Net.WebSocketClosedException value)
    {
        ConversionGuard.Exact(value);
        return CopyDetails(value, new FluxerFramework.Net.WebSocketClosedException(value.CloseCode, value.Reason, value));
    }

    private static FluxerFramework.Net.HttpException CopyHttpDetails(Discord.Net.HttpException value, Exception? original)
        => new(value.HttpCode, value.Request?.ToFluxer()!, value.DiscordCode?.ToFluxer(), value.Reason,
            value.Errors?.Select(static error => error.ToFluxer()).ToArray()!, null, original!);

    internal static T CopyDetails<T>(Exception source, T target) where T : Exception
    {
        target.Source = source.Source;
        target.HelpLink = source.HelpLink;
        foreach (DictionaryEntry entry in source.Data)
            target.Data.Add(entry.Key, entry.Value);
        if (source.StackTrace is { Length: > 0 } stackTrace)
            ExceptionDispatchInfo.SetRemoteStackTrace(target, stackTrace);
        return target;
    }

    private sealed class RequestSnapshot(DateTimeOffset? timeoutAt, FluxerFramework.RequestOptions options) : FluxerFramework.Net.IRequest
    {
        public DateTimeOffset? TimeoutAt { get; } = timeoutAt;
        public FluxerFramework.RequestOptions Options { get; } = options;
    }
}
