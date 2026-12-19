using Newtonsoft.Json;

namespace Fluxer.API.Voice
{
    internal class SelectProtocolParams
    {
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
        [JsonProperty("data")]
        public UdpProtocolInfo Data { get; set; }
    }
}
