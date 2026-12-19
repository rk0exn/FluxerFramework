using FluxerFramework;
using FluxerFramework.Interop;
using FluxerFramework.WebSocket;

internal static class LiveMessagingChecks
{
    internal static async Task RunAsync(DiscordSocketClient bot1, DiscordSocketClient bot2,
        ITextChannel channel, TimeSpan timeout)
    {
        var marker = "rich:" + Guid.NewGuid().ToString("N");
        var updatedText = marker + ":updated";
        var created = Signal<SocketMessage>();
        var updated = Signal<(Cacheable<IMessage, ulong> Before, SocketMessage After)>();
        var deleted = Signal<Cacheable<IMessage, ulong>>();
        var typing = Signal<ulong>();
        var added = Signal<SocketReaction>();
        var removed = Signal<SocketReaction>();
        var emoji = new Emoji("✅");
        ulong messageId = 0;
        IUserMessage? message = null;
        IUserMessage? reply = null;
        Task OnCreated(SocketMessage value)
        {
            if (value.Channel.Id == channel.Id && value.Author.Id == bot1.CurrentUser.Id && value.Content == marker)
                created.TrySetResult(value);
            return Task.CompletedTask;
        }
        Task OnUpdated(Cacheable<IMessage, ulong> before, SocketMessage after, ISocketMessageChannel source)
        {
            if (source.Id == channel.Id && after.Id == messageId && after.Content == updatedText)
                updated.TrySetResult((before, after));
            return Task.CompletedTask;
        }
        Task OnDeleted(Cacheable<IMessage, ulong> value, Cacheable<IMessageChannel, ulong> source)
        {
            if (source.Id == channel.Id && value.Id == messageId) deleted.TrySetResult(value);
            return Task.CompletedTask;
        }
        Task OnTyping(Cacheable<IUser, ulong> user, Cacheable<IMessageChannel, ulong> source)
        {
            if (source.Id == channel.Id && user.Id == bot2.CurrentUser.Id) typing.TrySetResult(user.Id);
            return Task.CompletedTask;
        }
        Task OnAdded(Cacheable<IUserMessage, ulong> _, Cacheable<IMessageChannel, ulong> source, SocketReaction value)
        {
            if (source.Id == channel.Id && value.MessageId == messageId && value.UserId == bot2.CurrentUser.Id && value.Emote.Name == emoji.Name)
                added.TrySetResult(value);
            return Task.CompletedTask;
        }
        Task OnRemoved(Cacheable<IUserMessage, ulong> _, Cacheable<IMessageChannel, ulong> source, SocketReaction value)
        {
            if (source.Id == channel.Id && value.MessageId == messageId && value.UserId == bot2.CurrentUser.Id && value.Emote.Name == emoji.Name)
                removed.TrySetResult(value);
            return Task.CompletedTask;
        }
        bot2.MessageReceived += OnCreated; bot2.MessageUpdated += OnUpdated; bot2.MessageDeleted += OnDeleted;
        bot1.UserIsTyping += OnTyping; bot1.ReactionAdded += OnAdded; bot1.ReactionRemoved += OnRemoved;
        try
        {
            var timestamp = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            // A pinned external Discord.NET value is converted, sent over the real
            // Fluxer REST API, then observed independently through Bot2's Gateway.
            var original = new Discord.EmbedBuilder
            {
                Title = "FluxerFramework 実稼働 ✅", Description = "日本語の本文\nsecond line",
                Color = new Discord.Color(0x126ABC), Timestamp = timestamp,
                Author = new() { Name = "external SDK value" }, Footer = new() { Text = marker }
            }.AddField("field", "value", true);
            var embed = original.ToFluxer().Build();
            message = await channel.SendMessageAsync(marker, embed: embed, allowedMentions: AllowedMentions.None).WaitAsync(timeout);
            messageId = message.Id;
            var gateway = await created.Task.WaitAsync(timeout);
            Check(gateway.Id == messageId && gateway.Author.Id == bot1.CurrentUser.Id, "Gateway message identity");
            CheckEmbed(message, timestamp, marker); CheckEmbed(gateway, timestamp, marker);
            var channel2 = await bot2.Rest.GetChannelAsync(channel.Id).WaitAsync(timeout) as IMessageChannel
                ?? throw new InvalidOperationException("The second bot cannot resolve the rich-message channel.");
            var fetched = await channel2.GetMessageAsync(messageId, CacheMode.AllowDownload).WaitAsync(timeout)
                ?? throw new InvalidOperationException("The rich message cannot be fetched.");
            CheckEmbed(fetched, timestamp, marker);

            reply = await channel2.SendMessageAsync(marker + ":reply", allowedMentions: AllowedMentions.None,
                messageReference: new MessageReference(messageId, channel.Id, channel.GuildId)).WaitAsync(timeout);
            var fetchedReply = await channel.GetMessageAsync(reply.Id, CacheMode.AllowDownload).WaitAsync(timeout)
                ?? throw new InvalidOperationException("The reply cannot be fetched.");
            var reference = fetchedReply.Reference ?? throw new InvalidOperationException("The fetched reply has no reference.");
            Check(reference.MessageId.IsSpecified && reference.MessageId.Value == messageId,
                "reply reference survives REST roundtrip");
            Check(reference.ChannelId == channel.Id, "reply channel identity");

            await channel2.TriggerTypingAsync().WaitAsync(timeout);
            await typing.Task.WaitAsync(timeout);
            await fetched.AddReactionAsync(emoji).WaitAsync(timeout);
            await added.Task.WaitAsync(timeout);
            await fetched.RemoveReactionAsync(emoji, bot2.CurrentUser.Id).WaitAsync(timeout);
            await removed.Task.WaitAsync(timeout);
            var reactors = await message.GetReactionUsersAsync(emoji, 100).FlattenAsync().WaitAsync(timeout);
            Check(reactors.All(user => user.Id != bot2.CurrentUser.Id), "removed reaction is absent from REST");

            await message.ModifyAsync(properties => properties.Content = updatedText).WaitAsync(timeout);
            var change = await updated.Task.WaitAsync(timeout);
            Check(change.Before.HasValue && change.Before.Value.Content == marker, "cached pre-edit snapshot");
            Check(change.After.Content == updatedText && change.After.EditedTimestamp.HasValue, "Gateway edit content and timestamp");
            CheckEmbed(change.After, timestamp, marker);
            await message.DeleteAsync().WaitAsync(timeout);
            message = null;
            var deletion = await deleted.Task.WaitAsync(timeout);
            Check(deletion.HasValue && deletion.Value.Content == updatedText, "cached deleted-message snapshot");
            Console.WriteLine("  live converted embed REST/Gateway, reply, typing, reaction removal and cached edit/delete passed");
        }
        finally
        {
            bot2.MessageReceived -= OnCreated; bot2.MessageUpdated -= OnUpdated; bot2.MessageDeleted -= OnDeleted;
            bot1.UserIsTyping -= OnTyping; bot1.ReactionAdded -= OnAdded; bot1.ReactionRemoved -= OnRemoved;
            try { if (reply is not null) await reply.DeleteAsync().WaitAsync(timeout); }
            finally { if (message is not null) await message.DeleteAsync().WaitAsync(timeout); }
        }
    }

    private static TaskCompletionSource<T> Signal<T>() => new(TaskCreationOptions.RunContinuationsAsynchronously);
    private static void Check(bool condition, string name)
    { if (!condition) throw new InvalidOperationException("Live messaging check failed: " + name); }
    private static void CheckEmbed(IMessage message, DateTimeOffset timestamp, string marker)
    {
        var embed = message.Embeds.Single();
        Check(embed.Title == "FluxerFramework 実稼働 ✅" && embed.Description == "日本語の本文\nsecond line", "rich text");
        Check(embed.Color?.RawValue == 0x126ABC && embed.Timestamp == timestamp, "embed color and timestamp");
        Check(embed.Author?.Name == "external SDK value" && embed.Footer?.Text == marker, "embed author/footer");
        var field = embed.Fields.Single();
        Check(field.Name == "field" && field.Value == "value" && field.Inline, "embed field");
    }
}
