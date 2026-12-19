using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class ThreadMemberListUpdate
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }

        [JsonProperty("thread_id")]
        public ulong ThreadId { get; set; }

        [JsonProperty("members")]
        public ThreadMember[] Members { get; set; }
    }
}
