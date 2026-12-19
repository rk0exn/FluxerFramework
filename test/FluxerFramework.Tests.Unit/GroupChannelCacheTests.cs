using FluxerFramework.WebSocket;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class GroupChannelCacheTests
{
    [Fact]
    public void InitialSnapshotOwnsRecipientUntilRemoval()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201, User(101));
        var user = channel.GetUser(101);
        Assert.Same(user.GlobalUser, client.GetUser(101));
        Assert.Equal((ulong)101, Assert.Single(channel.Recipients).Id);
        AssertRecipientCount(channel, 1);

        Assert.Same(user, channel.RemoveUser(101));

        Assert.Null(client.GetUser(101));
        Assert.Empty(channel.Users);
        Assert.Empty(channel.Recipients);
        AssertRecipientCount(channel, 0);
        Assert.Null(channel.RemoveUser(101));
    }

    [Fact]
    public void RepeatedSnapshotRetainsWrapperAndOwnsOnlyOneReference()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201, User(101));
        var user = channel.GetUser(101);

        UpdateGroup(client, channel, User(101, "Updated"));

        Assert.Same(user, channel.GetUser(101));
        Assert.Equal("Updated", user.Username);
        Assert.Same(channel, client.RemovePrivateChannel(201));
        Assert.Null(client.GetUser(101));
    }

    [Fact]
    public void SnapshotBalancesAddedRemovedAndRetainedRecipients()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201, User(101), User(102));
        var retained = channel.GetUser(102);

        UpdateGroup(client, channel, User(102), User(103));

        Assert.Null(client.GetUser(101));
        Assert.Null(channel.GetUser(101));
        Assert.Same(retained, channel.GetUser(102));
        Assert.Same(retained.GlobalUser, client.GetUser(102));
        Assert.Same(channel.GetUser(103).GlobalUser, client.GetUser(103));

        client.RemovePrivateChannel(201);
        Assert.Null(client.GetUser(102));
        Assert.Null(client.GetUser(103));
    }

    [Fact]
    public void SnapshotRetainsIncrementalRecipientWithoutAcquiringAnotherReference()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201);
        var user = channel.GetOrAddUser(User(101));

        UpdateGroup(client, channel, User(101));

        Assert.Same(user, channel.GetUser(101));
        client.RemovePrivateChannel(201);
        Assert.Null(client.GetUser(101));
    }

    [Fact]
    public void EmptySnapshotReleasesIncrementalRecipients()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201);
        channel.GetOrAddUser(User(101));

        UpdateGroup(client, channel);

        Assert.Empty(channel.Users);
        Assert.Null(client.GetUser(101));
        client.RemovePrivateChannel(201);
        Assert.Null(client.GetUser(101));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RemovingGroupOwnershipPreservesGuildOwnership(bool removeChannel)
    {
        using var client = new GroupTestClient();
        var guild = new SocketGuild(client, 301);
        var member = guild.AddOrUpdateUser(User(101));
        var channel = AddGroup(client, 201, User(101));
        Assert.Same(member.GlobalUser, channel.GetUser(101).GlobalUser);

        if (removeChannel)
            client.RemovePrivateChannel(201);
        else
            channel.RemoveUser(101);

        Assert.Same(member, guild.GetUser(101));
        Assert.Same(member.GlobalUser, client.GetUser(101));
        guild.RemoveUser(101);
        Assert.Null(client.GetUser(101));
    }

    [Fact]
    public void RemovingOneGroupPreservesOtherGroupOwnership()
    {
        using var client = new GroupTestClient();
        AddGroup(client, 201, User(101));
        var other = AddGroup(client, 202, User(101));
        var user = other.GetUser(101);

        client.RemovePrivateChannel(201);

        Assert.Same(user.GlobalUser, client.GetUser(101));
        Assert.Same(user, other.GetUser(101));
        client.RemovePrivateChannel(202);
        Assert.Null(client.GetUser(101));
    }

    [Fact]
    public void GroupDeletionReleasesSelfReferenceAndKeepsClientReference()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201, User(900), User(101));
        Assert.Equal((ulong)101, Assert.Single(channel.Recipients).Id);
        AssertRecipientCount(channel, 1);
        var self = client.CurrentUser.GlobalUser;

        client.RemovePrivateChannel(201);

        Assert.Same(self, client.GetUser(900));
        Assert.Null(client.GetUser(101));
        self.RemoveRef(client);
        Assert.Null(client.GetUser(900));
    }

    [Fact]
    public void SnapshotRemovalReleasesSelfReferenceAndKeepsClientReference()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201, User(900), User(101));
        var self = client.CurrentUser.GlobalUser;

        UpdateGroup(client, channel, User(101));

        Assert.Same(self, client.GetUser(900));
        Assert.Null(channel.GetUser(900));
        Assert.Equal((ulong)101, Assert.Single(channel.Recipients).Id);
        AssertRecipientCount(channel, 1);
        self.RemoveRef(client);
        Assert.Null(client.GetUser(900));
        client.RemovePrivateChannel(201);
        Assert.Null(client.GetUser(101));
    }

    [Fact]
    public void DuplicateSnapshotRecipientsOwnOnlyOneReference()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201, User(101), User(101));
        var user = Assert.Single(channel.Users);

        UpdateGroup(client, channel, User(101), User(101, "Updated"));

        Assert.Same(user, Assert.Single(channel.Users));
        Assert.Equal("Updated", user.Username);
        client.RemovePrivateChannel(201);
        Assert.Null(client.GetUser(101));
    }

    [Fact]
    public void RepeatedIncrementalAdditionReturnsExistingWrapperAndOwnsOneReference()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201);
        var user = channel.GetOrAddUser(User(101));

        Assert.Same(user, channel.GetOrAddUser(User(101)));
        Assert.Same(user, channel.RemoveUser(101));
        Assert.Null(client.GetUser(101));
    }

    [Fact]
    public void DeletingAfterRecipientRemovalReleasesRemainingReferencesOnce()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201, User(101), User(102));
        channel.RemoveUser(101);

        Assert.Same(channel, client.RemovePrivateChannel(201));

        Assert.Null(client.GetChannel(201));
        Assert.Empty(client.PrivateChannels);
        Assert.Null(client.GetUser(101));
        Assert.Null(client.GetUser(102));
        Assert.Null(client.RemovePrivateChannel(201));

        // Releasing the old cache again must not consume a new owner's reference.
        var guild = new SocketGuild(client, 301);
        var member = guild.AddOrUpdateUser(User(102));
        channel.PurgeUserCache();
        Assert.Same(member.GlobalUser, client.GetUser(102));
        guild.RemoveUser(102);
        Assert.Null(client.GetUser(102));
    }

    [Fact]
    public void SnapshotRefreshPreservesClonedChannelMembership()
    {
        using var client = new GroupTestClient();
        var channel = AddGroup(client, 201, User(101), User(102));
        var before = channel.Clone();
        var retained = channel.GetUser(102);

        UpdateGroup(client, channel, User(102), User(103));

        Assert.NotNull(before.GetUser(101));
        Assert.Same(retained, before.GetUser(102));
        Assert.Null(before.GetUser(103));
        Assert.Null(channel.GetUser(101));
        Assert.Same(retained, channel.GetUser(102));
        Assert.NotNull(channel.GetUser(103));
        Assert.Equal(2, before.Users.Count);
        Assert.Equal(2, channel.Users.Count);
    }

    private static void AssertRecipientCount(SocketGroupChannel channel, int expected)
    {
        // Validate the reported Count contract, independently of enumeration.
        int reportedCount = channel.Recipients.Count;
        Assert.Equal(expected, reportedCount);
    }

    private static SocketGroupChannel AddGroup(GroupTestClient client, ulong channelId, params API.User[] recipients)
        => Assert.IsType<SocketGroupChannel>(client.AddPrivateChannel(Model(channelId, recipients), client.State));

    private static void UpdateGroup(GroupTestClient client, SocketGroupChannel channel, params API.User[] recipients)
        => channel.Update(client.State, Model(channel.Id, recipients));

    private static API.Channel Model(ulong channelId, API.User[] recipients) => new()
    {
        Id = channelId,
        Type = ChannelType.Group,
        Recipients = recipients
    };

    private static API.User User(ulong id, string name = "Alice")
        => new() { Id = id, Username = name, Discriminator = "0000" };

    private sealed class GroupTestClient : DiscordSocketClient
    {
        public GroupTestClient()
        {
            CurrentUser = SocketSelfUser.Create(this, State, User(900, "Self"));
        }
    }
}
