using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class PollAnswer
{
    [JsonProperty("answer_id", DefaultValueHandling = DefaultValueHandling.Ignore)]
    public uint AnswerId { get; set; }

    [JsonProperty("poll_media")]
    public PollMedia PollMedia { get; set; }
}
