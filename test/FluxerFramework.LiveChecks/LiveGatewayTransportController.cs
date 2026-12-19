using FluxerFramework.Net;
using FluxerFramework.Net.WebSockets;
using FluxerFramework.WebSocket;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;

/// <summary>Controls the live test's Gateway transport without changing the SDK transport.</summary>
internal sealed class LiveGatewayTransportController
{
    private ControlledWebSocket? _gateway;
    private readonly ConcurrentDictionary<string, int> _generated = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, int> _fallback = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte> _fallbackShapes = new(StringComparer.Ordinal);
    private int _observerFailures;
    private int _voiceJoins, _voiceLeaves;
    private ulong _watchedChannelId;
    private int _generatedOverwriteEvents;
    private int _fallbackOverwriteEvents;
    private readonly TaskCompletionSource _overwriteObserved = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly MethodInfo _parse = typeof(DiscordSocketClient).Assembly
        .GetType("FluxerFramework.API.Gateway.FluxerGatewayJson", throwOnError: true)!
        .GetMethod("DeserializeFrame", BindingFlags.Public | BindingFlags.Static)!;

    internal IWebSocketClient Create()
    {
        var socket = new ControlledWebSocket(DefaultWebSocketProvider.Instance(), ObserveTextAsync, ObserveOutgoing);
        if (Interlocked.CompareExchange(ref _gateway, socket, null) is not null)
            throw new InvalidOperationException("The controlled Gateway provider was created more than once.");
        return socket;
    }

    internal Task CloseResumableAsync()
        => (_gateway ?? throw new InvalidOperationException("The controlled Gateway has not been created."))
            .DisconnectAsync(4000);

    internal Task ReportInterruptedAsync()
        => (_gateway ?? throw new InvalidOperationException("The controlled Gateway has not been created."))
            .ReportInterruptedAsync();

    internal void WatchPermissionOverwrites(ulong channelId) => _watchedChannelId = channelId;

    internal async Task VerifyGeneratedPermissionOverwritesAsync(TimeSpan timeout)
    {
        await _overwriteObserved.Task.WaitAsync(timeout);
        // Observe any already in-flight update after the REST overwrite sequence.
        await Task.Delay(500);
        int generated = Volatile.Read(ref _generatedOverwriteEvents);
        int fallback = Volatile.Read(ref _fallbackOverwriteEvents);
        Console.WriteLine($"  scoped channel updates with overwrites: generated={generated}, fallback={fallback}");
        if (fallback != 0)
            foreach (var shape in _fallbackShapes.Keys.Where(x => x.StartsWith("CHANNEL_UPDATE:", StringComparison.Ordinal)))
                Console.WriteLine("  fallback field names: " + shape);
        if (generated == 0 || fallback != 0 || Volatile.Read(ref _observerFailures) != 0)
            throw new InvalidOperationException("Scoped channel permission updates did not consistently use generated decoding.");
    }

    private void ObserveOutgoing(ReadOnlyMemory<byte> data)
    {
        try
        {
            using var json = JsonDocument.Parse(data);
            var frame = json.RootElement;
            if (frame.GetProperty("op").GetInt32() != 4) return;
            var voice = frame.GetProperty("d");
            if (voice.GetProperty("channel_id").ValueKind == JsonValueKind.Null)
            {
                if (!voice.TryGetProperty("connection_id", out var id) || string.IsNullOrEmpty(id.GetString()))
                    Interlocked.Increment(ref _observerFailures);
                Interlocked.Increment(ref _voiceLeaves);
            }
            else if (!voice.TryGetProperty("connection_id", out var existing) || existing.ValueKind == JsonValueKind.Null)
                Interlocked.Increment(ref _voiceJoins);
        }
        catch (Exception) { Interlocked.Increment(ref _observerFailures); }
    }

    internal void VerifyGeneratedVoiceEvents(int expectedSessions)
    {
        if (Volatile.Read(ref _observerFailures) != 0)
            throw new InvalidOperationException("Voice event diagnostics could not inspect a Gateway frame.");
        int joins = Volatile.Read(ref _voiceJoins), leaves = Volatile.Read(ref _voiceLeaves);
        Console.WriteLine($"  receiver Gateway voice joins={joins}, leaves={leaves}");
        if (joins != expectedSessions || leaves != expectedSessions)
            throw new InvalidOperationException("Expected one Gateway join and one scoped leave per voice connection.");
        bool failed = false;
        foreach (var type in new[] { "VOICE_STATE_UPDATE", "VOICE_SERVER_UPDATE" })
        {
            var generated = _generated.GetValueOrDefault(type);
            var fallback = _fallback.GetValueOrDefault(type);
            Console.WriteLine($"  {type}: generated={generated}, fallback={fallback}");
            if (fallback != 0)
                foreach (var shape in _fallbackShapes.Keys.Where(x => x.StartsWith(type + ":", StringComparison.Ordinal)))
                    Console.WriteLine("  fallback field names: " + shape);
            failed |= generated == 0 || fallback != 0;
        }
        if (failed) throw new InvalidOperationException("Live voice events did not consistently use generated decoding.");
    }

    private Task ObserveTextAsync(string text)
    {
        try { ObserveText(text); }
        catch { Interlocked.Increment(ref _observerFailures); }
        return Task.CompletedTask;
    }

    private void ObserveText(string text)
    {
        using var document = JsonDocument.Parse(text);
        if (!document.RootElement.TryGetProperty("t", out var eventType) || eventType.ValueKind != JsonValueKind.String)
            return;
        var type = eventType.GetString();
        if (type == "CHANNEL_UPDATE")
        {
            ObservePermissionOverwrite(text, document.RootElement);
            return;
        }
        if (type is not ("VOICE_STATE_UPDATE" or "VOICE_SERVER_UPDATE")) return;

        var frame = _parse.Invoke(null, [text]);
        var payload = frame?.GetType().GetProperty("Payload")?.GetValue(frame);
        var expected = type == "VOICE_STATE_UPDATE" ? "FluxerFramework.API.VoiceState" : "FluxerFramework.API.Gateway.VoiceServerUpdateEvent";
        if (payload?.GetType().FullName == expected)
            _generated.AddOrUpdate(type, 1, static (_, count) => count + 1);
        else
        {
            _fallback.AddOrUpdate(type, 1, static (_, count) => count + 1);
            // Record field names only: voice grant values, session IDs, tokens,
            // encryption keys, and other payload values must never be logged.
            if (document.RootElement.TryGetProperty("d", out var data) && data.ValueKind == JsonValueKind.Object)
            {
                static IEnumerable<string> Fields(JsonElement item) => item.ValueKind == JsonValueKind.Object
                    ? item.EnumerateObject().Select(x => x.Name + ":" + x.Value.ValueKind).Order(StringComparer.Ordinal)
                    : Array.Empty<string>();
                var names = Fields(data);
                IEnumerable<string> memberNames = data.TryGetProperty("member", out var member) && member.ValueKind == JsonValueKind.Object
                    ? Fields(member) : Array.Empty<string>();
                IEnumerable<string> userNames = member.ValueKind == JsonValueKind.Object && member.TryGetProperty("user", out var user)
                    ? Fields(user) : Array.Empty<string>();
                _fallbackShapes.TryAdd(type + ": " + string.Join(",", names) + " | member: " + string.Join(",", memberNames) + " | user: " + string.Join(",", userNames), 0);
            }
        }
    }

    private void ObservePermissionOverwrite(string text, JsonElement envelope)
    {
        if (_watchedChannelId == 0 || !envelope.TryGetProperty("d", out var data) ||
            data.ValueKind != JsonValueKind.Object || !data.TryGetProperty("id", out var id) ||
            !ulong.TryParse(id.ValueKind == JsonValueKind.String ? id.GetString() : id.GetRawText(), out var channelId) ||
            channelId != _watchedChannelId || !data.TryGetProperty("permission_overwrites", out var overwrites) ||
            overwrites.ValueKind != JsonValueKind.Array || overwrites.GetArrayLength() == 0) return;

        var frame = _parse.Invoke(null, [text]);
        var payload = frame?.GetType().GetProperty("Payload")?.GetValue(frame);
        if (payload?.GetType().FullName == "FluxerFramework.API.Channel")
            Interlocked.Increment(ref _generatedOverwriteEvents);
        else
        {
            Interlocked.Increment(ref _fallbackOverwriteEvents);
            var names = data.EnumerateObject().Select(x => x.Name + ":" + x.Value.ValueKind).Order(StringComparer.Ordinal);
            _fallbackShapes.TryAdd("CHANNEL_UPDATE: " + string.Join(",", names), 0);
        }
        _overwriteObserved.TrySetResult();
    }

    private sealed class ControlledWebSocket : IWebSocketClient
    {
        private readonly IWebSocketClient _inner;
        private readonly Func<string, Task> _observer;
        private readonly Action<ReadOnlyMemory<byte>> _outgoing;

        internal ControlledWebSocket(IWebSocketClient inner, Func<string, Task> observer, Action<ReadOnlyMemory<byte>> outgoing)
        {
            _inner = inner;
            _observer = observer;
            _outgoing = outgoing;
            _inner.Closed += ForwardClosedAsync;
            _inner.TextMessage += _observer;
        }

        public event Func<byte[], int, int, Task> BinaryMessage
        {
            add => _inner.BinaryMessage += value;
            remove => _inner.BinaryMessage -= value;
        }

        public event Func<string, Task> TextMessage
        {
            add => _inner.TextMessage += value;
            remove => _inner.TextMessage -= value;
        }

        public event Func<Exception, Task>? Closed;

        public void SetHeader(string key, string value) => _inner.SetHeader(key, value);
        public void SetCancelToken(CancellationToken cancelToken) => _inner.SetCancelToken(cancelToken);
        public Task ConnectAsync(string host) => _inner.ConnectAsync(host);
        public Task DisconnectAsync(int closeCode = 1000) => _inner.DisconnectAsync(closeCode);
        public Task SendAsync(byte[] data, int index, int count, bool isText)
        {
            if (isText) _outgoing(data.AsMemory(index, count));
            return _inner.SendAsync(data, index, count, isText);
        }

        internal Task ReportInterruptedAsync()
            => ForwardClosedAsync(new WebSocketClosedException(4000, "controlled live-test interruption"));

        private async Task ForwardClosedAsync(Exception error)
        {
            if (Closed is not { } handlers) return;
            foreach (Func<Exception, Task> handler in handlers.GetInvocationList())
                await handler(error).ConfigureAwait(false);
        }

        public void Dispose()
        {
            _inner.Closed -= ForwardClosedAsync;
            _inner.TextMessage -= _observer;
            _inner.Dispose();
        }
    }
}
