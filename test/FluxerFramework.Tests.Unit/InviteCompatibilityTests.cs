using FluxerFramework.Net.Converters;
using FluxerFramework.Rest;
using Newtonsoft.Json;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class InviteCompatibilityTests
{
    private static readonly JsonSerializerSettings Settings = new() { ContractResolver = new DiscordContractResolver() };

    [Theory]
    [InlineData("\"member_count\":42,\"presence_count\":7", 42, 7)]
    [InlineData("\"approximate_member_count\":12,\"approximate_presence_count\":3", 12, 3)]
    [InlineData("\"approximate_member_count\":12,\"member_count\":42,\"approximate_presence_count\":3,\"presence_count\":7", 42, 7)]
    [InlineData("\"member_count\":42,\"approximate_member_count\":12,\"presence_count\":7,\"approximate_presence_count\":3", 42, 7)]
    public void NativeCountsWinOverLegacyAliasesRegardlessOfOrder(string fields, int members, int presences)
    {
        var model = JsonConvert.DeserializeObject<API.Invite>("{\"code\":\"custom\",\"channel\":{\"id\":\"200\",\"type\":0},\"inviter\":null," + fields + "}", Settings);
        var invite = RestInvite.Create(null, null, null, model);
        Assert.Null(invite.Inviter);
        Assert.Equal(members, invite.MemberCount);
        Assert.Equal(presences, invite.PresenceCount);
    }

    [Fact]
    public void ExplicitNativeNullDoesNotUseLegacyCounts()
    {
        var model = JsonConvert.DeserializeObject<API.Invite>("""{"code":"custom","channel":{"id":"200","type":0},"member_count":null,"presence_count":null,"approximate_member_count":12,"approximate_presence_count":3}""", Settings);
        var invite = RestInvite.Create(null, null, null, model);
        Assert.Null(invite.MemberCount);
        Assert.Null(invite.PresenceCount);
        Assert.Null(invite.Inviter);
    }

    [Fact]
    public void NullableInviteEntitiesAreAbsentAndUpdatesClearPreviousSnapshots()
    {
        var initial = JsonConvert.DeserializeObject<API.Invite>("""{"code":"custom","channel":{"id":"200","type":0},"guild":{"id":"400","name":"old guild"},"target_user":{"id":"101","username":"old user","discriminator":"0001"}}""", Settings);
        var invite = RestInvite.Create(null, null, null, initial);
        Assert.NotNull(invite.PartialGuild);
        Assert.NotNull(invite.TargetUser);

        var cleared = JsonConvert.DeserializeObject<API.Invite>("""{"code":"custom","channel":{"id":"200","type":0},"guild":null,"inviter":null,"target_user":null,"target_application":null,"guild_scheduled_event":null,"roles":null}""", Settings);
        invite.Update(cleared);

        Assert.Null(invite.GuildId);
        Assert.Null(invite.GuildName);
        Assert.Null(invite.PartialGuild);
        Assert.Null(invite.Inviter);
        Assert.Null(invite.TargetUser);
        Assert.Null(invite.Application);
        Assert.Null(invite.ScheduledEvent);
        Assert.Empty(invite.Roles);
    }
}
