using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FluxerFramework.Interop;
using Xunit;

namespace FluxerFramework.Tests;

public class InteropCoverageCompletionTests
{
    [Fact]
    public void RateLimitSnapshotKeepsTheOriginalClockObservationAndNullableValues()
    {
        var source = OriginalRateLimit(new Dictionary<string, string>
        {
            ["X-RateLimit-Global"] = "true", ["X-RateLimit-Limit"] = "8", ["X-RateLimit-Remaining"] = "0",
            ["X-RateLimit-Reset"] = "1794000000.125", ["Retry-After"] = "3", ["X-RateLimit-Reset-After"] = "0.125",
            ["X-RateLimit-Bucket"] = "historical-bucket", ["Date"] = "Sun, 01 Nov 2026 00:00:00 GMT"
        }, "/historical/route");
        var target = source.ToFluxer();
        Assert.True(target.IsGlobal);
        Assert.Equal(source.Limit, target.Limit); Assert.Equal(source.Remaining, target.Remaining);
        Assert.Equal(source.RetryAfter, target.RetryAfter); Assert.Equal(source.Reset, target.Reset);
        Assert.Equal(source.ResetAfter, target.ResetAfter); Assert.Equal(source.Bucket, target.Bucket);
        Assert.Equal(source.Lag, target.Lag); Assert.Equal(source.Endpoint, target.Endpoint);
        Assert.IsType<FluxerFramework.Net.RateLimitInfo>(((Discord.IRateLimitInfo)source).ToFluxer());
        var empty = default(Discord.Net.RateLimitInfo).ToFluxer();
        Assert.Null(empty.Limit); Assert.Null(empty.Reset); Assert.Null(empty.Bucket); Assert.Null(empty.Lag);
    }

    [Fact]
    public void InteractableInterfacesKeepConcreteValuesAndDetachBuilderMutations()
    {
        var original = new Discord.ButtonBuilder { CustomId = "before", Label = "send", Style = Discord.ButtonStyle.Primary };
        var target = Assert.IsType<FluxerFramework.ButtonBuilder>(((Discord.IInteractableComponentBuilder)original).ToFluxer());
        original.CustomId = "after";
        Assert.Equal("before", target.CustomId);
        var sourceComponent = original.Build();
        var component = Assert.IsType<FluxerFramework.ButtonComponent>(((Discord.IInteractableComponent)sourceComponent).ToFluxer());
        Assert.Equal("after", component.CustomId); Assert.Equal("send", component.Label);
        Assert.Throws<ArgumentNullException>(() => ((Discord.IInteractableComponent)null).ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((Discord.IInteractableComponentBuilder)null).ToFluxer());
    }

    [Fact]
    public void RestIntegrationAccountReadsTheWireModelWithoutOverwritingIt()
    {
        var model = new FluxerFramework.API.IntegrationAccount { Id = "provider-account", Name = "original" };
        var account = FluxerFramework.Rest.RestIntegrationAccount.Create(model);
        Assert.Equal("provider-account", account.Id); Assert.Equal("original", account.Name);
        Assert.Equal("provider-account", model.Id); Assert.Equal("original", model.Name);
        model.Name = "updated";
        account.Update(model);
        Assert.Equal("updated", account.Name); Assert.Equal("updated", model.Name);
    }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern Discord.Net.RateLimitInfo OriginalRateLimit(Dictionary<string, string> headers, string endpoint);
}
