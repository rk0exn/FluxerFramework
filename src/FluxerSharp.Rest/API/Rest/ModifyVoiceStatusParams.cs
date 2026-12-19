using Newtonsoft.Json;

namespace Fluxer.API.Rest;

internal class ModifyVoiceStatusParams
{
    [JsonProperty("status")]
    public string Status { get; set; }
}
