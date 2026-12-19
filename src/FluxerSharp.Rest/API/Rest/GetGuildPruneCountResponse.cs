using Newtonsoft.Json;

namespace Fluxer.API.Rest
{
    internal class GetGuildPruneCountResponse
    {
        [JsonProperty("pruned")]
        public int Pruned { get; set; }
    }
}
