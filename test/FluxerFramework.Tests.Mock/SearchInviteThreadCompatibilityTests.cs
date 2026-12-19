using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using FluxerFramework;
using FluxerFramework.Rest;
using Xunit;

namespace FluxerMockTests;

public sealed partial class SearchInviteThreadCompatibilityTests
{
    [Theory]
    [InlineData(0, 3, 1, 1)]
    [InlineData(24, 3, 1, 2)]
    [InlineData(26, 4, 2, 1)]
    [InlineData(9975, 25, 400, 1)]
    [InlineData(0, 0, 1, 1)]
    public async Task SearchUsesNativePostAndPreservesOffsetWindow(int offset, int limit, int firstPage, int requestCount)
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var guild = await client.GetGuildAsync(400);
        var result = await guild.SearchMessagesAsync(new SearchGuildMessages { Offset = offset, Limit = limit, Content = "quoted & 日本語" });
        Assert.Equal(10000, result.TotalResults);
        Assert.False(result.IndexNotYetAvailable);
        Assert.Equal(Enumerable.Range(offset, limit).Select(index => (ulong)(300 + index)), result.Messages.Select(message => message.Id));
        Assert.All(result.Messages, message => Assert.Equal("from-search", message.Channel.Name));
        Assert.DoesNotContain(server.Requests, request => request.Path == "/api/v1/channels/200");
        var searches = server.Requests.Where(request => request.Path == "/api/v1/search/messages").ToArray();
        Assert.Equal(requestCount, searches.Length);
        for (int index = 0; index < searches.Length; index++)
        {
            Assert.Equal("POST", searches[index].Method);
            Assert.Equal("", searches[index].Query);
            using var body = JsonDocument.Parse(searches[index].Body);
            Assert.Equal(firstPage + index, body.RootElement.GetProperty("page").GetInt32());
            Assert.Equal(25, body.RootElement.GetProperty("hits_per_page").GetInt32());
            Assert.Equal("400", body.RootElement.GetProperty("context_guild_id").GetString());
            Assert.Equal("quoted & 日本語", body.RootElement.GetProperty("content").GetString());
        }
        Assert.DoesNotContain(server.Requests, request => request.Path.Contains("/messages/search", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task IndexingResponseDoesNotExposePartialResults(int indexingPage)
    {
        await using var server = new CompatibilityServer(indexingPage);
        using var client = await server.CreateClientAsync();
        var guild = await client.GetGuildAsync(400);
        var result = await guild.SearchMessagesAsync(new SearchGuildMessages { Offset = 24, Limit = 3 });
        Assert.True(result.IndexNotYetAvailable);
        Assert.Empty(result.Messages);
        Assert.Null(result.RetryAfter);
    }

    [Fact]
    public async Task UnrepresentableSearchFiltersFailBeforeSearchHttp()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var guild = await client.GetGuildAsync(400);
        var filters = new[]
        {
            new SearchGuildMessages { Slop = 0 },
            new SearchGuildMessages { RoleMentionIds = new ulong[] { 10 } },
            new SearchGuildMessages { RepliedToUserIds = new ulong[] { 10 } },
            new SearchGuildMessages { RepliedToMessageIds = new ulong[] { 10 } }
        };
        foreach (var filter in filters)
            await Assert.ThrowsAsync<NotSupportedException>(() => guild.SearchMessagesAsync(filter));
        Assert.DoesNotContain(server.Requests, request => request.Path.Contains("search", StringComparison.Ordinal));
    }

    [Fact]
    public async Task CustomInviteWithNullInviterRetainsNativeCounts()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var invite = await client.GetInviteAsync("custom");
        Assert.Null(invite.Inviter);
        Assert.Equal(42, invite.MemberCount);
        Assert.Equal(7, invite.PresenceCount);
        Assert.Equal("custom", invite.Code);
    }

    [Fact]
    public async Task AnonymousPollVisibilityPreservesFalseAndOmittedValues()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var guild = await client.GetGuildAsync(400);
        ITextChannel channel = await guild.CreateTextChannelAsync("polls", p => p.ModeratorsSeeAnonymousVotes = true);
        Assert.True(channel.ModeratorsSeeAnonymousVotes);
        await channel.ModifyAsync((TextChannelProperties p) => p.ModeratorsSeeAnonymousVotes = false);
        Assert.False(channel.ModeratorsSeeAnonymousVotes);
        await channel.ModifyAsync((TextChannelProperties p) => p.Name = "renamed");
        Assert.False(channel.ModeratorsSeeAnonymousVotes);
        var requests = server.Requests.Where(x => x.Method is "POST" or "PATCH").ToArray();
        Assert.Equal(3, requests.Length);
        using var create = JsonDocument.Parse(requests[0].Body);
        using var change = JsonDocument.Parse(requests[1].Body);
        using var rename = JsonDocument.Parse(requests[2].Body);
        Assert.True(create.RootElement.GetProperty("moderators_see_anonymous_votes").GetBoolean());
        Assert.False(change.RootElement.GetProperty("moderators_see_anonymous_votes").GetBoolean());
        Assert.False(rename.RootElement.TryGetProperty("moderators_see_anonymous_votes", out _));
    }

    [Fact]
    public async Task ActiveAndArchivedListsMapMembershipByThreadIdAndRespectParent()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        var active = Assert.Single(await channel.GetActiveThreadsAsync());
        Assert.True(active.HasJoined);
        Assert.Equal(300UL, active.Id);
        var guild = await client.GetGuildAsync(400);
        var all = await guild.GetThreadChannelsAsync();
        Assert.Equal(2, all.Count);
        Assert.False(all.Single(x => x.Id == 301).HasJoined);
        var archived = Assert.Single(await channel.GetPublicArchivedThreadsAsync(null, null, null));
        Assert.True(archived.HasJoined);
        await active.LeaveAsync();
        Assert.False(active.HasJoined);
        await active.JoinAsync();
        Assert.True(active.HasJoined);
        await active.ModifyAsync((ThreadChannelProperties p) => p.Name = "edited");
        Assert.True(active.HasJoined);
        Assert.Equal("edited", active.Name);
    }

    [Fact]
    public async Task MessageThreadUsesSourceRouteAndOmitsStandaloneOnlyFields()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        var source = await channel.GetMessageAsync(210);
        await channel.CreateThreadAsync("reply", message: source, slowmode: 3);
        var request = Assert.Single(server.Requests, x => x.Method == "POST" && x.Path.EndsWith("/messages/210/threads", StringComparison.Ordinal));
        using var json = JsonDocument.Parse(request.Body);
        Assert.False(json.RootElement.TryGetProperty("type", out _));
        Assert.False(json.RootElement.TryGetProperty("invitable", out _));
        Assert.Equal(3, json.RootElement.GetProperty("rate_limit_per_user").GetInt32());
        await Assert.ThrowsAsync<ArgumentException>(() => channel.CreateThreadAsync("invalid", ThreadType.PrivateThread, message: source));
    }

    [Fact]
    public async Task ThreadMembersUseBoundedPagesAndGuildIdWithoutLoadedGuild()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var thread = Assert.IsType<RestThreadChannel>(await client.GetChannelAsync(300));
        var users = (await thread.GetThreadUsersAsync(101).FlattenAsync()).ToArray();
        Assert.Equal(101, users.Length);
        Assert.Equal(101UL, users[^1].Id);
        Assert.Equal(400UL, users[^1].GuildUser.GuildId);
        Assert.Null(users[0].GuildUser);
        var queries = server.Requests.Where(x => x.Path.EndsWith("/thread-members", StringComparison.Ordinal)).ToArray();
        Assert.Equal(2, queries.Length);
        Assert.Contains("limit=100", queries[0].Query);
        Assert.Contains("with_member=true", queries[0].Query);
        Assert.Contains("after=100", queries[1].Query);
        Assert.Contains("limit=1", queries[1].Query);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(3)]
    public async Task JoinedArchivedThreadCursorAlwaysUsesSnowflake(int? limit)
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        var before = new DateTimeOffset(2026, 5, 5, 12, 30, 0, TimeSpan.Zero);
        await channel.GetJoinedPrivateArchivedThreadsAsync(limit, before, null);
        var request = Assert.Single(server.Requests, request => request.Path.EndsWith("/users/@me/threads/archived/private", StringComparison.Ordinal));
        var expectedCursor = SnowflakeUtils.ToSnowflake(before).ToString(CultureInfo.InvariantCulture);
        Assert.Contains("before=" + expectedCursor, request.Query);
        Assert.DoesNotContain("2026-", request.Query);
        if (limit.HasValue) Assert.Contains("limit=3", request.Query);
    }

    private sealed record Request(string Method, string Path, string Query, string Body, string Features);

    private sealed class CompatibilityServer : IAsyncDisposable
    {
        private readonly HttpListener _listener = new();
        private readonly CancellationTokenSource _stop = new();
        private readonly Task _loop;
        private readonly int? _indexingPage;
        private string? _stageTopic;
        internal ConcurrentQueue<Request> Requests { get; } = new();
        internal string BaseUrl { get; }

        internal CompatibilityServer(int? indexingPage = null)
        {
            _indexingPage = indexingPage;
            var reservation = new TcpListener(IPAddress.Loopback, 0);
            reservation.Start();
            int port = ((IPEndPoint)reservation.LocalEndpoint).Port;
            reservation.Stop();
            BaseUrl = $"http://127.0.0.1:{port}/";
            _listener.Prefixes.Add(BaseUrl);
            _listener.Start();
            _loop = RunAsync();
        }

        internal async Task<DiscordRestClient> CreateClientAsync()
        {
            var client = new DiscordRestClient(new DiscordRestConfig { InstanceOrigin = BaseUrl });
            await client.LoginAsync(TokenType.Bot, "local-test-token").WaitAsync(TimeSpan.FromSeconds(10));
            return client;
        }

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
                    Requests.Enqueue(new(context.Request.HttpMethod, path, context.Request.Url.Query, body,
                        context.Request.Headers["X-Fluxer-Features"] ?? ""));
                    string response;
                    int status = 200;
                    if (path == "/.well-known/fluxer")
                        response = JsonSerializer.Serialize(new { endpoints = new { api_public = BaseUrl + "api", gateway = BaseUrl.Replace("http://", "ws://", StringComparison.Ordinal) + "gateway" } });
                    else if (path == "/api/v1/users/@me")
                        response = """{"id":"100","username":"testbot","discriminator":"0001","bot":true}""";
                    else if (path == "/api/v1/oauth2/applications/@me")
                        response = """{"id":"100","name":"testbot","description":"","icon":null}""";
                    else if (path == "/api/v1/guilds/400")
                        response = """{"id":"400","name":"test guild","owner_id":"101","roles":[],"emojis":[],"features":[]}""";
                    else if (path == "/api/v1/channels/222" || (path == "/api/v1/guilds/400/channels" && body.Contains("stage-test", StringComparison.Ordinal)))
                        response = """{"id":"222","guild_id":"400","type":13,"name":"stage-test","position":0,"permission_overwrites":[]}""";
                    else if (path == "/api/v1/stage-instances" || path == "/api/v1/stage-instances/222")
                    {
                        if (context.Request.HttpMethod == "DELETE")
                            _stageTopic = null;
                        else if ((context.Request.HttpMethod == "POST" && path.EndsWith("/stage-instances", StringComparison.Ordinal)) ||
                            context.Request.HttpMethod == "PATCH")
                        {
                            using var json = JsonDocument.Parse(body);
                            _stageTopic = json.RootElement.GetProperty("topic").GetString();
                        }
                        if (context.Request.HttpMethod == "DELETE") { status = 204; response = ""; }
                        else if (_stageTopic == null) { status = 404; response = """{"code":"UNKNOWN_STAGE_INSTANCE","message":"Offline"}"""; }
                        else response = JsonSerializer.Serialize(new { id = "333", guild_id = "400", channel_id = "222",
                            topic = _stageTopic, privacy_level = 2, discoverable_disabled = true, guild_scheduled_event_id = (string?)null });
                    }
                    else if (path == "/api/v1/guilds/400/voice-states/@me")
                    {
                        status = 204;
                        response = "";
                    }
                    else if (path == "/api/v1/channels/200")
                        response = """{"id":"200","guild_id":"400","type":0,"name":"general","position":0,"permission_overwrites":[]}""";
                    else if (path == "/api/v1/guilds/400/channels")
                        response = """{"id":"205","guild_id":"400","type":0,"name":"polls","moderators_see_anonymous_votes":true}""";
                    else if (path == "/api/v1/channels/205")
                        response = body.Contains("renamed", StringComparison.Ordinal)
                            ? """{"id":"205","guild_id":"400","type":0,"name":"renamed"}"""
                            : """{"id":"205","guild_id":"400","type":0,"name":"polls","moderators_see_anonymous_votes":false}""";
                    else if (path == "/api/v1/channels/200/messages" && body.Contains("poll-unavailable", StringComparison.Ordinal))
                    {
                        status = 400;
                        response = """{"code":"POLLS_UNAVAILABLE","message":"Polls are unavailable."}""";
                    }
                    else if (path is "/api/v1/channels/200/messages" or "/api/v1/channels/200/messages/310"
                        or "/api/v1/channels/200/polls/310/expire")
                        response = PollMessage(path.EndsWith("/expire", StringComparison.Ordinal));
                    else if (path == "/api/v1/channels/200/messages/312")
                        response = """{"id":"312","guild_id":"400","channel_id":"200","type":46,"content":"","timestamp":"2026-12-14T00:00:00Z", "author":{"id":"100","username":"testbot","discriminator":"0001","bot":true}, "message_reference":{"guild_id":"400","channel_id":"200","message_id":"310"}, "embeds":[{"type":"poll_result","fields":[{"name":"poll_question_text","value":"When?"},    {"name":"total_votes","value":"3"},{"name":"victor_answer_votes","value":"3"}]}]}""";
                    else if (path == "/api/v1/channels/200/messages/311")
                        response = PollMessage(false, visible: true);
                    else if (path == "/api/v1/channels/200/polls/311/answers/1")
                    {
                        int after = int.Parse(context.Request.QueryString["after"] ?? "0", CultureInfo.InvariantCulture);
                        int limit = int.Parse(context.Request.QueryString["limit"] ?? "25", CultureInfo.InvariantCulture);
                        response = JsonSerializer.Serialize(new { users = Enumerable.Range(after + 1, Math.Min(102 - after, limit))
                            .Select(id => new { id = id.ToString(CultureInfo.InvariantCulture), username = "voter", discriminator = "0001" }) });
                    }
                    else if (path == "/api/v1/guilds/400/threads/active")
                        response = """{"threads":[{"id":"300","type":11,"name":"joined","guild_id":"400","parent_id":"200"},{"id":"301","type":11,"name":"other","guild_id":"400","parent_id":"201","member":null}],"members":[{"id":"300","user_id":"100"}]}""";
                    else if (path == "/api/v1/channels/200/threads/archived/public")
                        response = """{"threads":[{"id":"305","type":11,"name":"archived","guild_id":"400","parent_id":"200"}],"members":[{"id":"305","user_id":"100"}]}""";
                    else if (path == "/api/v1/channels/200/messages/210")
                        response = """{"id":"210","type":0,"channel_id":"200","guild_id":"400","content":"source","author":{"id":"101","username":"author","discriminator":"0001"},"timestamp":"2026-01-01T00:00:00Z","attachments":[],"embeds":[],"mentions":[],"mention_roles":[]}""";
                    else if (path is "/api/v1/channels/300" or "/api/v1/channels/200/messages/210/threads")
                        response = """{"id":"300","type":11,"name":"edited","guild_id":"400","parent_id":"200"}""";
                    else if (path == "/api/v1/channels/300/thread-members/@me")
                        response = "{}";
                    else if (path == "/api/v1/channels/300/thread-members")
                        response = context.Request.QueryString["after"] == null
                            ? JsonSerializer.Serialize(Enumerable.Range(1, 100).Select(index => new { id = "300", user_id = index.ToString(CultureInfo.InvariantCulture), member = (object?)null }))
                            : """[{"id":"300","user_id":"101","member":{"user":{"id":"101","username":"author","discriminator":"0001"},"roles":[]}}]""";
                    else if (path == "/api/v1/guilds/400/members/101")
                        response = """{"user":{"id":"101","username":"author","discriminator":"0001"},"roles":[],"joined_at":"2026-01-01T00:00:00Z"}""";
                    else if (path == "/api/v1/search/messages" && context.Request.HttpMethod == "POST")
                    {
                        using var request = JsonDocument.Parse(body);
                        int page = request.RootElement.GetProperty("page").GetInt32();
                        response = page == _indexingPage ? """{"indexing":true}""" : SearchPage(page);
                    }
                    else if (path == "/api/v1/invites/custom")
                        response = """{"code":"custom","type":0,"guild":{"id":"400","name":"test guild"},"channel":{"id":"200","name":"general","type":0},"inviter":null,"member_count":42,"presence_count":7,"expires_at":null,"temporary":false}""";
                    else if (path == "/api/v1/channels/200/users/@me/threads/archived/private")
                        response = """{"threads":[],"members":[],"has_more":false}""";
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

        private static string SearchPage(int page)
            => JsonSerializer.Serialize(new
            {
                messages = Enumerable.Range((page - 1) * 25, 25).Select(index => new
                {
                    id = (300 + index).ToString(CultureInfo.InvariantCulture),
                    channel_id = "200", guild_id = "400", type = 0, content = "message " + index,
                    author = new { id = "101", username = "author", discriminator = "0001" },
                    timestamp = "2026-01-01T00:00:00Z", mentions = Array.Empty<object>(),
                    mention_roles = Array.Empty<string>(), attachments = Array.Empty<object>(), embeds = Array.Empty<object>()
                }),
                channels = new[] { new { id = "200", guild_id = "400", type = 0, name = "from-search", position = 0, permission_overwrites = Array.Empty<object>() } },
                total = 10000, hits_per_page = 25, page
            });

        public async ValueTask DisposeAsync()
        {
            _stop.Cancel();
            _listener.Close();
            try { await _loop; }
            finally { _stop.Dispose(); }
        }
    }
}
