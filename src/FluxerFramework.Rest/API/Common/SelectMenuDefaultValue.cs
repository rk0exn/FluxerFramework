using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class SelectMenuDefaultValue
{
    [JsonProperty("id")]
    public ulong Id { get; set; }

    [JsonProperty("type")]
    public SelectDefaultValueType Type { get; set; }
}
