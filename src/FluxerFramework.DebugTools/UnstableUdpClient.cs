using FluxerFramework.Net.Udp;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FluxerFramework.Net.Providers.UnstableUdpSocket
{
    internal sealed class UnstableUdpSocket : IUdpSocket
    {
        private const double FailureRate = 0.10;
        private readonly IUdpSocket _inner = DefaultUdpSocketProvider.Instance();
        public event Func<byte[], int, int, Task> ReceivedDatagram
        {
            add => _inner.ReceivedDatagram += value;
            remove => _inner.ReceivedDatagram -= value;
        }
        public ushort Port => _inner.Port;
        public void SetCancelToken(CancellationToken cancelToken) => _inner.SetCancelToken(cancelToken);
        public void SetDestination(string ip, int port) => _inner.SetDestination(ip, port);
        public Task StartAsync() => _inner.StartAsync();
        public Task StopAsync() => _inner.StopAsync();
        public Task SendAsync(byte[] data, int index, int count)
            => Random.Shared.NextDouble() < FailureRate ? Task.CompletedTask : _inner.SendAsync(data, index, count);
        public void Dispose() => _inner.Dispose();
    }
}
