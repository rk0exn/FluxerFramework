namespace Fluxer.Interop;

/// <summary>Copies client configuration values while selecting Fluxer transports explicitly.</summary>
public static class FluxerClientConfigConversionExtensions
{
    /// <summary>
    /// Copies public settings to a detached Fluxer REST configuration. Built-in providers
    /// use the corresponding Fluxer provider; custom providers require an explicit mapper.
    /// </summary>
    public static Fluxer.Rest.DiscordRestConfig ToFluxer(this Discord.Rest.DiscordRestConfig value, FluxerClientConfigMapping? mapping = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value is Discord.WebSocket.DiscordSocketConfig socket)
            return socket.ToFluxer(mapping);
        ConversionGuard.Exact(value);
        var result = new Fluxer.Rest.DiscordRestConfig();
        CopyRest(value, result, mapping);
        return result;
    }

    /// <summary>
    /// Copies public settings to a detached Fluxer socket configuration. A non-null source
    /// Gateway override requires an explicit target override, including an explicit null to use discovery.
    /// Intents and legacy voice settings retain their values without adding server capabilities.
    /// </summary>
    public static Fluxer.WebSocket.DiscordSocketConfig ToFluxer(this Discord.WebSocket.DiscordSocketConfig value, FluxerClientConfigMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        if (value.GatewayHost is not null && !(mapping?.GatewayHost.IsSpecified ?? false))
            throw new NotSupportedException("A Discord Gateway override cannot select a Fluxer endpoint. Specify the target GatewayHost, or an explicit null to use instance discovery.");

        var result = new Fluxer.WebSocket.DiscordSocketConfig
        {
            GatewayHost = mapping?.GatewayHost.IsSpecified == true ? mapping.GatewayHost.Value! : null!,
            ConnectionTimeout = value.ConnectionTimeout,
            ShardId = value.ShardId,
            TotalShards = value.TotalShards,
            AlwaysDownloadDefaultStickers = value.AlwaysDownloadDefaultStickers,
            AlwaysResolveStickers = value.AlwaysResolveStickers,
            MessageCacheSize = value.MessageCacheSize,
            AuditLogCacheSize = value.AuditLogCacheSize,
            LargeThreshold = value.LargeThreshold,
            AlwaysDownloadUsers = value.AlwaysDownloadUsers,
            HandlerTimeout = value.HandlerTimeout,
            IdentifyMaxConcurrency = value.IdentifyMaxConcurrency,
            MaxWaitBetweenGuildAvailablesBeforeReady = value.MaxWaitBetweenGuildAvailablesBeforeReady,
            IncludeRawPayloadOnGatewayErrors = value.IncludeRawPayloadOnGatewayErrors,
            GatewayIntents = value.GatewayIntents.ToFluxer(),
            LogGatewayIntentWarnings = value.LogGatewayIntentWarnings,
            SuppressUnknownDispatchWarnings = value.SuppressUnknownDispatchWarnings,
            EnableVoiceDaveEncryption = value.EnableVoiceDaveEncryption,
            WebSocketProvider = ConvertProvider(value.WebSocketProvider, Discord.Net.WebSockets.DefaultWebSocketProvider.Instance,
                Fluxer.Net.WebSockets.DefaultWebSocketProvider.Instance, mapping?.WebSocketProvider, "WebSocket")!,
            UdpSocketProvider = ConvertProvider(value.UdpSocketProvider, Discord.Net.Udp.DefaultUdpSocketProvider.Instance,
                Fluxer.Net.Udp.DefaultUdpSocketProvider.Instance, mapping?.UdpSocketProvider, "UDP")!
        };
        CopyRest(value, result, mapping);
        return result;
    }

    private static void CopyRest(Discord.Rest.DiscordRestConfig source, Fluxer.Rest.DiscordRestConfig target, FluxerClientConfigMapping? mapping)
    {
        FluxerTransportValueConversionExtensions.CopyConfig(source, target);
        target.InstanceOrigin = mapping?.InstanceOrigin ?? "https://fluxer.app";
        target.APIOnRestInteractionCreation = source.APIOnRestInteractionCreation;
        target.RestClientProvider = ConvertProvider(source.RestClientProvider, Discord.Net.Rest.DefaultRestClientProvider.Instance,
            Fluxer.Net.Rest.DefaultRestClientProvider.Instance, mapping?.RestClientProvider, "REST")!;
    }

    private static TTarget? ConvertProvider<TSource, TTarget>(TSource? source, TSource builtInSource,
        TTarget builtInTarget, Func<TSource, TTarget>? mapper, string name)
        where TSource : Delegate where TTarget : Delegate
    {
        if (source is null) return null;
        if (mapper is not null)
            return mapper(source) ?? throw new InvalidOperationException($"The {name} provider mapper returned null for a non-null source provider.");
        // Delegate equality compares the known invocation list without inspecting Method metadata.
        if (source.Equals(builtInSource)) return builtInTarget;
        throw new NotSupportedException($"A custom {name} provider requires an explicit Fluxer provider mapper.");
    }
}
