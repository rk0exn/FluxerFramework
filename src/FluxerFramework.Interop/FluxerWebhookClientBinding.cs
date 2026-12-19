using System.Runtime.CompilerServices;

namespace FluxerFramework.Interop;

/// <summary>Rebinds a webhook client to a separately authenticated Fluxer webhook; tokens are never copied.</summary>
public sealed class FluxerWebhookClientBinding
{
    public Discord.Webhook.DiscordWebhookClient Original { get; }
    public FluxerFramework.Webhook.DiscordWebhookClient Target { get; }
    public IFluxerEntityIdentityMapping Identities { get; }

    public FluxerWebhookClientBinding(Discord.Webhook.DiscordWebhookClient original,
        FluxerFramework.Webhook.DiscordWebhookClient target, IFluxerEntityIdentityMapping identities)
    {
        Original = original ?? throw new ArgumentNullException(nameof(original));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }
}

public static class FluxerWebhookClientBindingConversionExtensions
{
    public static async Task<FluxerFramework.Webhook.DiscordWebhookClient> ToFluxer(this Discord.Webhook.DiscordWebhookClient value,
        FluxerWebhookClientBinding binding, FluxerFramework.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(binding);
        if (!ReferenceEquals(value, binding.Original)) throw new FluxerMappingException("The original webhook client differs from its binding.");
        ObjectDisposedException.ThrowIf(TargetDisposed(binding.Target.ApiClient), binding.Target);
        var token = options?.CancelToken ?? CancellationToken.None;
        token.ThrowIfCancellationRequested();
        var sourceId = SourceId(value);
        if (sourceId == 0) throw new FluxerMappingException("The original webhook client has no initialized webhook identity.");
        var id = await binding.Identities.MapEntityAsync(new(FluxerEntityKind.Webhook, sourceId), token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        if (id is null or 0 || TargetId(binding.Target) != id.Value)
            throw new FluxerMappingException("The target webhook client does not match the explicitly mapped webhook identity.");
        if (binding.Target.ApiClient.LoginState != FluxerFramework.LoginState.LoggedIn ||
            binding.Target.ApiClient.AuthTokenType != FluxerFramework.TokenType.Webhook || string.IsNullOrEmpty(binding.Target.ApiClient.AuthToken))
            throw new FluxerMappingException("The target webhook client has no initialized webhook authentication.");
        return binding.Target;
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_webhookId")]
    private static extern ref ulong SourceId(Discord.Webhook.DiscordWebhookClient value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_webhookId")]
    private static extern ref ulong TargetId(FluxerFramework.Webhook.DiscordWebhookClient value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_isDisposed")]
    private static extern ref bool TargetDisposed(FluxerFramework.API.DiscordRestApiClient value);
}
