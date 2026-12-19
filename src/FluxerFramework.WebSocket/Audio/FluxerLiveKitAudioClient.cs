using FluxerFramework.Logging;
using LiveKit.Rtc;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using RtcAudioStream = LiveKit.Rtc.AudioStream;

namespace FluxerFramework.Audio;

// LiveKit owns the WebRTC transport and codecs. Its native runtime and protobuf
// dependency have not been certified for NativeAOT by this SDK.
internal sealed partial class FluxerLiveKitAudioClient : IAudioClient
{
    private sealed class Session
    {
        internal readonly object Gate = new();
        internal readonly Room Room = new Room();
        internal readonly CancellationTokenSource Cancel = new CancellationTokenSource();
        internal readonly ConcurrentDictionary<LiveKitOutputStream, byte> Outputs = new();
        internal readonly ConcurrentDictionary<string, Receiver> Receivers = new();
        // Livekit.Rtc 0.1.9's native Room.close drops the last handle for each
        // subscribed SID, even after TrackUnsubscribed. Keep that wrapper alive
        // through room shutdown, independently of the short-lived audio pump.
        internal readonly Dictionary<string, RemoteAudioTrack> RoomTracks = new();
        internal readonly ConcurrentDictionary<ulong, Receiver> Users = new();
        internal readonly HashSet<ulong> Speakers = new();
        internal Task StatsTask;
        internal volatile bool IsClosing;
        internal volatile bool IsReconnecting;
        internal bool IsAudienceRoom { get; init; }
    }

    private sealed class Receiver
    {
        internal readonly ulong UserId;
        internal readonly string Identity;
        internal readonly RemoteAudioTrack Track;
        internal readonly RtcAudioStream Source;
        internal readonly LiveKitInputStream Input = new();
        internal readonly CancellationTokenSource Cancel;
        internal Task Pump;
        private readonly object _closeLock = new();
        private Task _closeTask;

        internal Receiver(ulong userId, string identity, RemoteAudioTrack track, CancellationToken cancelToken)
        {
            UserId = userId;
            Identity = identity;
            Track = track;
            Source = new RtcAudioStream(track, 48000, 2, 20, capacity: 100);
            Cancel = CancellationTokenSource.CreateLinkedTokenSource(cancelToken);
        }

        internal Task CloseAsync()
        {
            lock (_closeLock) return _closeTask ??= CloseCoreAsync();
        }

        private async Task CloseCoreAsync()
        {
            Cancel.Cancel();
            try
            {
                if (Pump != null)
                {
                    try { await Pump.ConfigureAwait(false); }
                    catch (OperationCanceledException) { }
                }
            }
            finally
            {
                // Finish reading before the RTC runtime releases the native stream.
                try { await Source.DisposeAsync().ConfigureAwait(false); }
                finally
                {
                    Input.Complete();
                    Cancel.Dispose();
                }
            }
        }
    }

    private readonly SemaphoreSlim _stateLock = new(1, 1);
    // A guild shutdown and a room/IAudioClient stop can race on the same Gateway connection.
    private readonly Lazy<Task> _leave;
    private readonly Logger _logger;
    private readonly bool? _singlePeerConnection;
    private readonly object _eventLock = new();
    private Task _events = Task.CompletedTask;
    private Session _session;
    private int _state = (int)ConnectionState.Disconnected;
    private bool _selfMute;
    private bool _selfDeaf;
    private bool _speaking = true;
    private bool _disposed;
    private bool _finished;
    private int _latency;

    internal ulong ChannelId { get; set; }
    internal string ConnectionId { get; private set; }
    internal bool IsFinished => _finished;
    internal bool IsReconnecting => _session is { IsClosing: false, IsReconnecting: true };

    internal bool CanPublishMicrophone
    {
        get
        {
            var session = _session;
            if (session == null || ConnectionState != ConnectionState.Connected) return false;
            lock (session.Gate)
            {
                if (session.IsClosing || session.IsAudienceRoom || !ReferenceEquals(_session, session)) return false;
                var permissions = session.Room.LocalParticipant?.Permissions;
                return permissions?.CanPublish == true && (permissions.CanPublishSources.Count == 0 ||
                    permissions.CanPublishSources.Contains(LiveKit.Proto.TrackSource.SourceMicrophone));
            }
        }
    }

    public ConnectionState ConnectionState => (ConnectionState)Volatile.Read(ref _state);
    // LiveKit reports the selected ICE candidate pair RTT. Both compatibility
    // properties expose that measured transport RTT.
    public int Latency => Volatile.Read(ref _latency);
    public int UdpLatency => Latency;

    internal FluxerLiveKitAudioClient(ulong channelId, Func<Task> leaveAsync, Logger logger = null, bool? singlePeerConnection = null)
    {
        ChannelId = channelId;
        _leave = new Lazy<Task>(leaveAsync ?? (() => Task.CompletedTask));
        _logger = logger;
        _singlePeerConnection = singlePeerConnection;
    }

    internal async Task ConnectAsync(string endpoint, string token, string connectionId, string e2eeKey = null,
        bool selfMute = false, bool selfDeaf = false, CancellationToken cancellationToken = default,
        bool isAudienceRoom = false)
    {
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) ||
            (uri.Scheme != "wss" && uri.Scheme != "ws") || uri.UserInfo.Length != 0)
            throw new ArgumentException("A valid LiveKit WebSocket endpoint is required.", nameof(endpoint));
        ArgumentException.ThrowIfNullOrEmpty(token);
        ArgumentException.ThrowIfNullOrEmpty(connectionId);

        Exception failure = null;
        await _stateLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            // A promotion from a stage audience shard needs the main-room grant
            // connected before the old listener is disconnected.
            Volatile.Write(ref _state, (int)ConnectionState.Connecting);
            var previous = _session;
            bool handoff = previous?.IsAudienceRoom == true && !isAudienceRoom && ConnectionId == connectionId;
            if (previous != null && !handoff)
                await CloseSessionAsync(previous).ConfigureAwait(false);

            _finished = false;
            _selfMute = selfMute;
            _selfDeaf = selfDeaf;
            ConnectionId = connectionId;
            var session = new Session { IsAudienceRoom = isAudienceRoom };
            _session = session;
            BindEvents(session);

            var options = new RoomOptions { AutoSubscribe = !selfDeaf, SinglePeerConnection = _singlePeerConnection };
            if (e2eeKey != null)
            {
                options.E2EE = new E2EEOptions
                {
                    KeyProviderOptions = new KeyProviderOptions
                    {
                        SharedKey = Encoding.UTF8.GetBytes(e2eeKey),
                        RatchetWindowSize = 0,
                        FailureTolerance = -1
                    }
                };
            }
            try
            {
                using var linked = CancellationTokenSource.CreateLinkedTokenSource(session.Cancel.Token, cancellationToken);
                await session.Room.ConnectAsync(endpoint, token, options, linked.Token).ConfigureAwait(false);
                Volatile.Write(ref _state, (int)ConnectionState.Connected);
                session.StatsTask = RunStatsAsync(session);
            }
            catch (Exception ex)
            {
                failure = ex;
                await CloseSessionAsync(session).ConfigureAwait(false);
                _session = null;
                _finished = true;
                Volatile.Write(ref _state, (int)ConnectionState.Disconnected);
                throw;
            }
            finally
            {
                if (handoff) await CloseSessionAsync(previous).ConfigureAwait(false);
            }
        }
        finally
        {
            _stateLock.Release();
            if (failure != null)
                QueueEvent(() => _disconnectedEvent.InvokeAsync(failure));
        }
        if (ConnectionState == ConnectionState.Connected)
            await InvokeSafelyAsync(() => _connectedEvent.InvokeAsync()).ConfigureAwait(false);
    }

    internal Task LeaveOnceAsync() => _leave.Value;

    public Task StopAsync() => StopAsync(true);

    internal Task StopAsync(bool sendLeave, Exception disconnectReason = null)
        => StopAsync(sendLeave, disconnectReason, null);

    // The guild owns its audio lock during teardown. User callbacks may
    // themselves call DisconnectAsync or join another channel.
    internal Task StopFromGuildAsync(Exception reason = null)
        => StopAsync(false, reason, null, queueNotification: true);

    private async Task StopAsync(bool sendLeave, Exception disconnectReason, Session expectedSession,
        bool queueNotification = false)
    {
        bool stopped = false;
        Exception failure = disconnectReason;
        await _stateLock.WaitAsync().ConfigureAwait(false);
        try
        {
            var session = _session;
            if (expectedSession != null && !ReferenceEquals(session, expectedSession)) return;
            if (session == null && _finished) return;
            _session = null;
            Volatile.Write(ref _state, (int)ConnectionState.Disconnecting);
            try
            {
                if (session != null) await CloseSessionAsync(session).ConfigureAwait(false);
            }
            catch (Exception ex) { failure = failure is null ? ex : new AggregateException(failure, ex); }
            _finished = true;
            Volatile.Write(ref _state, (int)ConnectionState.Disconnected);
            stopped = true;
        }
        finally { _stateLock.Release(); }
        if (stopped)
        {
            try
            {
                if (sendLeave) await LeaveOnceAsync().ConfigureAwait(false);
            }
            finally
            {
                if (queueNotification) QueueEvent(() => _disconnectedEvent.InvokeAsync(failure));
                else await InvokeSafelyAsync(() => _disconnectedEvent.InvokeAsync(failure)).ConfigureAwait(false);
            }
        }
    }

    private async Task CloseSessionAsync(Session session)
    {
        LiveKitOutputStream[] outputs;
        Receiver[] receivers;
        lock (session.Gate)
        {
            session.IsClosing = true;
            session.Cancel.Cancel();
            outputs = session.Outputs.Keys.ToArray();
            receivers = session.Receivers.Values.ToArray();
            session.Receivers.Clear();
            session.Users.Clear();
        }
        foreach (var output in outputs)
        {
            try { await output.CloseAsync().ConfigureAwait(false); }
            catch (Exception ex) { await LogErrorAsync(ex).ConfigureAwait(false); }
        }
        foreach (var receiver in receivers)
        {
            try { await receiver.CloseAsync().ConfigureAwait(false); }
            catch (Exception ex) { await LogErrorAsync(ex).ConfigureAwait(false); }
            QueueEvent(() => _streamDestroyedEvent.InvokeAsync(receiver.UserId));
        }
        try
        {
            if (session.Room.IsConnected) await session.Room.DisconnectAsync().ConfigureAwait(false);
        }
        catch (Exception ex) { await LogErrorAsync(ex).ConfigureAwait(false); }
        finally
        {
            try
            {
                if (session.StatsTask != null) await session.StatsTask.ConfigureAwait(false);
            }
            finally
            {
                try { session.Room.Dispose(); }
                finally
                {
                    foreach (var track in session.RoomTracks.Values)
                        track.Dispose();
                    session.RoomTracks.Clear();
                    session.Cancel.Dispose();
                }
            }
        }
    }

    public IReadOnlyDictionary<ulong, AudioInStream> GetStreams()
        => _session?.Users.ToDictionary(x => x.Key, x => (AudioInStream)x.Value.Input)
            ?? new Dictionary<ulong, AudioInStream>();

    internal AudioInStream GetInputStream(ulong userId)
        => _session?.Users.TryGetValue(userId, out var receiver) == true ? receiver.Input : null;

    public Task SetSpeakingAsync(bool value)
    {
        _speaking = value;
        ApplyMute();
        return Task.CompletedTask;
    }

    internal Task SetVoiceFlagsAsync(bool selfMute, bool selfDeaf)
    {
        _selfMute = selfMute;
        _selfDeaf = selfDeaf;
        ApplyMute();
        var session = _session;
        if (session != null)
        {
            foreach (var participant in session.Room.RemoteParticipants.Values)
                foreach (var publication in participant.TrackPublications.Values.OfType<RemoteTrackPublication>())
                    publication.SetSubscribed(!selfDeaf);
        }
        return Task.CompletedTask;
    }

    private void ApplyMute()
    {
        var session = _session;
        if (session == null) return;
        foreach (var output in session.Outputs.Keys)
            output.SetMuted(_selfMute || !_speaking);
    }

    public AudioOutStream CreatePCMStream(AudioApplication application, int? bitrate = null, int bufferMillis = 1000, int packetLoss = 30)
        => CreateOutput(false, application, bitrate, bufferMillis, packetLoss);

    public AudioOutStream CreateDirectPCMStream(AudioApplication application, int? bitrate = null, int packetLoss = 30)
        => CreateOutput(false, application, bitrate, 0, packetLoss);

    public AudioOutStream CreateOpusStream(int bufferMillis = 1000)
        => CreateOutput(true, AudioApplication.Music, null, bufferMillis, 30);

    public AudioOutStream CreateDirectOpusStream()
        => CreateOutput(true, AudioApplication.Music, null, 0, 30);

    private AudioOutStream CreateOutput(bool opus, AudioApplication application, int? bitrate, int bufferMillis, int packetLoss)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (bufferMillis < 0) throw new ArgumentOutOfRangeException(nameof(bufferMillis));
        if (bitrate is <= 0) throw new ArgumentOutOfRangeException(nameof(bitrate));
        if (packetLoss < 0 || packetLoss > 100) throw new ArgumentOutOfRangeException(nameof(packetLoss));
        var session = _session;
        if (session == null || ConnectionState != ConnectionState.Connected)
            throw new InvalidOperationException("The LiveKit audio client is not connected.");
        lock (session.Gate)
        {
            if (session.IsClosing) throw new InvalidOperationException("The LiveKit audio connection is closing.");
            var output = new LiveKitOutputStream(session.Room, opus, application, bitrate, bufferMillis, packetLoss,
                session.Cancel.Token, () => _selfMute || !_speaking);
            session.Outputs.TryAdd(output, 0);
            output.Closed = () => session.Outputs.TryRemove(output, out _);
            return output;
        }
    }

    private void BindEvents(Session session)
    {
        var room = session.Room;
        room.TrackSubscribed += (_, data) =>
        {
            if (data.Track is not RemoteAudioTrack track) return;
            lock (session.Gate)
            {
                if (session.IsClosing) return;
                session.RoomTracks[track.Sid] = track;
            }
            QueueEvent(() => AddReceiverAsync(session, data));
        };
        room.TrackUnsubscribed += (_, data) =>
        {
            if (data.Track is RemoteAudioTrack track)
                QueueEvent(() => RemoveReceiverAsync(session, track.Sid, track));
        };
        room.ParticipantDisconnected += (_, participant) => QueueEvent(() => RemoveParticipantAsync(session, participant.Identity));
        room.ActiveSpeakersChanged += (_, data) => QueueEvent(() => UpdateSpeakersAsync(session, data.Speakers));
        room.Reconnecting += (_, _) =>
        {
            if (ReferenceEquals(_session, session) && !session.IsClosing)
            {
                session.IsReconnecting = true;
                Interlocked.CompareExchange(ref _state, (int)ConnectionState.Connecting, (int)ConnectionState.Connected);
            }
        };
        room.Reconnected += (_, _) =>
        {
            session.IsReconnecting = false;
            if (ReferenceEquals(_session, session) && !session.IsClosing &&
                Interlocked.CompareExchange(ref _state, (int)ConnectionState.Connected, (int)ConnectionState.Connecting)
                    == (int)ConnectionState.Connecting)
            {
                QueueEvent(() => ReferenceEquals(_session, session) && ConnectionState == ConnectionState.Connected
                    ? _connectedEvent.InvokeAsync() : Task.CompletedTask);
            }
        };
        room.Disconnected += (_, reason) =>
        {
            if (ReferenceEquals(_session, session) && !session.IsClosing)
                QueueEvent(() => StopAsync(true, GetDisconnectException(reason), session));
        };
    }

    internal static Exception GetDisconnectException(LiveKit.Proto.DisconnectReason reason)
        => reason == LiveKit.Proto.DisconnectReason.ClientInitiated
            ? null
            : new IOException($"The LiveKit room disconnected: {reason}.");

    private async Task AddReceiverAsync(Session session, TrackSubscribedEventArgs data)
    {
        if (!ReferenceEquals(_session, session) || session.Cancel.IsCancellationRequested ||
            data.Track is not RemoteAudioTrack track || !TryUserId(data.Participant.Identity, session.IsAudienceRoom, out var userId))
            return;
        if (track.Source is not (LiveKit.Proto.TrackSource.SourceMicrophone or LiveKit.Proto.TrackSource.SourceUnknown))
            return;
        if (_selfDeaf)
        {
            data.Publication.SetSubscribed(false);
            return;
        }
        // A full RTC reconnect can resubscribe a new track under an existing SID.
        // Retain the input stream only when the same native track is still active.
        if (session.Receivers.TryGetValue(track.Sid, out var sameSid))
        {
            if (ReferenceEquals(sameSid.Track, track)) return;
            await RemoveReceiverAsync(session, track.Sid, sameSid.Track).ConfigureAwait(false);
        }
        if (session.Users.TryGetValue(userId, out var previous))
        {
            var old = session.Receivers.FirstOrDefault(x => ReferenceEquals(x.Value, previous));
            if (old.Key != null) await RemoveReceiverAsync(session, old.Key).ConfigureAwait(false);
        }
        Receiver receiver;
        lock (session.Gate)
        {
            if (session.IsClosing) return;
            receiver = new Receiver(userId, data.Participant.Identity, track, session.Cancel.Token);
            session.Receivers[track.Sid] = receiver;
            session.Users[userId] = receiver;
            receiver.Pump = PumpReceiverAsync(session, receiver);
        }
        if (!session.IsClosing)
            await _streamCreatedEvent.InvokeAsync(userId, receiver.Input).ConfigureAwait(false);
    }

    private async Task PumpReceiverAsync(Session session, Receiver receiver)
    {
        ushort sequence = 0;
        uint timestamp = 0;
        try
        {
            await foreach (var packet in receiver.Source.WithCancellation(receiver.Cancel.Token).ConfigureAwait(false))
            {
                if (!_selfDeaf)
                    receiver.Input.Enqueue(new RTPFrame(sequence, timestamp, packet.Frame.DataBytes, false));
                sequence++;
                timestamp += (uint)packet.Frame.SamplesPerChannel;
            }
        }
        catch (OperationCanceledException) { }
        catch (ObjectDisposedException) when (session.Cancel.IsCancellationRequested || receiver.Cancel.IsCancellationRequested) { }
        catch (Exception ex) { await LogErrorAsync(ex).ConfigureAwait(false); }
        finally { receiver.Input.Complete(); }
    }

    private async Task RemoveReceiverAsync(Session session, string trackSid, RemoteAudioTrack expected = null)
    {
        Receiver receiver;
        lock (session.Gate)
        {
            if (session.IsClosing || !session.Receivers.TryGetValue(trackSid, out receiver) ||
                (expected != null && !ReferenceEquals(expected, receiver.Track))) return;
            session.Receivers.TryRemove(trackSid, out _);
            session.Users.TryRemove(new KeyValuePair<ulong, Receiver>(receiver.UserId, receiver));
        }
        await receiver.CloseAsync().ConfigureAwait(false);
        await _streamDestroyedEvent.InvokeAsync(receiver.UserId).ConfigureAwait(false);
    }

    private async Task RemoveParticipantAsync(Session session, string identity)
    {
        if (!ReferenceEquals(_session, session)) return;
        foreach (var pair in session.Receivers.Where(x => x.Value.Identity == identity).ToArray())
            await RemoveReceiverAsync(session, pair.Key).ConfigureAwait(false);
        if (TryUserId(identity, session.IsAudienceRoom, out var userId) && !session.Users.ContainsKey(userId))
        {
            if (session.Speakers.Remove(userId))
                await _speakingUpdatedEvent.InvokeAsync(userId, false).ConfigureAwait(false);
            await _clientDisconnectedEvent.InvokeAsync(userId).ConfigureAwait(false);
        }
    }

    private async Task UpdateSpeakersAsync(Session session, IReadOnlyList<Participant> speakers)
    {
        if (!ReferenceEquals(_session, session)) return;
        var next = new HashSet<ulong>();
        foreach (var participant in speakers)
            if (TryUserId(participant.Identity, session.IsAudienceRoom, out var userId)) next.Add(userId);
        foreach (var userId in session.Speakers.Except(next).ToArray())
            await _speakingUpdatedEvent.InvokeAsync(userId, false).ConfigureAwait(false);
        foreach (var userId in next.Except(session.Speakers).ToArray())
            await _speakingUpdatedEvent.InvokeAsync(userId, true).ConfigureAwait(false);
        session.Speakers.Clear();
        session.Speakers.UnionWith(next);
    }

    private async Task RunStatsAsync(Session session)
    {
        try
        {
            while (!session.Cancel.IsCancellationRequested)
            {
                await Task.Delay(5000, session.Cancel.Token).ConfigureAwait(false);
                if (session.IsReconnecting || !session.Room.IsConnected) continue;
                LiveKit.Rtc.RtcStats stats;
                try { stats = await session.Room.GetRtcStatsAsync().WaitAsync(session.Cancel.Token).ConfigureAwait(false); }
                catch (Exception) when (session.IsReconnecting || session.IsClosing) { continue; }
                var pairs = stats.PublisherStats.Concat(stats.SubscriberStats)
                    .Select(x => x.CandidatePair?.CandidatePair_)
                    .Where(x => x != null && x.Nominated && x.HasCurrentRoundTripTime).ToArray();
                if (pairs.Length == 0) continue;
                double seconds = pairs.Max(x => x.CurrentRoundTripTime);
                if (!double.IsFinite(seconds) || seconds < 0) continue;
                int latency = (int)Math.Min(int.MaxValue, Math.Round(seconds * 1000));
                int before = Interlocked.Exchange(ref _latency, latency);
                QueueEvent(async () =>
                {
                    if (!ReferenceEquals(_session, session) || session.IsClosing) return;
                    await _latencyUpdatedEvent.InvokeAsync(before, latency).ConfigureAwait(false);
                    await _udpLatencyUpdatedEvent.InvokeAsync(before, latency).ConfigureAwait(false);
                });
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { await LogErrorAsync(ex).ConfigureAwait(false); }
    }

    internal static bool TryUserId(string identity, bool isAudienceRoom, out ulong userId)
    {
        userId = 0;
        ReadOnlySpan<char> value;
        if (isAudienceRoom && identity?.StartsWith("m:", StringComparison.Ordinal) == true)
            value = identity.AsSpan(2);
        else
        {
            if (identity?.StartsWith("user_", StringComparison.Ordinal) != true) return false;
            int end = identity.IndexOf('_', 5);
            if (end <= 5 || end == identity.Length - 1) return false;
            value = identity.AsSpan(5, end - 5);
        }
        return ulong.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out userId) && userId != 0;
    }

    private void QueueEvent(Func<Task> handler)
    {
        lock (_eventLock)
            _events = _events.ContinueWith(_ => InvokeSafelyAsync(handler), CancellationToken.None,
                TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
    }

    private async Task InvokeSafelyAsync(Func<Task> handler)
    {
        try { await handler().ConfigureAwait(false); }
        catch (Exception ex) { await LogErrorAsync(ex).ConfigureAwait(false); }
    }

    private async Task LogErrorAsync(Exception ex)
    {
        try
        {
            if (_logger != null)
                await _logger.WarningAsync("LiveKit audio processing failed.", ex).ConfigureAwait(false);
        }
        catch { }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        StopAsync(!_finished).GetAwaiter().GetResult();
        // Keep the semaphore alive for callers already waiting to observe disposal.
    }
}
