using Newtonsoft.Json;

namespace Fluxer.API.Rest
{
    internal class GetGatewayResponse
    {
        [JsonProperty("url")]
        public string Url { get; set; }
    }
}
