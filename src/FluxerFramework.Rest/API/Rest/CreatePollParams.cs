using Newtonsoft.Json;

namespace FluxerFramework.API.Rest;

internal class CreatePollParams
{
    [JsonProperty("question")]
    public PollMedia Question { get; set; }

    [JsonProperty("answers")]
    public PollAnswer[] Answers { get; set; }

    [JsonProperty("duration")]
    public uint Duration { get; set; }

    [JsonProperty("allow_multiselect")]
    public bool AllowMultiselect { get; set; }

    [JsonProperty("anonymous_voting")]
    public Optional<bool> AnonymousVoting { get; set; }

    [JsonProperty("results_visibility")]
    public Optional<PollResultsVisibility> ResultsVisibility { get; set; }

    [JsonProperty("layout_type")]
    public Optional<PollLayout> LayoutType { get; set; }
}
