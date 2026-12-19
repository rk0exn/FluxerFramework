namespace FluxerFramework.Interop;

/// <summary>
/// Explicit target endpoint and provider mappings for detached client configurations.
/// These mappings do not reconnect or transfer an existing client session.
/// </summary>
public sealed class FluxerClientConfigMapping
{
    /// <summary>The target Fluxer instance, used instead of a Discord API endpoint.</summary>
    public string InstanceOrigin { get; init; } = "https://fluxer.app";

    /// <summary>
    /// The target Gateway override. A specified null selects Fluxer discovery.
    /// A Discord Gateway override requires this setting to be specified explicitly.
    /// </summary>
    public FluxerFramework.Optional<string?> GatewayHost { get; init; }

    /// <summary>Maps a custom REST provider without invoking the original factory.</summary>
    public Func<Discord.Net.Rest.RestClientProvider, FluxerFramework.Net.Rest.RestClientProvider>? RestClientProvider { get; init; }

    /// <summary>Maps a custom WebSocket provider without invoking the original factory.</summary>
    public Func<Discord.Net.WebSockets.WebSocketProvider, FluxerFramework.Net.WebSockets.WebSocketProvider>? WebSocketProvider { get; init; }

    /// <summary>Maps a custom UDP provider without invoking the original factory.</summary>
    public Func<Discord.Net.Udp.UdpSocketProvider, FluxerFramework.Net.Udp.UdpSocketProvider>? UdpSocketProvider { get; init; }
}
