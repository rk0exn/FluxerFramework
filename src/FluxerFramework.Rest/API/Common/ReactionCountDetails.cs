using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class ReactionCountDetails
{
    [JsonProperty("normal")]
    public int NormalCount { get; set;}

    [JsonProperty("burst")]
    public int BurstCount { get; set;}
}
