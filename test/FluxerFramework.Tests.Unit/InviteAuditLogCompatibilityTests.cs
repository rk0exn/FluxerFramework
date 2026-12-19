using FluxerFramework.Net.Converters;
using FluxerFramework.Rest;
using FluxerFramework.WebSocket;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class InviteAuditLogCompatibilityTests
{
    private static readonly JsonSerializerSettings Settings = new() { ContractResolver = new DiscordContractResolver() };

    [Theory]
    [InlineData("invite-_code")]
    [InlineData("001234")]
    public void AuditTargetRetainsRawString(string target)
    {
        var model = JsonConvert.DeserializeObject<API.AuditLogEntry>("{\"target_id\":\"" + target + "\"}", Settings)!;
        Assert.Equal(target, model.RawTargetId);
        var serialized = JObject.Parse(JsonConvert.SerializeObject(model, Settings));
        Assert.Equal(target, serialized["target_id"]!.Value<string>());
        Assert.Null(serialized["TargetId"]);
    }

    [Fact]
    public void NonnumericInviteTargetDoesNotBecomeNumericEntityId()
    {
        var model = JsonConvert.DeserializeObject<API.AuditLogEntry>("""{"target_id":"invite-code"}""", Settings)!;
        Assert.Null(model.TargetId);
        model.TargetId = 123;
        Assert.Equal("123", model.RawTargetId);
        Assert.Equal(123UL, model.TargetId);
        model.TargetId = null;
        Assert.Null(model.RawTargetId);
    }

    [Fact]
    public void NumericAndNullWireTargetsRemainSupported()
    {
        var numeric = JsonConvert.DeserializeObject<API.AuditLogEntry>("""{"target_id":123}""", Settings)!;
        Assert.Equal("123", numeric.RawTargetId);
        Assert.Equal(123UL, numeric.TargetId);
        var empty = JsonConvert.DeserializeObject<API.AuditLogEntry>("""{"target_id":null}""", Settings)!;
        Assert.Null(empty.RawTargetId);
        Assert.Null(empty.TargetId);
    }

    [Fact]
    public void RestAndSocketInviteHandlersUseTargetAndOptionMetadata()
    {
        var model = JsonConvert.DeserializeObject<API.AuditLogEntry>("""
            {"target_id":"invite-code","options":{"channel_id":"10","max_age":60,"max_uses":2,"temporary":true}}
            """, Settings)!;
        var created = InviteCreateAuditLogData.Create(null, model, null);
        Assert.Equal("invite-code", created.Code);
        Assert.Equal(10UL, created.ChannelId);
        Assert.Equal(60, created.MaxAge);
        Assert.Equal(2, created.MaxUses);
        Assert.True(created.Temporary);
        Assert.Equal("invite-code", InviteDeleteAuditLogData.Create(null, model, null).Code);
        var updated = InviteUpdateAuditLogData.Create(null, model, null);
        Assert.Equal("invite-code", updated.Before.Code);
        Assert.Equal("invite-code", updated.After.Code);

        var socketCreated = SocketInviteCreateAuditLogData.Create(null, model);
        Assert.Equal("invite-code", socketCreated.Code);
        Assert.Equal(10UL, socketCreated.ChannelId);
        Assert.Equal(60, socketCreated.MaxAge);
        Assert.Equal(2, socketCreated.MaxUses);
        Assert.True(socketCreated.Temporary);
        Assert.Equal("invite-code", SocketInviteDeleteAuditLogData.Create(null, model).Code);
        Assert.Equal("invite-code", SocketInviteUpdateAuditLogData.Create(null, model).After.Code);
    }

    [Fact]
    public void ExplicitInviteCodeChangesTakePriorityOverTargetFallback()
    {
        var model = JsonConvert.DeserializeObject<API.AuditLogEntry>("""
            {"target_id":"target","changes":[{"key":"code","old_value":"before","new_value":"after"}]}
            """, Settings)!;
        var changes = AuditLogHelper.GetInviteChanges(model);
        Assert.Equal("before", changes.Before.Code);
        Assert.Equal("after", changes.After.Code);
    }

    [Fact]
    public void PartialInviteDeletionDoesNotRequireDiscordOnlyFields()
    {
        var model = new API.AuditLogEntry { RawTargetId = "removed-code" };
        var removed = InviteDeleteAuditLogData.Create(null, model, null);
        Assert.Equal("removed-code", removed.Code);
        Assert.Null(removed.Creator);
        Assert.Equal(0, removed.Uses);
        Assert.Equal("removed-code", SocketInviteDeleteAuditLogData.Create(null, model).Code);
    }

    [Fact]
    public void ConcreteAuditEntriesExposeRawTarget()
    {
        var rest = RestAuditLogEntry.Create(null, null, new API.AuditLogEntry { RawTargetId = "invite-code", Action = (ActionType)999 });
        Assert.Equal("invite-code", rest.RawTargetId);
        using var client = new DiscordSocketClient();
        var socket = SocketAuditLogEntry.Create(client, new API.Gateway.AuditLogCreatedEvent { RawTargetId = "invite-code", Action = (ActionType)999 });
        Assert.Equal("invite-code", socket.RawTargetId);
    }
}
