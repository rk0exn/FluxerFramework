using System;
using System.Linq;
using FluxerFramework.Rest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class RestAuditLogCompatibilityTests
{
    [Fact]
    public void NativeRoleArraysProduceOnlyActualAdditionsAndRemovals()
    {
        var entry = Entry("""
            {"action_type":25,"target_id":"20","changes":[
              {"key":"user_id","old_value":"20","new_value":"20"},
              {"key":"roles","old_value":["10","30"],"new_value":["10","40"]}
            ]}
            """);
        var data = MemberRoleAuditLogData.Create(null, entry);
        Assert.Null(data.Target);
        Assert.Collection(data.Roles,
            removed => { Assert.Equal(30UL, removed.RoleId); Assert.True(removed.Removed); Assert.False(removed.Added); },
            added => { Assert.Equal(40UL, added.RoleId); Assert.True(added.Added); Assert.False(added.Removed); });
    }

    [Theory]
    [InlineData("$add", true)]
    [InlineData("$remove", false)]
    public void LegacyRoleChangesAcceptBothIdsAndObjects(string key, bool added)
    {
        var entry = new API.AuditLogEntry
        {
            Changes = new[] { new API.AuditLogChange { ChangedProperty = key, NewValue = JArray.Parse("""["10",20,{"id":"30","name":"historical"}]""") } }
        };
        var changes = AuditLogHelper.GetMemberRoleChanges(entry).ToArray();
        Assert.Equal(new ulong[] { 10, 20, 30 }, changes.Select(role => role.RoleId));
        Assert.All(changes, role => { Assert.Equal(added, role.Added); Assert.Equal(!added, role.Removed); });
        Assert.Equal("historical", changes[2].Name);
    }

    [Fact]
    public void SingleNativeRoleChangeUsesHistoricalOptionName()
    {
        var entry = Entry("""
            {"changes":[{"key":"roles","old_value":["10"],"new_value":["10","20"]}],"options":{"role_name":"then-name"}}
            """);
        Assert.Equal("then-name", Assert.Single(AuditLogHelper.GetMemberRoleChanges(entry)).Name);
    }

    [Fact]
    public void MissingRoleChangesAreEmptyAndUnrelatedFieldsAreIgnored()
    {
        Assert.Empty(AuditLogHelper.GetMemberRoleChanges(new API.AuditLogEntry()));
        var entry = Entry("""{"changes":[{"key":"nick","old_value":"before","new_value":"after"}]}""");
        Assert.Empty(AuditLogHelper.GetMemberRoleChanges(entry));
    }

    [Fact]
    public void DeleteTargetIsMessageIdAndMissingCountMeansSingleMessage()
    {
        var entry = new API.AuditLogEntry { TargetId = 99, Options = new API.AuditLogOptions { ChannelId = 10 } };
        var log = new API.AuditLog { Users = new[] { new API.User { Id = 99, Username = "unrelated" } } };
        var data = MessageDeleteAuditLogData.Create(null, entry, log);
        Assert.Equal(10UL, data.ChannelId);
        Assert.Equal(99UL, data.MessageId);
        Assert.Equal(1, data.MessageCount);
        Assert.Null(data.Target);
    }

    [Fact]
    public void BulkDeleteUsesOptionChannelWhenTargetIsNull()
    {
        var entry = new API.AuditLogEntry { Options = new API.AuditLogOptions { ChannelId = 10, Count = 3 } };
        var data = MessageBulkDeleteAuditLogData.Create(null, entry, null);
        Assert.Equal(10UL, data.ChannelId);
        Assert.Equal(3, data.MessageCount);
    }

    [Fact]
    public void MessageActionsAcceptAbsentOptionsAndDoNotGuessAuthors()
    {
        var entry = new API.AuditLogEntry { TargetId = 99 };
        var log = new API.AuditLog { Users = new[] { new API.User { Id = 99 } } };
        var deleted = MessageDeleteAuditLogData.Create(null, entry, log);
        Assert.Equal(0UL, deleted.ChannelId);
        Assert.Equal(99UL, deleted.MessageId);
        Assert.Null(deleted.Target);
        var pinned = MessagePinAuditLogData.Create(null, entry, log);
        Assert.Equal(99UL, pinned.MessageId);
        Assert.Equal(0UL, pinned.ChannelId);
        Assert.Null(pinned.Target);
        var unpinned = MessageUnpinAuditLogData.Create(null, entry, log);
        Assert.Equal(99UL, unpinned.MessageId);
        Assert.Null(unpinned.Target);
    }

    [Fact]
    public void AuditEntryAcceptsAbsentSupplementalUserList()
    {
        var entry = RestAuditLogEntry.Create(null, new API.AuditLog(), new API.AuditLogEntry { Id = 10, UserId = 20, Action = (ActionType)999 });
        Assert.Null(entry.User);
    }

    private static API.AuditLogEntry Entry(string json)
        => JsonConvert.DeserializeObject<API.AuditLogEntry>(json)!;
}
