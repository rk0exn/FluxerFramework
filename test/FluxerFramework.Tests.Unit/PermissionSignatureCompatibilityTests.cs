using System;
using System.Linq;
using System.Net;
using FluxerFramework.Net;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class PermissionSignatureCompatibilityTests
{
    [Theory]
    [InlineData(typeof(ChannelPermissions), 40)]
    [InlineData(typeof(GuildPermissions), 53)]
    [InlineData(typeof(OverwritePermissions), 41)]
    public void OriginalConstructorAndModifyAritiesRemainAvailable(Type type, int count)
    {
        var constructor = Assert.Single(type.GetConstructors(), c => c.GetParameters().Length == count);
        var modify = Assert.Single(type.GetMethods(), m => m.Name == "Modify" && m.GetParameters().Length == count);
        Assert.Equal(constructor.GetParameters().Select(p => p.Name), modify.GetParameters().Select(p => p.Name));
        Assert.All(constructor.GetParameters(), p => Assert.True(p.IsOptional));
        Assert.All(modify.GetParameters(), p => Assert.True(p.IsOptional));
    }

    [Fact]
    public void OriginalNamedArgumentsPreserveAdditionalFluxerBits()
    {
        var guild = new GuildPermissions(updateRtcRegion: true).Modify(sendMessages: true);
        Assert.True(guild.UpdateRtcRegion);
        Assert.True(guild.SendMessages);
        var channel = new ChannelPermissions(viewChannelMembers: true).Modify(sendMessages: true);
        Assert.True(channel.ViewChannelMembers);
        Assert.True(channel.SendMessages);
        var overwrite = new OverwritePermissions(viewChannelMembers: PermValue.Deny, pinMessages: PermValue.Allow)
            .Modify(sendMessages: PermValue.Allow);
        Assert.Equal(PermValue.Allow, overwrite.SendMessages);
        Assert.Equal(PermValue.Deny, overwrite.ViewChannelMembers);
        Assert.Equal(PermValue.Allow, overwrite.PinMessages);
        Assert.False(new ChannelPermissions(sendMessages: true).ViewChannelMembers);
        Assert.False(new GuildPermissions(sendMessages: true).UpdateRtcRegion);
        Assert.Equal(PermValue.Inherit, new OverwritePermissions(sendMessages: PermValue.Deny).ViewChannelMembers);
    }

    [Fact]
    public void HttpExceptionSupportsBothConstructorForms()
    {
        Assert.NotNull(typeof(HttpException).GetConstructor([typeof(HttpStatusCode), typeof(IRequest),
            typeof(DiscordErrorCode?), typeof(string), typeof(DiscordJsonError[])]));
        Assert.Null(new HttpException(HttpStatusCode.BadRequest, null, reason: "test").FluxerCode);
        Assert.Equal("TEST", new HttpException(HttpStatusCode.BadRequest, null, fluxerCode: "TEST").FluxerCode);
    }
}
