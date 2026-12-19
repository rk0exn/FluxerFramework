using Newtonsoft.Json;

namespace FluxerFramework.API.Rest;

internal class ModifyApplicationEmoteParams
{
    [JsonProperty("name")]
    public Optional<string> Name { get; set; }
}
