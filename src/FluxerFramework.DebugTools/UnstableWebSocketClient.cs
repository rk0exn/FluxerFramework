using FluxerFramework.Net.WebSockets;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FluxerFramework.Net.Providers.UnstableWebSocket
{
    internal sealed class UnstableWebSocketClient : IWebSocketClient
    {
        private const double FailureRate = 0.10;
        private readonly IWebSocketClient _inner = DefaultWebSocketProvider.Instance();
        public event Func<byte[], int, int, Task> BinaryMessage
        {
            add => _inner.BinaryMessage += value;
            remove => _inner.BinaryMessage -= value;
        }
        public event Func<string, Task> TextMessage
        {
            add => _inner.TextMessage += value;
            remove => _inner.TextMessage -= value;
        }
        public event Func<Exception, Task> Closed
        {
            add => _inner.Closed += value;
            remove => _inner.Closed -= value;
        }
        public void SetHeader(string key, string value) => _inner.SetHeader(key, value);
        public void SetCancelToken(CancellationToken cancelToken) => _inner.SetCancelToken(cancelToken);
        public Task ConnectAsync(string host) => _inner.ConnectAsync(host);
        public Task DisconnectAsync(int closeCode = 1000) => _inner.DisconnectAsync(closeCode);
        public Task SendAsync(byte[] data, int index, int count, bool isText)
            => Random.Shared.NextDouble() < FailureRate ? Task.CompletedTask : _inner.SendAsync(data, index, count, isText);
        public void Dispose() => _inner.Dispose();
    }
}
