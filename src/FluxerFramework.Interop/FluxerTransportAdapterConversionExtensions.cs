using System.Net.Http;
using System.Runtime.CompilerServices;
using DR = Discord.Net.Rest;
using DW = Discord.Net.WebSockets;
using DU = Discord.Net.Udp;
using FR = FluxerFramework.Net.Rest;
using FW = FluxerFramework.Net.WebSockets;
using FU = FluxerFramework.Net.Udp;

namespace FluxerFramework.Interop;

/// <summary>Describes a file passed to a custom legacy multipart transport.</summary>
public sealed record FluxerMultipartValue(Stream Stream, string Filename, string? ContentType);

/// <summary>Adapts generic transport contracts only after explicit selection of the original transport.</summary>
public static class FluxerTransportAdapterConversionExtensions
{
    public static FR.IRestClient ToFluxer(this DR.IRestClient value, bool useOriginalTransport, bool leaveOpen = true,
        Func<object, object>? mapMultipartValue = null)
    {
        Check(value, useOriginalTransport);
        // Reuse the actual configured HttpClient, not Discord's private multipart DTOs.
        // The target encoder preserves file names and does not dispose upload streams.
        if (value.GetType().FullName == "Discord.Net.Rest.DefaultRestClient" &&
            value.GetType().Assembly == typeof(Discord.Rest.DiscordRestClient).Assembly)
        {
            ObjectDisposedException.ThrowIf(DefaultRestAccessors.Disposed(value), value);
            return new FR.DefaultRestClient(DefaultRestAccessors.Client(value), DefaultRestAccessors.BaseUrl(value),
                DefaultRestAccessors.Token(value), leaveOpen ? null! : value.Dispose);
        }
        return new RestAdapter(value, leaveOpen, mapMultipartValue);
    }

    public static FR.RestClientProvider ToFluxer(this DR.RestClientProvider value, bool useOriginalTransport,
        Func<object, object>? mapMultipartValue = null)
    {
        Check(value, useOriginalTransport);
        return endpoint => (value(endpoint) ?? throw new FluxerMappingException("The original REST provider returned null."))
            .ToFluxer(true, leaveOpen: false, mapMultipartValue);
    }

    public static FW.IWebSocketClient ToFluxer(this DW.IWebSocketClient value, bool useOriginalTransport, bool leaveOpen = true)
    {
        Check(value, useOriginalTransport);
        return new WebSocketAdapter(value, leaveOpen);
    }

    public static FW.WebSocketProvider ToFluxer(this DW.WebSocketProvider value, bool useOriginalTransport)
    {
        Check(value, useOriginalTransport);
        return () => (value() ?? throw new FluxerMappingException("The original WebSocket provider returned null."))
            .ToFluxer(true, leaveOpen: false);
    }

    public static FU.IUdpSocket ToFluxer(this DU.IUdpSocket value, bool useOriginalTransport, bool leaveOpen = true)
    {
        Check(value, useOriginalTransport);
        return new UdpAdapter(value, leaveOpen);
    }

    public static FU.UdpSocketProvider ToFluxer(this DU.UdpSocketProvider value, bool useOriginalTransport)
    {
        Check(value, useOriginalTransport);
        return () => (value() ?? throw new FluxerMappingException("The original UDP provider returned null."))
            .ToFluxer(true, leaveOpen: false);
    }

    private static void Check(object? value, bool useOriginalTransport)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!useOriginalTransport)
            throw new ArgumentException("A transport adapter requires explicit useOriginalTransport: true.", nameof(useOriginalTransport));
    }

    private static Exception Error(Exception value) => value switch
    {
        Discord.Net.WebSocketClosedException error when value.GetType() == typeof(Discord.Net.WebSocketClosedException) => error.ToFluxer(),
        Discord.Net.RateLimitedException error when value.GetType() == typeof(Discord.Net.RateLimitedException) => error.ToFluxer(),
        Discord.Net.HttpException error when value.GetType() == typeof(Discord.Net.HttpException) => error.ToFluxer(),
        _ => value
    };

    private static async Task Forward(Func<Task> operation)
    {
        try { await operation().ConfigureAwait(false); }
        catch (Exception exception)
        {
            var mapped = Error(exception);
            if (ReferenceEquals(mapped, exception)) throw;
            throw mapped;
        }
    }

    private static async Task<T> Forward<T>(Func<Task<T>> operation)
    {
        try { return await operation().ConfigureAwait(false); }
        catch (Exception exception)
        {
            var mapped = Error(exception);
            if (ReferenceEquals(mapped, exception)) throw;
            throw mapped;
        }
    }

    private sealed class RestAdapter(DR.IRestClient source, bool leaveOpen, Func<object, object>? multipartMapper) : FR.IRestClient
    {
        private int _disposed;
        private DR.IRestClient Source
        {
            get { ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this); return source; }
        }
        public void SetHeader(string key, string value) => Source.SetHeader(key, value);
        public void SetCancelToken(CancellationToken token) => Source.SetCancelToken(token);
        public async Task<FR.RestResponse> SendAsync(string method, string endpoint, CancellationToken token,
            bool headerOnly = false, string? reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>>? requestHeaders = null)
            => Transfer(await Forward(() => Source.SendAsync(method, endpoint, token, headerOnly, reason, requestHeaders)).ConfigureAwait(false));
        public async Task<FR.RestResponse> SendAsync(string method, string endpoint, string json, CancellationToken token,
            bool headerOnly = false, string? reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>>? requestHeaders = null)
            => Transfer(await Forward(() => Source.SendAsync(method, endpoint, json, token, headerOnly, reason, requestHeaders)).ConfigureAwait(false));
        public async Task<FR.RestResponse> SendAsync(string method, string endpoint, IReadOnlyDictionary<string, object> multipart,
            CancellationToken token, bool headerOnly = false, string? reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>>? requestHeaders = null)
        {
            var client = Source;
            var values = multipart?.ToDictionary(static item => item.Key, item => MapMultipart(item.Value));
            return Transfer(await Forward(() => client.SendAsync(method, endpoint, values!, token, headerOnly, reason, requestHeaders)).ConfigureAwait(false));
        }
        private object MapMultipart(object value) => value switch
        {
            string text => text,
            byte[] bytes => (byte[])bytes.Clone(),
            Stream stream => new BorrowedReadStream(stream),
            FR.MultipartFile file => MapCustom(new FluxerMultipartValue(new BorrowedReadStream(file.Stream), file.Filename, file.ContentType)),
            _ => MapCustom(value)
        };
        private object MapCustom(object value) => multipartMapper is null
            ? throw new NotSupportedException("The custom legacy transport requires a multipart value mapper for this value.")
            : multipartMapper(value) ?? throw new FluxerMappingException("The multipart value mapper returned null.");
        private static FR.RestResponse Transfer(DR.RestResponse response)
        {
            try
            {
                return new(response.StatusCode, response.Headers is null ? null! : new(response.Headers, response.Headers.Comparer), response.Stream);
            }
            catch { response.Stream?.Dispose(); throw; }
        }
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0 && !leaveOpen) source.Dispose();
        }
    }

    private sealed class WebSocketAdapter : FW.IWebSocketClient
    {
        private readonly DW.IWebSocketClient _source;
        private readonly bool _leaveOpen;
        private int _disposed;
        public event Func<byte[], int, int, Task>? BinaryMessage;
        public event Func<string, Task>? TextMessage;
        public event Func<Exception, Task>? Closed;
        public WebSocketAdapter(DW.IWebSocketClient source, bool leaveOpen)
        {
            _source = source; _leaveOpen = leaveOpen;
            source.BinaryMessage += Binary; source.TextMessage += Text; source.Closed += Close;
        }
        private DW.IWebSocketClient Source
        {
            get { ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this); return _source; }
        }
        private async Task Binary(byte[] bytes, int offset, int count)
        {
            if (Volatile.Read(ref _disposed) != 0) return;
            if (BinaryMessage is { } handlers)
                foreach (Func<byte[], int, int, Task> handler in handlers.GetInvocationList())
                    await handler(bytes, offset, count).ConfigureAwait(false);
        }
        private async Task Text(string text)
        {
            if (Volatile.Read(ref _disposed) != 0) return;
            if (TextMessage is { } handlers)
                foreach (Func<string, Task> handler in handlers.GetInvocationList()) await handler(text).ConfigureAwait(false);
        }
        private async Task Close(Exception exception)
        {
            if (Volatile.Read(ref _disposed) != 0) return;
            exception = Error(exception);
            if (Closed is { } handlers)
                foreach (Func<Exception, Task> handler in handlers.GetInvocationList()) await handler(exception).ConfigureAwait(false);
        }
        public void SetHeader(string key, string value) => Source.SetHeader(key, value);
        public void SetCancelToken(CancellationToken token) => Source.SetCancelToken(token);
        public Task ConnectAsync(string host) => Forward(() => Source.ConnectAsync(host));
        public Task DisconnectAsync(int closeCode = 1000) => Forward(() => Source.DisconnectAsync(closeCode));
        public Task SendAsync(byte[] data, int index, int count, bool isText) => Forward(() => Source.SendAsync(data, index, count, isText));
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
            _source.BinaryMessage -= Binary; _source.TextMessage -= Text; _source.Closed -= Close;
            BinaryMessage = null; TextMessage = null; Closed = null;
            if (!_leaveOpen) _source.Dispose();
        }
    }

    private sealed class UdpAdapter : FU.IUdpSocket
    {
        private readonly DU.IUdpSocket _source;
        private readonly bool _leaveOpen;
        private int _disposed;
        public event Func<byte[], int, int, Task>? ReceivedDatagram;
        public UdpAdapter(DU.IUdpSocket source, bool leaveOpen)
        { _source = source; _leaveOpen = leaveOpen; source.ReceivedDatagram += Receive; }
        private DU.IUdpSocket Source
        {
            get { ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this); return _source; }
        }
        public ushort Port => Source.Port;
        private async Task Receive(byte[] data, int offset, int count)
        {
            if (Volatile.Read(ref _disposed) != 0) return;
            if (ReceivedDatagram is { } handlers)
                foreach (Func<byte[], int, int, Task> handler in handlers.GetInvocationList())
                    await handler(data, offset, count).ConfigureAwait(false);
        }
        public void SetCancelToken(CancellationToken token) => Source.SetCancelToken(token);
        public void SetDestination(string ip, int port) => Source.SetDestination(ip, port);
        public Task StartAsync() => Forward(() => Source.StartAsync());
        public Task StopAsync() => Forward(() => Source.StopAsync());
        public Task SendAsync(byte[] data, int offset, int count) => Forward(() => Source.SendAsync(data, offset, count));
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
            _source.ReceivedDatagram -= Receive; ReceivedDatagram = null;
            if (!_leaveOpen) _source.Dispose();
        }
    }

    private sealed class BorrowedReadStream(Stream source) : Stream
    {
        public override bool CanRead => source.CanRead;
        public override bool CanSeek => source.CanSeek;
        public override bool CanWrite => false;
        public override long Length => source.Length;
        public override long Position { get => source.Position; set => source.Position = value; }
        public override int Read(byte[] buffer, int offset, int count) => source.Read(buffer, offset, count);
        public override int Read(Span<byte> buffer) => source.Read(buffer);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default) => source.ReadAsync(buffer, token);
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken token) => source.ReadAsync(buffer, offset, count, token);
        public override long Seek(long offset, SeekOrigin origin) => source.Seek(offset, origin);
        public override void Flush() { }
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    private static class DefaultRestAccessors
    {
        private const string Name = "Discord.Net.Rest.DefaultRestClient, Discord.Net.Rest";
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_client")]
        internal static extern ref HttpClient Client([UnsafeAccessorType(Name)] object source);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_baseUrl")]
        internal static extern ref string BaseUrl([UnsafeAccessorType(Name)] object source);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_cancelToken")]
        internal static extern ref CancellationToken Token([UnsafeAccessorType(Name)] object source);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_isDisposed")]
        internal static extern ref bool Disposed([UnsafeAccessorType(Name)] object source);
    }
}
