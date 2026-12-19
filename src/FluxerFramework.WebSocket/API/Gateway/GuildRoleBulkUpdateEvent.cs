using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class GuildRoleBulkUpdateEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("roles")]
        public Role[] Roles { get; set; }
    }
}
