using FluxerFramework.Net.Rest;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FluxerFramework.Net.Queue
{
    public class MultipartRestRequest : RestRequest
    {
        public IReadOnlyDictionary<string, object> MultipartParams { get; }

        public MultipartRestRequest(IRestClient client, string method, string endpoint, IReadOnlyDictionary<string, object> multipartParams, RequestOptions options)
            : base(client, method, endpoint, options)
        {
            MultipartParams = multipartParams;
        }

        public override Task<RestResponse> SendAsync()
            => Client.SendAsync(Method, Endpoint, MultipartParams, Options.CancelToken, Options.HeaderOnly, Options.AuditLogReason, Options.RequestHeaders);
    }
}
