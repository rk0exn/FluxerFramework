using Newtonsoft.Json;

namespace FluxerFramework.API.Rest
{
    internal class GetGuildPruneCountResponse
    {
        [JsonProperty("pruned")]
        public int Pruned { get; set; }
    }
}
