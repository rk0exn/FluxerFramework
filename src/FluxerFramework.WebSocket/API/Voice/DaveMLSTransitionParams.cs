using Newtonsoft.Json;

namespace FluxerFramework.API.Voice;

internal class DaveMLSTransitionParams
{
    [JsonProperty("transition_id")]
    public ushort TransitionId { get; set; }
}
