using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FluxerFramework.API.Gateway;
using FluxerFramework.WebSocket;
using Newtonsoft.Json.Linq;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class GatewayThreadCompatibilityTests
{
    [Fact]
    public async Task SnapshotResolvesParentAndImplicitSelfWithoutAddingOwnerOnRead()
    {
        using var client = new TestClient();
        var guild = await AddGuildAsync(client);
        var thread = guild.GetThreadChannel(30);
        Assert.Same(guild.GetChannel(20), thread.ParentChannel);
        Assert.Same(guild.CurrentUser, thread.CurrentUser.GuildUser);
        Assert.True(thread.HasJoined);
        Assert.Equal(900UL, thread.Owner.Id);

        SocketThreadChannel before = null;
        client.ThreadUpdated += (previous, _) => { before = previous.Value; return Task.CompletedTask; };
        await SendAsync(client, "THREAD_UPDATE", """
            {"guild_id":"10","id":"30","type":11,"parent_id":"20","name":"edited"}
            """);
        Assert.True(thread.HasJoined);
        Assert.Equal("edited", thread.Name);
        Assert.Equal(1, thread.MemberCount);
        await SendAsync(client, "THREAD_UPDATE", """
            {"guild_id":"10","id":"30","type":11,"parent_id":"20","member":null}
            """);
        Assert.True(before.HasJoined);
        Assert.Equal(900UL, before.CurrentUser.Id);
        Assert.False(thread.HasJoined);
        Assert.Equal(900UL, thread.Owner.Id);
        Assert.Null(thread.CurrentUser);
        Assert.Empty(thread.Users);
    }

    [Fact]
    public async Task ScopedAndGuildSyncReconcileActiveThreadsAndSeparateMemberships()
    {
        using var client = new TestClient();
        var guild = await AddGuildAsync(client);
        await SendAsync(client, "THREAD_LIST_SYNC", """
            {"guild_id":"10","channel_ids":["20"],"threads":[
             {"id":"33","parent_id":"20","type":11,"name":"joined","owner_id":"901"},
             {"id":"34","parent_id":"20","type":11,"name":"other","owner_id":"901"}],
             "members":[{"id":"33","user_id":"900","join_timestamp":"2026-01-01T00:00:00Z"}]}
            """);
        Assert.Null(client.GetChannel(30));
        Assert.Null(guild.GetThreadChannel(30));
        Assert.NotNull(client.GetChannel(31));
        Assert.True(guild.GetThreadChannel(32).IsArchived);
        var joined = guild.GetThreadChannel(33);
        Assert.True(joined.HasJoined);
        Assert.Same(guild.CurrentUser, joined.CurrentUser.GuildUser);
        Assert.False(guild.GetThreadChannel(34).HasJoined);

        await SendAsync(client, "THREAD_LIST_SYNC", """
            {"guild_id":"10","threads":[{"id":"33","parent_id":"20","type":11,"name":"updated"}],"members":[]}
            """);
        Assert.Same(joined, guild.GetThreadChannel(33));
        Assert.Null(joined.CurrentUser);
        Assert.False(joined.HasJoined);
        Assert.Null(client.GetChannel(34));
        Assert.Null(client.GetChannel(31));
        Assert.NotNull(client.GetChannel(32));
    }

    [Fact]
    public async Task MemberDeltasAndFullListMaintainCountsIdentitiesAndReferenceLifetimes()
    {
        using var client = new TestClient();
        var guild = await AddGuildAsync(client);
        var thread = guild.GetThreadChannel(30);
        SocketThreadUser joined = null, left = null;
        int countWhenJoined = 0;
        client.ThreadMemberJoined += user =>
        {
            joined = user;
            countWhenJoined = user.Thread.MemberCount;
            return Task.CompletedTask;
        };
        client.ThreadMemberLeft += user => { left = user; return Task.CompletedTask; };
        await SendAsync(client, "THREAD_MEMBERS_UPDATE", """
            {"guild_id":"10","id":"30","member_count":2,"added_members":[
             {"id":"30","user_id":"902","join_timestamp":"2026-01-01T00:00:00Z",
              "member":{"user":{"id":"902","username":"other","discriminator":"0002"},"roles":[]}}]}
            """);
        Assert.Equal(2, countWhenJoined);
        Assert.Same(joined, thread.GetUser(902));
        Assert.Equal("other", joined.Username);
        Assert.Same(guild.GetUser(902), joined.GuildUser);
        await SendAsync(client, "THREAD_MEMBERS_UPDATE", """
            {"guild_id":"10","id":"30","member_count":1,"removed_member_ids":["902"]}
            """);
        Assert.Same(joined, left);
        Assert.Null(thread.GetUser(902));
        Assert.Equal(1, thread.MemberCount);
        guild.RemoveUser(902);
        Assert.Null(client.GetUser(902));

        await SendAsync(client, "THREAD_MEMBER_LIST_UPDATE", """
            {"guild_id":"10","thread_id":"30","members":[{"user_id":"903","member":null}]}
            """);
        Assert.False(thread.HasJoined);
        Assert.Equal(903UL, Assert.Single(thread.Users).Id);
        Assert.Null(guild.GetUser(903));
        Assert.NotNull(client.GetUser(903));
        await SendAsync(client, "THREAD_DELETE", """
            {"guild_id":"10","id":"30","type":11,"parent_id":"20"}
            """);
        Assert.Null(client.GetChannel(30));
        Assert.Null(client.GetUser(903));
    }

    private static Task SendAsync(TestClient client, string type, string payload)
        => Dispatch(client, GatewayOpCode.Dispatch, 1, type, JObject.Parse(payload));

    private static async Task<SocketGuild> AddGuildAsync(TestClient client)
    {
        var guild = client.AddGuild(new ExtendedGuild
        {
            Id = 10, Name = "test",
            Channels = [
                new API.Channel { Id = 20, Name = "one", Type = ChannelType.Text },
                new API.Channel { Id = 21, Name = "two", Type = ChannelType.Text }
            ],
            Threads = [
                new API.Channel { Id = 30, Name = "first", Type = ChannelType.PublicThread, CategoryId = 20,
                    OwnerId = 900UL, MemberCount = 1, ThreadMember = new API.ThreadMember { JoinTimestamp = DateTimeOffset.UtcNow } },
                new API.Channel { Id = 31, Name = "second", Type = ChannelType.PublicThread, CategoryId = 21 },
                new API.Channel { Id = 32, Name = "old", Type = ChannelType.PublicThread, CategoryId = 20,
                    ThreadMetadata = new API.ThreadMetadata { Archived = true } }
            ],
            Members = [new API.GuildMember { User = Self(), Roles = Array.Empty<ulong>() }],
            Presences = [], VoiceStates = [], GuildScheduledEvents = []
        }, client.State);
        await guild.SyncPromise;
        return guild;
    }

    private static API.User Self() => new() { Id = 900, Username = "self", Discriminator = "0000" };

    private sealed class TestClient : DiscordSocketClient
    {
        public TestClient() => CurrentUser = SocketSelfUser.Create(this, State, Self());
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ProcessMessageAsync")]
    private static extern Task Dispatch(DiscordSocketClient client, GatewayOpCode opcode, int? sequence, string type, object payload);
}
