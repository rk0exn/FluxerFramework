using Newtonsoft.Json;

namespace FluxerFramework.API.Rest
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class ModifyTextChannelParams : ModifyGuildChannelParams
    {
        [JsonProperty("topic")]
        public Optional<string> Topic { get; set; }

        [JsonProperty("nsfw")]
        public Optional<bool> IsNsfw { get; set; }
        [JsonProperty("moderators_see_anonymous_votes")]
        public Optional<bool> ModeratorsSeeAnonymousVotes { get; set; }

        [JsonProperty("rate_limit_per_user")]
        public Optional<int> SlowModeInterval { get; set; }

        [JsonProperty("default_thread_rate_limit_per_user")]
        public Optional<int> DefaultSlowModeInterval { get; set; }

        [JsonProperty("type")]
        public Optional<ChannelType> Type { get; set; }
    }
}
