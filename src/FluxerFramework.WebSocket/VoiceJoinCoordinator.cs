using System;
using System.Threading;
using System.Threading.Tasks;

namespace FluxerFramework.WebSocket;

// Opcode 12 contains no guild, channel or request id. Only one join may be
// waiting for a Gateway response per socket. LiveKit negotiation and waiting
// in the stage queue do not occupy that slot.
internal sealed class VoiceJoinCoordinator
{
    private sealed class Attempt(ulong guildId, ulong channelId)
    {
        internal readonly ulong GuildId = guildId;
        internal readonly ulong ChannelId = channelId;
        internal readonly TaskCompletionSource<int?> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private readonly SemaphoreSlim _slot = new(1, 1);
    private Attempt _pending;

    internal bool Refuse(VoiceStateUpdateException error)
        => Volatile.Read(ref _pending)?.Response.TrySetException(error) == true;

    internal bool Respond(ulong guildId, ulong channelId, int? retryAfterMs = null)
    {
        var pending = Volatile.Read(ref _pending);
        return pending != null && pending.GuildId == guildId && pending.ChannelId == channelId &&
            retryAfterMs is not < 0 && pending.Response.TrySetResult(retryAfterMs);
    }

    internal async Task JoinAsync(ulong guildId, ulong channelId, Func<Task> send, CancellationToken cancellationToken)
    {
        while (true)
        {
            int? retry;
            await _slot.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var attempt = new Attempt(guildId, channelId);
                Volatile.Write(ref _pending, attempt);
                await send().ConfigureAwait(false);
                retry = await attempt.Response.Task.WaitAsync(TimeSpan.FromSeconds(30), cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                Volatile.Write(ref _pending, null);
                _slot.Release();
            }
            if (retry == null) return;
            // The server reserves a place beyond this deadline. A queued
            // stage join is not a timed-out voice grant.
            await Task.Delay(TimeSpan.FromMilliseconds((long)retry.Value + Random.Shared.Next(251)), cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
