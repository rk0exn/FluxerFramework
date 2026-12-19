using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class GuildRoleDeleteEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("role_id")]
        public ulong RoleId { get; set; }
    }
}
