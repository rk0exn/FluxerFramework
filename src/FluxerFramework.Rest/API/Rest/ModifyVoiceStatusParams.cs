using Newtonsoft.Json;

namespace FluxerFramework.API.Rest;

internal class ModifyVoiceStatusParams
{
    [JsonProperty("status")]
    public string Status { get; set; }
}
