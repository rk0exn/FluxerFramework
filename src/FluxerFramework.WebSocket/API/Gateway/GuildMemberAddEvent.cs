using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class GuildMemberAddEvent : GuildMember
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
    }
}
