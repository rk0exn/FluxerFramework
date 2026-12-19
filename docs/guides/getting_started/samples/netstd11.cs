using FluxerFramework.Providers.WS4Net;
using FluxerFramework.Providers.UDPClient;
using FluxerFramework.WebSocket;
// ...
var client = new DiscordSocketClient(new DiscordSocketConfig 
{
	WebSocketProvider = WS4NetProvider.Instance,
	UdpSocketProvider = UDPClientProvider.Instance,
});