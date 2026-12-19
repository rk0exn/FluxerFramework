using Newtonsoft.Json;

namespace Fluxer.API.Voice;

internal class DaveMLSTransitionParams
{
    [JsonProperty("transition_id")]
    public ushort TransitionId { get; set; }
}
