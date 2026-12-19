using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Net.Rest;
using FluxerFramework.Rest;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class RestPermissionOverwriteTests
{
    [Theory]
    [InlineData(PermissionTarget.Role)]
    [InlineData(PermissionTarget.User)]
    public async Task RepeatedOverwriteUpdatesAndRemovalMatchFreshRestState(PermissionTarget targetType)
    {
        var transport = new PermissionTransport();
        var preserved = new OverwritePermissions(readMessageHistory: PermValue.Allow);
        transport.Overwrites.Add(new Overwrite(301, PermissionTarget.Role, preserved));
        using var client = await CreateClientAsync(transport);
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        IRole role = new RestRole(client, new RestGuild(client, 400), 300);
        IUser user = new RestUser(client, 300);

        foreach (var permission in new[] { PermValue.Deny, PermValue.Allow })
        {
            var expected = new OverwritePermissions(sendMessages: permission);
            if (targetType == PermissionTarget.Role)
                await channel.AddPermissionOverwriteAsync(role, expected);
            else
                await channel.AddPermissionOverwriteAsync(user, expected);

            var fresh = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
            Assert.NotSame(channel, fresh);
            foreach (var snapshot in new[] { channel, fresh })
            {
                AssertPermissions(expected, targetType == PermissionTarget.Role
                    ? snapshot.GetPermissionOverwrite(role) : snapshot.GetPermissionOverwrite(user));
                var overwrite = Assert.Single(snapshot.PermissionOverwrites, value => value.TargetId == 300);
                Assert.Equal(targetType, overwrite.TargetType);
                AssertPermissions(preserved, Assert.Single(snapshot.PermissionOverwrites, value => value.TargetId == 301).Permissions);
                Assert.Equal(2, snapshot.PermissionOverwrites.Count);
            }
        }

        if (targetType == PermissionTarget.Role)
            await channel.RemovePermissionOverwriteAsync(role);
        else
            await channel.RemovePermissionOverwriteAsync(user);

        var removed = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        foreach (var snapshot in new[] { channel, removed })
        {
            Assert.Null(targetType == PermissionTarget.Role
                ? snapshot.GetPermissionOverwrite(role) : snapshot.GetPermissionOverwrite(user));
            Assert.Equal(301UL, Assert.Single(snapshot.PermissionOverwrites).TargetId);
        }
        Assert.Equal(new[] { "PUT", "PUT", "DELETE" }, transport.Mutations.Select(request => request.Method));
        Assert.All(transport.Mutations.Where(request => request.Method == "PUT"), request =>
        {
            using var body = JsonDocument.Parse(request.Json);
            Assert.Equal((int)targetType, body.RootElement.GetProperty("type").GetInt32());
        });
    }

    [Theory]
    [InlineData(PermissionTarget.Role)]
    [InlineData(PermissionTarget.User)]
    public async Task EqualTargetIdsKeepRoleAndUserOverwritesSeparate(PermissionTarget targetType)
    {
        var transport = new PermissionTransport();
        var denied = new OverwritePermissions(sendMessages: PermValue.Deny);
        var allowed = new OverwritePermissions(sendMessages: PermValue.Allow);
        // A malformed or synthetic snapshot can reuse an ID across target kinds.
        // Cache operations must still honor the target kind supplied by the caller.
        transport.Overwrites.Add(new Overwrite(300, PermissionTarget.Role, denied));
        transport.Overwrites.Add(new Overwrite(300, PermissionTarget.User, allowed));
        using var client = await CreateClientAsync(transport);
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        IRole role = new RestRole(client, new RestGuild(client, 400), 300);
        IUser user = new RestUser(client, 300);
        AssertPermissions(denied, channel.GetPermissionOverwrite(role));
        AssertPermissions(allowed, channel.GetPermissionOverwrite(user));

        var replacement = new OverwritePermissions(embedLinks: PermValue.Allow);
        if (targetType == PermissionTarget.Role)
            await channel.AddPermissionOverwriteAsync(role, replacement);
        else
            await channel.AddPermissionOverwriteAsync(user, replacement);

        var fresh = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        foreach (var snapshot in new[] { channel, fresh })
        {
            AssertPermissions(targetType == PermissionTarget.Role ? replacement : denied, snapshot.GetPermissionOverwrite(role));
            AssertPermissions(targetType == PermissionTarget.User ? replacement : allowed, snapshot.GetPermissionOverwrite(user));
            Assert.Equal(2, snapshot.PermissionOverwrites.Count);
        }

        // DELETE addresses the ID on the wire; only the requested kind is removed
        // from this object's cache, independently of an artificial ID collision.
        if (targetType == PermissionTarget.Role)
        {
            await channel.RemovePermissionOverwriteAsync(role);
            Assert.Null(channel.GetPermissionOverwrite(role));
            AssertPermissions(allowed, channel.GetPermissionOverwrite(user));
        }
        else
        {
            await channel.RemovePermissionOverwriteAsync(user);
            Assert.Null(channel.GetPermissionOverwrite(user));
            AssertPermissions(denied, channel.GetPermissionOverwrite(role));
        }
        Assert.Single(channel.PermissionOverwrites);
    }

    [Fact]
    public async Task FailedMutationsRetainTheExistingLocalOverwrite()
    {
        var transport = new PermissionTransport();
        var original = new OverwritePermissions(sendMessages: PermValue.Deny);
        transport.Overwrites.Add(new Overwrite(300, PermissionTarget.Role, original));
        using var client = await CreateClientAsync(transport);
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        IRole role = new RestRole(client, new RestGuild(client, 400), 300);
        transport.RejectMutations = true;

        await Assert.ThrowsAsync<FluxerFramework.Net.HttpException>(() =>
            channel.AddPermissionOverwriteAsync(role, new OverwritePermissions(sendMessages: PermValue.Allow)));
        AssertPermissions(original, channel.GetPermissionOverwrite(role));
        await Assert.ThrowsAsync<FluxerFramework.Net.HttpException>(() => channel.RemovePermissionOverwriteAsync(role));
        AssertPermissions(original, channel.GetPermissionOverwrite(role));
        Assert.Single(channel.PermissionOverwrites);
    }

    private static async Task<DiscordRestClient> CreateClientAsync(PermissionTransport transport)
    {
        var client = new DiscordRestClient(new DiscordRestConfig
        {
            InstanceOrigin = "https://offline.invalid",
            RestClientProvider = _ => transport
        });
        await client.LoginAsync(TokenType.Bot, "offline-permission-test", validateToken: false);
        return client;
    }

    private static void AssertPermissions(OverwritePermissions expected, OverwritePermissions? actual)
    {
        Assert.True(actual.HasValue);
        Assert.Equal(expected.AllowValue, actual.Value.AllowValue);
        Assert.Equal(expected.DenyValue, actual.Value.DenyValue);
    }

    private sealed class PermissionTransport : IRestClient
    {
        internal List<Overwrite> Overwrites { get; } = new();
        internal List<(string Method, string Json)> Mutations { get; } = new();
        internal bool RejectMutations { get; set; }

        public void SetHeader(string key, string value) { }
        public void SetCancelToken(CancellationToken cancelToken) { }
        public void Dispose() { }

        public Task<RestResponse> SendAsync(string method, string endpoint, CancellationToken cancelToken,
            bool headerOnly = false, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
            => Respond(method, endpoint, null);

        public Task<RestResponse> SendAsync(string method, string endpoint, string json, CancellationToken cancelToken,
            bool headerOnly = false, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
            => Respond(method, endpoint, json);

        public Task<RestResponse> SendAsync(string method, string endpoint, IReadOnlyDictionary<string, object> multipartParams,
            CancellationToken cancelToken, bool headerOnly = false, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
            => throw new InvalidOperationException("Permission checks must not send multipart requests.");

        private Task<RestResponse> Respond(string method, string endpoint, string json)
        {
            if (method == "GET" && endpoint == ".well-known/fluxer")
                return JsonResponse("""{"endpoints":{"api_public":"https://offline.invalid/api","gateway":"wss://offline.invalid/gateway"}}""");
            if (method == "GET" && endpoint == "users/@me")
                return JsonResponse("""{"id":"100","username":"permissionbot","discriminator":"0000","bot":true}""");
            if (method == "GET" && endpoint == "channels/200")
                return JsonResponse(JsonSerializer.Serialize(new
                {
                    id = "200", guild_id = "400", type = 0, name = "permissions", position = 0,
                    permission_overwrites = Overwrites.Select(value => new
                    {
                        id = value.TargetId.ToString(), type = (int)value.TargetType,
                        allow = value.Permissions.AllowValue.ToString(), deny = value.Permissions.DenyValue.ToString()
                    })
                }));
            if (endpoint == "channels/200/permissions/300" && (method == "PUT" || method == "DELETE"))
            {
                Mutations.Add((method, json));
                if (RejectMutations)
                    return JsonResponse("""{"code":"MISSING_PERMISSIONS","message":"fixture rejection"}""", HttpStatusCode.Forbidden);
                if (method == "PUT")
                {
                    using var body = JsonDocument.Parse(json);
                    var targetType = (PermissionTarget)body.RootElement.GetProperty("type").GetInt32();
                    var permissions = new OverwritePermissions(
                        body.RootElement.GetProperty("allow").GetString(), body.RootElement.GetProperty("deny").GetString());
                    Overwrites.RemoveAll(value => value.TargetId == 300 && value.TargetType == targetType);
                    Overwrites.Add(new Overwrite(300, targetType, permissions));
                }
                else
                    Overwrites.RemoveAll(value => value.TargetId == 300);
                return Task.FromResult(new RestResponse(HttpStatusCode.NoContent, new Dictionary<string, string>(), Stream.Null));
            }
            throw new InvalidOperationException($"Unexpected offline permission request: {method} {endpoint}.");
        }

        private static Task<RestResponse> JsonResponse(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
            => Task.FromResult(new RestResponse(statusCode, new Dictionary<string, string>(),
                new MemoryStream(Encoding.UTF8.GetBytes(json))));
    }
}
