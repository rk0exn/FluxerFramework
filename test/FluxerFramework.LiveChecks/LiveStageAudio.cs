using FluxerFramework;
using FluxerFramework.WebSocket;

internal static class LiveStageAudio
{
    internal static async Task RunAsync(DiscordSocketClient sender, DiscordSocketClient listener, ulong guildId,
        ulong channelId, TimeSpan timeout)
    {
        using var deadline = new CancellationTokenSource(timeout);
        var token = deadline.Token;
        var source = sender.GetGuild(guildId).GetStageChannel(channelId);
        var target = listener.GetGuild(guildId).GetStageChannel(channelId);
        var speaker = source.Guild.CurrentUser;
        var audience = target.Guild.CurrentUser;
        var sourceGrant = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var targetGrant = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var connected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var received = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Task? reader = null;

        Task SourceGrant(SocketVoiceServer grant)
        {
            if (grant.ChannelId == channelId && !sourceGrant.TrySetResult(grant.Shard.HasValue))
                Console.WriteLine($"  refreshed stage grant (audience shard={grant.Shard.HasValue})");
            return Task.CompletedTask;
        }
        Task TargetGrant(SocketVoiceServer grant)
        {
            if (grant.ChannelId == channelId) targetGrant.TrySetResult(grant.Shard.HasValue);
            return Task.CompletedTask;
        }
        async Task WaitForAsync(Func<bool> condition)
        {
            while (!condition()) await Task.Delay(50, token);
        }

        sender.VoiceServerUpdated += SourceGrant;
        listener.VoiceServerUpdated += TargetGrant;
        try
        {
            Console.WriteLine("  stage audio connecting two listeners");
            var receiving = await target.ConnectAsync(selfDeaf: false).WaitAsync(token);
            receiving.StreamCreated += (userId, stream) =>
            {
                if (userId == speaker.Id)
                    reader = LiveAudioSignal.ReadAsync(stream, received, token);
                return Task.CompletedTask;
            };
            var sending = await source.ConnectAsync(selfDeaf: true).WaitAsync(token);
            sending.Connected += () =>
            {
                connected.TrySetResult();
                return Task.CompletedTask;
            };
            var fromShard = await sourceGrant.Task.WaitAsync(token);
            var toShard = await targetGrant.Task.WaitAsync(token);
            await WaitForAsync(() => speaker.VoiceChannelId == channelId && speaker.IsSuppressed &&
                audience.VoiceChannelId == channelId && audience.IsSuppressed);
            Console.WriteLine($"  stage audience shards: sender={fromShard}, listener={toShard}");
            await source.RequestToSpeakAsync().WaitAsync(token);
            await WaitForAsync(() => speaker.RequestToSpeakTimestamp.HasValue && speaker.IsSuppressed &&
                target.Guild.GetUser(speaker.Id)?.RequestToSpeakTimestamp != null);
            await source.ClearRequestToSpeakAsync().WaitAsync(token);
            await WaitForAsync(() => !speaker.RequestToSpeakTimestamp.HasValue && speaker.IsSuppressed &&
                target.Guild.GetUser(speaker.Id)?.RequestToSpeakTimestamp == null);
            Console.WriteLine("  stage hand raised and lowered on both sockets");
            await source.BecomeSpeakerAsync().WaitAsync(token);
            await WaitForAsync(() => source.IsSpeaker && target.Speakers.Any(user => user.Id == speaker.Id));
            if (fromShard) await connected.Task.WaitAsync(token);
            Console.WriteLine("  stage speaker role received, waiting for microphone permission");
            await WaitForAsync(() => source.CanPublishAudio);
            if (sending.ConnectionState != ConnectionState.Connected || target.IsSpeaker || target.CanPublishAudio)
                throw new InvalidOperationException("Invalid stage media state after promotion.");
            Console.WriteLine("  stage speaker promoted, publishing 440 Hz");
            using (var output = LiveAudioSignal.Create(sending))
            {
                await LiveAudioSignal.WriteAsync(output, token);
                await received.Task.WaitAsync(token);
            }
            await source.StopSpeakingAsync().WaitAsync(token);
            await WaitForAsync(() => speaker.IsSuppressed && !source.IsSpeaker && !source.CanPublishAudio &&
                !target.Speakers.Any(user => user.Id == speaker.Id));
            Console.WriteLine($"  stage {LiveAudioSignal.Format} 440 Hz reception and return to audience passed");
            // An audience member is not always visible in the other bot's member cache.
            var guest = await ((IGuild)source.Guild).GetUserAsync(audience.Id).WaitAsync(token)
                ?? throw new InvalidOperationException("Could not resolve the listener in the stage guild.");
            await source.MoveToSpeakerAsync(guest).WaitAsync(token);
            await WaitForAsync(() => target.CanPublishAudio && source.Speakers.Any(user => user.Id == guest.Id));
            await source.RemoveFromSpeakerAsync(guest).WaitAsync(token);
            await WaitForAsync(() => audience.IsSuppressed && !target.IsSpeaker && !source.Speakers.Any(user => user.Id == guest.Id));
            Console.WriteLine("  second bot promoted and demoted by the moderator");
        }
        finally
        {
            sender.VoiceServerUpdated -= SourceGrant;
            listener.VoiceServerUpdated -= TargetGrant;
            deadline.Cancel();
            try { await source.DisconnectAsync().WaitAsync(timeout); }
            finally
            {
                try { await target.DisconnectAsync().WaitAsync(timeout); }
                finally { if (reader != null) await reader.WaitAsync(timeout); }
            }
        }
        using var cleanup = new CancellationTokenSource(timeout);
        while (speaker.VoiceChannelId == channelId || audience.VoiceChannelId == channelId ||
               source.Guild.AudioClient != null || target.Guild.AudioClient != null)
            await Task.Delay(50, cleanup.Token);
        Console.WriteLine("  both stage connections released");
    }
}
