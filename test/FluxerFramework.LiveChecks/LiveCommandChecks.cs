using System.Collections.Concurrent;
using FluxerFramework;
using FluxerFramework.Commands;
using FluxerFramework.WebSocket;

/// <summary>Exercises the command pipeline only after messages arrive from the real Gateway.</summary>
internal static class LiveCommandChecks
{
    internal static async Task RunAsync(DiscordSocketClient bot1, DiscordSocketClient bot2,
        ITextChannel channel, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(bot1);
        ArgumentNullException.ThrowIfNull(bot2);
        ArgumentNullException.ThrowIfNull(channel);
        if (bot1.CurrentUser is null || bot2.CurrentUser is null || bot1.CurrentUser.Id == bot2.CurrentUser.Id)
            throw new InvalidOperationException("Command checks require two separately authenticated bots.");

        using var deadline = new CancellationTokenSource(timeout);
        var options = new RequestOptions { CancelToken = deadline.Token };
        var sender = await bot2.Rest.GetChannelAsync(channel.Id, options).WaitAsync(deadline.Token) as IMessageChannel
            ?? throw new InvalidOperationException("Bot 2 cannot fetch the command test channel.");
        var prefix = "!fluxerframework-live-" + Guid.NewGuid().ToString("N") + " ";
        const string quoted = "quoted 日本語 value";
        var replyText = "command-reply:" + prefix.TrimEnd() + ":42:" + quoted;
        var exceptionText = "intentional command failure:" + prefix.TrimEnd();
        var inputs = new[]
        {
            prefix + "gateway sum 41 \"" + quoted + "\"",
            prefix + "gateway sum not-an-integer \"" + quoted + "\"",
            prefix + "gateway explode",
            prefix + "gateway unknown"
        };
        var completions = inputs.ToDictionary(static text => text,
            static _ => new TaskCompletionSource<Observation>(TaskCreationOptions.RunContinuationsAsynchronously), StringComparer.Ordinal);
        var traces = new ConcurrentDictionary<ulong, ConcurrentQueue<string>>();
        var eventResults = new ConcurrentDictionary<ulong, IResult>();
        var processed = new ConcurrentDictionary<ulong, byte>();
        var pendingHandlers = new ConcurrentBag<Task>();
        var created = new ConcurrentBag<ulong>();
        var replySent = new TaskCompletionSource<ulong>(TaskCreationOptions.RunContinuationsAsynchronously);
        var replyReceived = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var expectedException = new InvalidOperationException(exceptionText);
        var sumCallbacks = 0;
        var throwingCallbacks = 0;
        var stopping = 0;

        using var commands = new CommandService(new CommandServiceConfig
        {
            DefaultRunMode = RunMode.Sync,
            ThrowOnError = false,
            CaseSensitiveCommands = true,
            IgnoreExtraArgs = false
        });
        await commands.CreateModuleAsync("gateway", module =>
        {
            module.AddCommand("sum", async (context, args, _, _) =>
            {
                ValidateContext(context);
                if (args.Length != 2 || args[0] is not int number || number != 41 ||
                    args[1] is not string text || text != quoted)
                    throw new InvalidOperationException("Gateway command binding lost its typed integer or quoted Unicode argument.");
                Interlocked.Increment(ref sumCallbacks);
                traces[context.Message.Id].Enqueue("callback");
                var reply = await context.Channel.SendMessageAsync(replyText, options: options,
                    allowedMentions: AllowedMentions.None).WaitAsync(deadline.Token);
                created.Add(reply.Id);
                replySent.TrySetResult(reply.Id);
            }, command => command.WithRunMode(RunMode.Sync)
                .AddParameter<int>("number", _ => { })
                .AddParameter<string>("text", _ => { }));
            module.AddCommand("explode", (context, _, _, _) =>
            {
                ValidateContext(context);
                Interlocked.Increment(ref throwingCallbacks);
                traces[context.Message.Id].Enqueue("callback");
                throw expectedException;
            }, command => command.WithRunMode(RunMode.Sync));
        });

        void ValidateContext(ICommandContext context)
        {
            if (context is not SocketCommandContext socket || !ReferenceEquals(socket.Client, bot1) ||
                context.Message is not SocketUserMessage || context.Channel.Id != channel.Id ||
                context.User.Id != bot2.CurrentUser.Id || context.Guild?.Id != channel.GuildId || socket.IsPrivate)
                throw new InvalidOperationException("The command context does not describe the actual scoped Gateway message and bot session.");
        }

        async Task FirstExecuted(Optional<CommandInfo> command, ICommandContext context, IResult result)
        {
            ValidateContext(context);
            var unknown = context.Message.Content == inputs[3];
            if (command.IsSpecified == unknown || !unknown && command.Value.Name != (context.Message.Content == inputs[2] ? "explode" : "sum"))
                throw new InvalidOperationException("CommandExecuted selected the wrong command or unknown-command state.");
            if (!eventResults.TryAdd(context.Message.Id, result))
                throw new InvalidOperationException("CommandExecuted was raised more than once for one request.");
            var trace = traces[context.Message.Id];
            trace.Enqueue("event-1-start");
            await Task.Yield();
            trace.Enqueue("event-1-finished");
        }

        Task SecondExecuted(Optional<CommandInfo> _, ICommandContext context, IResult result)
        {
            var trace = traces[context.Message.Id];
            if (trace.LastOrDefault() != "event-1-finished")
                throw new InvalidOperationException("CommandExecuted did not await its earlier asynchronous subscriber.");
            trace.Enqueue("event-2");
            return Task.CompletedTask;
        }

        async Task ExecuteGatewayAsync(SocketUserMessage message, TaskCompletionSource<Observation> completion)
        {
            try
            {
                var trace = traces.GetOrAdd(message.Id, static _ => new());
                trace.Enqueue("gateway");
                var argPos = 0;
                if (!message.HasStringPrefix(prefix, ref argPos) || argPos != prefix.Length)
                    throw new InvalidOperationException("The exact per-run prefix was not recognized.");
                var context = new SocketCommandContext(bot1, message);
                // This is deliberately the only ExecuteAsync call: its input is a real Gateway event.
                var result = await commands.ExecuteAsync(context, argPos, services: null!).WaitAsync(deadline.Token);
                if (trace.LastOrDefault() != "event-2" || !eventResults.TryGetValue(message.Id, out var observed) ||
                    observed.IsSuccess != result.IsSuccess || observed.Error != result.Error || observed.ErrorReason != result.ErrorReason)
                    throw new InvalidOperationException("ExecuteAsync returned before its result events completed or returned another result.");
                trace.Enqueue("execute-return");
                completion.TrySetResult(new(message.Id, result, trace.ToArray()));
            }
            catch (Exception error) { completion.TrySetException(error); }
        }

        Task Incoming(SocketMessage incoming)
        {
            // Bot messages are accepted solely for the selected sender/channel/prefix and finite input set.
            // The reply is authored by Bot 1 and therefore can never recursively enter this pipeline.
            if (Volatile.Read(ref stopping) != 0 || incoming is not SocketUserMessage message ||
                message.Channel.Id != channel.Id || message.Author.Id != bot2.CurrentUser.Id ||
                !completions.TryGetValue(message.Content, out var completion) || !processed.TryAdd(message.Id, 0))
                return Task.CompletedTask;
            var task = ExecuteGatewayAsync(message, completion);
            pendingHandlers.Add(task);
            return task;
        }

        Task ReplyIncoming(SocketMessage message)
        {
            if (message.Channel.Id == channel.Id && message.Author.Id == bot1.CurrentUser.Id && message.Content == replyText)
                replyReceived.TrySetResult(message);
            return Task.CompletedTask;
        }

        async Task<Observation> SendAsync(string input)
        {
            var sent = await sender.SendMessageAsync(input, options: options, allowedMentions: AllowedMentions.None)
                .WaitAsync(deadline.Token);
            created.Add(sent.Id);
            var observation = await completions[input].Task.WaitAsync(deadline.Token);
            if (observation.MessageId != sent.Id)
                throw new InvalidOperationException("The command result was correlated to another Gateway message.");
            return observation;
        }

        commands.CommandExecuted += FirstExecuted;
        commands.CommandExecuted += SecondExecuted;
        bot1.MessageReceived += Incoming;
        bot2.MessageReceived += ReplyIncoming;
        try
        {
            var success = await SendAsync(inputs[0]);
            Require(success.Result.IsSuccess, "The typed/quoted command did not succeed.");
            CheckTrace(success, hasCallback: true);
            var receivedReply = await replyReceived.Task.WaitAsync(deadline.Token);
            Require(receivedReply.Id == await replySent.Task.WaitAsync(deadline.Token), "Bot 2 did not receive the callback's actual reply.");
            var fetchedReply = await sender.GetMessageAsync(receivedReply.Id, CacheMode.AllowDownload, options).WaitAsync(deadline.Token);
            Require(fetchedReply?.Content == replyText, "The command reply was not persisted correctly by the real service.");

            var parse = await SendAsync(inputs[1]);
            Require(parse.Result.Error == CommandError.ParseFailed, "An invalid integer did not produce ParseFailed.");
            CheckTrace(parse, hasCallback: false);
            var failed = await SendAsync(inputs[2]);
            Require(failed.Result is ExecuteResult execution && execution.Error == CommandError.Exception &&
                ReferenceEquals(execution.Exception, expectedException) && execution.ErrorReason == exceptionText,
                "The throwing callback did not retain its original exception and expected failure result.");
            CheckTrace(failed, hasCallback: true);
            var unknown = await SendAsync(inputs[3]);
            Require(unknown.Result.Error == CommandError.UnknownCommand, "The unknown command did not produce UnknownCommand.");
            CheckTrace(unknown, hasCallback: false);
            Require(Volatile.Read(ref sumCallbacks) == 1 && Volatile.Read(ref throwingCallbacks) == 1 && processed.Count == 4 && eventResults.Count == 4,
                "The bounded command requests or callbacks were skipped, duplicated, or recursively executed.");
            Console.WriteLine("  real Gateway prefix routing, typed/quoted Commands, reply, parse/runtime/unknown failures and awaited result events passed (4 requests)");
        }
        finally
        {
            Interlocked.Exchange(ref stopping, 1);
            bot1.MessageReceived -= Incoming;
            bot2.MessageReceived -= ReplyIncoming;
            deadline.Cancel();
            await Task.WhenAll(pendingHandlers).WaitAsync(timeout);
            commands.CommandExecuted -= FirstExecuted;
            commands.CommandExecuted -= SecondExecuted;
            // All created messages are in the parent's temporary channel. Remove them now;
            // the parent's existing finally also deletes the whole channel on any failure.
            using var cleanup = new CancellationTokenSource(timeout);
            foreach (var messageId in created.Distinct())
                await channel.DeleteMessageAsync(messageId, new RequestOptions { CancelToken = cleanup.Token }).WaitAsync(cleanup.Token);
        }
    }

    private static void CheckTrace(Observation observation, bool hasCallback)
    {
        var expected = hasCallback
            ? new[] { "gateway", "callback", "event-1-start", "event-1-finished", "event-2", "execute-return" }
            : new[] { "gateway", "event-1-start", "event-1-finished", "event-2", "execute-return" };
        Require(observation.Trace.SequenceEqual(expected), "The real command callback/result-event completion order differs.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed record Observation(ulong MessageId, IResult Result, string[] Trace);
}
