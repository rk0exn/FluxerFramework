#pragma warning disable CS1591
using Newtonsoft.Json;

namespace FluxerFramework.API.Rpc
{
    internal class AuthorizeResponse
    {
        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
