using System;
using System.Threading;

namespace FluxerFramework.WebSocket;

// The same connection ID can survive several full WebRTC restarts. Only
// the deadline belonging to the current restart may end the connection.
internal sealed class VoiceReconnectWindow
{
    internal sealed class Attempt(string connectionId)
    {
        internal string ConnectionId { get; } = connectionId;
    }

    private Attempt _pending;

    internal Attempt Begin(string connectionId)
    {
        ArgumentException.ThrowIfNullOrEmpty(connectionId);
        var next = new Attempt(connectionId);
        Volatile.Write(ref _pending, next);
        return next;
    }

    internal bool IsPending(string connectionId)
        => Volatile.Read(ref _pending) is { } current && current.ConnectionId == connectionId;

    internal void Confirm(string connectionId)
    {
        var current = Volatile.Read(ref _pending);
        if (current != null && current.ConnectionId == connectionId)
            Interlocked.CompareExchange(ref _pending, null, current);
    }

    internal bool Expire(Attempt expected)
        => expected != null && ReferenceEquals(Interlocked.CompareExchange(ref _pending, null, expected), expected);

    internal void Reset() => Volatile.Write(ref _pending, null);
}
