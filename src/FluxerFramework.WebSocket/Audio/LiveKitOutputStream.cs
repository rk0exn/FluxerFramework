using LiveKit.Rtc;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace FluxerFramework.Audio;

internal sealed class LiveKitOutputStream : AudioOutStream
{
    private readonly Room _room;
    private readonly AudioSource _source;
    private readonly LocalAudioTrack _track;
    private readonly TrackPublishOptions _publishOptions;
    private readonly LiveKitOpusDecoder _decoder;
    private readonly Func<bool> _getSelfMute;
    private readonly SemaphoreSlim _writer = new(1, 1);
    private readonly CancellationTokenSource _cancel;
    private readonly object _closeLock = new();
    private readonly object _trackLock = new();
    private readonly LiveKitPcmFramer _framer;
    private int _closed;
    private Task _closeTask;
    private LocalTrackPublication _publication;

    internal Action Closed { get; set; }
    public override bool CanWrite => Volatile.Read(ref _closed) == 0;

    internal LiveKitOutputStream(Room room, bool opus, AudioApplication application, int? bitrate, int bufferMillis,
        int packetLoss, CancellationToken cancellationToken, Func<bool> getSelfMute)
    {
        _room = room;
        _getSelfMute = getSelfMute;
        _cancel = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        try
        {
            if (opus) _decoder = new LiveKitOpusDecoder();
            _source = new AudioSource(LiveKitPcmFramer.SampleRate, LiveKitPcmFramer.Channels, bufferMillis);
            _framer = new LiveKitPcmFramer(bufferMillis == 0, CaptureAsync);
            _track = LocalAudioTrack.Create("fluxerframework-audio-" + Guid.NewGuid().ToString("N"), _source);
            _publishOptions = new TrackPublishOptions
            {
                Source = LiveKit.Proto.TrackSource.SourceMicrophone,
                AudioEncoding = new AudioEncodingOptions { MaxBitrate = (uint)(bitrate ?? 96000) },
                Dtx = application == AudioApplication.Voice,
                Red = packetLoss > 0
            };
        }
        catch
        {
            _track?.Dispose();
            _source?.Dispose();
            _decoder?.Dispose();
            _cancel.Dispose();
            _writer.Dispose();
            throw;
        }
    }

    // LiveKit generates its own RTP headers. Accept compatibility headers without
    // transferring their sequence number or timestamp to the WebRTC transport.
    public override void WriteHeader(ushort seq, uint timestamp, bool missed)
        => ObjectDisposedException.ThrowIf(!CanWrite, this);

    public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        ValidateBuffer(buffer, offset, count);
        ObjectDisposedException.ThrowIf(!CanWrite, this);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(_cancel.Token, cancellationToken);
        await _writer.WaitAsync(linked.Token).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(!CanWrite, this);
            if (count == 0) return;
            await EnsurePublishedAsync(linked.Token).ConfigureAwait(false);
            SetMuted(_getSelfMute());
            if (_decoder != null)
            {
                buffer = _decoder.Decode(buffer, offset, count);
                offset = 0;
                count = buffer.Length;
            }
            await _framer.WriteAsync(buffer.AsMemory(offset, count), linked.Token).ConfigureAwait(false);
        }
        finally { _writer.Release(); }
    }

    public override async Task FlushAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(!CanWrite, this);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(_cancel.Token, cancellationToken);
        await _writer.WaitAsync(linked.Token).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(!CanWrite, this);
            if (_framer.HasPendingSamples)
            {
                SetMuted(_getSelfMute());
                await _framer.FlushAsync(linked.Token).ConfigureAwait(false);
            }
            await _source.WaitForPlayoutAsync(linked.Token).ConfigureAwait(false);
        }
        finally { _writer.Release(); }
    }

    public override async Task ClearAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(!CanWrite, this);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(_cancel.Token, cancellationToken);
        await _writer.WaitAsync(linked.Token).ConfigureAwait(false);
        try
        {
            _framer.Clear();
            _source.ClearQueue();
        }
        finally { _writer.Release(); }
    }

    private async Task EnsurePublishedAsync(CancellationToken cancellationToken)
    {
        if (_publication != null) return;
        var participant = _room.LocalParticipant ?? throw new InvalidOperationException("The LiveKit room is disconnected.");
        _publication = await participant.PublishTrackAsync(_track, _publishOptions, cancellationToken).ConfigureAwait(false);
    }

    private Task CaptureAsync(byte[] pcm, CancellationToken cancellationToken)
        => _source.CaptureFrameAsync(new AudioFrame(pcm, LiveKitPcmFramer.SampleRate, LiveKitPcmFramer.Channels,
            pcm.Length / LiveKitPcmFramer.SampleBytes), cancellationToken);

    internal void SetMuted(bool muted)
    {
        lock (_trackLock)
        {
            if (!CanWrite) return;
            if (muted) _track.Mute();
            else _track.Unmute();
        }
    }

    internal Task CloseAsync()
    {
        lock (_closeLock)
            return _closeTask ??= CloseCoreAsync();
    }

    private async Task CloseCoreAsync()
    {
        Interlocked.Exchange(ref _closed, 1);
        _cancel.Cancel();
        await _writer.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_publication != null && _room.IsConnected && _room.LocalParticipant != null)
            {
                try { await _room.LocalParticipant.UnpublishTrackAsync(_publication.Sid).ConfigureAwait(false); }
                catch (RoomException) { }
                catch (InvalidOperationException) when (!_room.IsConnected) { }
            }
        }
        finally
        {
            lock (_trackLock) _track.Dispose();
            _source.Dispose();
            _decoder?.Dispose();
            _cancel.Dispose();
            _writer.Release();
            Closed?.Invoke();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) CloseAsync().GetAwaiter().GetResult();
        base.Dispose(disposing);
    }

    private static void ValidateBuffer(byte[] buffer, int offset, int count)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        if (offset < 0 || count < 0 || offset > buffer.Length - count)
            throw new ArgumentOutOfRangeException(nameof(count));
    }
}

// PCM publication does not use this decoder. Opus compatibility streams require
// the platform libopus library, just as the original Discord.NET Opus helpers do.
internal sealed unsafe class LiveKitOpusDecoder : IDisposable
{
    private IntPtr _decoder;

    [DllImport("opus", EntryPoint = "opus_decoder_create", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr Create(int sampleRate, int channels, out int error);
    [DllImport("opus", EntryPoint = "opus_decode", CallingConvention = CallingConvention.Cdecl)]
    private static extern int DecodeNative(IntPtr decoder, byte* data, int length, short* pcm, int frameSize, int decodeFec);
    [DllImport("opus", EntryPoint = "opus_decoder_destroy", CallingConvention = CallingConvention.Cdecl)]
    private static extern void Destroy(IntPtr decoder);

    internal LiveKitOpusDecoder()
    {
        _decoder = Create(48000, 2, out int error);
        if (error < 0 || _decoder == IntPtr.Zero)
        {
            if (_decoder != IntPtr.Zero) Destroy(_decoder);
            _decoder = IntPtr.Zero;
            throw new InvalidDataException("Unable to create the Opus decoder.");
        }
    }

    internal byte[] Decode(byte[] packet, int offset, int count)
    {
        const int maxSamplesPerChannel = 5760; // Opus supports packets up to 120 ms.
        var pcm = new short[maxSamplesPerChannel * 2];
        int samples;
        fixed (byte* input = packet)
        fixed (short* output = pcm)
            samples = DecodeNative(_decoder, input + offset, count, output, maxSamplesPerChannel, 0);
        if (samples < 0) throw new InvalidDataException("The Opus packet could not be decoded.");
        var bytes = new byte[samples * 2 * sizeof(short)];
        Buffer.BlockCopy(pcm, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    public void Dispose()
    {
        var decoder = Interlocked.Exchange(ref _decoder, IntPtr.Zero);
        if (decoder != IntPtr.Zero) Destroy(decoder);
    }
}
