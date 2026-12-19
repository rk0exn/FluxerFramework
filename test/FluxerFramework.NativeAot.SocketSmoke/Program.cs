using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using FluxerFramework;
using FluxerFramework.WebSocket;

// This executable connects only to its own loopback server. It covers the fixed
// JSON profiles used below; it does not certify rich responses or voice for AOT.
Check(!JsonSerializer.IsReflectionEnabledByDefault, "JSON reflection must remain disabled.");
using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
await using var server = new LoopbackServer();
using var client = new DiscordSocketClient(new DiscordSocketConfig
{
    InstanceOrigin = server.BaseUrl,
    ConnectionTimeout = 10000
});
var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var incoming = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
var reactionAdded = new TaskCompletionSource<SocketReaction>(TaskCreationOptions.RunContinuationsAsynchronously);
var reactionRemoved = new TaskCompletionSource<SocketReaction>(TaskCreationOptions.RunContinuationsAsynchronously);
var reactionsCleared = new TaskCompletionSource<(ulong MessageId, ulong ChannelId)>(TaskCreationOptions.RunContinuationsAsynchronously);
var emojiCleared = new TaskCompletionSource<(ulong MessageId, ulong ChannelId, string Emoji)>(TaskCreationOptions.RunContinuationsAsynchronously);
var typing = new TaskCompletionSource<(ulong UserId, ulong ChannelId, bool IsCached)>(TaskCreationOptions.RunContinuationsAsynchronously);
var recipientAdded = new TaskCompletionSource<SocketGroupUser>(TaskCreationOptions.RunContinuationsAsynchronously);
var recipientRemoved = new TaskCompletionSource<SocketGroupUser>(TaskCreationOptions.RunContinuationsAsynchronously);
var groupDestroyed = new TaskCompletionSource<SocketChannel>(TaskCreationOptions.RunContinuationsAsynchronously);
var voiceJoined = new TaskCompletionSource<(ulong UserId, SocketVoiceState Before, SocketVoiceState After)>(TaskCreationOptions.RunContinuationsAsynchronously);
var voiceLeft = new TaskCompletionSource<(ulong UserId, SocketVoiceState Before, SocketVoiceState After)>(TaskCreationOptions.RunContinuationsAsynchronously);
var voiceGrant = new TaskCompletionSource<SocketVoiceServer>(TaskCreationOptions.RunContinuationsAsynchronously);
var voiceEvents = 0;
var errors = new ConcurrentQueue<LogMessage>();
client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
client.MessageReceived += message => { incoming.TrySetResult(message); return Task.CompletedTask; };
client.ReactionAdded += (_, _, reaction) => { reactionAdded.TrySetResult(reaction); return Task.CompletedTask; };
client.ReactionRemoved += (_, _, reaction) => { reactionRemoved.TrySetResult(reaction); return Task.CompletedTask; };
client.ReactionsCleared += (message, channel) => { reactionsCleared.TrySetResult((message.Id, channel.Id)); return Task.CompletedTask; };
client.ReactionsRemovedForEmote += (message, channel, emoji) => { emojiCleared.TrySetResult((message.Id, channel.Id, emoji.Name)); return Task.CompletedTask; };
client.UserIsTyping += (user, channel) => { typing.TrySetResult((user.Id, channel.Id, user.HasValue)); return Task.CompletedTask; };
client.RecipientAdded += user => { recipientAdded.TrySetResult(user); return Task.CompletedTask; };
client.RecipientRemoved += user => { recipientRemoved.TrySetResult(user); return Task.CompletedTask; };
client.ChannelDestroyed += channel => { groupDestroyed.TrySetResult(channel); return Task.CompletedTask; };
client.UserVoiceStateUpdated += (user, before, after) =>
{
    Interlocked.Increment(ref voiceEvents);
    if (after.VoiceChannelId.HasValue) voiceJoined.TrySetResult((user.Id, before, after));
    else voiceLeft.TrySetResult((user.Id, before, after));
    return Task.CompletedTask;
};
client.VoiceServerUpdated += grant => { voiceGrant.TrySetResult(grant); return Task.CompletedTask; };
client.Log += log =>
{
    if (log.Severity <= LogSeverity.Error)
    {
        errors.Enqueue(log);
        Console.Error.WriteLine(log);
    }
    return Task.CompletedTask;
};

try
{
    await client.LoginAsync(TokenType.Bot, LoopbackServer.Token).WaitAsync(deadline.Token);
    await client.StartAsync().WaitAsync(deadline.Token);
    await ready.Task.WaitAsync(deadline.Token);
    await server.Identify.Task.WaitAsync(deadline.Token);
    await server.Heartbeat.Task.WaitAsync(deadline.Token);
    Check(client.CurrentUser.Id == 100, "Gateway READY did not populate the current user.");
    var privateChannel = client.GetChannel(201) as SocketDMChannel;
    Check(privateChannel?.Recipient?.Id == 101, "Gateway READY must cache fixture DM 201 with recipient 101 before testing its reaction and typing events.");
    var group = client.GetChannel(202) as SocketGroupChannel
        ?? throw new InvalidOperationException("Gateway READY did not cache fixture group 202.");
    Check(group.Users.Count == 2 && group.Recipients.Count == 1, "Gateway READY must cache fixture group 202 including self and recipient 101.");
    Console.WriteLine("NativeAOT READY fixture: cached private channel and recipient passed.");

    var currentUser = await client.Rest.GetCurrentUserAsync().WaitAsync(deadline.Token);
    Check(currentUser.Id == 100 && currentUser.IsBot, "REST user response was not decoded.");
    var channel = await client.GetChannelAsync(200).AsTask().WaitAsync(deadline.Token) as IMessageChannel
        ?? throw new InvalidOperationException("REST channel response was not decoded.");
    var guildChannel = channel as IGuildChannel
        ?? throw new InvalidOperationException("REST channel response was not a guild channel.");
    Check(guildChannel.PermissionOverwrites.Any(x => x.TargetId == 400 && x.TargetType == PermissionTarget.Role &&
        x.Permissions.AllowValue == 2048 && x.Permissions.DenyValue == 0) &&
        guildChannel.PermissionOverwrites.Any(x => x.TargetId == 101 && x.TargetType == PermissionTarget.User &&
        x.Permissions.AllowValue == 0 && x.Permissions.DenyValue == 1024),
        "Generated REST channel permission overwrites were not preserved.");
    var sent = await channel.SendMessageAsync("hello from native aot").WaitAsync(deadline.Token);
    Check(sent.Id == 300 && sent.Content == "hello from native aot", "REST message roundtrip failed.");

    await server.SendGatewayAsync("""{"op":0,"s":2,"t":"MESSAGE_CREATE","d":{"id":"301","channel_id":"201","type":0,"content":"hello native gateway","author":{"id":"101","username":"alice","discriminator":"0001"},"timestamp":"2026-01-01T00:00:00Z","mentions":[],"mention_roles":[],"attachments":[],"embeds":[]}}""");
    var received = await incoming.Task.WaitAsync(deadline.Token);
    Check(received.Id == 301 && received.Author.Id == 101 && received.Channel.Id == 201 &&
        received.Content == "hello native gateway", "Gateway message roundtrip failed.");

    await server.SendGatewayAsync("""{"op":0,"s":3,"t":"MESSAGE_REACTION_ADD","d":{"channel_id":"201","message_id":"301","user_id":"101","emoji":{"name":"👍"}}}""");
    var added = await reactionAdded.Task.WaitAsync(deadline.Token);
    Check(added.MessageId == 301 && added.Channel?.Id == 201 && added.UserId == 101 && added.Emote?.Name == "👍",
        "Generated Gateway reaction-add dispatch failed.");

    await server.SendGatewayAsync("""{"op":0,"s":4,"t":"MESSAGE_REACTION_REMOVE","d":{"channel_id":"201","message_id":"301","user_id":"101","emoji":{"name":"👍"}}}""");
    var removed = await reactionRemoved.Task.WaitAsync(deadline.Token);
    Check(removed.MessageId == 301 && removed.Channel?.Id == 201 && removed.UserId == 101 && removed.Emote?.Name == "👍",
        "Generated Gateway reaction-remove dispatch failed.");

    await server.SendGatewayAsync("""{"op":0,"s":5,"t":"MESSAGE_REACTION_REMOVE_ALL","d":{"channel_id":"201","message_id":"301"}}""");
    Check(await reactionsCleared.Task.WaitAsync(deadline.Token) == (301UL, 201UL), "Generated reaction-clear dispatch failed.");
    await server.SendGatewayAsync("""{"op":0,"s":6,"t":"MESSAGE_REACTION_REMOVE_EMOJI","d":{"channel_id":"201","message_id":"301","emoji":{"name":"👍"}}}""");
    Check(await emojiCleared.Task.WaitAsync(deadline.Token) == (301UL, 201UL, "👍"), "Generated emoji-reaction-clear dispatch failed.");

    await server.SendGatewayAsync("""{"op":0,"s":7,"t":"TYPING_START","d":{"channel_id":"201","user_id":"101","timestamp":1793491200}}""");
    Check(await typing.Task.WaitAsync(deadline.Token) == (101UL, 201UL, true), "Generated typing dispatch or cached user resolution failed.");

    await server.SendGatewayAsync("""{"op":0,"s":8,"t":"CHANNEL_RECIPIENT_ADD","d":{"channel_id":"202","user":{"id":"102","username":"bob","discriminator":"0001"}}}""");
    var joined = await recipientAdded.Task.WaitAsync(deadline.Token);
    Check(joined.Id == 102 && joined.Channel.Id == 202 && ReferenceEquals(group.GetUser(102), joined),
        "Generated recipient-add dispatch did not populate the group cache.");
    await server.SendGatewayAsync("""{"op":0,"s":9,"t":"CHANNEL_RECIPIENT_REMOVE","d":{"channel_id":"202","user":{"id":"102"}}}""");
    var left = await recipientRemoved.Task.WaitAsync(deadline.Token);
    Check(ReferenceEquals(left, joined) && group.GetUser(102) is null && client.GetUser(102) is null,
        "Generated recipient-remove dispatch did not release its group-owned reference.");
    await server.SendGatewayAsync("""{"op":0,"s":10,"t":"VOICE_STATE_UPDATE","d":{"guild_id":null,"channel_id":"202","user_id":"101","connection_id":"voice-connection","session_id":"session","member":null,"mute":false,"deaf":false,"self_mute":true,"self_deaf":false,"self_video":false,"self_stream":false,"suppress":false,"request_to_speak_timestamp":null,"is_mobile":false,"viewer_stream_keys":[],"e2ee_capable":true,"p2p":false,"version":1}}""");
    var joinedVoice = await voiceJoined.Task.WaitAsync(deadline.Token);
    Check(joinedVoice.UserId == 101 && joinedVoice.After.VoiceChannelId == 202 &&
        joinedVoice.After.ConnectionId == "voice-connection" && joinedVoice.After.IsSelfMuted,
        "Generated private voice join did not preserve its channel and connection.");
    await server.SendGatewayAsync("""{"op":0,"s":11,"t":"VOICE_STATE_UPDATE","d":{"guild_id":null,"channel_id":null,"user_id":"101","connection_id":"old-connection"}}""");
    await server.SendGatewayAsync("""{"op":0,"s":12,"t":"VOICE_STATE_UPDATE","d":{"guild_id":null,"channel_id":null,"user_id":"101","connection_id":"voice-connection"}}""");
    var leftVoice = await voiceLeft.Task.WaitAsync(deadline.Token);
    Check(leftVoice.UserId == 101 && leftVoice.Before.VoiceChannelId == 202 &&
        leftVoice.Before.ConnectionId == "voice-connection" && leftVoice.After.VoiceChannelId is null &&
        Volatile.Read(ref voiceEvents) == 2, "Private voice leave removed the wrong connection or lost its previous state.");

    await server.SendGatewayAsync("""{"op":0,"s":13,"t":"VOICE_SERVER_UPDATE","d":{"guild_id":"999","channel_id":"202","connection_id":"voice-connection","endpoint":"wss://example.invalid","token":"fixture-voice-token","e2ee_key":"fixture-voice-key","room":"fixture-room","shard":null}}""");
    var grant = await voiceGrant.Task.WaitAsync(deadline.Token);
    Check(grant.Guild.Id == 999 && grant.ChannelId == 202 && grant.ConnectionId == "voice-connection" &&
        grant.Endpoint == "wss://example.invalid" && grant.Token == "fixture-voice-token" && grant.E2eeKey == "fixture-voice-key",
        "Generated voice grant did not preserve its routing and encryption fields.");

    await server.SendGatewayAsync("""{"op":0,"s":14,"t":"CHANNEL_DELETE","d":{"id":"202","type":3}}""");
    Check((await groupDestroyed.Task.WaitAsync(deadline.Token)).Id == 202 && client.GetChannel(202) is null &&
        client.GetUser(101) is null && client.GetUser(100)?.Id == 100 && client.GetChannel(201) is SocketDMChannel,
        "Group deletion did not preserve self ownership and the independent DM cache.");
    server.VerifyRequests();
    Check(errors.IsEmpty, "The SDK logged an error during the NativeAOT loopback check.");
    Console.WriteLine("NativeAOT loopback discovery, REST user/channel/overwrites/message, Gateway Identify/heartbeat/READY/message/reactions/typing/group recipients/voice state and grant/cache ownership passed.");
}
finally
{
    await client.StopAsync().WaitAsync(TimeSpan.FromSeconds(10));
}

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

internal sealed class LoopbackServer : IAsyncDisposable
{
    internal const string Token = "native-aot-local-token";
    private readonly HttpListener _listener = new();
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly ConcurrentQueue<RecordedRequest> _requests = new();
    private readonly Task _httpLoop;
    private Task? _gatewayLoop;
    private WebSocket? _gateway;
    internal string BaseUrl { get; }
    internal TaskCompletionSource Identify { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal TaskCompletionSource Heartbeat { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal LoopbackServer()
    {
        var reservation = new TcpListener(IPAddress.Loopback, 0);
        reservation.Start();
        int port = ((IPEndPoint)reservation.LocalEndpoint).Port;
        reservation.Stop();
        BaseUrl = $"http://127.0.0.1:{port}/";
        _listener.Prefixes.Add(BaseUrl);
        _listener.Start();
        _httpLoop = RunHttpAsync();
    }

    private async Task RunHttpAsync()
    {
        try
        {
            while (!_stop.IsCancellationRequested)
            {
                var context = await _listener.GetContextAsync().WaitAsync(_stop.Token);
                string path = context.Request.Url!.AbsolutePath;
                if (context.Request.IsWebSocketRequest && path == "/gateway")
                {
                    Require(_gatewayLoop == null, "Unexpected second Gateway connection.");
                    Require(context.Request.Url.Query == "?v=1&encoding=json", "Incorrect Gateway protocol query.");
                    _gatewayLoop = RunGatewayAsync(context);
                    continue;
                }
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                string body = await reader.ReadToEndAsync(_stop.Token);
                _requests.Enqueue(new(context.Request.HttpMethod, path, context.Request.Headers["Authorization"], body));
                string? payload = (context.Request.HttpMethod, path) switch
                {
                    ("GET", "/.well-known/fluxer") => "{\"endpoints\":{\"api_public\":\"" + BaseUrl +
                        "api\",\"gateway\":\"" + BaseUrl.Replace("http://", "ws://", StringComparison.Ordinal) + "gateway\"}}",
                    ("GET", "/api/v1/users/@me") => """{"id":"100","username":"testbot","discriminator":"0001","bot":true}""",
                    ("GET", "/api/v1/channels/200") => """{"id":"200","type":0,"guild_id":"400","name":"general","position":0,"nsfw":false,"nsfw_override":null,"content_warning_level":0,"content_warning_text":null,"permission_overwrites":[{"id":"400","type":0,"allow":"2048","deny":"0"},{"id":"101","type":1,"allow":"0","deny":"1024"}]}""",
                    ("POST", "/api/v1/channels/200/messages") => """{"id":"300","channel_id":"200","type":0,"content":"hello from native aot","author":{"id":"100","username":"testbot","discriminator":"0001","bot":true},"timestamp":"2026-01-01T00:00:00Z","mentions":[],"mention_roles":[],"attachments":[],"embeds":[]}""",
                    _ => null
                };
                context.Response.StatusCode = payload == null ? 404 : 200;
                context.Response.ContentType = "application/json";
                byte[] bytes = Encoding.UTF8.GetBytes(payload ?? """{"code":"UNKNOWN_ROUTE","message":"Unexpected local smoke-test route"}""");
                context.Response.ContentLength64 = bytes.Length;
                await context.Response.OutputStream.WriteAsync(bytes, _stop.Token);
                context.Response.Close();
            }
        }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
        catch (HttpListenerException) when (_stop.IsCancellationRequested) { }
        catch (ObjectDisposedException) when (_stop.IsCancellationRequested) { }
    }

    private async Task RunGatewayAsync(HttpListenerContext context)
    {
        try
        {
            _gateway = (await context.AcceptWebSocketAsync(null)).WebSocket;
            await SendGatewayAsync("""{"op":10,"d":{"heartbeat_interval":60000}}""");
            var buffer = new byte[16384];
            while (!_stop.IsCancellationRequested && _gateway.State == WebSocketState.Open)
            {
                using var packet = new MemoryStream();
                WebSocketReceiveResult frame;
                do
                {
                    frame = await _gateway.ReceiveAsync(new ArraySegment<byte>(buffer), _stop.Token);
                    if (frame.MessageType == WebSocketMessageType.Close)
                    {
                        await _gateway.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                        return;
                    }
                    Require(frame.MessageType == WebSocketMessageType.Text, "Gateway sent a non-JSON frame.");
                    Require(packet.Length + frame.Count <= 16384, "Gateway frame exceeded the protocol limit.");
                    packet.Write(buffer, 0, frame.Count);
                } while (!frame.EndOfMessage);
                using var document = JsonDocument.Parse(packet.ToArray());
                var envelope = document.RootElement;
                switch (envelope.GetProperty("op").GetInt32())
                {
                    case 2:
                        var data = envelope.GetProperty("d");
                        Require(data.GetProperty("token").GetString() == Token, "Identify used an incorrect token.");
                        Require(!data.TryGetProperty("intents", out _), "Discord intents were sent to Fluxer.");
                        Require(data.GetProperty("properties").GetProperty("e2ee_capable").GetBoolean(), "Identify omitted voice capabilities.");
                        Identify.TrySetResult();
                        await SendGatewayAsync("""{"op":0,"s":1,"t":"READY","d":{"v":1,"session_id":"native-aot-session","user":{"id":"100","username":"testbot","discriminator":"0001","bot":true},"guilds":[],"private_channels":[{"id":"202","type":3,"recipients":[{"id":"100","username":"testbot","discriminator":"0001","bot":true},{"id":"101","username":"alice","discriminator":"0001"}]},{"id":"201","type":1,"recipients":[{"id":"101","username":"alice","discriminator":"0001"}]}]}}""");
                        break;
                    case 1:
                        Heartbeat.TrySetResult();
                        await SendGatewayAsync("""{"op":11,"d":null}""");
                        break;
                    default:
                        throw new InvalidOperationException("Unexpected Gateway opcode in the local smoke test.");
                }
            }
        }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
        catch (WebSocketException) when (_stop.IsCancellationRequested || _gateway?.State != WebSocketState.Open) { }
        catch (Exception ex)
        {
            Identify.TrySetException(ex);
            Heartbeat.TrySetException(ex);
            throw;
        }
    }

    internal async Task SendGatewayAsync(string json)
    {
        await _sendLock.WaitAsync(_stop.Token);
        try
        {
            await _gateway!.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(json)),
                WebSocketMessageType.Text, true, _stop.Token);
        }
        finally { _sendLock.Release(); }
    }

    internal void VerifyRequests()
    {
        var requests = _requests.ToArray();
        Require(requests.Any(x => x.Path == "/.well-known/fluxer" && x.Authorization == null), "Unauthenticated discovery was not requested.");
        Require(requests.Any(x => x.Method == "GET" && x.Path == "/api/v1/users/@me"), "Current-user route was not requested.");
        Require(requests.Any(x => x.Method == "GET" && x.Path == "/api/v1/channels/200"), "Channel route was not requested.");
        var sends = requests.Where(x => x.Method == "POST" && x.Path == "/api/v1/channels/200/messages").ToArray();
        Require(sends.Length == 1, "Message must be submitted exactly once.");
        using var body = JsonDocument.Parse(sends[0].Body);
        Require(body.RootElement.GetProperty("content").GetString() == "hello from native aot", "Generated message JSON omitted content.");
        Require(requests.Where(x => x.Path.StartsWith("/api/", StringComparison.Ordinal)).All(x => x.Authorization == "Bot " + Token), "REST Bot authorization was incorrect.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    public async ValueTask DisposeAsync()
    {
        _stop.Cancel();
        _listener.Close();
        _gateway?.Abort();
        try
        {
            await _httpLoop;
            if (_gatewayLoop != null) await _gatewayLoop;
        }
        finally
        {
            _gateway?.Dispose();
            _sendLock.Dispose();
            _stop.Dispose();
        }
    }

    private sealed record RecordedRequest(string Method, string Path, string? Authorization, string Body);
}
