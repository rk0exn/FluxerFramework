using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using FluxerFramework;
using FluxerFramework.Rest;
using FluxerFramework.Webhook;
using Xunit;

namespace FluxerMockTests;

public sealed class WebhookCompatibilityTests
{
    [Fact]
    public async Task TokenWebhookRenameOmitsExistingAvatarHash()
    {
        await using var server = new WebhookServer();
        using var webhook = server.CreateClient();
        await webhook.ModifyWebhookAsync(properties => properties.Name = "renamed");
        var patch = Assert.Single(server.Requests, request => request.Method == "PATCH");
        using var body = JsonDocument.Parse(patch.Body);
        Assert.Equal("renamed", body.RootElement.GetProperty("name").GetString());
        Assert.False(body.RootElement.TryGetProperty("avatar", out _));
        Assert.Null(patch.Authorization);
    }

    [Fact]
    public async Task BotWebhookRenameOmitsExistingAvatarHash()
    {
        await using var server = new WebhookServer();
        using var bot = new DiscordRestClient(new DiscordRestConfig { InstanceOrigin = server.BaseUrl });
        await bot.LoginAsync(TokenType.Bot, "local-test-token");
        var webhook = await bot.GetWebhookAsync(123);
        await webhook.ModifyAsync(properties => properties.Name = "renamed");
        var patch = Assert.Single(server.Requests, request => request.Method == "PATCH");
        using var body = JsonDocument.Parse(patch.Body);
        Assert.False(body.RootElement.TryGetProperty("avatar", out _));
        Assert.Equal("Bot local-test-token", patch.Authorization);
    }

    [Fact]
    public async Task MultipartSendOmitsUnspecifiedForumFieldsAndKeepsStreamOpen()
    {
        await using var server = new WebhookServer();
        using var webhook = server.CreateClient();
        using var upload = new MemoryStream(Encoding.UTF8.GetBytes("the uploaded bytes"));
        var id = await webhook.SendFileAsync(upload, "sample.txt", "file message");
        Assert.Equal(301UL, id);
        var post = Assert.Single(server.Requests, request => request.Method == "POST");
        Assert.Contains("wait=true", post.Query);
        Assert.Contains("files[0]", post.Body);
        Assert.Contains("sample.txt", post.Body);
        Assert.Contains("the uploaded bytes", post.Body);
        Assert.DoesNotContain("\"thread_name\"", post.Body);
        Assert.DoesNotContain("\"applied_tags\"", post.Body);
        Assert.Null(post.Authorization);
        Assert.True(upload.CanRead);
    }

    [Fact]
    public async Task RenameCanExplicitlyClearAvatar()
    {
        await using var server = new WebhookServer();
        using var webhook = server.CreateClient();
        await webhook.ModifyWebhookAsync(properties => properties.Image = null);
        var patch = Assert.Single(server.Requests, request => request.Method == "PATCH");
        using var body = JsonDocument.Parse(patch.Body);
        Assert.Equal(JsonValueKind.Null, body.RootElement.GetProperty("avatar").ValueKind);
    }

    [Fact]
    public async Task UnsupportedMessageEditsFailBeforeHttpRequest()
    {
        await using var server = new WebhookServer();
        using var webhook = server.CreateClient();
        await Assert.ThrowsAsync<NotSupportedException>(() => webhook.ModifyMessageAsync(301,
            properties => properties.Attachments = Array.Empty<FileAttachment>()));
        await Assert.ThrowsAsync<NotSupportedException>(() => webhook.ModifyMessageAsync(301,
            properties => properties.Components = null));
        await Assert.ThrowsAsync<NotSupportedException>(() => webhook.ModifyMessageAsync(301,
            properties => properties.AllowedMentions = AllowedMentions.None));
        Assert.DoesNotContain(server.Requests, request => request.Method == "PATCH");
    }

    [Fact]
    public async Task ExplicitNullEmbedsClearExistingEmbeds()
    {
        await using var server = new WebhookServer();
        using var webhook = server.CreateClient();
        await webhook.ModifyMessageAsync(301, properties => properties.Embeds = null);
        var patch = Assert.Single(server.Requests, request => request.Method == "PATCH");
        using var body = JsonDocument.Parse(patch.Body);
        Assert.Equal(0, body.RootElement.GetProperty("embeds").GetArrayLength());
    }

    [Fact]
    public async Task RequestAndRateLimitLogsDoNotRevealWebhookToken()
    {
        await using var server = new WebhookServer(rateLimitOnce: true);
        using var webhook = server.CreateClient(LogSeverity.Verbose);
        var logs = new ConcurrentQueue<LogMessage>();
        webhook.Log += log => { logs.Enqueue(log); return Task.CompletedTask; };
        await webhook.SendMessageAsync("hello").WaitAsync(TimeSpan.FromSeconds(15));
        Assert.Contains(logs, log => log.Message?.Contains("POST", StringComparison.Ordinal) == true);
        Assert.Contains(logs, log => log.Message?.Contains("Rate limit", StringComparison.OrdinalIgnoreCase) == true);
        Assert.All(logs, log => Assert.DoesNotContain(WebhookServer.Token, log.ToString()));
        Assert.Contains(logs, log => log.Message?.Contains("[REDACTED]", StringComparison.Ordinal) == true);
    }

    private sealed record Request(string Method, string Path, string Query, string? Authorization, string Body);

    private sealed class WebhookServer : IAsyncDisposable
    {
        internal const string Token = "local-webhook-test-secret";
        private readonly HttpListener _listener = new();
        private readonly CancellationTokenSource _stop = new();
        private readonly Task _loop;
        private readonly bool _rateLimitOnce;
        private int _postCount;
        internal ConcurrentQueue<Request> Requests { get; } = new();
        internal string BaseUrl { get; }

        internal WebhookServer(bool rateLimitOnce = false)
        {
            _rateLimitOnce = rateLimitOnce;
            var reservation = new TcpListener(IPAddress.Loopback, 0);
            reservation.Start();
            int port = ((IPEndPoint)reservation.LocalEndpoint).Port;
            reservation.Stop();
            BaseUrl = $"http://127.0.0.1:{port}/";
            _listener.Prefixes.Add(BaseUrl);
            _listener.Start();
            _loop = RunAsync();
        }

        internal DiscordWebhookClient CreateClient(LogSeverity severity = LogSeverity.Info)
            => new(123, Token, new DiscordRestConfig { InstanceOrigin = BaseUrl, LogLevel = severity });

        private async Task RunAsync()
        {
            try
            {
                while (!_stop.IsCancellationRequested)
                {
                    var context = await _listener.GetContextAsync().WaitAsync(_stop.Token);
                    string path = context.Request.Url!.AbsolutePath;
                    using var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
                    string body = await reader.ReadToEndAsync(_stop.Token);
                    Requests.Enqueue(new(context.Request.HttpMethod, path, context.Request.Url.Query,
                        context.Request.Headers["Authorization"], body));
                    string? response;
                    int status = 200;
                    if (path == "/.well-known/fluxer")
                        response = JsonSerializer.Serialize(new { endpoints = new { api_public = BaseUrl + "api", gateway = BaseUrl.Replace("http://", "ws://", StringComparison.Ordinal) + "gateway" } });
                    else if (path == "/api/v1/users/@me")
                        response = """{"id":"100","username":"testbot","discriminator":"0001","bot":true}""";
                    else if (path == "/api/v1/oauth2/applications/@me")
                        response = """{"id":"100","name":"testbot","description":"","icon":null}""";
                    else if (path == "/api/v1/webhooks/123" || path == "/api/v1/webhooks/123/" + Token && context.Request.HttpMethod != "POST")
                        response = """{"id":"123","type":1,"guild_id":"400","channel_id":"200","name":"hook","avatar":"existing-avatar-hash","token":"local-webhook-test-secret"}""";
                    else if (path == "/api/v1/webhooks/123/" + Token && context.Request.HttpMethod == "POST")
                    {
                        if (_rateLimitOnce && Interlocked.Increment(ref _postCount) == 1)
                        {
                            status = 429;
                            context.Response.Headers["Retry-After"] = "0.01";
                            response = """{"code":"RATE_LIMITED","message":"wait","retry_after":0.01,"global":false}""";
                        }
                        else response = Message;
                    }
                    else if (path == "/api/v1/webhooks/123/" + Token + "/messages/301" && context.Request.HttpMethod == "PATCH")
                        response = Message;
                    else
                    {
                        status = 404;
                        response = """{"code":"UNKNOWN_ROUTE","message":"Unexpected local test route"}""";
                    }
                    context.Response.StatusCode = status;
                    context.Response.ContentType = "application/json";
                    var bytes = Encoding.UTF8.GetBytes(response);
                    context.Response.ContentLength64 = bytes.Length;
                    await context.Response.OutputStream.WriteAsync(bytes, _stop.Token);
                    context.Response.Close();
                }
            }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
            catch (HttpListenerException) when (_stop.IsCancellationRequested) { }
            catch (ObjectDisposedException) when (_stop.IsCancellationRequested) { }
        }

        private const string Message = """{"id":"301","channel_id":"200","type":0,"content":"message","author":{"id":"123","username":"hook","discriminator":"0000","bot":true},"timestamp":"2026-01-01T00:00:00Z","mentions":[],"mention_roles":[],"attachments":[],"embeds":[]}""";

        public async ValueTask DisposeAsync()
        {
            _stop.Cancel();
            _listener.Close();
            try { await _loop; }
            finally { _stop.Dispose(); }
        }
    }
}
