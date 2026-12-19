using FluxerFramework.WebSocket;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class PrivateChannelCacheTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RemovingDirectMessageWithTemporaryRecipientClearsBothIndexes(bool purge)
    {
        using var client = new DiscordSocketClient();
        var channel = AddDirectMessage(client, 201, 101);
        Assert.IsType<SocketUnknownUser>(channel.Recipient);
        Assert.Same(channel, client.GetChannel(201));
        Assert.Same(channel, client.State.GetDMChannel(101));

        RemoveDirectMessage(client, channel, purge);

        Assert.Null(client.GetChannel(201));
        Assert.Null(client.State.GetDMChannel(101));
        Assert.Empty(client.PrivateChannels);
        Assert.Null(client.GetUser(101));

        // Repeated removals must also work after both indexes have been cleared.
        RemoveDirectMessage(client, null, purge);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RemovingDirectMessageDoesNotReleaseGuildOwnedUser(bool purge)
    {
        using var client = new DiscordSocketClient();
        var guild = new SocketGuild(client, 301);
        var member = guild.AddOrUpdateUser(User(101));
        var globalUser = client.GetUser(101);
        Assert.NotNull(globalUser);
        var channel = AddDirectMessage(client, 201, 101);
        Assert.Same(globalUser, channel.Recipient);

        RemoveDirectMessage(client, channel, purge);

        Assert.Null(client.GetChannel(201));
        Assert.Null(client.State.GetDMChannel(101));
        Assert.Same(member, guild.GetUser(101));
        Assert.Same(globalUser, client.GetUser(101));

        // The guild remains the sole owner and can release its reference normally.
        Assert.Same(member, guild.RemoveUser(101));
        Assert.Null(client.GetUser(101));
    }

    private static SocketDMChannel AddDirectMessage(DiscordSocketClient client, ulong channelId, ulong recipientId)
        => Assert.IsType<SocketDMChannel>(client.AddPrivateChannel(new API.Channel
        {
            Id = channelId,
            Type = ChannelType.DM,
            Recipients = new[] { User(recipientId) }
        }, client.State));

    private static API.User User(ulong id) => new() { Id = id, Username = "Alice", Discriminator = "0000" };

    private static void RemoveDirectMessage(DiscordSocketClient client, SocketDMChannel channel, bool purge)
    {
        if (purge)
            client.PurgeDMChannelCache();
        else
            Assert.Same(channel, client.RemovePrivateChannel(channel?.Id ?? 201));
    }
}
