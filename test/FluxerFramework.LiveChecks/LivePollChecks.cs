using FluxerFramework;
using FluxerFramework.Net;
using FluxerFramework.WebSocket;

internal static class LivePollChecks
{
    internal static async Task<bool> RunAsync(DiscordSocketClient author, DiscordSocketClient observer,
        ITextChannel channel, TimeSpan timeout, bool anonymous = false)
    {
        var visibility = anonymous ? PollResultsVisibility.AfterEnd : PollResultsVisibility.Always;
        var question = "FluxerFramework poll " + Guid.NewGuid().ToString("N");
        var created = new TaskCompletionSource<SocketUserMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var finalized = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var outcome = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IUserMessage? sent = null;
        Task OnReceived(SocketMessage msg)
        {
            if (msg.Channel.Id != channel.Id || msg.Author.Id != author.CurrentUser.Id)
                return Task.CompletedTask;
            if (msg is SocketUserMessage message && message.Poll?.Question.Text == question)
                created.TrySetResult(message);
            if (msg.Type == MessageType.PollResult && sent != null && msg.Reference?.MessageId.GetValueOrDefault() == sent.Id)
            {
                var embed = msg.Embeds.SingleOrDefault();
                if (embed?.Type == EmbedType.PollResult &&
                    embed.Fields.Any(field => field.Name == "total_votes" && field.Value == "0") &&
                    embed.Fields.Any(field => field.Name == "poll_question_text" && field.Value == question))
                    outcome.TrySetResult();
                else
                    outcome.TrySetException(new InvalidOperationException("Missing poll result fields."));
            }
            return Task.CompletedTask;
        }
        Task OnUpdated(Cacheable<IMessage, ulong> before, SocketMessage after, ISocketMessageChannel _)
        {
            if (after.Channel.Id == channel.Id && after.Id == sent?.Id && after is SocketUserMessage message &&
                message.Poll?.Results?.IsFinalized == true)
                finalized.TrySetResult();
            return Task.CompletedTask;
        }

        observer.MessageReceived += OnReceived;
        observer.MessageUpdated += OnUpdated;
        try
        {
            try
            {
                sent = await channel.SendMessageAsync(poll: new PollProperties
                {
                    Question = new() { Text = question },
                    Answers = [new() { Text = "first", Emoji = new Emoji("🌤️") }, new() { Text = "second" }],
                    Duration = 1,
                    AllowMultiselect = true,
                    AnonymousVoting = anonymous,
                    ResultsVisibility = visibility
                }).WaitAsync(timeout);
            }
            catch (HttpException ex) when (!anonymous && ex.FluxerCode == "POLLS_UNAVAILABLE")
            {
                Console.WriteLine("  poll creation unavailable (POLLS_UNAVAILABLE), lifecycle unverified");
                return false;
            }
            var received = await created.Task.WaitAsync(timeout);
            if (received.Id != sent.Id || sent.Poll is not { } poll || poll.Question.Text != question ||
                !poll.AllowMultiselect || poll.AnonymousVoting != anonymous || poll.ResultsVisibility != visibility ||
                poll.Answers.Count != 2 ||
                poll.Answers.First().PollMedia.Emoji?.Name != "🌤️" || received.Poll?.Answers.Count != 2)
                throw new InvalidOperationException("Poll REST and Gateway payloads differ.");
            Console.WriteLine("  poll creation, question, answer emoji and Gateway reception passed");

            if (anonymous)
            {
                if (poll.ModeratorsSeeVotes || received.Poll is not
                    { AnonymousVoting: true, ModeratorsSeeVotes: false, ResultsVisibility: PollResultsVisibility.AfterEnd } ||
                    poll.Results is not { HasAnswerCounts: false } || received.Poll?.Results is not { HasAnswerCounts: false })
                    throw new InvalidOperationException("Anonymous poll privacy or visibility was lost.");
                await RequireVotersHiddenAsync(sent, timeout);
            }
            else
            {
                var voters = await sent.GetPollAnswerVotersAsync(poll.Answers.First().AnswerId, limit: 10).FlattenAsync().WaitAsync(timeout);
                if (voters.Any())
                    throw new InvalidOperationException("Unexpected votes on the private test poll.");
            }
            await sent.EndPollAsync(null).WaitAsync(timeout);
            await Task.WhenAll(finalized.Task, outcome.Task).WaitAsync(timeout);
            var other = (IMessageChannel)await observer.Rest.GetChannelAsync(channel.Id).WaitAsync(timeout);
            var final = await other.GetMessageAsync(sent.Id).WaitAsync(timeout) as IUserMessage;
            if (final?.Poll?.Results is not { IsFinalized: true, TotalVotes: 0 })
                throw new InvalidOperationException("The fetched poll did not finalize with zero votes.");
            if (anonymous)
            {
                if (final.Poll is not { Results.HasAnswerCounts: true, AnonymousVoting: true,
                    ModeratorsSeeVotes: false, ResultsVisibility: PollResultsVisibility.AfterEnd })
                    throw new InvalidOperationException("The finalized anonymous poll had unexpected privacy settings or hidden counts.");
                await RequireVotersHiddenAsync(final, timeout);
                Console.WriteLine("  anonymous poll hidden counts, 403 before and after end, final counts and result message passed");
            }
            else
                Console.WriteLine("  poll voter list, end, finalized counts and result message passed");
            return true;
        }
        finally
        {
            observer.MessageReceived -= OnReceived;
            observer.MessageUpdated -= OnUpdated;
            if (sent != null)
                await sent.DeleteAsync().WaitAsync(timeout);
        }
    }

    private static async Task RequireVotersHiddenAsync(IUserMessage message, TimeSpan timeout)
    {
        try
        {
            await message.GetPollAnswerVotersAsync(message.Poll!.Value.Answers.First().AnswerId, limit: 10)
                .FlattenAsync().WaitAsync(timeout);
        }
        catch (HttpException ex) when (ex.HttpCode == System.Net.HttpStatusCode.Forbidden && ex.FluxerCode == "MISSING_PERMISSIONS")
        {
            return;
        }
        throw new InvalidOperationException("The anonymous poll exposed the voter list.");
    }
}
