using System;
using System.Threading;
using System.Threading.Tasks;

namespace FluxerFramework.Audio;

// Called under LiveKitOutputStream's writer lock. The native direct path requires
// exactly 10 ms per capture, even when the caller supplies a longer Opus packet.
internal sealed class LiveKitPcmFramer
{
    internal const int SampleRate = 48000;
    internal const int Channels = 2;
    internal const int SampleBytes = sizeof(short) * Channels;

    private readonly byte[] _frame;
    private readonly Func<byte[], CancellationToken, Task> _capture;
    private int _count;

    internal LiveKitPcmFramer(bool direct, Func<byte[], CancellationToken, Task> capture)
    {
        _frame = new byte[SampleRate / (direct ? 100 : 50) * SampleBytes];
        _capture = capture;
    }

    internal bool HasPendingSamples => _count != 0;

    internal async Task WriteAsync(ReadOnlyMemory<byte> pcm, CancellationToken token)
    {
        while (!pcm.IsEmpty)
        {
            token.ThrowIfCancellationRequested();
            int take = Math.Min(pcm.Length, _frame.Length - _count);
            pcm.Span[..take].CopyTo(_frame.AsSpan(_count));
            pcm = pcm[take..];
            _count += take;
            if (_count == _frame.Length)
            {
                // A failed/cancelled capture may already have reached the transport.
                // Do not replay it during the next Write or Flush.
                _count = 0;
                await _capture(_frame, token).ConfigureAwait(false);
            }
        }
    }

    internal Task FlushAsync(CancellationToken token)
    {
        if (_count == 0) return Task.CompletedTask;
        token.ThrowIfCancellationRequested();
        _frame.AsSpan(_count).Clear();
        _count = 0;
        return _capture(_frame, token);
    }

    internal void Clear() => _count = 0;
}
