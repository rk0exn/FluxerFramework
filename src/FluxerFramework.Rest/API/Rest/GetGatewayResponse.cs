using Newtonsoft.Json;

namespace FluxerFramework.API.Rest
{
    internal class GetGatewayResponse
    {
        [JsonProperty("url")]
        public string Url { get; set; }
    }
}
