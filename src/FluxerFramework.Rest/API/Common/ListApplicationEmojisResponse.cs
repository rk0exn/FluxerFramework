using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class ListApplicationEmojisResponse
{
    [JsonProperty("items")]
    public Emoji[] Items { get; set; }
}
