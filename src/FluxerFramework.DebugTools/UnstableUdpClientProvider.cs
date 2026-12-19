using FluxerFramework.Net.Udp;

namespace FluxerFramework.Net.Providers.UnstableUdpSocket
{
    public static class UnstableUdpSocketProvider
    {
        public static readonly UdpSocketProvider Instance = () => new UnstableUdpSocket();
    }
}
