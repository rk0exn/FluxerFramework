using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using FluxerFramework;
using FluxerFramework.WebSocket;

/// <summary>Exercises an actual resumable Gateway close and server replay with two real bots.</summary>
internal static class LiveResumeChecks
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_sessionId")]
    private static extern ref string? SessionId(DiscordSocketClient client);

    internal static async Task RunAsync(DiscordSocketClient bot1, DiscordSocketClient bot2,
        ITextChannel channel, LiveGatewayTransportController transport, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(bot1);
        ArgumentNullException.ThrowIfNull(bot2);
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(transport);
        if (timeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(timeout));
        if (bot1.ConnectionState != ConnectionState.Connected || bot2.ConnectionState != ConnectionState.Connected ||
            bot1.CurrentUser is null || bot2.CurrentUser is null || bot1.CurrentUser.Id == bot2.CurrentUser.Id)
            throw new InvalidOperationException("Resume checks need two distinct, connected bots.");

        var session = SessionId(bot2);
        if (string.IsNullOrEmpty(session)) throw new InvalidOperationException("The Gateway did not expose a resumable session.");
        var firstId = bot1.CurrentUser.Id;
        var secondId = bot2.CurrentUser.Id;
        var text = "fluxerframework-resume:" + Guid.NewGuid().ToString("N");
        var replayed = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var resumed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var connected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var rejected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var readyCount = 0;
        var deliveryCount = 0;
        IUserMessage? sent = null;
        var interrupted = false;
        var notified = false;
        var failures = new List<Exception>();
        using var deadline = new CancellationTokenSource(timeout);
        var options = new RequestOptions { CancelToken = deadline.Token, Timeout = (int)Math.Clamp(timeout.TotalMilliseconds, 1, int.MaxValue) };

        Task OnMessage(SocketMessage message)
        {
            if (message.Channel.Id == channel.Id && message.Author.Id == firstId && message.Content == text)
            {
                Interlocked.Increment(ref deliveryCount);
                replayed.TrySetResult(message);
            }
            return Task.CompletedTask;
        }
        Task OnReady() { Interlocked.Increment(ref readyCount); return Task.CompletedTask; }
        Task OnConnected() { connected.TrySetResult(); return Task.CompletedTask; }
        Task OnLog(LogMessage message)
        {
            if (message.Message == "Resumed previous session") resumed.TrySetResult();
            else if (message.Message == "Failed to resume previous session") rejected.TrySetResult();
            return Task.CompletedTask;
        }

        bot2.MessageReceived += OnMessage;
        bot2.Ready += OnReady;
        bot2.Connected += OnConnected;
        bot2.Log += OnLog;
        try
        {
            // Close the actual transport with Fluxer's resumable code. Do not notify
            // the SDK until after the peer has sent the message while it is offline.
            interrupted = true;
            await transport.CloseResumableAsync().WaitAsync(deadline.Token);
            await Task.Delay(250, deadline.Token);
            sent = await channel.SendMessageAsync(text, options: options).WaitAsync(deadline.Token);
            await transport.ReportInterruptedAsync().WaitAsync(deadline.Token);
            notified = true;

            var success = Task.WhenAll(replayed.Task, resumed.Task, connected.Task);
            if (await Task.WhenAny(success, rejected.Task).WaitAsync(deadline.Token) == rejected.Task)
                throw new InvalidOperationException("Fluxer rejected the resumable Gateway session.");
            await success.WaitAsync(deadline.Token);
            var actual = await replayed.Task;
            if (actual.Id != sent.Id || actual.Channel.Id != channel.Id || actual.Author.Id != firstId || actual.Content != text)
                throw new InvalidOperationException("The replayed message did not match the message sent during the interruption.");
            if (!string.Equals(session, SessionId(bot2), StringComparison.Ordinal) ||
                bot2.LoginState != LoginState.LoggedIn || bot2.ConnectionState != ConnectionState.Connected ||
                bot2.CurrentUser?.Id != secondId)
                throw new InvalidOperationException("The original authenticated Gateway session was not retained.");
            await Task.Delay(TimeSpan.FromSeconds(2), deadline.Token);
            if (Volatile.Read(ref readyCount) != 0 || Volatile.Read(ref deliveryCount) != 1)
                throw new InvalidOperationException("Resume produced a fresh READY or a duplicate replay within the observation window.");
            Console.WriteLine("  Gateway resumable close: same session, RESUMED and one offline message replay passed");
        }
        catch (Exception error) { failures.Add(error); }
        finally
        {
            if (interrupted && !notified)
            {
                try { await transport.ReportInterruptedAsync().WaitAsync(timeout); }
                catch (Exception error) { failures.Add(new InvalidOperationException("Could not report the test interruption.", error)); }
            }
            bot2.MessageReceived -= OnMessage;
            bot2.Ready -= OnReady;
            bot2.Connected -= OnConnected;
            bot2.Log -= OnLog;
            try
            {
                if (bot2.LoginState == LoginState.LoggedIn && bot2.ConnectionState != ConnectionState.Connected)
                    await LiveRecoveryChecks.RestoreConnectedAsync(bot2, secondId, timeout);
            }
            catch (Exception error) { failures.Add(new InvalidOperationException("Bot 2 could not be restored after the resume check.", error)); }
            if (sent is not null)
            {
                try { await sent.DeleteAsync().WaitAsync(timeout); }
                catch (Exception error) { failures.Add(new InvalidOperationException("The resume test message could not be removed.", error)); }
            }
        }
        if (failures.Count == 1) ExceptionDispatchInfo.Capture(failures[0]).Throw();
        if (failures.Count > 1) throw new AggregateException("Gateway resume or its cleanup failed.", failures);
    }
}
