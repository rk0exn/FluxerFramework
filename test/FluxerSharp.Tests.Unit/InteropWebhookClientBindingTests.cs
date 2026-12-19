using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Fluxer.Interop;
using Xunit;
using DW = Discord.Webhook;
using FW = Fluxer.Webhook;

namespace Fluxer.Tests;

public sealed class InteropWebhookClientBindingTests
{
    [Fact]
    public async Task ExplicitWebhookIdentityReturnsTheIndependentAuthenticatedDestinationClientOffline()
    {
        using var fixture = new WebhookFixture();
        var mapped = await fixture.Source.ToFluxer(fixture.Binding);
        Assert.Same(fixture.Target, mapped);
        Assert.NotSame(fixture.Source, mapped);
        Assert.Equal("synthetic-destination-auth", fixture.Target.ApiClient.AuthToken);
        Assert.Equal(1, fixture.Ids.Calls);
        Assert.Equal(new FluxerEntityIdentity(FluxerEntityKind.Webhook, 7), fixture.Ids.Last);
        Assert.Equal(0, fixture.SourceTransport.Requests);
        Assert.Equal(0, fixture.TargetTransport.Requests);
    }

    [Theory]
    [InlineData(Fluxer.LoginState.LoggedOut, Fluxer.TokenType.Webhook, "synthetic-destination-auth")]
    [InlineData(Fluxer.LoginState.LoggingIn, Fluxer.TokenType.Webhook, "synthetic-destination-auth")]
    [InlineData(Fluxer.LoginState.LoggedIn, Fluxer.TokenType.Bot, "synthetic-destination-auth")]
    [InlineData(Fluxer.LoginState.LoggedIn, Fluxer.TokenType.Webhook, null)]
    [InlineData(Fluxer.LoginState.LoggedIn, Fluxer.TokenType.Webhook, "")]
    public async Task IncompleteOrIncorrectDestinationAuthenticationCannotBeUsedAsABinding(Fluxer.LoginState state, Fluxer.TokenType type, string token)
    {
        using var fixture = new WebhookFixture();
        SetLoginState(fixture.Target.ApiClient, state);
        SetTokenType(fixture.Target.ApiClient, type);
        SetToken(fixture.Target.ApiClient, token);
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Binding));
        Assert.Equal(0, fixture.SourceTransport.Requests);
        Assert.Equal(0, fixture.TargetTransport.Requests);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0UL)]
    [InlineData(71UL)]
    public async Task NoDestinationIdentityIsInferredFromNumbersOrAuthenticationAlone(ulong? mappedId)
    {
        using var fixture = new WebhookFixture();
        fixture.Ids.Destination = mappedId;
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Binding));
        Assert.Equal(0, fixture.SourceTransport.Requests);
        Assert.Equal(0, fixture.TargetTransport.Requests);
    }

    [Fact]
    public async Task BindingRequiresTheExactSourceClientAndAnInitializedSourceIdentity()
    {
        using var fixture = new WebhookFixture();
        using var other = NewSource(new Discord.Rest.DiscordRestConfig { RestClientProvider = _ => new SourceTransport() });
        SourceId(other) = 7;
        await Assert.ThrowsAsync<FluxerMappingException>(() => other.ToFluxer(fixture.Binding));
        Assert.Equal(0, fixture.Ids.Calls);
        SourceId(fixture.Source) = 0;
        await Assert.ThrowsAsync<FluxerMappingException>(() => fixture.Source.ToFluxer(fixture.Binding));
        Assert.Equal(0, fixture.Ids.Calls);
        Assert.Throws<ArgumentNullException>(() => new FluxerWebhookClientBinding(null, fixture.Target, fixture.Ids));
        Assert.Throws<ArgumentNullException>(() => new FluxerWebhookClientBinding(fixture.Source, null, fixture.Ids));
        Assert.Throws<ArgumentNullException>(() => new FluxerWebhookClientBinding(fixture.Source, fixture.Target, null));
    }

    [Fact]
    public async Task CancellationIsCheckedBeforeMappingAndAgainAfterAnAsynchronousMap()
    {
        using var fixture = new WebhookFixture();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var options = new Fluxer.RequestOptions { CancelToken = cancellation.Token };
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Source.ToFluxer(fixture.Binding, options));
        Assert.Equal(0, fixture.Ids.Calls);
        using var afterMap = new CancellationTokenSource();
        fixture.Ids.AfterMapping = afterMap.Cancel;
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Source.ToFluxer(fixture.Binding, new Fluxer.RequestOptions { CancelToken = afterMap.Token }));
        Assert.Equal(afterMap.Token, fixture.Ids.LastToken);
        Assert.Equal(1, fixture.Ids.Calls);
        Assert.Equal(0, fixture.SourceTransport.Requests);
        Assert.Equal(0, fixture.TargetTransport.Requests);
    }

    [Fact]
    public async Task DisposedDestinationIsNotAUsableAuthenticatedBinding()
    {
        using var fixture = new WebhookFixture();
        fixture.Target.Dispose();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => fixture.Source.ToFluxer(fixture.Binding));
        Assert.Equal(0, fixture.SourceTransport.Requests);
        Assert.Equal(0, fixture.TargetTransport.Requests);
    }

    private sealed class WebhookFixture : IDisposable
    {
        public readonly SourceTransport SourceTransport = new();
        public readonly TargetTransport TargetTransport = new();
        public readonly DW.DiscordWebhookClient Source;
        public readonly FW.DiscordWebhookClient Target;
        public readonly IdentityMap Ids = new();
        public FluxerWebhookClientBinding Binding => new(Source, Target, Ids);
        public WebhookFixture()
        {
            // These private configuration-only constructors do not log in, discover an instance, or fetch a webhook.
            Source = NewSource(new Discord.Rest.DiscordRestConfig { RestClientProvider = _ => SourceTransport });
            Target = NewTarget(new Fluxer.Rest.DiscordRestConfig { RestClientProvider = _ => TargetTransport });
            SourceId(Source) = 7;
            TargetId(Target) = 70;
            // Synthetic local state only. Neither SDK login method is invoked and neither transport can send requests.
            SetLoginState(Target.ApiClient, Fluxer.LoginState.LoggedIn);
            SetTokenType(Target.ApiClient, Fluxer.TokenType.Webhook);
            SetToken(Target.ApiClient, "synthetic-destination-auth");
        }
        public void Dispose() { Source.Dispose(); Target.Dispose(); }
    }

    private sealed class IdentityMap : IFluxerEntityIdentityMapping
    {
        public ulong? Destination = 70;
        public int Calls;
        public FluxerEntityIdentity Last;
        public CancellationToken LastToken;
        public Action AfterMapping;
        public async ValueTask<ulong?> MapEntityAsync(FluxerEntityIdentity identity, CancellationToken cancellationToken = default)
        {
            Calls++;
            Last = identity;
            LastToken = cancellationToken;
            await Task.Yield();
            AfterMapping?.Invoke();
            return Destination;
        }
        public ValueTask<string> MapEntityTextAsync(FluxerEntityTextIdentity identity, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("A webhook binding must use its numeric identity mapping.");
    }

    private sealed class SourceTransport : Discord.Net.Rest.IRestClient
    {
        public int Requests;
        public void SetHeader(string key, string value) { }
        public void SetCancelToken(CancellationToken cancelToken) { }
        public void Dispose() { }
        private Task<Discord.Net.Rest.RestResponse> Reject() { Requests++; throw new InvalidOperationException("Offline webhook tests must not send source requests."); }
        public Task<Discord.Net.Rest.RestResponse> SendAsync(string method, string endpoint, CancellationToken cancelToken, bool headerOnly = false, string reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null) => Reject();
        public Task<Discord.Net.Rest.RestResponse> SendAsync(string method, string endpoint, string json, CancellationToken cancelToken, bool headerOnly = false, string reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null) => Reject();
        public Task<Discord.Net.Rest.RestResponse> SendAsync(string method, string endpoint, IReadOnlyDictionary<string, object> data, CancellationToken cancelToken, bool headerOnly = false, string reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null) => Reject();
    }

    private sealed class TargetTransport : Fluxer.Net.Rest.IRestClient
    {
        public int Requests;
        public void SetHeader(string key, string value) { }
        public void SetCancelToken(CancellationToken cancelToken) { }
        public void Dispose() { }
        private Task<Fluxer.Net.Rest.RestResponse> Reject() { Requests++; throw new InvalidOperationException("Offline webhook tests must not send destination requests."); }
        public Task<Fluxer.Net.Rest.RestResponse> SendAsync(string method, string endpoint, CancellationToken cancelToken, bool headerOnly = false, string reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null) => Reject();
        public Task<Fluxer.Net.Rest.RestResponse> SendAsync(string method, string endpoint, string json, CancellationToken cancelToken, bool headerOnly = false, string reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null) => Reject();
        public Task<Fluxer.Net.Rest.RestResponse> SendAsync(string method, string endpoint, IReadOnlyDictionary<string, object> data, CancellationToken cancelToken, bool headerOnly = false, string reason = null, IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null) => Reject();
    }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DW.DiscordWebhookClient NewSource(Discord.Rest.DiscordRestConfig config);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern FW.DiscordWebhookClient NewTarget(Fluxer.Rest.DiscordRestConfig config);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_webhookId")]
    private static extern ref ulong SourceId(DW.DiscordWebhookClient value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_webhookId")]
    private static extern ref ulong TargetId(FW.DiscordWebhookClient value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_LoginState")]
    private static extern void SetLoginState(Fluxer.API.DiscordRestApiClient value, Fluxer.LoginState state);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_AuthTokenType")]
    private static extern void SetTokenType(Fluxer.API.DiscordRestApiClient value, Fluxer.TokenType type);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_AuthToken")]
    private static extern void SetToken(Fluxer.API.DiscordRestApiClient value, string token);
}
