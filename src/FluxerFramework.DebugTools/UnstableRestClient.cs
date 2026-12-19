using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FluxerFramework.Net.Rest
{
    // Wrap the supported provider so request headers, multipart ownership and
    // cancellation follow the same behavior as the normal transport.
    internal sealed class UnstableRestClient : IRestClient
    {
        private const double FailureRate = 0.10;
        private readonly IRestClient _inner;

        public UnstableRestClient(string baseUrl) => _inner = DefaultRestClientProvider.Instance(baseUrl);
        public void SetHeader(string key, string value) => _inner.SetHeader(key, value);
        public void SetCancelToken(CancellationToken token) => _inner.SetCancelToken(token);
        public void Dispose() => _inner.Dispose();

        public Task<RestResponse> SendAsync(string method, string endpoint, CancellationToken cancelToken,
            bool headerOnly = false, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
            => ShouldFail() ? Failure() : _inner.SendAsync(method, endpoint, cancelToken, headerOnly, reason, requestHeaders);

        public Task<RestResponse> SendAsync(string method, string endpoint, string json, CancellationToken cancelToken,
            bool headerOnly = false, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
            => ShouldFail() ? Failure() : _inner.SendAsync(method, endpoint, json, cancelToken, headerOnly, reason, requestHeaders);

        public Task<RestResponse> SendAsync(string method, string endpoint, IReadOnlyDictionary<string, object> multipartParams,
            CancellationToken cancelToken, bool headerOnly = false, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
            => ShouldFail() ? Failure() : _inner.SendAsync(method, endpoint, multipartParams, cancelToken, headerOnly, reason, requestHeaders);

        private static bool ShouldFail() => Random.Shared.NextDouble() < FailureRate;
        private static Task<RestResponse> Failure() => Task.FromException<RestResponse>(new TimeoutException("Simulated transport timeout."));
    }
}
