using System.Linq;
using System.Threading.Tasks;
using FluxerFramework.API;
using FluxerFramework.WebSocket;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class SocketAuditLogTests
{
    [Fact]
    public async Task SingleMessageDeletionPreservesMessageIdWithoutInventingAnAuthor()
    {
        using var client = new DiscordSocketClient();
        var entry = new AuditLogEntry
        {
            Action = ActionType.MessageDeleted,
            TargetId = 300,
            Options = new AuditLogOptions { ChannelId = 200 }
        };

        var data = Assert.IsType<SocketMessageDeleteAuditLogData>(SocketAuditLogHelper.CreateData(client, entry));
        Assert.Equal(200UL, data.ChannelId);
        Assert.Equal(300UL, data.MessageId);
        Assert.Equal(1, data.MessageCount);
        Assert.False(data.Target.HasValue);
        Assert.Equal(0UL, data.Target.Id);
        // Unknown authors must not make a GET /users/{message-id} request.
        Assert.Null(await data.Target.DownloadAsync());

        entry.Options = null;
        var partial = SocketMessageDeleteAuditLogData.Create(client, entry);
        Assert.Equal(300UL, partial.MessageId);
        Assert.Equal(1, partial.MessageCount);
    }

    [Fact]
    public void BulkMessageDeletionUsesOptionChannelWithNullTarget()
    {
        var entry = new AuditLogEntry
        {
            Action = ActionType.MessageBulkDeleted,
            TargetId = null,
            Options = new AuditLogOptions { ChannelId = 200, Count = 4 }
        };
        var data = SocketMessageBulkDeleteAuditLogData.Create(null, entry);
        Assert.Equal(200UL, data.ChannelId);
        Assert.Equal(4, data.MessageCount);
    }

    [Fact]
    public void PinAndUnpinTargetsAreMessagesRatherThanUsers()
    {
        using var client = new DiscordSocketClient();
        var entry = new AuditLogEntry
        {
            TargetId = 300,
            Options = new AuditLogOptions { ChannelId = 200, MessageId = 300 }
        };
        var pin = SocketMessagePinAuditLogData.Create(client, entry);
        var unpin = SocketMessageUnpinAuditLogData.Create(client, entry);
        Assert.Equal(300UL, pin.MessageId);
        Assert.Equal(300UL, unpin.MessageId);
        Assert.Equal(200UL, pin.ChannelId);
        Assert.Equal(200UL, unpin.ChannelId);
        Assert.Null(pin.Target);
        Assert.Null(unpin.Target);
    }

    [Fact]
    public void MemberRoleChangeComputesDifferencesFromFluxerRoleIdArrays()
    {
        using var client = new DiscordSocketClient();
        var entry = new API.Gateway.AuditLogCreatedEvent
        {
            GuildId = 400,
            TargetId = 100,
            Changes = new[]
            {
                new AuditLogChange
                {
                    ChangedProperty = "roles",
                    OldValue = JArray.Parse("""["10","11"]"""),
                    NewValue = JArray.Parse("""["11","12"]""")
                }
            },
            Options = new AuditLogOptions { IntegrationType = "test-integration" }
        };

        var data = SocketMemberRoleAuditLogData.Create(client, entry);
        Assert.Equal(2, data.Roles.Count);
        Assert.True(data.Roles.Single(x => x.RoleId == 12).Added);
        Assert.True(data.Roles.Single(x => x.RoleId == 10).Removed);
        Assert.DoesNotContain(data.Roles, x => x.RoleId == 11);
        Assert.Equal(100UL, data.Target.Id);
        Assert.Equal("test-integration", data.IntegrationType);
    }
}
