using D = Discord;
using DS = Discord.WebSocket;
using F = FluxerFramework;
using FS = FluxerFramework.WebSocket;
using System.Runtime.CompilerServices;

namespace FluxerFramework.Interop;

/// <summary>
/// Selects a real Fluxer client for a specific original client. This binds counterparts;
/// it never copies authentication tokens, active sessions, event subscriptions or caches.
/// </summary>
public sealed class FluxerClientBinding
{
    public D.IDiscordClient Original { get; }
    public F.IDiscordClient Target { get; }
    public IFluxerIdMapping Ids { get; }

    public FluxerClientBinding(D.IDiscordClient original, F.IDiscordClient target, IFluxerIdMapping ids)
    {
        Original = original ?? throw new ArgumentNullException(nameof(original));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Ids = ids ?? throw new ArgumentNullException(nameof(ids));
    }

    internal async Task<T> ResolveAsync<T>(D.IDiscordClient source, F.RequestOptions? options) where T : class, F.IDiscordClient
    {
        ArgumentNullException.ThrowIfNull(source);
        F.IDiscordClient candidate;
        if (ReferenceEquals(source, Original)) candidate = Target;
        else if (Original is DS.BaseSocketClient originalSocket && ReferenceEquals(source, originalSocket.Rest) && Target is FS.BaseSocketClient targetSocket)
            candidate = targetSocket.Rest;
        else throw new FluxerMappingException("The source client is not the client or REST facade selected by this binding.");
        if (candidate is not T result)
            throw new FluxerMappingException($"The selected target does not preserve client kind {typeof(T).FullName}.");
        if (candidate is F.Rest.BaseDiscordClient client)
            ObjectDisposedException.ThrowIf(ClientDisposed(client) || ApiDisposed(client.ApiClient), client);
        var token = options?.CancelToken ?? CancellationToken.None;
        token.ThrowIfCancellationRequested();
        if (Original.CurrentUser is { } user)
        {
            var expected = await Ids.MapUserAsync(user.Id, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            if (expected is null or 0 || Target.CurrentUser is null || Target.CurrentUser.Id != expected.Value)
                throw new FluxerMappingException("The target client is not authenticated as the explicitly mapped account.");
        }
        return result;
    }
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_isDisposed")]
    private static extern ref bool ClientDisposed(F.Rest.BaseDiscordClient value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_isDisposed")]
    private static extern ref bool ApiDisposed(F.API.DiscordRestApiClient value);
}

/// <summary>Resolves explicit client counterparts, preserving their concrete standard client kind.</summary>
public static class FluxerClientBindingConversionExtensions
{
    public static async Task<F.IDiscordClient> ToFluxer(this D.IDiscordClient value, FluxerClientBinding binding, F.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(binding);
        ArgumentNullException.ThrowIfNull(value);
        if (value is DS.DiscordShardedClient) return await ((DS.DiscordShardedClient)value).ToFluxer(binding, options).ConfigureAwait(false);
        if (value is DS.DiscordSocketClient) return await ((DS.DiscordSocketClient)value).ToFluxer(binding, options).ConfigureAwait(false);
        if (value is DS.DiscordSocketRestClient) return await ((DS.DiscordSocketRestClient)value).ToFluxer(binding, options).ConfigureAwait(false);
        if (value is D.Rest.DiscordRestClient) return await ((D.Rest.DiscordRestClient)value).ToFluxer(binding, options).ConfigureAwait(false);
        return await binding.ResolveAsync<F.IDiscordClient>(value, options).ConfigureAwait(false);
    }
    public static Task<FS.DiscordSocketClient> ToFluxer(this DS.DiscordSocketClient value, FluxerClientBinding binding, F.RequestOptions? options = null)
        => Require(binding).ResolveAsync<FS.DiscordSocketClient>(value, options);
    public static Task<FS.DiscordShardedClient> ToFluxer(this DS.DiscordShardedClient value, FluxerClientBinding binding, F.RequestOptions? options = null)
        => Require(binding).ResolveAsync<FS.DiscordShardedClient>(value, options);
    public static Task<FS.DiscordSocketRestClient> ToFluxer(this DS.DiscordSocketRestClient value, FluxerClientBinding binding, F.RequestOptions? options = null)
        => Require(binding).ResolveAsync<FS.DiscordSocketRestClient>(value, options);
    public static Task<F.Rest.DiscordRestClient> ToFluxer(this D.Rest.DiscordRestClient value, FluxerClientBinding binding, F.RequestOptions? options = null)
        => Require(binding).ResolveAsync<F.Rest.DiscordRestClient>(value, options);
    public static async Task<F.Rest.BaseDiscordClient> ToFluxer(this D.Rest.BaseDiscordClient value, FluxerClientBinding binding, F.RequestOptions? options = null)
        => await ((D.IDiscordClient)value).ToFluxer(binding, options).ConfigureAwait(false) as F.Rest.BaseDiscordClient
            ?? throw new FluxerMappingException("The selected target is not a standard REST-based client.");
    public static async Task<FS.BaseSocketClient> ToFluxer(this DS.BaseSocketClient value, FluxerClientBinding binding, F.RequestOptions? options = null)
        => await ((D.IDiscordClient)value).ToFluxer(binding, options).ConfigureAwait(false) as FS.BaseSocketClient
            ?? throw new FluxerMappingException("The selected target is not a standard socket client.");
    public static async Task<F.Rest.IRestClientProvider> ToFluxer(this D.Rest.IRestClientProvider value, FluxerClientBinding binding, F.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        var rest = await value.RestClient.ToFluxer(binding, options).ConfigureAwait(false);
        return rest;
    }
    private static FluxerClientBinding Require(FluxerClientBinding binding)
        => binding ?? throw new ArgumentNullException(nameof(binding));
}
