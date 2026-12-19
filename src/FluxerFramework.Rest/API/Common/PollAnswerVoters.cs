using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class PollAnswerVoters
{
    [JsonProperty("users")]
    public User[] Users { get; set; }
}
