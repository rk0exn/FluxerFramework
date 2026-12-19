using System.Threading;

namespace FluxerFramework.Interop;

/// <summary>Wraps the original Discord audio transport only when explicitly requested.</summary>
public static class FluxerAudioStreamConversionExtensions
{
    /// <summary>The adapter continues to use the original transport. It does not join a Fluxer voice connection.</summary>
    public static FluxerFramework.Audio.AudioStream ToFluxer(this Discord.Audio.AudioStream value, bool useOriginalTransport, bool leaveOpen = true)
    {
        CheckTransport(value, useOriginalTransport);
        return value switch
        {
            Discord.Audio.AudioInStream input => new OriginalAudioInStream(input, leaveOpen),
            Discord.Audio.AudioOutStream output => new OriginalAudioOutStream(output, leaveOpen),
            _ => new OriginalAudioStream(value, leaveOpen)
        };
    }

    /// <summary>The adapter reads from the original transport. The original stream stays open by default.</summary>
    public static FluxerFramework.Audio.AudioInStream ToFluxer(this Discord.Audio.AudioInStream value, bool useOriginalTransport, bool leaveOpen = true)
    {
        CheckTransport(value, useOriginalTransport);
        return new OriginalAudioInStream(value, leaveOpen);
    }

    /// <summary>The adapter writes to the original transport. The original stream stays open by default.</summary>
    public static FluxerFramework.Audio.AudioOutStream ToFluxer(this Discord.Audio.AudioOutStream value, bool useOriginalTransport, bool leaveOpen = true)
    {
        CheckTransport(value, useOriginalTransport);
        return new OriginalAudioOutStream(value, leaveOpen);
    }

    private static void CheckTransport(Discord.Audio.AudioStream value, bool useOriginalTransport)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!useOriginalTransport)
            throw new ArgumentException("An audio stream adapter requires explicit useOriginalTransport: true.", nameof(useOriginalTransport));
    }

    private sealed class OriginalAudioStream : FluxerFramework.Audio.AudioStream
    {
        private readonly OriginalTransport<Discord.Audio.AudioStream> _transport;

        public OriginalAudioStream(Discord.Audio.AudioStream source, bool leaveOpen)
            => _transport = new(source, leaveOpen);

        public override bool CanRead => !_transport.IsDisposed && _transport.Source.CanRead;
        public override bool CanSeek => !_transport.IsDisposed && _transport.Source.CanSeek;
        public override bool CanWrite => !_transport.IsDisposed && _transport.Source.CanWrite;
        public override bool CanTimeout => !_transport.IsDisposed && _transport.Source.CanTimeout;
        public override long Length => _transport.Source.Length;
        public override long Position { get => _transport.Source.Position; set => _transport.Source.Position = value; }
        public override int ReadTimeout { get => _transport.Source.ReadTimeout; set => _transport.Source.ReadTimeout = value; }
        public override int WriteTimeout { get => _transport.Source.WriteTimeout; set => _transport.Source.WriteTimeout = value; }
        public override void WriteHeader(ushort seq, uint timestamp, bool missed) => _transport.Source.WriteHeader(seq, timestamp, missed);
        public override void Flush() => _transport.Source.Flush();
        public override Task FlushAsync(CancellationToken cancellationToken) => _transport.Source.FlushAsync(cancellationToken);
        public override Task ClearAsync(CancellationToken cancellationToken) => _transport.Source.ClearAsync(cancellationToken);
        public override int Read(byte[] buffer, int offset, int count) => _transport.Source.Read(buffer, offset, count);
        public override int Read(Span<byte> buffer) => _transport.Source.Read(buffer);
        public override int ReadByte() => _transport.Source.ReadByte();
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => _transport.Source.ReadAsync(buffer, offset, count, cancellationToken);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => _transport.Source.ReadAsync(buffer, cancellationToken);
        public override long Seek(long offset, SeekOrigin origin) => _transport.Source.Seek(offset, origin);
        public override void SetLength(long value) => _transport.Source.SetLength(value);
        public override void Write(byte[] buffer, int offset, int count) => _transport.Source.Write(buffer, offset, count);
        public override void Write(ReadOnlySpan<byte> buffer) => _transport.Source.Write(buffer);
        public override void WriteByte(byte value) => _transport.Source.WriteByte(value);
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => _transport.Source.WriteAsync(buffer, offset, count, cancellationToken);
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
            => _transport.Source.WriteAsync(buffer, cancellationToken);
        public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
            => _transport.Source.CopyToAsync(destination, bufferSize, cancellationToken);

        protected override void Dispose(bool disposing)
        {
            if (disposing) _transport.Dispose();
            base.Dispose(disposing);
        }

        public override ValueTask DisposeAsync()
        {
            GC.SuppressFinalize(this);
            return _transport.DisposeAsync();
        }
    }

    private sealed class OriginalAudioInStream : FluxerFramework.Audio.AudioInStream
    {
        private readonly OriginalTransport<Discord.Audio.AudioInStream> _transport;

        public OriginalAudioInStream(Discord.Audio.AudioInStream source, bool leaveOpen)
            => _transport = new(source, leaveOpen);

        public override int AvailableFrames => _transport.Source.AvailableFrames;

        public override async Task<FluxerFramework.Audio.RTPFrame> ReadFrameAsync(CancellationToken cancelToken)
            => (await _transport.Source.ReadFrameAsync(cancelToken).ConfigureAwait(false)).ToFluxer();

        public override bool TryReadFrame(CancellationToken cancelToken, out FluxerFramework.Audio.RTPFrame frame)
        {
            if (_transport.Source.TryReadFrame(cancelToken, out var original))
            {
                frame = original.ToFluxer();
                return true;
            }
            frame = default;
            return false;
        }

        public override bool CanRead => !_transport.IsDisposed && _transport.Source.CanRead;
        public override bool CanSeek => !_transport.IsDisposed && _transport.Source.CanSeek;
        public override bool CanWrite => !_transport.IsDisposed && _transport.Source.CanWrite;
        public override bool CanTimeout => !_transport.IsDisposed && _transport.Source.CanTimeout;
        public override long Length => _transport.Source.Length;
        public override long Position { get => _transport.Source.Position; set => _transport.Source.Position = value; }
        public override int ReadTimeout { get => _transport.Source.ReadTimeout; set => _transport.Source.ReadTimeout = value; }
        public override int WriteTimeout { get => _transport.Source.WriteTimeout; set => _transport.Source.WriteTimeout = value; }
        public override void WriteHeader(ushort seq, uint timestamp, bool missed) => _transport.Source.WriteHeader(seq, timestamp, missed);
        public override void Flush() => _transport.Source.Flush();
        public override Task FlushAsync(CancellationToken cancellationToken) => _transport.Source.FlushAsync(cancellationToken);
        public override Task ClearAsync(CancellationToken cancellationToken) => _transport.Source.ClearAsync(cancellationToken);
        public override int Read(byte[] buffer, int offset, int count) => _transport.Source.Read(buffer, offset, count);
        public override int Read(Span<byte> buffer) => _transport.Source.Read(buffer);
        public override int ReadByte() => _transport.Source.ReadByte();
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => _transport.Source.ReadAsync(buffer, offset, count, cancellationToken);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => _transport.Source.ReadAsync(buffer, cancellationToken);
        public override long Seek(long offset, SeekOrigin origin) => _transport.Source.Seek(offset, origin);
        public override void SetLength(long value) => _transport.Source.SetLength(value);
        public override void Write(byte[] buffer, int offset, int count) => _transport.Source.Write(buffer, offset, count);
        public override void Write(ReadOnlySpan<byte> buffer) => _transport.Source.Write(buffer);
        public override void WriteByte(byte value) => _transport.Source.WriteByte(value);
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => _transport.Source.WriteAsync(buffer, offset, count, cancellationToken);
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
            => _transport.Source.WriteAsync(buffer, cancellationToken);
        public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
            => _transport.Source.CopyToAsync(destination, bufferSize, cancellationToken);

        protected override void Dispose(bool disposing)
        {
            if (disposing) _transport.Dispose();
            base.Dispose(disposing);
        }

        public override ValueTask DisposeAsync()
        {
            GC.SuppressFinalize(this);
            return _transport.DisposeAsync();
        }
    }

    private sealed class OriginalAudioOutStream : FluxerFramework.Audio.AudioOutStream
    {
        private readonly OriginalTransport<Discord.Audio.AudioOutStream> _transport;

        public OriginalAudioOutStream(Discord.Audio.AudioOutStream source, bool leaveOpen)
            => _transport = new(source, leaveOpen);

        public override bool CanRead => !_transport.IsDisposed && _transport.Source.CanRead;
        public override bool CanSeek => !_transport.IsDisposed && _transport.Source.CanSeek;
        public override bool CanWrite => !_transport.IsDisposed && _transport.Source.CanWrite;
        public override bool CanTimeout => !_transport.IsDisposed && _transport.Source.CanTimeout;
        public override long Length => _transport.Source.Length;
        public override long Position { get => _transport.Source.Position; set => _transport.Source.Position = value; }
        public override int ReadTimeout { get => _transport.Source.ReadTimeout; set => _transport.Source.ReadTimeout = value; }
        public override int WriteTimeout { get => _transport.Source.WriteTimeout; set => _transport.Source.WriteTimeout = value; }
        public override void WriteHeader(ushort seq, uint timestamp, bool missed) => _transport.Source.WriteHeader(seq, timestamp, missed);
        public override void Flush() => _transport.Source.Flush();
        public override Task FlushAsync(CancellationToken cancellationToken) => _transport.Source.FlushAsync(cancellationToken);
        public override Task ClearAsync(CancellationToken cancellationToken) => _transport.Source.ClearAsync(cancellationToken);
        public override int Read(byte[] buffer, int offset, int count) => _transport.Source.Read(buffer, offset, count);
        public override int Read(Span<byte> buffer) => _transport.Source.Read(buffer);
        public override int ReadByte() => _transport.Source.ReadByte();
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => _transport.Source.ReadAsync(buffer, offset, count, cancellationToken);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => _transport.Source.ReadAsync(buffer, cancellationToken);
        public override long Seek(long offset, SeekOrigin origin) => _transport.Source.Seek(offset, origin);
        public override void SetLength(long value) => _transport.Source.SetLength(value);
        public override void Write(byte[] buffer, int offset, int count) => _transport.Source.Write(buffer, offset, count);
        public override void Write(ReadOnlySpan<byte> buffer) => _transport.Source.Write(buffer);
        public override void WriteByte(byte value) => _transport.Source.WriteByte(value);
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => _transport.Source.WriteAsync(buffer, offset, count, cancellationToken);
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
            => _transport.Source.WriteAsync(buffer, cancellationToken);
        public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
            => _transport.Source.CopyToAsync(destination, bufferSize, cancellationToken);

        protected override void Dispose(bool disposing)
        {
            if (disposing) _transport.Dispose();
            base.Dispose(disposing);
        }

        public override ValueTask DisposeAsync()
        {
            GC.SuppressFinalize(this);
            return _transport.DisposeAsync();
        }
    }

    private sealed class OriginalTransport<TStream>(TStream source, bool leaveOpen) : IDisposable, IAsyncDisposable
        where TStream : Discord.Audio.AudioStream
    {
        private int _disposed;

        public bool IsDisposed => Volatile.Read(ref _disposed) != 0;

        public TStream Source
        {
            get
            {
                ObjectDisposedException.ThrowIf(IsDisposed, this);
                return source;
            }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0 && !leaveOpen)
                source.Dispose();
        }

        public ValueTask DisposeAsync()
            => Interlocked.Exchange(ref _disposed, 1) == 0 && !leaveOpen ? source.DisposeAsync() : ValueTask.CompletedTask;
    }
}
