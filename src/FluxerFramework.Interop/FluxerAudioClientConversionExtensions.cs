using DA = Discord.Audio;
using FA = FluxerFramework.Audio;

namespace FluxerFramework.Interop;

/// <summary>Adapts an existing audio transport without claiming to establish a Fluxer voice connection.</summary>
public static class FluxerAudioClientConversionExtensions
{
    /// <summary>IDs and audio IO describe the original connection. It remains open by default.</summary>
    public static FA.IAudioClient ToFluxer(this DA.IAudioClient value, bool useOriginalTransport, bool leaveOpen = true)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!useOriginalTransport)
            throw new ArgumentException("An audio client adapter requires explicit useOriginalTransport: true.", nameof(useOriginalTransport));
        return new AudioAdapter(value, leaveOpen);
    }

    private sealed class AudioAdapter : FA.IAudioClient
    {
        private readonly DA.IAudioClient _source;
        private readonly bool _leaveOpen;
        private readonly object _gate = new();
        private readonly Dictionary<DA.AudioInStream, FA.AudioInStream> _streams = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<ulong, DA.AudioInStream> _streamIds = new();
        private int _disposed;
        public event Func<Task>? Connected;
        public event Func<Exception, Task>? Disconnected;
        public event Func<int, int, Task>? LatencyUpdated;
        public event Func<int, int, Task>? UdpLatencyUpdated;
        public event Func<ulong, FA.AudioInStream, Task>? StreamCreated;
        public event Func<ulong, Task>? StreamDestroyed;
        public event Func<ulong, bool, Task>? SpeakingUpdated;
        public event Func<ulong, Task>? ClientDisconnected;

        public AudioAdapter(DA.IAudioClient source, bool leaveOpen)
        {
            _source = source; _leaveOpen = leaveOpen;
            source.Connected += OnConnected; source.Disconnected += OnDisconnected;
            source.LatencyUpdated += OnLatency; source.UdpLatencyUpdated += OnUdpLatency;
            source.StreamCreated += OnStream; source.StreamDestroyed += OnDestroyed;
            source.SpeakingUpdated += OnSpeaking; source.ClientDisconnected += OnClientDisconnected;
        }
        private DA.IAudioClient Source
        {
            get { ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this); return _source; }
        }
        public FluxerFramework.ConnectionState ConnectionState => Source.ConnectionState.ToFluxer();
        public int Latency => Source.Latency;
        public int UdpLatency => Source.UdpLatency;
        private FA.AudioInStream Stream(ulong id, DA.AudioInStream original)
        {
            lock (_gate)
            {
                ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
                if (!_streams.TryGetValue(original, out var result))
                    _streams.Add(original, result = original.ToFluxer(true, leaveOpen: true));
                if (_streamIds.TryGetValue(id, out var previous) && !ReferenceEquals(previous, original))
                    RemoveStream(id);
                _streamIds[id] = original;
                return result;
            }
        }
        public IReadOnlyDictionary<ulong, FA.AudioInStream> GetStreams()
            => Source.GetStreams().ToDictionary(static pair => pair.Key, pair => Stream(pair.Key, pair.Value));
        public Task StopAsync() => Source.StopAsync();
        public Task SetSpeakingAsync(bool value) => Source.SetSpeakingAsync(value);
        public FA.AudioOutStream CreateOpusStream(int bufferMillis = 1000)
            => Source.CreateOpusStream(bufferMillis).ToFluxer(true, leaveOpen: false);
        public FA.AudioOutStream CreateDirectOpusStream() => Source.CreateDirectOpusStream().ToFluxer(true, leaveOpen: false);
        public FA.AudioOutStream CreatePCMStream(FA.AudioApplication application, int? bitrate = null, int bufferMillis = 1000, int packetLoss = 30)
            => Source.CreatePCMStream((DA.AudioApplication)application, bitrate, bufferMillis, packetLoss).ToFluxer(true, leaveOpen: false);
        public FA.AudioOutStream CreateDirectPCMStream(FA.AudioApplication application, int? bitrate = null, int packetLoss = 30)
            => Source.CreateDirectPCMStream((DA.AudioApplication)application, bitrate, packetLoss).ToFluxer(true, leaveOpen: false);

        private async Task Emit(Delegate? handlers, Func<Delegate, Task> invoke)
        {
            if (Volatile.Read(ref _disposed) != 0 || handlers is null) return;
            foreach (var handler in handlers.GetInvocationList()) await invoke(handler).ConfigureAwait(false);
        }
        private Task OnConnected() => Emit(Connected, static handler => ((Func<Task>)handler)());
        private Task OnDisconnected(Exception exception) => Emit(Disconnected, handler => ((Func<Exception, Task>)handler)(exception));
        private Task OnLatency(int old, int current) => Emit(LatencyUpdated, handler => ((Func<int, int, Task>)handler)(old, current));
        private Task OnUdpLatency(int old, int current) => Emit(UdpLatencyUpdated, handler => ((Func<int, int, Task>)handler)(old, current));
        private Task OnStream(ulong id, DA.AudioInStream input)
        {
            FA.AudioInStream stream;
            lock (_gate)
            {
                if (Volatile.Read(ref _disposed) != 0) return Task.CompletedTask;
                stream = Stream(id, input);
            }
            return Emit(StreamCreated, handler => ((Func<ulong, FA.AudioInStream, Task>)handler)(id, stream));
        }
        private Task OnDestroyed(ulong id)
        {
            lock (_gate) RemoveStream(id);
            return Emit(StreamDestroyed, handler => ((Func<ulong, Task>)handler)(id));
        }
        private void RemoveStream(ulong id)
        {
            if (!_streamIds.Remove(id, out var original) || _streamIds.Values.Any(value => ReferenceEquals(value, original))) return;
            if (_streams.Remove(original, out var wrapper)) wrapper.Dispose();
        }
        private Task OnSpeaking(ulong id, bool speaking) => Emit(SpeakingUpdated, handler => ((Func<ulong, bool, Task>)handler)(id, speaking));
        private Task OnClientDisconnected(ulong id) => Emit(ClientDisconnected, handler => ((Func<ulong, Task>)handler)(id));

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
            _source.Connected -= OnConnected; _source.Disconnected -= OnDisconnected;
            _source.LatencyUpdated -= OnLatency; _source.UdpLatencyUpdated -= OnUdpLatency;
            _source.StreamCreated -= OnStream; _source.StreamDestroyed -= OnDestroyed;
            _source.SpeakingUpdated -= OnSpeaking; _source.ClientDisconnected -= OnClientDisconnected;
            lock (_gate)
            {
                foreach (var stream in _streams.Values) stream.Dispose();
                _streams.Clear();
                _streamIds.Clear();
            }
            Connected = null; Disconnected = null; LatencyUpdated = null; UdpLatencyUpdated = null;
            StreamCreated = null; StreamDestroyed = null; SpeakingUpdated = null; ClientDisconnected = null;
            if (!_leaveOpen) _source.Dispose();
        }
    }
}
