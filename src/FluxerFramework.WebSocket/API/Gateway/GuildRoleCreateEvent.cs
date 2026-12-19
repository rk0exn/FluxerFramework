using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class GuildRoleCreateEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("role")]
        public Role Role { get; set; }
    }
}
