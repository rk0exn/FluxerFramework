using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using FluxerFramework;
using FluxerFramework.WebSocket;

/// <summary>Exercises planned Gateway stop/start against the real service without replacing either client.</summary>
internal static class LiveRecoveryChecks
{
    internal static async Task RunAsync(DiscordSocketClient bot1, DiscordSocketClient bot2,
        ITextChannel channel, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(bot1);
        ArgumentNullException.ThrowIfNull(bot2);
        ArgumentNullException.ThrowIfNull(channel);
        if (timeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(timeout));
        if (ReferenceEquals(bot1, bot2) || bot1.CurrentUser is null || bot2.CurrentUser is null ||
            bot1.CurrentUser.Id == bot2.CurrentUser.Id)
            throw new InvalidOperationException("Recovery checks need two distinct, authenticated bots.");
        RequireConnected(bot1, bot1.CurrentUser.Id);
        RequireConnected(bot2, bot2.CurrentUser.Id);
        if (bot2.GetGuild(channel.GuildId) is null)
            throw new InvalidOperationException("Bot 2 does not have the scoped recovery guild.");

        var firstId = bot1.CurrentUser.Id;
        var secondId = bot2.CurrentUser.Id;
        var nonce = "fluxerframework-recovery:" + Guid.NewGuid().ToString("N");
        var expectedAtFirst = new ConcurrentDictionary<string, TaskCompletionSource<SocketMessage>>(StringComparer.Ordinal);
        var expectedAtSecond = new ConcurrentDictionary<string, TaskCompletionSource<SocketMessage>>(StringComparer.Ordinal);
        var deliveries = new ConcurrentDictionary<string, int>(StringComparer.Ordinal);
        var sentMessages = new List<IUserMessage>();
        var failures = new List<Exception>();
        var connectedCount = 0;
        var disconnectedCount = 0;
        var readyCount = 0;
        var invalidSessionCount = 0;
        TaskCompletionSource? currentConnected = null;
        TaskCompletionSource? currentDisconnected = null;
        TaskCompletionSource? currentReady = null;
        var budget = TimeSpan.FromTicks(Math.Min(timeout.Ticks, TimeSpan.FromMinutes(1).Ticks) * 2);
        using var deadline = new CancellationTokenSource(budget);
        var options = new RequestOptions
        {
            CancelToken = deadline.Token,
            Timeout = (int)Math.Clamp(timeout.TotalMilliseconds, 1, int.MaxValue)
        };

        Task OnConnected()
        {
            Interlocked.Increment(ref connectedCount);
            Volatile.Read(ref currentConnected)?.TrySetResult();
            return Task.CompletedTask;
        }
        Task OnDisconnected(Exception error)
        {
            Interlocked.Increment(ref disconnectedCount);
            var pending = Volatile.Read(ref currentDisconnected);
            if (error is null) pending?.TrySetResult();
            else pending?.TrySetException(error);
            return Task.CompletedTask;
        }
        Task OnReady()
        {
            Interlocked.Increment(ref readyCount);
            Volatile.Read(ref currentReady)?.TrySetResult();
            return Task.CompletedTask;
        }
        Task OnLog(LogMessage message)
        {
            if (message.Message == "Failed to resume previous session") Interlocked.Increment(ref invalidSessionCount);
            return Task.CompletedTask;
        }
        Task Observe(SocketMessage message, ulong author,
            ConcurrentDictionary<string, TaskCompletionSource<SocketMessage>> expected)
        {
            if (message.Channel.Id != channel.Id || message.Author.Id != author ||
                !expected.TryGetValue(message.Content, out var pending))
                return Task.CompletedTask;
            deliveries.AddOrUpdate(message.Content, 1, static (_, count) => count + 1);
            pending.TrySetResult(message);
            return Task.CompletedTask;
        }
        Task OnFirstMessage(SocketMessage message) => Observe(message, secondId, expectedAtFirst);
        Task OnSecondMessage(SocketMessage message) => Observe(message, firstId, expectedAtSecond);

        // These exact subscriptions remain in place across both stop/start cycles.
        bot2.Connected += OnConnected;
        bot2.Disconnected += OnDisconnected;
        bot2.Ready += OnReady;
        bot2.Log += OnLog;
        bot1.MessageReceived += OnFirstMessage;
        bot2.MessageReceived += OnSecondMessage;
        try
        {
            for (var cycle = 1; cycle <= 2; cycle++)
            {
                RequireConnected(bot1, firstId);
                RequireConnected(bot2, secondId);
                var disconnected = NewSignal();
                var connected = NewSignal();
                var ready = NewSignal();
                Volatile.Write(ref currentDisconnected, disconnected);
                Volatile.Write(ref currentConnected, connected);
                Volatile.Write(ref currentReady, ready);

                // StopAsync requests cancellation; the Disconnected event proves
                // that the old Gateway connection has actually shut down.
                await bot2.StopAsync().WaitAsync(deadline.Token);
                await disconnected.Task.WaitAsync(deadline.Token);
                if (bot2.ConnectionState != ConnectionState.Disconnected || bot2.LoginState != LoginState.LoggedIn)
                    throw new InvalidOperationException("Gateway stop did not retain the authenticated, disconnected client.");
                if (Volatile.Read(ref disconnectedCount) != cycle)
                    throw new InvalidOperationException("An unexpected additional Gateway disconnection occurred.");

                // No LoginAsync, client replacement, or event resubscription.
                await bot2.StartAsync().WaitAsync(deadline.Token);
                await connected.Task.WaitAsync(deadline.Token);
                await ready.Task.WaitAsync(deadline.Token);
                RequireConnected(bot2, secondId);
                if (Volatile.Read(ref connectedCount) != cycle)
                    throw new InvalidOperationException("An unexpected additional Gateway connection occurred.");

                var pingText = nonce + ":ping:" + cycle;
                var replyText = nonce + ":reply:" + cycle;
                var pingReceived = NewMessageSignal();
                var replyReceived = NewMessageSignal();
                if (!expectedAtSecond.TryAdd(pingText, pingReceived) || !expectedAtFirst.TryAdd(replyText, replyReceived))
                    throw new InvalidOperationException("Recovery message identifiers were reused.");
                var secondChannel = await bot2.Rest.GetChannelAsync(channel.Id, options).WaitAsync(deadline.Token) as IMessageChannel
                    ?? throw new InvalidOperationException("Bot 2 could not fetch the recovery channel after restarting.");
                var ping = await channel.SendMessageAsync(pingText, options: options).WaitAsync(deadline.Token);
                sentMessages.Add(ping);
                var receivedPing = await pingReceived.Task.WaitAsync(deadline.Token);
                CheckMessage(receivedPing, ping.Id, firstId, channel.Id, pingText);
                var reply = await secondChannel.SendMessageAsync(replyText, options: options).WaitAsync(deadline.Token);
                sentMessages.Add(reply);
                var receivedReply = await replyReceived.Task.WaitAsync(deadline.Token);
                CheckMessage(receivedReply, reply.Id, secondId, channel.Id, replyText);
                RequireConnected(bot1, firstId);
                RequireConnected(bot2, secondId);
                if (bot2.GetGuild(channel.GuildId)?.IsConnected != true)
                    throw new InvalidOperationException("The scoped guild was not restored as connected.");
                Console.WriteLine($"  Gateway stop/start cycle {cycle}: retained login, handshake and bidirectional messages passed");
            }

            // Detect replay/duplicate delivery during a bounded observation
            // window; this does not claim exactly-once delivery indefinitely.
            await Task.Delay(TimeSpan.FromSeconds(2), deadline.Token);
            foreach (var text in expectedAtFirst.Keys.Concat(expectedAtSecond.Keys))
                if (!deliveries.TryGetValue(text, out var count) || count != 1)
                    throw new InvalidOperationException("Recovery observed a missing or duplicate scoped Gateway message.");
            if (Volatile.Read(ref connectedCount) != 2 || Volatile.Read(ref disconnectedCount) != 2)
                throw new InvalidOperationException("Gateway lifecycle event counts changed during recovery observation.");
            if (Volatile.Read(ref readyCount) != 2 || Volatile.Read(ref invalidSessionCount) != 0)
                throw new InvalidOperationException("A normal restart should identify anew without attempting to resume the closed session.");
            Console.WriteLine("  Gateway recovery: two clean new sessions, no invalid resume, preserved subscribers and four single deliveries passed");
        }
        catch (Exception error) { failures.Add(error); }
        finally
        {
            bot2.Connected -= OnConnected;
            bot2.Disconnected -= OnDisconnected;
            bot2.Ready -= OnReady;
            bot2.Log -= OnLog;
            bot1.MessageReceived -= OnFirstMessage;
            bot2.MessageReceived -= OnSecondMessage;
            try
            {
                if (bot2.LoginState == LoginState.LoggedIn && bot2.ConnectionState != ConnectionState.Connected)
                    await RestoreConnectedAsync(bot2, secondId, timeout);
            }
            catch (Exception error) { failures.Add(new InvalidOperationException("Bot 2 could not be restored after the recovery check.", error)); }
            using var cleanup = new CancellationTokenSource(timeout);
            foreach (var message in sentMessages)
            {
                try { await message.DeleteAsync(new RequestOptions { CancelToken = cleanup.Token }).WaitAsync(cleanup.Token); }
                catch (Exception error) { failures.Add(new InvalidOperationException("A scoped recovery message could not be removed.", error)); }
            }
        }
        if (failures.Count == 1) ExceptionDispatchInfo.Capture(failures[0]).Throw();
        if (failures.Count > 1) throw new AggregateException("Gateway recovery or its cleanup failed.", failures);
    }

    private static TaskCompletionSource NewSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
    private static TaskCompletionSource<SocketMessage> NewMessageSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    private static void RequireConnected(DiscordSocketClient client, ulong userId)
    {
        if (client.ConnectionState != ConnectionState.Connected || client.LoginState != LoginState.LoggedIn || client.CurrentUser?.Id != userId)
            throw new InvalidOperationException("The expected authenticated Gateway connection is not active.");
    }

    private static void CheckMessage(SocketMessage actual, ulong messageId, ulong authorId, ulong channelId, string content)
    {
        if (actual.Id != messageId || actual.Author.Id != authorId || actual.Channel.Id != channelId || actual.Content != content)
            throw new InvalidOperationException("A post-restart Gateway message had a different identity, author, channel or content.");
    }

    internal static async Task RestoreConnectedAsync(DiscordSocketClient client, ulong userId, TimeSpan timeout)
    {
        using var deadline = new CancellationTokenSource(timeout);
        await client.StopAsync().WaitAsync(deadline.Token);
        while (client.ConnectionState != ConnectionState.Disconnected)
            await Task.Delay(25, deadline.Token);
        var connected = NewSignal();
        Task OnConnected() { connected.TrySetResult(); return Task.CompletedTask; }
        client.Connected += OnConnected;
        try
        {
            await client.StartAsync().WaitAsync(deadline.Token);
            await connected.Task.WaitAsync(deadline.Token);
            RequireConnected(client, userId);
        }
        finally { client.Connected -= OnConnected; }
    }
}
