using Fluxer.Providers.WS4Net;
using Fluxer.Providers.UDPClient;
using Fluxer.WebSocket;
// ...
var client = new DiscordSocketClient(new DiscordSocketConfig 
{
	WebSocketProvider = WS4NetProvider.Instance,
	UdpSocketProvider = UDPClientProvider.Instance,
});