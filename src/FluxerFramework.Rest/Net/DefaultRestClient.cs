using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FluxerFramework.Net.Rest
{
    internal sealed class DefaultRestClient : IRestClient, IDisposable
    {
        private const string AuditReasonHeader = "X-Audit-Log-Reason";

        private readonly HttpClient _client;
        private readonly string _baseUrl;
        private CancellationToken _cancelToken;
        private volatile bool _isDisposed;
        private readonly object _disposeGate = new object();
        private readonly bool _ownsClient = true;
        private readonly Action _disposeOwner;

        internal DefaultRestClient(HttpClient client, string baseUrl, CancellationToken cancelToken, Action disposeOwner)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _baseUrl = baseUrl;
            _cancelToken = cancelToken;
            _ownsClient = false;
            _disposeOwner = disposeOwner;
        }

        public DefaultRestClient(string baseUrl, bool useProxy = false, IWebProxy webProxy = null)
        {
            _baseUrl = baseUrl;

#pragma warning disable IDISP014
            _client = new HttpClient(new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                UseCookies = false,
                UseProxy = useProxy,
                Proxy = webProxy,
                RequestHeaderEncodingSelector = (name, _) => name.Equals(AuditReasonHeader, StringComparison.OrdinalIgnoreCase) ? Encoding.UTF8 : null,
            });
#pragma warning restore IDISP014
            SetHeader("accept-encoding", "gzip, deflate");

            _cancelToken = CancellationToken.None;
        }
        private void Dispose(bool disposing)
        {
            lock (_disposeGate)
            {
                if (_isDisposed) return;
                _isDisposed = true;
                if (disposing)
                {
                    if (_ownsClient) _client.Dispose();
                    _disposeOwner?.Invoke();
                }
            }
        }
        public void Dispose()
        {
            Dispose(true);
        }

        public void SetHeader(string key, string value)
        {
            ObjectDisposedException.ThrowIf(_isDisposed, this);
            _client.DefaultRequestHeaders.Remove(key);
            if (value != null)
                _client.DefaultRequestHeaders.Add(key, value);
        }
        public void SetCancelToken(CancellationToken cancelToken)
        {
            ObjectDisposedException.ThrowIf(_isDisposed, this);
            _cancelToken = cancelToken;
        }

        public async Task<RestResponse> SendAsync(string method, string endpoint, CancellationToken cancelToken, bool headerOnly, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
        {
            string uri = Path.Combine(_baseUrl, endpoint);
            using (var restRequest = new HttpRequestMessage(GetMethod(method), uri))
            {
                SetAuditReason(restRequest, reason);
                if (requestHeaders != null)
                    foreach (var header in requestHeaders)
                        restRequest.Headers.Add(header.Key, header.Value);
                return await SendInternalAsync(restRequest, cancelToken, headerOnly).ConfigureAwait(false);
            }
        }
        public async Task<RestResponse> SendAsync(string method, string endpoint, string json, CancellationToken cancelToken, bool headerOnly, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
        {
            string uri = Path.Combine(_baseUrl, endpoint);
            using (var restRequest = new HttpRequestMessage(GetMethod(method), uri))
            {
                SetAuditReason(restRequest, reason);
                if (requestHeaders != null)
                    foreach (var header in requestHeaders)
                        restRequest.Headers.Add(header.Key, header.Value);
                restRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");
                return await SendInternalAsync(restRequest, cancelToken, headerOnly).ConfigureAwait(false);
            }
        }

        /// <exception cref="InvalidOperationException">Unsupported param type.</exception>
        public async Task<RestResponse> SendAsync(string method, string endpoint, IReadOnlyDictionary<string, object> multipartParams, CancellationToken cancelToken, bool headerOnly, string reason = null,
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> requestHeaders = null)
        {
            string uri = Path.Combine(_baseUrl, endpoint);

            using var restRequest = new HttpRequestMessage(GetMethod(method), uri);

            SetAuditReason(restRequest, reason);
            if (requestHeaders != null)
                foreach (var header in requestHeaders)
                    restRequest.Headers.Add(header.Key, header.Value);
            var content = new MultipartFormDataContent("Upload----" + Guid.NewGuid().ToString("N"));
            restRequest.Content = content;

            static HttpContent GetStreamContent(Stream stream)
            {
                if (stream.CanSeek)
                {
                    // Reset back to the beginning; it may have been used elsewhere or in a previous request.
                    stream.Position = 0;
                }

#pragma warning disable IDISP004
                return new BorrowedStreamContent(stream);
#pragma warning restore IDISP004
            }

            foreach (var p in multipartParams ?? ImmutableDictionary<string, object>.Empty)
            {
                switch (p.Value)
                {
#pragma warning disable IDISP004
                    case string stringValue:
                        { content.Add(new StringContent(stringValue, Encoding.UTF8, "text/plain"), p.Key); continue; }
                    case byte[] byteArrayValue:
                        { content.Add(new ByteArrayContent(byteArrayValue), p.Key); continue; }
                    case Stream streamValue:
                        { content.Add(GetStreamContent(streamValue), p.Key); continue; }
                    case MultipartFile fileValue:
                        {
                            var streamContent = GetStreamContent(fileValue.Stream);

                            if (fileValue.ContentType != null)
                                streamContent.Headers.ContentType = new MediaTypeHeaderValue(fileValue.ContentType);

                            content.Add(streamContent, p.Key, fileValue.Filename);
#pragma warning restore IDISP004

                            continue;
                        }
                    default:
                        throw new InvalidOperationException($"Unsupported param type \"{p.Value?.GetType().Name ?? "null"}\".");
                }
            }

            return await SendInternalAsync(restRequest, cancelToken, headerOnly).ConfigureAwait(false);
        }

        // Disposing a request must release its multipart containers while preserving
        // the caller's stream for another upload or a rate-limit retry.
        private sealed class BorrowedStreamContent(Stream stream) : HttpContent
        {
            private readonly long _start = stream.CanSeek ? stream.Position : 0;

            protected override Task SerializeToStreamAsync(Stream destination, TransportContext context)
                => SerializeToStreamAsync(destination, context, CancellationToken.None);

            protected override Task SerializeToStreamAsync(Stream destination, TransportContext context, CancellationToken cancellationToken)
            {
                if (stream.CanSeek)
                    stream.Position = _start;
                return stream.CopyToAsync(destination, cancellationToken);
            }

            protected override bool TryComputeLength(out long length)
            {
                length = stream.CanSeek ? stream.Length - _start : 0;
                return stream.CanSeek;
            }
        }

        private async Task<RestResponse> SendInternalAsync(HttpRequestMessage request, CancellationToken cancelToken, bool headerOnly)
        {
            ObjectDisposedException.ThrowIf(_isDisposed, this);
            using (var cancelTokenSource = CancellationTokenSource.CreateLinkedTokenSource(_cancelToken, cancelToken))
            {
                cancelToken = cancelTokenSource.Token;
                HttpResponseMessage response = await _client.SendAsync(request, cancelToken).ConfigureAwait(false);
                try
                {
                    var headers = response.Headers.ToDictionary(x => x.Key, x => x.Value.FirstOrDefault(), StringComparer.OrdinalIgnoreCase);
                    if (headerOnly && response.IsSuccessStatusCode)
                    {
                        var statusCode = response.StatusCode;
                        response.Dispose();
                        return new RestResponse(statusCode, headers, null);
                    }

                    var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    // The queue owns the returned stream. Keep the HTTP response alive for
                    // that lifetime and dispose it when the consumer disposes the stream.
                    return new RestResponse(response.StatusCode, headers, new ResponseStream(stream, response));
                }
                catch
                {
                    response.Dispose();
                    throw;
                }
            }
        }

        private static void SetAuditReason(HttpRequestMessage request, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                return;

            // HTTP header values cannot contain CR, LF or other control characters.
            if (reason.Any(char.IsControl))
                reason = string.Concat(reason.Where(character => !char.IsControl(character)));

            reason = reason.Trim();
            if (reason.Length != 0)
                request.Headers.TryAddWithoutValidation(AuditReasonHeader, reason);
        }

        private sealed class ResponseStream : Stream
        {
            private readonly Stream _stream;
            private HttpResponseMessage _response;

            public ResponseStream(Stream stream, HttpResponseMessage response)
            {
                _stream = stream;
                _response = response;
            }

            public override bool CanRead => _stream.CanRead;
            public override bool CanSeek => _stream.CanSeek;
            public override bool CanWrite => _stream.CanWrite;
            public override long Length => _stream.Length;
            public override long Position { get => _stream.Position; set => _stream.Position = value; }
            public override void Flush() => _stream.Flush();
            public override Task FlushAsync(CancellationToken cancellationToken) => _stream.FlushAsync(cancellationToken);
            public override int Read(byte[] buffer, int offset, int count) => _stream.Read(buffer, offset, count);
            public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
                => _stream.ReadAsync(buffer, offset, count, cancellationToken);
            public override long Seek(long offset, SeekOrigin origin) => _stream.Seek(offset, origin);
            public override void SetLength(long value) => _stream.SetLength(value);
            public override void Write(byte[] buffer, int offset, int count) => _stream.Write(buffer, offset, count);
            public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
                => _stream.WriteAsync(buffer, offset, count, cancellationToken);

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    Interlocked.Exchange(ref _response, null)?.Dispose();
                base.Dispose(disposing);
            }
        }

        private static readonly HttpMethod Patch = new HttpMethod("PATCH");
        private HttpMethod GetMethod(string method)
        {
            return method switch
            {
                "DELETE" => HttpMethod.Delete,
                "GET" => HttpMethod.Get,
                "PATCH" => Patch,
                "POST" => HttpMethod.Post,
                "PUT" => HttpMethod.Put,
                _ => throw new ArgumentOutOfRangeException(nameof(method), $"Unknown HttpMethod: {method}"),
            };
        }
    }
}
