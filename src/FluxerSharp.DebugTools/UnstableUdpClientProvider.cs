using Fluxer.Net.Udp;

namespace Fluxer.Net.Providers.UnstableUdpSocket
{
    public static class UnstableUdpSocketProvider
    {
        public static readonly UdpSocketProvider Instance = () => new UnstableUdpSocket();
    }
}
