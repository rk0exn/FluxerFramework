using Newtonsoft.Json;

namespace FluxerFramework.API
{
    internal class GameParty
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("size")]
        public long[] Size { get; set; }
    }
}
