using System;
using System.IO;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace FluxerFramework.Audio;

internal sealed class LiveKitInputStream : AudioInStream
{
    private readonly Channel<RTPFrame> _frames = Channel.CreateBounded<RTPFrame>(new BoundedChannelOptions(100)
    {
        FullMode = BoundedChannelFullMode.DropOldest,
        SingleWriter = true,
        AllowSynchronousContinuations = false
    });
    private bool _disposed;

    public override bool CanRead => !_disposed;
    public override bool CanWrite => false;
    public override int AvailableFrames => _frames.Reader.Count;

    internal void Enqueue(RTPFrame frame) => _frames.Writer.TryWrite(frame);
    internal void Complete() => _frames.Writer.TryComplete();

    public override bool TryReadFrame(CancellationToken cancelToken, out RTPFrame frame)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        cancelToken.ThrowIfCancellationRequested();
        return _frames.Reader.TryRead(out frame);
    }

    public override async Task<RTPFrame> ReadFrameAsync(CancellationToken cancelToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        try { return await _frames.Reader.ReadAsync(cancelToken).ConfigureAwait(false); }
        catch (ChannelClosedException) { throw new EndOfStreamException("The remote audio stream has ended."); }
    }

    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        if (offset < 0 || count < 0 || offset > buffer.Length - count)
            throw new ArgumentOutOfRangeException(nameof(count));
        if (count == 0) return 0;
        RTPFrame frame;
        try { frame = await ReadFrameAsync(cancellationToken).ConfigureAwait(false); }
        catch (EndOfStreamException) { return 0; }
        if (count < frame.Payload.Length) throw new InvalidOperationException("The buffer is too small for an audio frame.");
        Buffer.BlockCopy(frame.Payload, 0, buffer, offset, frame.Payload.Length);
        return frame.Payload.Length;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _disposed = true;
            Complete();
        }
        base.Dispose(disposing);
    }
}
