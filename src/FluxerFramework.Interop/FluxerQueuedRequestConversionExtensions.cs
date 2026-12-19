using System.Runtime.CompilerServices;
using D = Discord.Net.Queue;
using F = FluxerFramework.Net.Queue;

namespace FluxerFramework.Interop;

/// <summary>Rebinds each request component. The caller must remove the source request from its original queue.</summary>
public sealed class FluxerQueuedRequestMapping
{
    public Func<Discord.Net.Rest.IRestClient, FluxerFramework.Net.Rest.IRestClient>? RestClient { get; init; }
    public Func<Discord.Net.WebSockets.IWebSocketClient, FluxerFramework.Net.WebSockets.IWebSocketClient>? WebSocketClient { get; init; }
    public Func<string, string>? Endpoint { get; init; }
    public Func<string, string>? Json { get; init; }
    public Func<ReadOnlyMemory<byte>, byte[]>? WebSocketData { get; init; }
    /// <summary>Maps opaque/private file values by key. Return a FluxerMultipartValue for a target file upload.</summary>
    public Func<string, object, object>? MultipartValue { get; init; }
    /// <summary>Explicitly transfers completion responsibility; the original request must never be enqueued again.</summary>
    public bool TransferCompletion { get; init; }
}

/// <summary>Copies request metadata and payloads, using explicit transport/payload mappings and completion transfer.</summary>
public static class FluxerQueuedRequestConversionExtensions
{
    public static F.RestRequest ToFluxer(this D.RestRequest value, FluxerQueuedRequestMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(value);
        Check(mapping);
        if (value is D.JsonRestRequest json) return json.ToFluxer(mapping);
        if (value is D.MultipartRestRequest multipart) return multipart.ToFluxer(mapping);
        ConversionGuard.Exact(value);
        var target = new F.RestRequest(Rest(value, mapping), value.Method, Endpoint(value, mapping), Options(value.Options));
        RestTimeout(target) = value.TimeoutAt;
        RestPromise(target) = value.Promise;
        return target;
    }

    public static F.JsonRestRequest ToFluxer(this D.JsonRestRequest value, FluxerQueuedRequestMapping mapping)
    {
        ConversionGuard.Exact(value);
        Check(mapping);
        var json = mapping.Json is null ? throw Missing("JSON payload") : mapping.Json(value.Json);
        var target = new F.JsonRestRequest(Rest(value, mapping), value.Method, Endpoint(value, mapping), json, Options(value.Options));
        RestTimeout(target) = value.TimeoutAt;
        RestPromise(target) = value.Promise;
        return target;
    }

    public static F.MultipartRestRequest ToFluxer(this D.MultipartRestRequest value, FluxerQueuedRequestMapping mapping)
    {
        ConversionGuard.Exact(value);
        Check(mapping);
        var values = value.MultipartParams?.ToDictionary(static pair => pair.Key, pair => Multipart(pair.Key, pair.Value, mapping));
        var target = new F.MultipartRestRequest(Rest(value, mapping), value.Method, Endpoint(value, mapping), values!, Options(value.Options));
        RestTimeout(target) = value.TimeoutAt;
        RestPromise(target) = value.Promise;
        return target;
    }

    public static F.WebSocketRequest ToFluxer(this D.WebSocketRequest value, FluxerQueuedRequestMapping mapping)
    {
        ConversionGuard.Exact(value);
        Check(mapping);
        var client = mapping.WebSocketClient?.Invoke(value.Client) ?? throw Missing("WebSocket transport");
        var data = mapping.WebSocketData is null ? throw Missing("WebSocket payload") : mapping.WebSocketData(value.Data);
        if (data is null) throw new FluxerMappingException("The WebSocket payload mapper returned null.");
        var target = new F.WebSocketRequest(client, (byte[])data.Clone(), value.IsText, value.IgnoreLimit, Options(value.Options))
        { CancelToken = value.CancelToken };
        SocketTimeout(target) = value.TimeoutAt;
        SocketPromise(target) = value.Promise;
        return target;
    }

    public static FluxerFramework.Net.IRequest ToFluxer(this Discord.Net.IRequest value, FluxerQueuedRequestMapping mapping)
        => value switch
        {
            D.RestRequest rest => rest.ToFluxer(mapping),
            D.WebSocketRequest socket => socket.ToFluxer(mapping),
            null => throw new ArgumentNullException(nameof(value)),
            _ => throw new NotSupportedException("Custom executable requests require their own implementation.")
        };

    private static object Multipart(string key, object value, FluxerQueuedRequestMapping mapping)
    {
        var mapped = mapping.MultipartValue is not null ? mapping.MultipartValue(key, value) : value;
        return mapped switch
        {
            null => null!,
            string text => text,
            byte[] bytes => (byte[])bytes.Clone(),
            Stream stream => stream,
            FluxerMultipartValue file => new FluxerFramework.Net.Rest.MultipartFile(file.Stream, file.Filename, file.ContentType),
            _ => throw Missing("opaque multipart value")
        };
    }
    private static FluxerFramework.RequestOptions Options(Discord.RequestOptions source)
    {
        var target = source.ToFluxer();
        foreach (var header in SourceHeaders(source))
            target.RequestHeaders.Add(header.Key, header.Value?.ToArray()!);
        // Rate-limit bucket identities and state belong to the destination queue.
        return target;
    }
    private static FluxerFramework.Net.Rest.IRestClient Rest(D.RestRequest value, FluxerQueuedRequestMapping mapping)
        => mapping.RestClient?.Invoke(value.Client) ?? throw Missing("REST transport");
    private static string Endpoint(D.RestRequest value, FluxerQueuedRequestMapping mapping)
        => mapping.Endpoint?.Invoke(value.Endpoint) ?? throw Missing("destination endpoint");
    private static FluxerMappingException Missing(string part) => new($"An explicit {part} mapping is required.");
    private static void Check(FluxerQueuedRequestMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        if (!mapping.TransferCompletion)
            throw new ArgumentException("Completion ownership must be explicitly transferred after removing the original request from its queue.", nameof(mapping));
    }
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<RequestHeaders>k__BackingField")]
    private static extern ref IDictionary<string, IEnumerable<string>> SourceHeaders(Discord.RequestOptions value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TimeoutAt>k__BackingField")]
    private static extern ref DateTimeOffset? RestTimeout(F.RestRequest value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Promise>k__BackingField")]
    private static extern ref TaskCompletionSource<Stream> RestPromise(F.RestRequest value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<TimeoutAt>k__BackingField")]
    private static extern ref DateTimeOffset? SocketTimeout(F.WebSocketRequest value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Promise>k__BackingField")]
    private static extern ref TaskCompletionSource<Stream> SocketPromise(F.WebSocketRequest value);
}
