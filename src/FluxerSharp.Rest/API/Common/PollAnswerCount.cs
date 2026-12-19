using Newtonsoft.Json;

namespace Fluxer.API;

internal class PollAnswerCount
{
    [JsonProperty("id")]
    public ulong Id { get; set; }

    [JsonProperty("count")]
    public uint Count { get; set; }

    [JsonProperty("me_voted")]
    public bool? MeVoted { get; set; }
}
