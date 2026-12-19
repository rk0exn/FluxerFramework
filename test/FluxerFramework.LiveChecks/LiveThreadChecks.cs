using FluxerFramework;
using FluxerFramework.Rest;
using FluxerFramework.WebSocket;

internal static class LiveThreadChecks
{
    internal static async Task RunAsync(DiscordSocketClient bot1, DiscordSocketClient bot2, ITextChannel parent, TimeSpan timeout)
    {
        var name = "fluxerframework-thread-" + Guid.NewGuid().ToString("N")[..10];
        var renamed = name + "-edited";
        var text = "message-" + name;
        var created = new TaskCompletionSource<SocketThreadChannel>(TaskCreationOptions.RunContinuationsAsynchronously);
        var joined = new TaskCompletionSource<SocketThreadUser>(TaskCreationOptions.RunContinuationsAsynchronously);
        var left = new TaskCompletionSource<SocketThreadUser>(TaskCreationOptions.RunContinuationsAsynchronously);
        var received = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var updated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var deleted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IThreadChannel? thread = null;
        bool deletionAccepted = false;

        Task OnCreate(SocketThreadChannel channel)
        {
            if (channel.Guild.Id == parent.GuildId && channel.Name == name)
                created.TrySetResult(channel);
            return Task.CompletedTask;
        }
        Task OnJoin(SocketThreadUser member)
        {
            if (member.Thread.Id == thread?.Id && member.Id == bot2.CurrentUser.Id)
                joined.TrySetResult(member);
            return Task.CompletedTask;
        }
        Task OnLeave(SocketThreadUser member)
        {
            if (member.Thread.Id == thread?.Id && member.Id == bot2.CurrentUser.Id)
                left.TrySetResult(member);
            return Task.CompletedTask;
        }
        Task OnMessage(SocketMessage message)
        {
            if (message.Channel.Id == thread?.Id && message.Content == text && message.Author.Id == bot2.CurrentUser.Id)
                received.TrySetResult(message);
            return Task.CompletedTask;
        }
        Task OnUpdate(Cacheable<SocketThreadChannel, ulong> before, SocketThreadChannel after)
        {
            if (after.Id == thread?.Id && after.Name == renamed && before.HasValue && before.Value.Name == name)
                updated.TrySetResult();
            return Task.CompletedTask;
        }
        Task OnDelete(Cacheable<SocketThreadChannel, ulong> channel)
        {
            if (channel.Id == thread?.Id && channel.HasValue)
                deleted.TrySetResult();
            return Task.CompletedTask;
        }

        bot2.ThreadCreated += OnCreate;
        bot2.ThreadMemberJoined += OnJoin;
        bot2.ThreadMemberLeft += OnLeave;
        bot1.MessageReceived += OnMessage;
        bot2.ThreadUpdated += OnUpdate;
        bot2.ThreadDeleted += OnDelete;
        try
        {
            thread = await parent.CreateThreadAsync(name).WaitAsync(timeout);
            Console.WriteLine($"  created public thread {thread.Id}");
            var peer = await created.Task.WaitAsync(timeout);
            if (thread.Id != peer.Id || peer.ParentChannel?.Id != parent.Id || peer.Type != ThreadType.PublicThread ||
                thread.OwnerId != bot1.CurrentUser.Id || bot2.GetChannel(thread.Id) != peer)
                throw new InvalidOperationException("Thread creation did not preserve the parent, owner, type or cached channel.");

            await peer.JoinAsync().WaitAsync(timeout);
            var member = await joined.Task.WaitAsync(timeout);
            if (!peer.HasJoined || peer.CurrentUser != member)
                throw new InvalidOperationException("The Gateway did not retain bot 2's thread membership.");
            Console.WriteLine("  thread join event and current user passed");

            var remote = await bot2.Rest.GetChannelAsync(thread.Id).WaitAsync(timeout) as RestThreadChannel
                ?? throw new InvalidOperationException("REST returned the wrong thread type.");
            var users = await remote.GetThreadUsersAsync().FlattenAsync().WaitAsync(timeout);
            if (!users.Any(x => x.Id == bot1.CurrentUser.Id) || !users.Any(x => x.Id == bot2.CurrentUser.Id))
                throw new InvalidOperationException("Thread members missing from REST.");
            await peer.DownloadUsersAsync().WaitAsync(timeout);
            if (peer.GetUser(bot1.CurrentUser.Id) == null || peer.GetUser(bot2.CurrentUser.Id) == null)
                throw new InvalidOperationException("Thread members missing from Gateway cache after download.");
            var active = await parent.GetActiveThreadsAsync().WaitAsync(timeout);
            if (!active.Any(x => x.Id == thread.Id && x.HasJoined))
                throw new InvalidOperationException("Thread creator missing from active thread memberships.");
            Console.WriteLine("  thread REST list, member download and active memberships passed");

            var sent = await peer.SendMessageAsync(text).WaitAsync(timeout);
            if ((await received.Task.WaitAsync(timeout)).Id != sent.Id)
                throw new InvalidOperationException("Thread message ID differs.");
            await thread.ModifyAsync((ThreadChannelProperties p) => p.Name = renamed).WaitAsync(timeout);
            await updated.Task.WaitAsync(timeout);
            Console.WriteLine("  thread message and rename passed");
            await peer.LeaveAsync().WaitAsync(timeout);
            await left.Task.WaitAsync(timeout);
            if (peer.HasJoined || peer.CurrentUser != null)
                throw new InvalidOperationException("Bot 2 remained cached after leaving the thread.");
            Console.WriteLine("  thread leave passed");
            await thread.DeleteAsync().WaitAsync(timeout);
            deletionAccepted = true;
            await deleted.Task.WaitAsync(timeout);
            if (bot2.GetChannel(thread.Id) != null || peer.Guild.GetThreadChannel(thread.Id) != null)
                throw new InvalidOperationException("Deleted thread remained cached.");
            Console.WriteLine("  thread deletion and cache removal passed");
        }
        finally
        {
            bot2.ThreadCreated -= OnCreate;
            bot2.ThreadMemberJoined -= OnJoin;
            bot2.ThreadMemberLeft -= OnLeave;
            bot1.MessageReceived -= OnMessage;
            bot2.ThreadUpdated -= OnUpdate;
            bot2.ThreadDeleted -= OnDelete;
            if (thread != null && !deletionAccepted && !deleted.Task.IsCompleted)
                await thread.DeleteAsync().WaitAsync(timeout);
        }
    }
}
