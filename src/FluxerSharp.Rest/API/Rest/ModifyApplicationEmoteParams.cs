using Newtonsoft.Json;

namespace Fluxer.API.Rest;

internal class ModifyApplicationEmoteParams
{
    [JsonProperty("name")]
    public Optional<string> Name { get; set; }
}
