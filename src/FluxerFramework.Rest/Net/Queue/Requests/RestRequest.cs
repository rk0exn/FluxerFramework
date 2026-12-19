using FluxerFramework.Net.Rest;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Threading.Tasks;

namespace FluxerFramework.Net.Queue
{
    public class RestRequest : IRequest
    {
        public IRestClient Client { get; }
        public string Method { get; }
        public string Endpoint { get; }
        internal string SafeEndpoint => RedactWebhookToken(Endpoint);

        internal static string RedactWebhookToken(string endpoint)
        {
            if (endpoint == null) return null;
            var parts = endpoint.Split('/');
            for (int i = 0; i + 2 < parts.Length; i++)
                if (parts[i] == "webhooks" && ulong.TryParse(parts[i + 1], out _))
                {
                    parts[i + 2] = "[REDACTED]";
                    break;
                }
            return string.Join("/", parts);
        }
        public DateTimeOffset? TimeoutAt { get; }
        public TaskCompletionSource<Stream> Promise { get; }
        public RequestOptions Options { get; }

        public RestRequest(IRestClient client, string method, string endpoint, RequestOptions options)
        {
            Preconditions.NotNull(options, nameof(options));

            Client = client;
            Method = method;
            Endpoint = endpoint;
            Options = options;
            TimeoutAt = options.Timeout.HasValue ? DateTimeOffset.UtcNow.AddMilliseconds(options.Timeout.Value) : (DateTimeOffset?)null;
            Promise = new TaskCompletionSource<Stream>();
        }

        public virtual Task<RestResponse> SendAsync()
            => Client.SendAsync(Method, Endpoint, Options.CancelToken, Options.HeaderOnly, Options.AuditLogReason, Options.RequestHeaders);
    }
}
