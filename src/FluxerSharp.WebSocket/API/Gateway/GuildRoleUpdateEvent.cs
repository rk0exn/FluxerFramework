using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class GuildRoleUpdateEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("role")]
        public Role Role { get; set; }
    }
}
