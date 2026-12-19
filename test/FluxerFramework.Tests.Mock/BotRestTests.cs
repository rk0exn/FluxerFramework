using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using FluxerFramework;
using FluxerFramework.Rest;
using FluxerFramework.WebSocket;
using FluxerFramework.Webhook;
using Xunit;

namespace FluxerMockTests;

public partial class BotRestTests
{
    [Fact]
    public async Task LoginAndSendMessage_UseBotAuthenticationAndExpectedRoutes()
    {
        await using var server = new MockServer();
        using var client = new DiscordRestClient(new DiscordRestConfig
        {
            InstanceOrigin = server.BaseUrl
        });

        await client.LoginAsync(TokenType.Bot, "mock-token").WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal(100UL, client.CurrentUser.Id);
        var channel = Assert.IsAssignableFrom<IMessageChannel>(await client.GetChannelAsync(200));
        var message = await channel.SendMessageAsync("hello from test");
        Assert.Equal(300UL, message.Id);
        Assert.Equal("hello from test", message.Content);
        var requests = server.Requests.ToArray();
        var discovery = Assert.Single(requests, r => r.Method == "GET" && r.Path == "/.well-known/fluxer");
        Assert.Null(discovery.Authorization);
        Assert.Contains(requests, r => r.Method == "GET" && r.Path == "/api/v1/users/@me");
        Assert.Contains(requests, r => r.Method == "GET" && r.Path == "/api/v1/channels/200");
        var send = Assert.Single(requests, r => r.Method == "POST" && r.Path == "/api/v1/channels/200/messages");
        Assert.Equal("Bot mock-token", send.Authorization);
        using var body = JsonDocument.Parse(send.Body);
        Assert.Equal("hello from test", body.RootElement.GetProperty("content").GetString());
        Assert.All(requests.Where(r => r.Path.StartsWith("/api/", StringComparison.Ordinal)),
            r => Assert.Equal("Bot mock-token", r.Authorization));
    }

    [Fact]
    public async Task Webhook_ValidDiscoveredUrlSendsOnlyToDiscoveredApi()
    {
        await using var server = new MockServer();
        var url = server.BaseUrl + "api/v1/webhooks/123/mock-webhook-token";
        using var webhook = await Task.Run(() => new DiscordWebhookClient(url, new DiscordRestConfig { InstanceOrigin = server.BaseUrl }))
            .WaitAsync(TimeSpan.FromSeconds(10));
        var id = await webhook.SendMessageAsync("hello webhook").WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal(301UL, id);

        var requests = server.Requests.ToArray();
        Assert.Contains(requests, r => r.Method == "GET" && r.Path == "/.well-known/fluxer");
        Assert.Contains(requests, r => r.Method == "GET" && r.Path == "/api/v1/webhooks/123/mock-webhook-token");
        var send = Assert.Single(requests, r => r.Method == "POST" && r.Path == "/api/v1/webhooks/123/mock-webhook-token");
        using var body = JsonDocument.Parse(send.Body);
        Assert.Equal("hello webhook", body.RootElement.GetProperty("content").GetString());
        Assert.All(requests, r => Assert.Null(r.Authorization));
    }

    [Fact]
    public async Task Webhook_ExternalOrWrongPathIsRejectedWithoutSendingToken()
    {
        await using var server = new MockServer();
        await using var external = new MockServer();
        const string token = "must-not-leak";
        var config = new DiscordRestConfig { InstanceOrigin = server.BaseUrl };
        await Task.Run(() => Assert.Throws<ArgumentException>(() => new DiscordWebhookClient(external.BaseUrl + "api/v1/webhooks/123/" + token, config)))
            .WaitAsync(TimeSpan.FromSeconds(10));
        await Task.Run(() => Assert.Throws<ArgumentException>(() => new DiscordWebhookClient(server.BaseUrl + "other/v1/webhooks/123/" + token, config)))
            .WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Empty(external.Requests);
        Assert.Equal(2, server.Requests.Count);
        Assert.All(server.Requests, request =>
        {
            Assert.Equal("/.well-known/fluxer", request.Path);
            Assert.Null(request.Authorization);
            Assert.DoesNotContain(token, request.Body);
        });
    }

    [Fact]
    public async Task Gateway_IdentifiesAfterHelloAndDeliversMessage()
    {
        await using var server = new MockServer();
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var received = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
        client.MessageReceived += message => { received.TrySetResult(message); return Task.CompletedTask; };

        await client.LoginAsync(TokenType.Bot, "mock-token");
        await client.StartAsync();
        var identifyJson = await server.Identify.Task.WaitAsync(TimeSpan.FromSeconds(10));
        using var identify = JsonDocument.Parse(identifyJson);
        Assert.Equal(2, identify.RootElement.GetProperty("op").GetInt32());
        Assert.Equal("mock-token", identify.RootElement.GetProperty("d").GetProperty("token").GetString());
        Assert.False(identify.RootElement.GetProperty("d").TryGetProperty("intents", out _));
        var properties = identify.RootElement.GetProperty("d").GetProperty("properties");
        Assert.False(string.IsNullOrWhiteSpace(properties.GetProperty("os").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(properties.GetProperty("browser").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(properties.GetProperty("device").GetString()));
        Assert.True(properties.GetProperty("e2ee_capable").GetBoolean());
        await server.Heartbeat.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal("?v=1&encoding=json", server.GatewayQuery);
        await ready.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal(100UL, client.CurrentUser.Id);

        await server.SendGatewayAsync("""{"op":0,"s":2,"t":"MESSAGE_CREATE","d":{"id":"300","channel_id":"200","type":0,"content":"hello gateway","author":{"id":"101","username":"alice","discriminator":"0001"},"timestamp":"2026-01-01T00:00:00Z","mentions":[],"mention_roles":[],"attachments":[],"embeds":[]}}""");
        var message = await received.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal("hello gateway", message.Content);
        Assert.Equal(101UL, message.Author.Id);
        await client.StopAsync();
    }

    [Fact]
    public async Task Gateway_NestedGuildCreatePopulatesChannelAndDeliversGuildMessage()
    {
        await using var server = new MockServer(guildMode: true);
        using var client = new DiscordSocketClient(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl });
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var received = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
        client.MessageReceived += message => { received.TrySetResult(message); return Task.CompletedTask; };

        await client.LoginAsync(TokenType.Bot, "mock-token");
        await client.StartAsync();
        await ready.Task.WaitAsync(TimeSpan.FromSeconds(10));
        var guild = client.GetGuild(123);
        Assert.NotNull(guild);
        Assert.Equal("Guild", guild.Name);
        Assert.Equal("general", guild.GetTextChannel(456).Name);

        await server.SendGatewayAsync("""{"op":0,"s":3,"t":"MESSAGE_CREATE","d":{"id":"301","channel_id":"456","guild_id":"123","type":0,"content":"hello guild","author":{"id":"20","username":"alice","discriminator":"0001"},"timestamp":"2026-01-01T00:00:00Z","flags":0,"pinned":false,"mention_everyone":false,"tts":false,"mentions":[],"mention_roles":[],"attachments":[],"embeds":[],"stickers":[]}}""");
        var message = await received.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal("hello guild", message.Content);
        Assert.Equal(20UL, message.Author.Id);
        Assert.Equal(456UL, message.Channel.Id);
        await client.StopAsync();
    }

    private sealed record Request(string Method, string Path, string? Authorization, string Body);

    private sealed class MockServer : IAsyncDisposable
    {
        private readonly HttpListener _listener = new();
        private readonly CancellationTokenSource _stop = new();
        private readonly Task _loop;
        private readonly bool _guildMode;
        public ConcurrentQueue<Request> Requests { get; } = new();
        public string BaseUrl { get; }
        public string? GatewayQuery { get; private set; }
        public TaskCompletionSource<string> Identify { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public System.Threading.Channels.Channel<JsonElement> VoiceRequests { get; } = System.Threading.Channels.Channel.CreateUnbounded<JsonElement>();
        public bool RejectResume { get; set; }
        public TaskCompletionSource<JsonElement> Resume { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Heartbeat { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private WebSocket? _gateway;
        private Task? _gatewayTask;

        public MockServer(bool guildMode = false)
        {
            _guildMode = guildMode;
            var socket = new TcpListener(IPAddress.Loopback, 0);
            socket.Start();
            int port = ((IPEndPoint)socket.LocalEndpoint).Port;
            socket.Stop();
            BaseUrl = $"http://127.0.0.1:{port}/";
            _listener.Prefixes.Add(BaseUrl);
            _listener.Start();
            _loop = RunAsync();
        }

        private async Task RunAsync()
        {
            while (!_stop.IsCancellationRequested)
            {
                HttpListenerContext context;
                try { context = await _listener.GetContextAsync().WaitAsync(_stop.Token); }
                catch (OperationCanceledException) { break; }
                catch (HttpListenerException) when (_stop.IsCancellationRequested) { break; }
                if (context.Request.IsWebSocketRequest && context.Request.Url!.AbsolutePath == "/gateway")
                {
                    GatewayQuery = context.Request.Url.Query;
                    _gatewayTask = RunGatewayAsync(context);
                    continue;
                }
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                var body = await reader.ReadToEndAsync();
                var path = Uri.UnescapeDataString(context.Request.Url!.AbsolutePath);
                Requests.Enqueue(new(context.Request.HttpMethod, path, context.Request.Headers["Authorization"], body));
                var payload = (context.Request.HttpMethod, path) switch
                {
                    ("GET", "/.well-known/fluxer") => JsonSerializer.Serialize(new
                    {
                        endpoints = new { api_public = BaseUrl + "api", gateway = BaseUrl.Replace("http://", "ws://") + "gateway" }
                    }),
                    ("GET", "/api/v1/webhooks/123/mock-webhook-token") => """{"id":"123","type":1,"channel_id":"200","name":"test","token":"mock-webhook-token"}""",
                    ("POST", "/api/v1/webhooks/123/mock-webhook-token") => """{"id":"301","channel_id":"200","type":0,"content":"hello webhook"}""",
                    ("GET", "/api/v1/users/@me") => """{"id":"100","username":"testbot","discriminator":"0001","bot":true}""",
                    ("GET", "/api/v1/oauth2/applications/@me") => """{"id":"100","name":"testbot","description":"","icon":null}""",
                    ("GET", "/api/v1/channels/200") => """{"id":"200","type":0,"guild_id":"400","name":"general","position":0,"permission_overwrites":[]}""",
                    ("POST", "/api/v1/channels/200/messages") => """{"id":"300","channel_id":"200","type":0,"content":"hello from test","author":{"id":"100","username":"testbot","discriminator":"0001","bot":true},"timestamp":"2026-01-01T00:00:00Z","mentions":[],"mention_roles":[],"attachments":[],"embeds":[]}""",
                    _ => null
                };
                context.Response.StatusCode = payload is null ? 404 : 200;
                context.Response.ContentType = "application/json";
                var bytes = Encoding.UTF8.GetBytes(payload ?? """{"message":"Unexpected mock route","code":0}""");
                context.Response.ContentLength64 = bytes.Length;
                await context.Response.OutputStream.WriteAsync(bytes);
                context.Response.Close();
            }
        }

        private async Task RunGatewayAsync(HttpListenerContext context)
        {
            try
            {
                var socket = (await context.AcceptWebSocketAsync(null)).WebSocket;
                Interlocked.Exchange(ref _gateway, socket)?.Dispose();
                await SendGatewayAsync("""{"op":10,"d":{"heartbeat_interval":60000}}""");
                var buffer = new byte[16384];
                while (!_stop.IsCancellationRequested && socket.State == WebSocketState.Open)
                {
                    var frame = await socket.ReceiveAsync(buffer, _stop.Token);
                    if (frame.MessageType == WebSocketMessageType.Close)
                    {
                        await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                        break;
                    }
                    var text = Encoding.UTF8.GetString(buffer, 0, frame.Count);
                    using var document = JsonDocument.Parse(text);
                    var op = document.RootElement.GetProperty("op").GetInt32();
                    if (op == 2)
                    {
                        Identify.TrySetResult(text);
                        if (_guildMode)
                        {
                            // Fixtures follow https://docs.fluxer.com/gateway/events/ (READY and GUILD_CREATE).
                            await SendGatewayAsync("""{"op":0,"s":1,"t":"READY","d":{"v":1,"session_id":"session","user":{"id":"100","username":"testbot","discriminator":"0001","bot":true},"guilds":[{"id":"123","unavailable":true}],"private_channels":[]}}""");
                            await SendGatewayAsync("""{"op":0,"s":2,"t":"GUILD_CREATE","d":{"id":"123","properties":{"id":"123","name":"Guild","owner_id":"10","features":[]},"roles":[],"channels":[{"id":"456","guild_id":"123","type":0,"name":"general","position":0,"permission_overwrites":[]},{"id":"457","guild_id":"123","type":13,"name":"stage","permission_overwrites":[]},{"id":"458","guild_id":"123","type":2,"name":"voice","permission_overwrites":[]}],"emojis":[],"stickers":[],"members":[{"user":{"id":"10"},"roles":[],"joined_at":"2026-01-01T00:00:00Z","mute":false,"deaf":false}],"member_count":1,"presences":[],"voice_states":[],"joined_at":"2026-01-01T00:00:00Z"}}""");
                        }
                        else
                            await SendGatewayAsync("""{"op":0,"s":1,"t":"READY","d":{"v":1,"session_id":"session","user":{"id":"100","username":"testbot","discriminator":"0001","bot":true},"guilds":[],"private_channels":[{"id":"200","type":1,"recipients":[{"id":"101","username":"alice","discriminator":"0001"}]}]}}""");
                    }
                    else if (op == 6)
                    {
                        var resume = document.RootElement.GetProperty("d").Clone();
                        Resume.TrySetResult(resume);
                        await SendGatewayAsync(RejectResume ? """{"op":9,"d":false}""" : """{"op":0,"s":6,"t":"RESUMED","d":{}}""");
                    }
                    else if (op == 4)
                        VoiceRequests.Writer.TryWrite(document.RootElement.GetProperty("d").Clone());
                    else if (op == 1)
                    {
                        Heartbeat.TrySetResult();
                        await SendGatewayAsync("""{"op":11,"d":null}""");
                    }
                }
            }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
            catch (WebSocketException) when (_stop.IsCancellationRequested || _gateway?.State != WebSocketState.Open) { }
        }

        public Task SendGatewayAsync(string message) => _gateway!.SendAsync(
            new ArraySegment<byte>(Encoding.UTF8.GetBytes(message)), WebSocketMessageType.Text, true, _stop.Token);

        public async ValueTask DisposeAsync()
        {
            _stop.Cancel();
            _listener.Close();
            await _loop;
            if (_gatewayTask is not null) await _gatewayTask;
            _gateway?.Dispose();
            _stop.Dispose();
        }
    }
}
