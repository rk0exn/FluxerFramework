using System.Reflection;
using FluxerFramework;
using FluxerFramework.Audio;
using FluxerFramework.WebSocket;
using SimulateScenarioKind = LiveKit.Proto.SimulateScenarioKind;
using LiveKit.Rtc;

internal static class LiveVoiceRecovery
{
    // The transport simulation is a test hook from LiveKit. Keep access to
    // the underlying room out of the SDK's public API and the shipping packages.
    private static Room GetRoom(IAudioClient client)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var session = client.GetType().GetField("_session", flags)?.GetValue(client)
            ?? throw new InvalidOperationException("The LiveKit session is not active.");
        return session.GetType().GetField("Room", flags)?.GetValue(session) as Room
            ?? throw new InvalidOperationException("The LiveKit room is not available.");
    }

    internal static async Task RunAsync(IGuild guild, DiscordSocketClient sender, DiscordSocketClient receiver,
        LiveGatewayTransportController transport, TimeSpan timeout)
    {
        var source = sender.GetGuild(guild.Id);
        var target = receiver.GetGuild(guild.Id);
        var voice = await guild.CreateVoiceChannelAsync("fluxerframework-recovery-voice").WaitAsync(timeout);
        IVoiceChannel? other = null;
        ITextChannel? text = null;
        try
        {
            other = await guild.CreateVoiceChannelAsync("fluxerframework-recovery-move").WaitAsync(timeout);
            text = await guild.CreateTextChannelAsync("fluxerframework-recovery-text").WaitAsync(timeout);
            using var deadline = new CancellationTokenSource(timeout * 5);
            var token = deadline.Token;
            while (source.GetVoiceChannel(voice.Id) == null || target.GetVoiceChannel(voice.Id) == null ||
                   target.GetVoiceChannel(other.Id) == null || target.GetTextChannel(text.Id) == null)
                await Task.Delay(50, token);
            Task OnVoice(SocketUser user, SocketVoiceState before, SocketVoiceState after)
            {
                if (user.Id == sender.CurrentUser.Id || user.Id == receiver.CurrentUser.Id)
                {
                    string Location(ulong? id) => id == voice.Id ? "original" : id == other.Id ? "other" : id == null ? "none" : "unrelated";
                    Console.WriteLine($"  Gateway {(user.Id == sender.CurrentUser.Id ? "sender" : "listener")}: {Location(before.VoiceChannelId)} -> {Location(after.VoiceChannelId)}, same connection={before.ConnectionId == after.ConnectionId}");
                }
                return Task.CompletedTask;
            }
            Task OnGrant(SocketVoiceServer grant)
            {
                Console.WriteLine($"  Gateway voice grant, moved={grant.ChannelId == other.Id}");
                return Task.CompletedTask;
            }

            var from = source.GetVoiceChannel(voice.Id);
            var to = target.GetVoiceChannel(voice.Id);
            try
            {
                sender.UserVoiceStateUpdated += OnVoice;
                receiver.VoiceServerUpdated += OnGrant;
                var receiving = await to.ConnectAsync(selfDeaf: false).WaitAsync(timeout, token);
                var sending = await from.ConnectAsync(selfDeaf: true).WaitAsync(timeout, token);
                using var output = LiveAudioSignal.Create(sending);
                var mic = GetRoom(sending);
                var listener = GetRoom(receiving);
                int streamsCreated = 0, streamsDestroyed = 0;
                var senderId = sender.CurrentUser.Id;
                receiving.StreamCreated += (id, _) =>
                {
                    if (id == senderId) Interlocked.Increment(ref streamsCreated);
                    return Task.CompletedTask;
                };
                receiving.StreamDestroyed += id =>
                {
                    if (id == senderId) Interlocked.Increment(ref streamsDestroyed);
                    return Task.CompletedTask;
                };
                // The media grant can be used before the Gateway delivers the
                // corresponding voice state. Wait for both independent caches.
                using var initial = new CancellationTokenSource(timeout);
                while (source.CurrentUser.VoiceChannelId != voice.Id || target.CurrentUser.VoiceChannelId != voice.Id)
                    await Task.Delay(50, initial.Token);
                var originalSender = source.CurrentUser.VoiceState?.ConnectionId;
                var originalListener = target.CurrentUser.VoiceState?.ConnectionId;
                if (string.IsNullOrEmpty(originalSender) || string.IsNullOrEmpty(originalListener))
                    throw new InvalidOperationException("The initial voice connection IDs are missing.");
                int disconnects = 0;
                sending.Disconnected += e =>
                {
                    Console.WriteLine($"  sender audio disconnected ({e?.GetType().Name ?? "clean"})");
                    Interlocked.Increment(ref disconnects);
                    return Task.CompletedTask;
                };
                receiving.Disconnected += e =>
                {
                    Console.WriteLine($"  listener audio disconnected ({e?.GetType().Name ?? "clean"})");
                    Interlocked.Increment(ref disconnects);
                    return Task.CompletedTask;
                };

                async Task SignalAsync(int hz)
                {
                    if (!ReferenceEquals(sending, source.AudioClient) || !ReferenceEquals(receiving, target.AudioClient)
                        || sending.ConnectionState != ConnectionState.Connected || receiving.ConnectionState != ConnectionState.Connected)
                        throw new InvalidOperationException("The original audio clients did not survive recovery.");
                    using var window = CancellationTokenSource.CreateLinkedTokenSource(token);
                    window.CancelAfter(TimeSpan.FromSeconds(15));
                    var proof = ReadSignalAsync(receiving, senderId, hz, window.Token);
                    try
                    {
                        await LiveAudioSignal.WriteAsync(output, window.Token, hz);
                        await proof;
                    }
                    finally
                    {
                        window.Cancel();
                        try { await proof; } catch (OperationCanceledException) when (window.IsCancellationRequested) { }
                    }
                    Console.WriteLine($"  received {hz} Hz on the original audio clients");
                }

                await SignalAsync(440);
                Console.WriteLine("  resuming the listener Gateway with published audio");
                await LiveResumeChecks.RunAsync(sender, receiver, text, transport, timeout);
                if (!ReferenceEquals(target, receiver.GetGuild(guild.Id)) || !ReferenceEquals(listener, GetRoom(receiving)))
                    throw new InvalidOperationException("The Gateway resume replaced the listener's guild or room.");
                await SignalAsync(660);

                await ReconnectAsync(sending, mic, SimulateScenarioKind.SimulateSignalReconnect, 0, timeout, token);
                await SignalAsync(880);

                var member = await ((IGuild)source).GetUserAsync(receiver.CurrentUser.Id).WaitAsync(timeout, token)
                    ?? throw new InvalidOperationException("The receiving bot was not found.");
                async Task MoveAsync(IVoiceChannel destination)
                {
                    var reconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    Task OnConnected() { reconnected.TrySetResult(); return Task.CompletedTask; }
                    Task OnLeft(Exception error)
                    {
                        reconnected.TrySetException(new InvalidOperationException("Audio disconnected during the moderator move.", error));
                        return Task.CompletedTask;
                    }
                    receiving.Disconnected += OnLeft;
                    receiving.Connected += OnConnected;
                    try
                    {
                        await member.ModifyAsync(p => p.ChannelId = destination.Id).WaitAsync(timeout, token);
                        await reconnected.Task.WaitAsync(timeout, token);
                        while (target.CurrentUser.VoiceChannelId != destination.Id)
                            await Task.Delay(50, token);
                    }
                    finally
                    {
                        receiving.Connected -= OnConnected;
                        receiving.Disconnected -= OnLeft;
                    }
                }
                Console.WriteLine("  moving the listener to the second room and back");
                await MoveAsync(other);
                await MoveAsync(voice);
                await SignalAsync(1100);
                Console.WriteLine("  post-resume voice grants and moderator moves passed");
                await ReconnectAsync(sending, mic, SimulateScenarioKind.SimulateFullReconnect, 1, timeout, token);
                await SignalAsync(1320);
                await ReconnectAsync(receiving, GetRoom(receiving), SimulateScenarioKind.SimulateFullReconnect, 0, timeout, token);
                await SignalAsync(1540);
                if (Volatile.Read(ref disconnects) != 0)
                    throw new InvalidOperationException("A temporary reconnect raised a terminal audio disconnect.");
                Console.WriteLine("  both RTC full reconnects passed");

                // Exercise finalization of old subscriptions before native Room.close.
                GC.Collect();
                GC.WaitForPendingFinalizers();

                // Outlast both Gateway leave deadlines. A late timeout must not
                // end a recovered room, even if the connection ID is reused.
                await Task.Delay(TimeSpan.FromSeconds(16), token);
                if (source.CurrentUser.VoiceState?.ConnectionId != originalSender ||
                    target.CurrentUser.VoiceState?.ConnectionId != originalListener ||
                    source.CurrentUser.VoiceChannelId != voice.Id || target.CurrentUser.VoiceChannelId != voice.Id)
                    throw new InvalidOperationException("The recovered voice connection IDs or channels changed.");
                await SignalAsync(1760);
                Console.WriteLine("  both Gateway connection IDs retained after the recovery deadlines");

                var offline = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var online = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                Task OnOffline(Exception error) { offline.TrySetResult(); return Task.CompletedTask; }
                Task OnOnline() { online.TrySetResult(); return Task.CompletedTask; }
                receiver.Disconnected += OnOffline;
                receiver.Connected += OnOnline;
                try
                {
                    await transport.CloseResumableAsync().WaitAsync(timeout, token);
                    await transport.ReportInterruptedAsync().WaitAsync(timeout, token);
                    await offline.Task.WaitAsync(timeout, token);
                    await to.DisconnectAsync().WaitAsync(timeout, token);
                    if (target.AudioClient != null)
                        throw new InvalidOperationException("The local RTC listener survived an explicit offline leave.");
                    await online.Task.WaitAsync(timeout, token);
                    if (!ReferenceEquals(target, receiver.GetGuild(guild.Id)))
                        throw new InvalidOperationException("The listener could not resume its original Gateway session.");
                    using var leaveWindow = new CancellationTokenSource(TimeSpan.FromSeconds(8));
                    while (target.CurrentUser.VoiceChannelId != null || source.GetUser(receiver.CurrentUser.Id)?.VoiceChannelId != null)
                        await Task.Delay(50, leaveWindow.Token);
                    if (!ReferenceEquals(source.AudioClient, sending) || sending.ConnectionState != ConnectionState.Connected)
                        throw new InvalidOperationException("The sender was also disconnected by the listener's deferred leave.");
                    while (Volatile.Read(ref streamsCreated) != Volatile.Read(ref streamsDestroyed) ||
                           Volatile.Read(ref disconnects) == 0)
                        await Task.Delay(50, leaveWindow.Token);
                    if (disconnects != 1 || streamsCreated == 0 || receiving.GetStreams().Count != 0)
                        throw new InvalidOperationException("Unexpected stream lifetimes or duplicate terminal disconnect.");
                    Console.WriteLine($"  listener input streams created={streamsCreated}, destroyed={streamsDestroyed}");
                    Console.WriteLine("  offline leave and same-session Gateway resume passed");
                }
                finally
                {
                    receiver.Disconnected -= OnOffline;
                    receiver.Connected -= OnOnline;
                }
            }
            finally
            {
                sender.UserVoiceStateUpdated -= OnVoice;
                receiver.VoiceServerUpdated -= OnGrant;
                try { await from.DisconnectAsync().WaitAsync(timeout); }
                finally { await to.DisconnectAsync().WaitAsync(timeout); }
            }
            using var cleanup = new CancellationTokenSource(timeout);
            while (source.AudioClient != null || target.AudioClient != null ||
                   source.CurrentUser.VoiceChannelId != null || target.CurrentUser.VoiceChannelId != null)
                await Task.Delay(50, cleanup.Token);
            transport.VerifyGeneratedVoiceEvents(1);
            Console.WriteLine("  recovered clients released and voice caches cleared");
        }
        finally
        {
            try { if (text != null) await text.DeleteAsync().WaitAsync(timeout); }
            finally
            {
                try { if (other != null) await other.DeleteAsync().WaitAsync(timeout); }
                finally { await voice.DeleteAsync().WaitAsync(timeout); }
            }
        }
    }

    private static async Task ReadSignalAsync(IAudioClient client, ulong sender, int frequency, CancellationToken token)
    {
        while (true)
        {
            if (!client.GetStreams().TryGetValue(sender, out var input))
            {
                await Task.Delay(20, token);
                continue;
            }
            int matches = 0;
            try
            {
                while (true)
                {
                    var frame = await input.ReadFrameAsync(token);
                    if (!frame.Missed && LiveAudioSignal.ContainsTone(frame.Payload, frequency) && ++matches >= 5)
                        return;
                }
            }
            catch (EndOfStreamException) { await Task.Delay(20, token); }
        }
    }

    private static async Task ReconnectAsync(IAudioClient client, Room room, SimulateScenarioKind scenario,
        int expectedPublications, TimeSpan timeout, CancellationToken token)
    {
        Console.WriteLine($"  exercising {scenario}, expected republished tracks={expectedPublications}");
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int reconnecting = 0, republished = 0, reconnected = 0;
        Task OnConnected()
        {
            Interlocked.Increment(ref reconnected);
            done.TrySetResult();
            return Task.CompletedTask;
        }
        client.Connected += OnConnected;
        void OnStarting(object? _, EventArgs e)
        {
            Console.WriteLine($"  RTC reconnecting, managed state={client.ConnectionState}");
            if (client.ConnectionState == ConnectionState.Connecting)
                Interlocked.Increment(ref reconnecting);
        }
        void OnRepublished(object? _, LocalTrackRepublishedEventArgs e)
        {
            Console.WriteLine("  RTC track republished");
            Interlocked.Increment(ref republished);
        }
        void OnRecovered(object? _, EventArgs e)
            => Console.WriteLine($"  RTC reconnected, managed state={client.ConnectionState}");
        Task OnDisconnected(Exception? reason)
        {
            done.TrySetException(new InvalidOperationException($"Terminal disconnect during {scenario}.", reason));
            return Task.CompletedTask;
        }
        void OnEnded(object? _, LiveKit.Proto.DisconnectReason reason)
            => Console.WriteLine($"  RTC ended ({reason})");
        room.Disconnected += OnEnded;
        client.Disconnected += OnDisconnected;
        room.Reconnected += OnRecovered;
        room.Reconnecting += OnStarting;
        room.LocalTrackRepublished += OnRepublished;
        try
        {
            await room.SimulateScenarioAsync(scenario, token).WaitAsync(timeout, token);
            try { await done.Task.WaitAsync(timeout, token); }
            catch (TimeoutException)
            {
                Console.WriteLine($"  timed out during {scenario}, starting={reconnecting}, connected={reconnected}, republished={republished}, room={room.IsConnected}, client={client.ConnectionState}");
                throw;
            }
            if (reconnecting != 1 || reconnected != 1 || republished != expectedPublications ||
                !ReferenceEquals(GetRoom(client), room) || client.ConnectionState != ConnectionState.Connected)
                throw new InvalidOperationException($"Unexpected recovery counts: {reconnecting}/{reconnected}, publications={republished}.");
            Console.WriteLine($"  {scenario} recovered, republished tracks={republished}");
        }
        finally
        {
            room.Disconnected -= OnEnded;
            client.Disconnected -= OnDisconnected;
            room.Reconnected -= OnRecovered;
            room.LocalTrackRepublished -= OnRepublished;
            room.Reconnecting -= OnStarting;
            client.Connected -= OnConnected;
        }
    }
}
