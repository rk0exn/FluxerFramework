using FluxerFramework;
using FluxerFramework.Audio;
using FluxerFramework.WebSocket;
using FluxerFramework.Webhook;
using System.Collections.Concurrent;
using System.Text;

// Explicit opt-in: this executable creates and deletes resources on real servers.
if (Environment.GetEnvironmentVariable("FLUXER_LIVE_CONFIRM") != "yes")
    throw new InvalidOperationException("Set FLUXER_LIVE_CONFIRM=yes to run live checks.");

string Required(string key) => Environment.GetEnvironmentVariable(key) is { Length: > 0 } value
    ? value : throw new InvalidOperationException($"Missing {key}.");

var token1 = Required("FLUXER_TEST_BOT_1");
var token2 = Required("FLUXER_TEST_BOT_2");
var guildIds = new[] { ulong.Parse(Required("FLUXER_TEST_GUILD_1")), ulong.Parse(Required("FLUXER_TEST_GUILD_2")) };
var origin = Environment.GetEnvironmentVariable("FLUXER_INSTANCE_ORIGIN") ?? "https://fluxer.app";
var timeLimit = TimeSpan.FromSeconds(45);
var failed = false;
var loggedErrors = 0;
var voiceTransport = Environment.GetEnvironmentVariable("FLUXER_LIVE_VOICE_TRANSPORT") switch
{
    null or "" or "default" => (bool?)null,
    "single" => true,
    "dual" => false,
    _ => throw new InvalidOperationException("FLUXER_LIVE_VOICE_TRANSPORT must be default, single or dual.")
};

var secrets = new ConcurrentBag<string>([token1, token2]);
string Redact(string text)
{
    foreach (var secret in secrets)
        if (!string.IsNullOrEmpty(secret)) text = text.Replace(secret, "[redacted]", StringComparison.Ordinal);
    return text;
}

using var bot1 = new DiscordSocketClient(new DiscordSocketConfig
{
    InstanceOrigin = origin, MessageCacheSize = 50, LiveKitSinglePeerConnection = voiceTransport
});
var bot2Gateway = new LiveGatewayTransportController();
using var bot2 = new DiscordSocketClient(new DiscordSocketConfig
{
    InstanceOrigin = origin, MessageCacheSize = 50, WebSocketProvider = bot2Gateway.Create,
    LiveKitSinglePeerConnection = voiceTransport
});
var ready1 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var ready2 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
bot1.Ready += () => { ready1.TrySetResult(); return Task.CompletedTask; };
bot2.Ready += () => { ready2.TrySetResult(); return Task.CompletedTask; };
Task LogAsync(string name, LogMessage log)
{
    if (log.Severity <= LogSeverity.Error)
        Interlocked.Increment(ref loggedErrors);
    Console.WriteLine("[" + name + "] " + Redact(log.ToString()));
    return Task.CompletedTask;
}
bot1.Log += log => LogAsync("bot1", log);
bot2.Log += log => LogAsync("bot2", log);

try
{
    await bot1.LoginAsync(TokenType.Bot, token1);
    await bot2.LoginAsync(TokenType.Bot, token2);
    await bot1.StartAsync();
    await bot2.StartAsync();
    await Task.WhenAll(ready1.Task, ready2.Task).WaitAsync(timeLimit);
    Console.WriteLine($"READY: {bot1.CurrentUser.Id}, {bot2.CurrentUser.Id}");

    var threadsOnly = Environment.GetEnvironmentVariable("FLUXER_LIVE_THREADS_ONLY") == "yes";
    var audioOnly = Environment.GetEnvironmentVariable("FLUXER_LIVE_AUDIO_ONLY") == "yes";
    var recoveryOnly = Environment.GetEnvironmentVariable("FLUXER_LIVE_AUDIO_RECOVERY") == "yes";
    int audioSessions = Environment.GetEnvironmentVariable("FLUXER_LIVE_AUDIO_REJOIN") == "yes" ? 2 : 1;
    var pollsOnly = Environment.GetEnvironmentVariable("FLUXER_LIVE_POLLS_ONLY") == "yes";
    var stagesOnly = Environment.GetEnvironmentVariable("FLUXER_LIVE_STAGES_ONLY") == "yes";
    if (new[] { audioOnly, threadsOnly, pollsOnly, stagesOnly, recoveryOnly }.Count(selected => selected) > 1)
        throw new InvalidOperationException("Select a single focused check.");
    foreach (var guildId in guildIds)
    {
        bool hasBot2 = guildId == guildIds[1];
        if ((threadsOnly || audioOnly || recoveryOnly) && !hasBot2) continue;
        Console.WriteLine($"Guild {guildId}");
        var guild = await bot1.Rest.GetGuildAsync(guildId);
        if (guild is null) throw new InvalidOperationException($"Bot 1 cannot access guild {guildId}.");
        if (hasBot2 && await bot2.Rest.GetGuildAsync(guildId) is null)
            throw new InvalidOperationException($"Bot 2 cannot access guild {guildId}.");

        if (pollsOnly || Environment.GetEnvironmentVariable("FLUXER_LIVE_EXTENDED") == "yes")
            Console.WriteLine($"  legacy POLLS flag: {guild.Features.HasPolls}");

        if (stagesOnly)
        {
            await LiveStageChecks.RunAsync(guild, hasBot2 ? bot2 : bot1, timeLimit,
                hasBot2 && Environment.GetEnvironmentVariable("FLUXER_LIVE_STAGE_AUDIO") == "yes" ? bot1 : null);
            continue;
        }

        if (recoveryOnly)
        {
            await LiveVoiceRecovery.RunAsync(guild, bot1, bot2, bot2Gateway, timeLimit);
            continue;
        }

        if (audioOnly)
        {
            await CheckAudioAsync(guild, bot1, bot2, timeLimit, audioSessions);
            bot2Gateway.VerifyGeneratedVoiceEvents(audioSessions);
            continue;
        }

        ITextChannel? channel = null;
        ILinkChannel? link = null;
        IRole? role = null;
        try
        {
            channel = await guild.CreateTextChannelAsync("fluxerframework-live-check", p => p.ModeratorsSeeAnonymousVotes = false);
            Console.WriteLine($"  created channel {channel.Id}");
            if (channel.ModeratorsSeeAnonymousVotes != false)
                throw new InvalidOperationException("The channel did not retain anonymous poll privacy on creation.");
            if (pollsOnly)
            {
                var observer = hasBot2 ? bot2 : bot1;
                if (await LivePollChecks.RunAsync(bot1, observer, channel, timeLimit))
                    await LivePollChecks.RunAsync(bot1, observer, channel, timeLimit, anonymous: true);
                continue;
            }
            if (threadsOnly)
            {
                await LiveThreadChecks.RunAsync(bot1, bot2, channel, timeLimit);
                continue;
            }
            role = await guild.CreateRoleAsync("fluxerframework-live-check");
            Console.WriteLine($"  created role {role.Id}");
            await role.ModifyAsync(properties => properties.Permissions = GuildPermissions.All);
            var members = await guild.SearchUsersAsyncV2(100);
            using (var searchDeadline = new CancellationTokenSource(timeLimit))
            {
                while (members.IsIndexing)
                {
                    await Task.Delay(250, searchDeadline.Token);
                    members = await guild.SearchUsersAsyncV2(100).WaitAsync(searchDeadline.Token);
                }
            }
            if (!members.Members.Any(member => member.User.Id == bot1.CurrentUser.Id))
                throw new InvalidOperationException("Member search did not include Bot 1.");
            if (hasBot2)
            {
                var member = await guild.GetUserAsync(bot2.CurrentUser.Id)
                    ?? throw new InvalidOperationException("Bot 2 was absent from the guild member lookup.");
                await member.AddRoleAsync(role);
                var assigned = await guild.GetUserAsync(bot2.CurrentUser.Id);
                if (assigned is null || !assigned.RoleIds.Contains(role.Id))
                    throw new InvalidOperationException("Assigned role was absent from the guild member lookup.");
                await member.RemoveRoleAsync(role);
                var unassigned = await guild.GetUserAsync(bot2.CurrentUser.Id);
                if (unassigned is null || unassigned.RoleIds.Contains(role.Id))
                    throw new InvalidOperationException("Removed role remained in the guild member lookup.");
            }
            Console.WriteLine("  role permissions, member search and applicable role assignment passed");
            link = await guild.CreateLinkChannelAsync("fluxerframework-live-link", "https://example.com/first");
            if (link.Url != "https://example.com/first") throw new InvalidOperationException("Created link URL differs.");
            await link.ModifyAsync(p => p.Url = "https://example.com/second");
            var fetchedLink = await bot1.Rest.GetChannelAsync(link.Id) as ILinkChannel;
            if (fetchedLink?.Url != "https://example.com/second") throw new InvalidOperationException("Updated link URL differs.");
            Console.WriteLine($"  link channel {link.Id} create, modify and fetch passed");

            await CheckWebhookAndAttachmentsAsync(channel, bot1, origin, secrets, timeLimit);
            await CheckMessageSearchAsync(guild, channel, bot1.CurrentUser.Id, timeLimit);
            await CheckInviteAsync(guild, channel, bot1, secrets, timeLimit);
            if (Environment.GetEnvironmentVariable("FLUXER_LIVE_EXTENDED") == "yes")
            {
                if (hasBot2) bot2Gateway.WatchPermissionOverwrites(channel.Id);
                await LivePermissionChecks.RunAsync(bot1, channel, role, timeLimit);
                if (hasBot2) await bot2Gateway.VerifyGeneratedPermissionOverwritesAsync(timeLimit);
            }

            if (!hasBot2)
            {
                var text = "single:" + Guid.NewGuid().ToString("N");
                var observed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                Task OnSingle(IMessage message)
                {
                    if (message.Channel.Id == channel.Id && message.Author.Id == bot1.CurrentUser.Id && message.Content == text)
                        observed.TrySetResult();
                    return Task.CompletedTask;
                }
                bot1.MessageReceived += OnSingle;
                try
                {
                    var sent = await channel.SendMessageAsync(text);
                    await observed.Task.WaitAsync(timeLimit);
                    var fetched = await channel.GetMessageAsync(sent.Id, CacheMode.AllowDownload);
                    if (fetched?.Content != text) throw new InvalidOperationException("Fetched message content differs.");
                    await sent.ModifyAsync(p => p.Content = text + ":edited");
                    await sent.DeleteAsync();
                    Console.WriteLine("  single-bot event, fetch, edit and deletion passed");
                    await guild.GetAuditLogsAsync(20).FlattenAsync();
                    Console.WriteLine("  REST audit log decoding passed");
                }
                finally { bot1.MessageReceived -= OnSingle; }
                continue;
            }

            var receivedByBot2 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var receivedByBot1 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var nonce = Guid.NewGuid().ToString("N");
            Task OnBot2(IMessage message)
            {
                if (message.Channel.Id == channel.Id && message.Author.Id == bot1.CurrentUser.Id && message.Content == "one:" + nonce)
                    receivedByBot2.TrySetResult();
                return Task.CompletedTask;
            }
            Task OnBot1(IMessage message)
            {
                if (message.Channel.Id == channel.Id && message.Author.Id == bot2.CurrentUser.Id && message.Content == "two:" + nonce)
                    receivedByBot1.TrySetResult();
                return Task.CompletedTask;
            }
            bot1.MessageReceived += OnBot1;
            bot2.MessageReceived += OnBot2;
            try
            {
                var sent = await channel.SendMessageAsync("one:" + nonce);
                await receivedByBot2.Task.WaitAsync(timeLimit);
                var channel2 = await bot2.Rest.GetChannelAsync(channel.Id) as IMessageChannel
                    ?? throw new InvalidOperationException("Bot 2 could not load the test channel.");
                var fetched = await channel2.GetMessageAsync(sent.Id, CacheMode.AllowDownload)
                    ?? throw new InvalidOperationException("Bot 2 could not fetch Bot 1's message.");
                if (fetched.Content != "one:" + nonce) throw new InvalidOperationException("Fetched message content differs.");
                await fetched.AddReactionAsync(new Emoji("👍"));
                var reactors = await sent.GetReactionUsersAsync(new Emoji("👍"), 100).FlattenAsync();
                if (!reactors.Any(user => user.Id == bot2.CurrentUser.Id))
                    throw new InvalidOperationException("Reaction users did not include Bot 2.");
                await sent.PinAsync();
                var pins = await channel2.GetPinnedMessagesAsync();
                if (!pins.Any(message => message.Id == sent.Id))
                    throw new InvalidOperationException("Pinned messages did not include the test message.");
                await sent.UnpinAsync();
                if ((await channel2.GetPinnedMessagesAsync()).Any(message => message.Id == sent.Id))
                    throw new InvalidOperationException("Unpinned message remained in the pin list.");
                var reply = await channel2.SendMessageAsync("two:" + nonce);
                await receivedByBot1.Task.WaitAsync(timeLimit);
                await sent.ModifyAsync(p => p.Content = "edited:" + nonce);
                var edited = await channel2.GetMessageAsync(sent.Id, CacheMode.AllowDownload);
                if (edited?.Content != "edited:" + nonce) throw new InvalidOperationException("Edited message content differs.");
                await reply.DeleteAsync();
                await sent.DeleteAsync();
                Console.WriteLine("  bidirectional events, fetch, reaction, edit and deletion passed");
            }
            finally { bot1.MessageReceived -= OnBot1; bot2.MessageReceived -= OnBot2; }

            if (Environment.GetEnvironmentVariable("FLUXER_LIVE_EXTENDED") == "yes")
            {
                await LiveMessagingChecks.RunAsync(bot1, bot2, channel, timeLimit);
                await LiveCommandChecks.RunAsync(bot1, bot2, channel, timeLimit);
                await LiveThreadChecks.RunAsync(bot1, bot2, channel, timeLimit);
                await LivePollChecks.RunAsync(bot1, bot2, channel, timeLimit);
                await LiveStageChecks.RunAsync(guild, bot2, timeLimit);
                await LiveRecoveryChecks.RunAsync(bot1, bot2, channel, timeLimit);
                await LiveResumeChecks.RunAsync(bot1, bot2, channel, bot2Gateway, timeLimit);
            }

            if (Environment.GetEnvironmentVariable("FLUXER_LIVE_AUDIO") == "yes")
            {
                Console.WriteLine($"  LiveKit peer connection preference: {(voiceTransport.HasValue ? voiceTransport.Value ? "single" : "dual" : "SDK default")}");
                await CheckAudioAsync(guild, bot1, bot2, timeLimit, audioSessions);
                bot2Gateway.VerifyGeneratedVoiceEvents(audioSessions);
            }
            await guild.GetAuditLogsAsync(20).FlattenAsync();
            Console.WriteLine("  REST audit log decoding passed");
        }
        finally
        {
            if (role is not null) try { await role.DeleteAsync(); } catch (Exception ex) { failed = true; Console.Error.WriteLine("Role cleanup: " + Redact(ex.Message)); }
            if (link is not null) try { await link.DeleteAsync(); } catch (Exception ex) { failed = true; Console.Error.WriteLine("Link cleanup: " + Redact(ex.Message)); }
            if (channel is not null) try { await channel.DeleteAsync(); } catch (Exception ex) { failed = true; Console.Error.WriteLine("Channel cleanup: " + Redact(ex.Message)); }
        }
    }
}
catch (Exception ex) { failed = true; Console.Error.WriteLine(Redact(ex.ToString())); }
finally
{
    try { await bot1.StopAsync(); } catch (Exception ex) { failed = true; Console.Error.WriteLine(Redact(ex.Message)); }
    try { await bot2.StopAsync(); } catch (Exception ex) { failed = true; Console.Error.WriteLine(Redact(ex.Message)); }
}
if (Volatile.Read(ref loggedErrors) != 0)
{
    failed = true;
    Console.Error.WriteLine($"SDK logged {loggedErrors} error(s) during live checks.");
}
return failed ? 1 : 0;

static async Task CheckWebhookAndAttachmentsAsync(ITextChannel channel, DiscordSocketClient bot, string origin,
    ConcurrentBag<string> secrets, TimeSpan timeout)
{
    var bytes = Encoding.UTF8.GetBytes("FluxerFramework multipart roundtrip " + Guid.NewGuid().ToString("N"));
    IUserMessage? uploaded = null;
    IWebhook? hook = null;
    DiscordWebhookClient? webhook = null;
    var webhookMessages = new List<ulong>();
    try
    {
        using var input = new MemoryStream(bytes);
        // The Stream convenience overload owns its FileAttachment and closes the stream.
        // This overload lets the caller own the attachment for reuse across requests.
        using var upload = new FileAttachment(input, "fluxerframework-check.txt");
        uploaded = await channel.SendFileAsync(upload, text: "attachment check").WaitAsync(timeout);
        if (!input.CanRead) throw new InvalidOperationException("The upload disposed the caller's stream.");
        await CheckFileAsync(uploaded, bytes, secrets, timeout);

        using var icon = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("FluxerFramework.TestIcon.png")
            ?? throw new InvalidOperationException("The webhook avatar fixture is missing.");
        hook = await channel.CreateWebhookAsync("fluxerframework-live-hook", icon).WaitAsync(timeout);
        secrets.Add(hook.Token);
        if (string.IsNullOrEmpty(hook.AvatarId)) throw new InvalidOperationException("Webhook creation omitted the supplied avatar.");
        var avatarId = hook.AvatarId;
        await hook.ModifyAsync(properties => properties.Name = "fluxerframework-bot-renamed").WaitAsync(timeout);
        var renamed = await bot.Rest.GetWebhookAsync(hook.Id).WaitAsync(timeout);
        if (renamed.Name != "fluxerframework-bot-renamed" || renamed.AvatarId != avatarId)
            throw new InvalidOperationException("Bot-authenticated webhook rename did not retain its avatar.");

        webhook = new DiscordWebhookClient(hook, new FluxerFramework.Rest.DiscordRestConfig { InstanceOrigin = origin });
        await webhook.ModifyWebhookAsync(properties => properties.Name = "fluxerframework-token-renamed").WaitAsync(timeout);
        renamed = await bot.Rest.GetWebhookAsync(hook.Id).WaitAsync(timeout);
        if (renamed.Name != "fluxerframework-token-renamed" || renamed.AvatarId != avatarId)
            throw new InvalidOperationException("Token-authenticated webhook rename did not retain its avatar.");

        var content = "webhook:" + Guid.NewGuid().ToString("N");
        var messageId = await webhook.SendMessageAsync(content).WaitAsync(timeout);
        webhookMessages.Add(messageId);
        var fetched = await channel.GetMessageAsync(messageId, CacheMode.AllowDownload).WaitAsync(timeout);
        if (fetched?.Content != content) throw new InvalidOperationException("The webhook message was not fetched correctly.");
        await webhook.ModifyMessageAsync(messageId, properties => properties.Content = content + ":edited").WaitAsync(timeout);
        fetched = await channel.GetMessageAsync(messageId, CacheMode.AllowDownload).WaitAsync(timeout);
        if (fetched?.Content != content + ":edited") throw new InvalidOperationException("The webhook message edit was not persisted.");

        input.Position = 0;
        var fileId = await webhook.SendFileAsync(input, "fluxerframework-hook.txt", "webhook file check").WaitAsync(timeout);
        webhookMessages.Add(fileId);
        if (!input.CanRead) throw new InvalidOperationException("The webhook upload disposed the caller's stream.");
        fetched = await channel.GetMessageAsync(fileId, CacheMode.AllowDownload).WaitAsync(timeout)
            ?? throw new InvalidOperationException("The webhook attachment message was not found.");
        await CheckFileAsync(fetched, bytes, secrets, timeout);
        Console.WriteLine("  bot/webhook multipart byte roundtrips, avatar-preserving renames and webhook send/edit passed");
    }
    finally
    {
        try
        {
            if (webhook != null)
                foreach (var messageId in webhookMessages)
                    await webhook.DeleteMessageAsync(messageId).WaitAsync(timeout);
        }
        finally
        {
            try { if (uploaded != null) await uploaded.DeleteAsync().WaitAsync(timeout); }
            finally
            {
                try { if (hook != null) await hook.DeleteAsync().WaitAsync(timeout); }
                finally { webhook?.Dispose(); }
            }
        }
    }
}

static async Task CheckFileAsync(IMessage message, byte[] expected, ConcurrentBag<string> secrets, TimeSpan timeout)
{
    var attachment = message.Attachments.Single();
    if (attachment.Size != (uint)expected.Length) throw new InvalidOperationException("Attachment size differs from the uploaded bytes.");
    secrets.Add(attachment.Url);
    using var downloader = new HttpClient { Timeout = timeout };
    var downloaded = await downloader.GetByteArrayAsync(attachment.Url);
    if (!downloaded.AsSpan().SequenceEqual(expected)) throw new InvalidOperationException("Downloaded attachment bytes differ from the upload.");
}

static async Task CheckMessageSearchAsync(IGuild guild, ITextChannel channel, ulong botId, TimeSpan timeout)
{
    var marker = "fsharpsearch" + Guid.NewGuid().ToString("N");
    var messages = new List<IUserMessage>();
    try
    {
        for (int index = 0; index < 26; index++)
        {
            // Backends can tie timestamps within one second. Give the two
            // page-boundary probes distinct sort keys without assuming an ID tie-break.
            if (index >= 24) await Task.Delay(1100);
            messages.Add(await channel.SendMessageAsync(marker + " " + index.ToString("D2")).WaitAsync(timeout));
        }

        using var deadline = new CancellationTokenSource(timeout);
        GuildMessageSearchData result;
        while (true)
        {
            result = await guild.SearchMessagesAsync(new SearchGuildMessages
            {
                Content = marker,
                ChannelIds = new[] { channel.Id },
                AuthorIds = new[] { botId },
                SortAlgorithm = SortAlgorithm.Timestamp,
                SortDirection = SortDirection.Ascending,
                Offset = 24,
                Limit = 2
            }).WaitAsync(deadline.Token);
            if (!result.IndexNotYetAvailable && result.TotalResults >= messages.Count) break;
            await Task.Delay(500, deadline.Token);
        }
        if (result.TotalResults != messages.Count ||
            !result.Messages.Select(message => message.Id).SequenceEqual(messages.Skip(24).Select(message => message.Id)))
            throw new InvalidOperationException($"Message search differed: total={result.TotalResults}, count={result.Messages.Count}, " +
                $"expected=[{string.Join(",", messages.Skip(24).Select(message => $"{message.Id}@{message.Timestamp:O}"))}], " +
                $"actual=[{string.Join(",", result.Messages.Select(message => $"{message.Id}@{message.Timestamp:O}"))}].");
        Console.WriteLine("  native message search, author/channel filters, total and cross-page offset window passed");
    }
    finally
    {
        foreach (var message in messages)
            await message.DeleteAsync().WaitAsync(timeout);
    }
}

static async Task CheckInviteAsync(IGuild guild, ITextChannel channel, DiscordSocketClient bot,
    ConcurrentBag<string> secrets, TimeSpan timeout)
{
    IInviteMetadata? invite = null;
    var created = new TaskCompletionSource<SocketInvite>(TaskCreationOptions.RunContinuationsAsynchronously);
    var deleted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    Task OnCreated(SocketInvite value)
    {
        if (value.ChannelId == channel.Id) created.TrySetResult(value);
        return Task.CompletedTask;
    }
    Task OnDeleted(SocketGuildChannel value, string code)
    {
        if (value.Id == channel.Id && code == invite?.Code) deleted.TrySetResult();
        return Task.CompletedTask;
    }
    bot.InviteCreated += OnCreated;
    bot.InviteDeleted += OnDeleted;
    try
    {
        invite = await channel.CreateInviteAsync(maxAge: 60, maxUses: 1, isUnique: true).WaitAsync(timeout);
        secrets.Add(invite.Code);
        var received = await created.Task.WaitAsync(timeout);
        if (received.Code != invite.Code || received.ChannelId != channel.Id || received.GuildId != guild.Id)
            throw new InvalidOperationException("InviteCreated did not retain its code, channel and guild.");
        _ = ((IInvite)received).MemberCount;
        _ = ((IInvite)received).PresenceCount;
        var fetched = await bot.Rest.GetInviteAsync(invite.Code).WaitAsync(timeout);
        if (fetched is null || fetched.Code != invite.Code || fetched.GuildId != guild.Id ||
            fetched.ChannelId != channel.Id || fetched.MemberCount is null || fetched.MemberCount < 2 ||
            fetched.PresenceCount is null)
            throw new InvalidOperationException("Invite lookup did not preserve its destination and native member/presence counts.");
        Console.WriteLine("  temporary invite creation, Gateway event, fetch and native counts passed");
    }
    finally
    {
        try
        {
            if (invite != null)
            {
                await invite.DeleteAsync().WaitAsync(timeout);
                await deleted.Task.WaitAsync(timeout);
            }
        }
        finally
        {
            bot.InviteCreated -= OnCreated;
            bot.InviteDeleted -= OnDeleted;
        }
    }
}

static async Task CheckAudioAsync(IGuild guild, DiscordSocketClient sender, DiscordSocketClient receiver,
    TimeSpan timeout, int sessions)
{
    var voice = await guild.CreateVoiceChannelAsync("fluxerframework-live-audio");
    try
    {
        var senderGuild = sender.GetGuild(guild.Id);
        var receiverGuild = receiver.GetGuild(guild.Id);
        for (int round = 1; round <= sessions; round++)
        {
            Console.WriteLine($"  voice session {round}/{sessions}");
            await CheckAudioRoundAsync(voice, sender, receiver, timeout, disconnectChannel: round == 2);
            using var deadline = new CancellationTokenSource(timeout);
            while (senderGuild.AudioClient != null || receiverGuild.AudioClient != null ||
                senderGuild.CurrentUser.VoiceChannel != null || receiverGuild.CurrentUser.VoiceChannel != null ||
                senderGuild.GetVoiceChannel(voice.Id).ConnectedUsers.Count != 0 ||
                receiverGuild.GetVoiceChannel(voice.Id).ConnectedUsers.Count != 0)
                await Task.Delay(50, deadline.Token);
            Console.WriteLine("  both guild voice caches cleared after leave");
        }
    }
    finally { await voice.DeleteAsync(); }
}

static async Task CheckAudioRoundAsync(IVoiceChannel voice, DiscordSocketClient sender, DiscordSocketClient receiver,
    TimeSpan timeout, bool disconnectChannel)
{
    static void Phase(string text) => Console.WriteLine($"  audio {DateTimeOffset.UtcNow:HH:mm:ss.fff} UTC: {text}");
    var format = LiveAudioSignal.Format;
    Console.WriteLine($"  testing {format} input");
    IAudioClient? sending = null;
    IAudioClient? receiving = null;
    Task? reader = null;
    using var cancellation = new CancellationTokenSource(timeout);
    var received = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    try
    {
        while (sender.GetGuild(voice.GuildId)?.GetVoiceChannel(voice.Id) is null || receiver.GetGuild(voice.GuildId)?.GetVoiceChannel(voice.Id) is null)
            await Task.Delay(50, cancellation.Token);

        Phase("receiver connecting");
        receiving = await receiver.GetGuild(voice.GuildId).GetVoiceChannel(voice.Id).ConnectAsync(selfDeaf: false).WaitAsync(cancellation.Token);
        Phase("receiver connected");
        receiving.StreamCreated += (userId, stream) =>
        {
            if (userId == sender.CurrentUser.Id)
                reader = LiveAudioSignal.ReadAsync(stream, received, cancellation.Token);
            return Task.CompletedTask;
        };
        Phase("sender connecting");
        sending = await sender.GetGuild(voice.GuildId).GetVoiceChannel(voice.Id).ConnectAsync(selfDeaf: true).WaitAsync(cancellation.Token);
        Phase("sender connected");
        using (var output = LiveAudioSignal.Create(sending))
        {
            await LiveAudioSignal.WriteAsync(output, cancellation.Token);
            await received.Task.WaitAsync(cancellation.Token);
            Phase("signal received; closing output");
        }
        Phase("output closed");
        Console.WriteLine($"  LiveKit {format} publication and 440 Hz reception passed");
    }
    finally
    {
        cancellation.Cancel();
        try
        {
            if (sending != null) { Phase("sender stopping"); await sending.StopAsync(); Phase("sender stopped"); }
        }
        finally
        {
            try
            {
                if (receiving != null)
                {
                    Phase("receiver stopping");
                    if (disconnectChannel)
                        await receiver.GetGuild(voice.GuildId).GetVoiceChannel(voice.Id).DisconnectAsync();
                    else
                        await receiving.StopAsync();
                    Phase("receiver stopped");
                }
            }
            finally
            {
                try
                {
                    if (reader != null) await reader;
                }
                finally
                {
                    try { sending?.Dispose(); }
                    finally { receiving?.Dispose(); }
                }
            }
        }
    }
}
