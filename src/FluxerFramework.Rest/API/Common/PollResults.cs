using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class PollResults
{
    [JsonProperty("is_finalized")]
    public bool IsFinalized { get; set; }

    [JsonProperty("total_votes")]
    public ulong? TotalVotes { get; set; }

    [JsonProperty("me_answer_ids")]
    public ulong[] MyAnswerIds { get; set; }

    [JsonProperty("answer_counts")]
    public PollAnswerCount[] AnswerCounts { get; set; }
}
