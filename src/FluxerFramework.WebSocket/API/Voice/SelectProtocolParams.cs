using Newtonsoft.Json;

namespace FluxerFramework.API.Voice
{
    internal class SelectProtocolParams
    {
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
        [JsonProperty("data")]
        public UdpProtocolInfo Data { get; set; }
    }
}
