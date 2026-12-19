using FluxerFramework.Net.WebSockets;

namespace FluxerFramework.Net.Providers.UnstableWebSocket
{
    public static class UnstableWebSocketProvider
    {
        public static readonly WebSocketProvider Instance = () => new UnstableWebSocketClient();
    }
}
