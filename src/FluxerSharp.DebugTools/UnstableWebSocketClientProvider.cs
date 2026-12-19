using Fluxer.Net.WebSockets;

namespace Fluxer.Net.Providers.UnstableWebSocket
{
    public static class UnstableWebSocketProvider
    {
        public static readonly WebSocketProvider Instance = () => new UnstableWebSocketClient();
    }
}
