using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class GuildMemberRemoveEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("user")]
        public User User { get; set; }
    }
}
