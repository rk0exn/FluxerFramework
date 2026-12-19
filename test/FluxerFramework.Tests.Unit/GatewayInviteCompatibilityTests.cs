using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FluxerFramework.API.Gateway;
using FluxerFramework.Net.Converters;
using FluxerFramework.WebSocket;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class GatewayInviteCompatibilityTests
{
    private static readonly JsonSerializerSettings Settings = new() { ContractResolver = new DiscordContractResolver() };

    [Fact]
    public void NativePayloadRetainsNestedInviteMetadataAndExplicitNullReferences()
    {
        var model = Read("""
            {"code":"native-code","guild":{"id":"10","name":"native guild"},
             "channel":{"id":"20","name":"native channel","type":0},
             "inviter":null,"target_user":null,"target_application":null,
             "member_count":42,"presence_count":7,"uses":3,"max_uses":5,"max_age":120,
             "temporary":true,"created_at":"2026-11-07T00:00:00Z","expires_at":"2026-11-07T00:02:00Z",
             "roles":[{"id":"60","name":"invite role"}],
             "guild_scheduled_event":{"id":"70","guild_id":"10","name":"event"}}
            """);
        Assert.IsAssignableFrom<API.InviteMetadata>(model);
        Assert.Equal("native-code", model.Code);
        Assert.Equal(20UL, model.ChannelId);
        Assert.Equal(10UL, model.GuildId.Value);
        Assert.Equal("native channel", model.Channel.Name);
        Assert.Equal("native guild", model.Guild.Value.Name);
        Assert.Equal(42, model.MemberCount.Value);
        Assert.Equal(7, model.PresenceCount.Value);
        Assert.Equal(3, model.Uses);
        Assert.Equal(5, model.MaxUses);
        Assert.Equal(120, model.MaxAge);
        Assert.True(model.Temporary);
        Assert.Equal(DateTimeOffset.Parse("2026-11-07T00:00:00Z"), model.CreatedAt);
        Assert.Equal(DateTimeOffset.Parse("2026-11-07T00:02:00Z"), model.ExpiresAt.Value);
        Assert.True(model.Inviter.IsSpecified);
        Assert.Null(model.Inviter.Value);
        Assert.True(model.TargetUser.IsSpecified);
        Assert.Null(model.TargetUser.Value);
        Assert.True(model.Application.IsSpecified);
        Assert.Null(model.Application.Value);
        Assert.Equal(60UL, Assert.Single(model.Roles.Value).Id);
        Assert.Equal(70UL, model.ScheduledEvent.Value.Id);
    }

    [Theory]
    [InlineData("""{"channel_id":"99","guild_id":"98","channel":{"id":"20","type":0},"guild":{"id":"10"}}""")]
    [InlineData("""{"channel":{"id":"20","type":0},"guild":{"id":"10"},"channel_id":"99","guild_id":"98"}""")]
    public void NestedLocationWinsRegardlessOfPropertyOrder(string json)
    {
        var model = Read(json);
        Assert.Equal(20UL, model.ChannelId);
        Assert.Equal(10UL, model.GuildId.Value);
        Assert.Equal(99UL, model.LegacyChannelId);
        Assert.Equal(98UL, model.LegacyGuildId.Value);
        model.ChannelId = 97;
        model.GuildId = 96UL;
        Assert.Equal(20UL, model.ChannelId);
        Assert.Equal(10UL, model.GuildId.Value);
    }

    [Fact]
    public void LegacyFlatIdsAndObjectInitializersStillResolveWithoutNestedObjects()
    {
        var flat = Read("""{"code":"legacy","channel_id":"20","guild_id":"10"}""");
        Assert.Equal(20UL, flat.ChannelId);
        Assert.Equal(10UL, flat.GuildId.Value);
        Assert.Null(flat.Channel);
        Assert.False(flat.Guild.IsSpecified);

        var nullNested = Read("""{"channel_id":"20","guild_id":"10","channel":null,"guild":null}""");
        Assert.Equal(20UL, nullNested.ChannelId);
        Assert.False(nullNested.GuildId.IsSpecified);
        Assert.Equal(10UL, nullNested.LegacyGuildId.Value);

        var initialized = new InviteCreateEvent { ChannelId = 21, GuildId = 11UL };
        Assert.Equal(21UL, initialized.ChannelId);
        Assert.Equal(11UL, initialized.GuildId.Value);
        Assert.Equal(21UL, initialized.LegacyChannelId);
        Assert.Equal(11UL, initialized.LegacyGuildId.Value);
        Assert.False(new InviteCreateEvent().GuildId.IsSpecified);
    }

    [Theory]
    [InlineData("\"member_count\":42,\"presence_count\":7", 42, 7)]
    [InlineData("\"approximate_member_count\":12,\"approximate_presence_count\":3", 12, 3)]
    [InlineData("\"approximate_member_count\":12,\"member_count\":42,\"approximate_presence_count\":3,\"presence_count\":7", 42, 7)]
    [InlineData("\"member_count\":42,\"approximate_member_count\":12,\"presence_count\":7,\"approximate_presence_count\":3", 42, 7)]
    [InlineData("\"member_count\":null,\"presence_count\":null,\"approximate_member_count\":12,\"approximate_presence_count\":3", null, null)]
    public async Task CountAliasesFlowIntoSocketInviteWithoutInventingUnavailableCounts(string fields, int? members, int? presences)
    {
        using var client = new InviteTestClient();
        var guild = await AddGuildAsync(client);
        var model = Read("{\"code\":\"count-code\",\"channel\":{\"id\":\"20\",\"type\":0},\"guild\":{\"id\":\"10\"}," + fields + "}");
        var invite = SocketInvite.Create(client, guild, guild.GetChannel(20), null, null, model);
        Assert.Equal(members, invite.MemberCount);
        Assert.Equal(presences, invite.PresenceCount);
        Assert.Equal(members, ((IInvite)invite).MemberCount);
        Assert.Equal(presences, ((IInvite)invite).PresenceCount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task GuildCreateDispatchResolvesCachedChannelAndUsersForNativeAndLegacyShapes(bool native)
    {
        using var client = new InviteTestClient();
        var guild = await AddGuildAsync(client);
        var inviter = guild.AddOrUpdateUser(User(30, "cached inviter"));
        var target = guild.AddOrUpdateUser(User(40, "cached target"));
        SocketInvite received = null;
        var logs = new List<LogMessage>();
        client.InviteCreated += invite => { received = invite; return Task.CompletedTask; };
        client.Log += message => { logs.Add(message); return Task.CompletedTask; };
        var location = native
            ? "\"channel\":{\"id\":\"20\",\"name\":\"payload name\",\"type\":0},\"guild\":{\"id\":\"10\",\"name\":\"payload guild\"}"
            : "\"channel_id\":\"20\",\"guild_id\":\"10\"";
        var payload = JObject.Parse("{\"code\":\"dispatch-code\"," + location + """
            ,"inviter":{"id":"30","username":"incoming inviter","discriminator":"0000"},
            "target_user":{"id":"40","username":"incoming target","discriminator":"0000"},
            "target_type":1,"target_application":{"id":"50","name":"target app","description":"application"},
            "member_count":42,"presence_count":7,"max_age":120,"max_uses":5,"uses":3,"temporary":true,
            "created_at":"2026-11-07T00:00:00Z","expires_at":"2026-11-07T00:02:00Z"}
            """);
        await Dispatch(client, GatewayOpCode.Dispatch, 1, "INVITE_CREATE", payload);

        Assert.NotNull(received);
        Assert.Same(guild, received.Guild);
        Assert.Same(guild.GetChannel(20), received.Channel);
        Assert.Same(client.GetChannel(20), received.Channel);
        Assert.Same(inviter, received.Inviter);
        Assert.Same(target, received.TargetUser);
        Assert.Equal("cached inviter", received.Inviter.Username);
        Assert.Equal("cached target", received.TargetUser.Username);
        Assert.Equal(20UL, received.ChannelId);
        Assert.Equal((ulong?)10UL, received.GuildId);
        Assert.Equal("dispatch-code", received.Code);
        Assert.Equal(42, ((IInvite)received).MemberCount);
        Assert.Equal(7, ((IInvite)received).PresenceCount);
        Assert.Equal(120, received.MaxAge);
        Assert.Equal(5, received.MaxUses);
        Assert.Equal(3, received.Uses);
        Assert.True(received.IsTemporary);
        Assert.Equal(DateTimeOffset.Parse("2026-11-07T00:00:00Z"), received.CreatedAt);
        Assert.Equal(DateTimeOffset.Parse("2026-11-07T00:02:00Z"), received.ExpiresAt);
        Assert.Equal((TargetUserType)1, received.TargetUserType);
        Assert.Equal(50UL, received.Application.Id);
        Assert.Equal("target app", received.Application.Name);
        Assert.DoesNotContain(logs, log => log.Exception != null || log.Message.Contains("Unknown Channel", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task NullOrAbsentUsersAndApplicationDoNotPreventCreateDispatch(bool explicitNull)
    {
        using var client = new InviteTestClient();
        await AddGuildAsync(client);
        SocketInvite received = null;
        client.InviteCreated += invite => { received = invite; return Task.CompletedTask; };
        var optionalReferences = explicitNull ? ",\"inviter\":null,\"target_user\":null,\"target_application\":null" : "";
        var payload = JObject.Parse("""
            {"code":"no-users","channel":{"id":"20","type":0},"guild":{"id":"10"},"member_count":null,"presence_count":null
            """ + optionalReferences + "}");
        await Dispatch(client, GatewayOpCode.Dispatch, 2, "INVITE_CREATE", payload);
        Assert.NotNull(received);
        Assert.Null(received.Inviter);
        Assert.Null(received.TargetUser);
        Assert.Null(received.Application);
        Assert.Null(((IInvite)received).MemberCount);
        Assert.Null(((IInvite)received).PresenceCount);
        Assert.Equal(TargetUserType.Undefined, received.TargetUserType);
    }

    [Fact]
    public async Task NewInviterUsesGuildCacheWhileUnknownTargetRemainsTemporary()
    {
        using var client = new InviteTestClient();
        var guild = await AddGuildAsync(client);
        SocketInvite received = null;
        client.InviteCreated += invite => { received = invite; return Task.CompletedTask; };
        await Dispatch(client, GatewayOpCode.Dispatch, 3, "INVITE_CREATE", JObject.Parse("""
            {"code":"new-users","channel":{"id":"20","type":0},"guild":{"id":"10"},
             "inviter":{"id":"31","username":"new inviter","discriminator":"0000"},
             "target_user":{"id":"41","username":"temporary target","discriminator":"0000"}}
            """));
        Assert.NotNull(received);
        Assert.Same(guild.GetUser(31), received.Inviter);
        Assert.Same(received.Inviter.GlobalUser, client.GetUser(31));
        Assert.Equal("new inviter", received.Inviter.Username);
        Assert.IsType<SocketUnknownUser>(received.TargetUser);
        Assert.Equal(41UL, received.TargetUser.Id);
        Assert.Null(guild.GetUser(41));
    }

    [Fact]
    public async Task GroupInviteDoesNotInventAGuildOrEmitAGuildSocketInvite()
    {
        using var client = new InviteTestClient();
        var group = client.AddPrivateChannel(new API.Channel
        {
            Id = 200, Type = ChannelType.Group, Recipients = Array.Empty<API.User>()
        }, client.State);
        SocketInvite received = null;
        client.InviteCreated += invite => { received = invite; return Task.CompletedTask; };
        var payload = JObject.Parse("""{"code":"group","guild":null,"guild_id":"10","channel":{"id":"200","name":"group","type":3}}""");
        var model = payload.ToObject<InviteCreateEvent>(JsonSerializer.Create(Settings));
        Assert.Equal(200UL, model.ChannelId);
        Assert.False(model.GuildId.IsSpecified);
        await Dispatch(client, GatewayOpCode.Dispatch, 4, "INVITE_CREATE", payload);
        Assert.Null(received);
        Assert.Same(group, client.GetChannel(200));
        Assert.Empty(client.Guilds);
    }

    [Fact]
    public async Task SocketInviteSnapshotUpdateClearsUnavailableCounts()
    {
        using var client = new InviteTestClient();
        var guild = await AddGuildAsync(client);
        var invite = SocketInvite.Create(client, guild, guild.GetChannel(20), null, null, Read("""
            {"code":"updated","channel_id":"20","member_count":42,"presence_count":7}
            """));
        Assert.Equal((ulong?)10UL, invite.GuildId);
        invite.Update(Read("""{"code":"updated","channel_id":"20","member_count":null}"""));
        Assert.Null(invite.MemberCount);
        Assert.Null(invite.PresenceCount);
    }

    private static InviteCreateEvent Read(string json) => JsonConvert.DeserializeObject<InviteCreateEvent>(json, Settings);

    private static async Task<SocketGuild> AddGuildAsync(InviteTestClient client)
    {
        var guild = client.AddGuild(new ExtendedGuild
        {
            Id = 10,
            Name = "cached guild",
            Channels = new[] { new API.Channel { Id = 20, Name = "cached channel", Type = ChannelType.Text } },
            Threads = Array.Empty<API.Channel>(),
            Members = Array.Empty<API.GuildMember>(),
            Presences = Array.Empty<API.Presence>(),
            VoiceStates = Array.Empty<API.VoiceState>(),
            GuildScheduledEvents = Array.Empty<API.GuildScheduledEvent>()
        }, client.State);
        await guild.SyncPromise;
        return guild;
    }

    private static API.User User(ulong id, string name) => new() { Id = id, Username = name, Discriminator = "0000" };

    private sealed class InviteTestClient : DiscordSocketClient
    {
        public InviteTestClient()
        {
            CurrentUser = SocketSelfUser.Create(this, State, User(900, "self"));
        }
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ProcessMessageAsync")]
    private static extern Task Dispatch(DiscordSocketClient client, GatewayOpCode opcode, int? sequence, string type, object payload);
}

