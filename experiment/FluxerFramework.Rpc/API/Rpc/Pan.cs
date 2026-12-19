using Newtonsoft.Json;

namespace FluxerFramework.API.Rpc
{
    internal class Pan
    {
        [JsonProperty("left")]
        public float Left { get; set; }
        [JsonProperty("right")]
        public float Right { get; set; }
    }
}
