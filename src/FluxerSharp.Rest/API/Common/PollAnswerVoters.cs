using Newtonsoft.Json;

namespace Fluxer.API;

internal class PollAnswerVoters
{
    [JsonProperty("users")]
    public User[] Users { get; set; }
}
