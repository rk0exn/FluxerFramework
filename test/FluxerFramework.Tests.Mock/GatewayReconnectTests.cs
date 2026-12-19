using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using FluxerFramework;
using FluxerFramework.WebSocket;
using Xunit;

namespace FluxerMockTests;

public sealed class GatewayReconnectTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    [Fact]
    public async Task ReconnectResumesAtProcessedSequenceAndRetainsCachedChannels()
    {
        await using var server = new ResumeServer();
        using var client = CreateClient(server);
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var replay = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var connectedAgain = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int readyCount = 0, connectedCount = 0;
        client.Ready += () => { Interlocked.Increment(ref readyCount); ready.TrySetResult(); return Task.CompletedTask; };
        client.Connected += () => { if (Interlocked.Increment(ref connectedCount) == 2) connectedAgain.TrySetResult(); return Task.CompletedTask; };
        client.MessageReceived += message => { if (message.Id == 303) replay.TrySetResult(message); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await ready.Task.WaitAsync(Timeout);
        var cached = client.GetChannel(200);
        Assert.NotNull(cached);
        await server.RequestReconnectAsync();
        using var resume = JsonDocument.Parse(await server.SecondAuthentication.Task.WaitAsync(Timeout));
        Assert.Equal(6, resume.RootElement.GetProperty("op").GetInt32());
        var data = resume.RootElement.GetProperty("d");
        Assert.Equal(ResumeServer.Token, data.GetProperty("token").GetString());
        Assert.Equal("session-1", data.GetProperty("session_id").GetString());
        Assert.Equal(1, data.GetProperty("seq").GetInt32());
        Assert.Equal(4000, await server.FirstCloseCode.Task.WaitAsync(Timeout));
        Assert.Equal("replayed", (await replay.Task.WaitAsync(Timeout)).Content);
        await connectedAgain.Task.WaitAsync(Timeout);
        Assert.Same(cached, client.GetChannel(200));
        Assert.Equal(100UL, client.CurrentUser.Id);
        Assert.Equal(1, readyCount);
        await client.StopAsync();
    }

    [Fact]
    public async Task InvalidResumeIdentifiesAgainOnTheSameNewSocket()
    {
        await using var server = new ResumeServer(rejectResume: true);
        using var client = CreateClient(server);
        var firstReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var freshReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int readyCount = 0;
        client.Ready += () => { if (Interlocked.Increment(ref readyCount) == 1) firstReady.TrySetResult(); else freshReady.TrySetResult(); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await firstReady.Task.WaitAsync(Timeout);
        var previousChannel = client.GetChannel(200);
        await server.RequestReconnectAsync();
        await freshReady.Task.WaitAsync(Timeout);
        using var resume = JsonDocument.Parse(await server.SecondAuthentication.Task.WaitAsync(Timeout));
        Assert.Equal(6, resume.RootElement.GetProperty("op").GetInt32());
        Assert.Equal(2, server.ConnectionCount);
        Assert.Equal(2, server.IdentifyCount);
        Assert.NotSame(previousChannel, client.GetChannel(200));
        Assert.Equal(100UL, client.CurrentUser.Id);
        await client.StopAsync();
    }

    [Fact]
    public async Task TransientFailureWhileSocketIsOpenClosesResumably()
    {
        await using var server = new ResumeServer();
        using var client = CreateClient(server);
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await ready.Task.WaitAsync(Timeout);

        // Inject a transient manager error while the real loopback socket is
        // still open, exercising the close code actually seen by the server.
        var manager = typeof(DiscordSocketClient).GetField("_connection", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(client)!;
        manager.GetType().GetMethod("Error")!.Invoke(manager, [new TimeoutException("controlled transient failure")]);

        Assert.Equal(4000, await server.FirstCloseCode.Task.WaitAsync(Timeout));
        using var authentication = JsonDocument.Parse(await server.SecondAuthentication.Task.WaitAsync(Timeout));
        Assert.Equal(6, authentication.RootElement.GetProperty("op").GetInt32());
        await client.StopAsync();
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(1001)]
    public async Task NormalServerCloseStartsANewSession(int closeCode)
    {
        await using var server = new ResumeServer();
        using var client = CreateClient(server);
        var firstReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var nextReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int readyCount = 0;
        client.Ready += () => { if (Interlocked.Increment(ref readyCount) == 1) firstReady.TrySetResult(); else nextReady.TrySetResult(); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await firstReady.Task.WaitAsync(Timeout);
        await server.CloseFirstAsync(closeCode);
        Assert.Equal(closeCode, await server.FirstCloseCode.Task.WaitAsync(Timeout));
        using var authentication = JsonDocument.Parse(await server.SecondAuthentication.Task.WaitAsync(Timeout));
        Assert.Equal(2, authentication.RootElement.GetProperty("op").GetInt32());
        await nextReady.Task.WaitAsync(Timeout);
        Assert.Equal(2, server.IdentifyCount);
        await client.StopAsync();
    }

    [Fact]
    public async Task ResumableServerCloseIsAcknowledgedWithoutEndingTheSession()
    {
        await using var server = new ResumeServer();
        using var client = CreateClient(server);
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var replay = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
        client.MessageReceived += message => { if (message.Id == 303) replay.TrySetResult(message); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await ready.Task.WaitAsync(Timeout);
        await server.CloseFirstAsync(4000);
        Assert.Equal(4000, await server.FirstCloseCode.Task.WaitAsync(Timeout));
        using var authentication = JsonDocument.Parse(await server.SecondAuthentication.Task.WaitAsync(Timeout));
        Assert.Equal(6, authentication.RootElement.GetProperty("op").GetInt32());
        Assert.Equal("replayed", (await replay.Task.WaitAsync(Timeout)).Content);
        await client.StopAsync();
    }

    [Fact]
    public async Task RejectedSequenceStartsFreshInsteadOfResumingAgain()
    {
        await using var server = new ResumeServer();
        using var client = CreateClient(server);
        var firstReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var freshReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int readyCount = 0;
        client.Ready += () => { if (Interlocked.Increment(ref readyCount) == 1) firstReady.TrySetResult(); else freshReady.TrySetResult(); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await firstReady.Task.WaitAsync(Timeout);
        await server.CloseFirstAsync(4007);
        await freshReady.Task.WaitAsync(Timeout);
        using var authentication = JsonDocument.Parse(await server.SecondAuthentication.Task.WaitAsync(Timeout));
        Assert.Equal(2, authentication.RootElement.GetProperty("op").GetInt32());
        Assert.Equal(2, server.IdentifyCount);
        await client.StopAsync();
    }

    [Theory]
    [InlineData(4004)]
    [InlineData(4010)]
    [InlineData(4011)]
    [InlineData(4012)]
    public async Task PermanentCloseDoesNotRetry(int closeCode)
    {
        await using var server = new ResumeServer();
        using var client = CreateClient(server);
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
        client.Disconnected += _ => { disconnected.TrySetResult(); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await ready.Task.WaitAsync(Timeout);
        await server.CloseFirstAsync(closeCode);
        await disconnected.Task.WaitAsync(Timeout);
        // A transient close retries after the initial one-second backoff.
        await Task.Delay(1300);
        Assert.Equal(1, server.ConnectionCount);
        Assert.Equal(ConnectionState.Disconnected, client.ConnectionState);
    }

    [Fact]
    public async Task RequestedStopClosesWithoutAnErrorLog()
    {
        await using var server = new ResumeServer();
        using var client = CreateClient(server);
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var errors = new ConcurrentQueue<LogMessage>();
        client.Ready += () => { ready.TrySetResult(); return Task.CompletedTask; };
        client.Disconnected += _ => { disconnected.TrySetResult(); return Task.CompletedTask; };
        client.Log += entry => { if (entry.Severity <= LogSeverity.Error) errors.Enqueue(entry); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await ready.Task.WaitAsync(Timeout);
        await client.StopAsync();
        await disconnected.Task.WaitAsync(Timeout);
        Assert.Empty(errors);
        Assert.Equal(1, server.ConnectionCount);
        Assert.Equal(1000, await server.FirstCloseCode.Task.WaitAsync(Timeout));
    }

    [Fact]
    public async Task StartAfterNormalStopIdentifiesInsteadOfResumingTheEndedSession()
    {
        await using var server = new ResumeServer();
        using var client = CreateClient(server);
        var firstReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var nextReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var warnings = new ConcurrentQueue<LogMessage>();
        int readyCount = 0;
        client.Ready += () => { if (Interlocked.Increment(ref readyCount) == 1) firstReady.TrySetResult(); else nextReady.TrySetResult(); return Task.CompletedTask; };
        client.Disconnected += _ => { disconnected.TrySetResult(); return Task.CompletedTask; };
        client.Log += entry => { if (entry.Message?.Contains("Failed to resume previous session", StringComparison.Ordinal) == true) warnings.Enqueue(entry); return Task.CompletedTask; };
        await client.LoginAsync(TokenType.Bot, ResumeServer.Token);
        await client.StartAsync();
        await firstReady.Task.WaitAsync(Timeout);
        var originalChannel = client.GetChannel(200);
        await client.StopAsync();
        await disconnected.Task.WaitAsync(Timeout);
        Assert.Equal(1000, await server.FirstCloseCode.Task.WaitAsync(Timeout));
        await client.StartAsync();
        using var authentication = JsonDocument.Parse(await server.SecondAuthentication.Task.WaitAsync(Timeout));
        Assert.Equal(2, authentication.RootElement.GetProperty("op").GetInt32());
        await nextReady.Task.WaitAsync(Timeout);
        Assert.Equal(2, server.IdentifyCount);
        Assert.NotSame(originalChannel, client.GetChannel(200));
        Assert.Empty(warnings);
        await client.StopAsync();
    }

    private static DiscordSocketClient CreateClient(ResumeServer server)
        => new(new DiscordSocketConfig { InstanceOrigin = server.BaseUrl, ConnectionTimeout = 10000 });

    private sealed class ResumeServer : IAsyncDisposable
    {
        internal const string Token = "local-gateway-token";
        private readonly HttpListener _listener = new();
        private readonly CancellationTokenSource _stop = new();
        private readonly ConcurrentBag<Task> _connections = new();
        private readonly ConcurrentBag<Peer> _peers = new();
        private readonly Task _httpLoop;
        private readonly bool _rejectResume;
        private readonly TaskCompletionSource<Peer> _firstPeer = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _connectionCount, _identifyCount;
        internal string BaseUrl { get; }
        internal int ConnectionCount => Volatile.Read(ref _connectionCount);
        internal int IdentifyCount => Volatile.Read(ref _identifyCount);
        internal TaskCompletionSource<string> SecondAuthentication { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal TaskCompletionSource<int> FirstCloseCode { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        internal ResumeServer(bool rejectResume = false)
        {
            _rejectResume = rejectResume;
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
                    if (context.Request.IsWebSocketRequest)
                    {
                        _connections.Add(RunGatewayAsync(context, Interlocked.Increment(ref _connectionCount)));
                        continue;
                    }
                    string path = context.Request.Url!.AbsolutePath;
                    string? payload = path switch
                    {
                        "/.well-known/fluxer" => "{\"endpoints\":{\"api_public\":\"" + BaseUrl + "api\",\"gateway\":\"" + BaseUrl.Replace("http://", "ws://", StringComparison.Ordinal) + "gateway\"}}",
                        "/api/v1/users/@me" => """{"id":"100","username":"bot","discriminator":"0001","bot":true}""",
                        _ => null
                    };
                    context.Response.StatusCode = payload == null ? 404 : 200;
                    var bytes = Encoding.UTF8.GetBytes(payload ?? "{}");
                    context.Response.ContentType = "application/json";
                    context.Response.ContentLength64 = bytes.Length;
                    await context.Response.OutputStream.WriteAsync(bytes, _stop.Token);
                    context.Response.Close();
                }
            }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
            catch (HttpListenerException) when (_stop.IsCancellationRequested) { }
            catch (ObjectDisposedException) when (_stop.IsCancellationRequested) { }
        }

        private async Task RunGatewayAsync(HttpListenerContext context, int number)
        {
            using var socket = (await context.AcceptWebSocketAsync(null)).WebSocket;
            var peer = new Peer(socket);
            _peers.Add(peer);
            if (number == 1) _firstPeer.TrySetResult(peer);
            try
            {
                await peer.SendAsync("""{"op":10,"d":{"heartbeat_interval":60000}}""", _stop.Token);
                var buffer = new byte[4096];
                while (!_stop.IsCancellationRequested && socket.State == WebSocketState.Open)
                {
                    using var packet = new MemoryStream();
                    WebSocketReceiveResult frame;
                    do
                    {
                        frame = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), _stop.Token);
                        if (frame.MessageType == WebSocketMessageType.Close)
                        {
                            if (number == 1 && frame.CloseStatus.HasValue)
                                FirstCloseCode.TrySetResult((int)frame.CloseStatus.Value);
                            if (socket.State == WebSocketState.CloseReceived)
                                await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", _stop.Token);
                            return;
                        }
                        packet.Write(buffer, 0, frame.Count);
                    } while (!frame.EndOfMessage);
                    string json = Encoding.UTF8.GetString(packet.ToArray());
                    using var document = JsonDocument.Parse(json);
                    int op = document.RootElement.GetProperty("op").GetInt32();
                    if (op == 1)
                        await peer.SendAsync("{\"op\":11}", _stop.Token);
                    else if (op is 2 or 6)
                    {
                        if (number == 2) SecondAuthentication.TrySetResult(json);
                        if (op == 2)
                        {
                            Interlocked.Increment(ref _identifyCount);
                            await peer.SendAsync(Ready(number), _stop.Token);
                        }
                        else if (_rejectResume)
                            await peer.SendAsync("{\"op\":9,\"d\":false}", _stop.Token);
                        else
                        {
                            await peer.SendAsync("""{"op":0,"s":2,"t":"MESSAGE_CREATE","d":{"id":"303","channel_id":"200","type":0,"content":"replayed","author":{"id":"101","username":"alice","discriminator":"0001"},"timestamp":"2026-01-01T00:00:00Z","mentions":[],"mention_roles":[],"attachments":[],"embeds":[]}}""", _stop.Token);
                            await peer.SendAsync("""{"op":0,"s":2,"t":"RESUMED","d":{}}""", _stop.Token);
                        }
                    }
                }
            }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
            catch (WebSocketException) when (_stop.IsCancellationRequested || socket.State != WebSocketState.Open) { }
        }

        private static string Ready(int number)
            => "{\"op\":0,\"s\":1,\"t\":\"READY\",\"d\":{\"version\":1,\"session_id\":\"session-" + number + "\",\"user\":{\"id\":\"100\",\"username\":\"bot\",\"discriminator\":\"0001\",\"bot\":true},\"guilds\":[],\"private_channels\":[{\"id\":\"200\",\"type\":1,\"recipients\":[{\"id\":\"101\",\"username\":\"alice\",\"discriminator\":\"0001\"}]}]}}";

        internal async Task RequestReconnectAsync()
            => await (await _firstPeer.Task.WaitAsync(Timeout)).SendAsync("{\"op\":7}", _stop.Token);

        internal async Task CloseFirstAsync(int code)
        {
            var peer = await _firstPeer.Task.WaitAsync(Timeout);
            await peer.Gate.WaitAsync(_stop.Token);
            try { await peer.Socket.CloseOutputAsync((WebSocketCloseStatus)code, "fixture close", _stop.Token); }
            finally { peer.Gate.Release(); }
        }

        public async ValueTask DisposeAsync()
        {
            _stop.Cancel();
            _listener.Close();
            try { await _httpLoop; await Task.WhenAll(_connections.ToArray()); }
            finally
            {
                foreach (var peer in _peers) peer.Dispose();
                _stop.Dispose();
            }
        }

        private sealed class Peer(WebSocket socket) : IDisposable
        {
            internal WebSocket Socket { get; } = socket;
            internal SemaphoreSlim Gate { get; } = new(1, 1);
            internal async Task SendAsync(string json, CancellationToken cancellationToken)
            {
                await Gate.WaitAsync(cancellationToken);
                try { await Socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(json)), WebSocketMessageType.Text, true, cancellationToken); }
                finally { Gate.Release(); }
            }
            public void Dispose() => Gate.Dispose();
        }
    }
}
