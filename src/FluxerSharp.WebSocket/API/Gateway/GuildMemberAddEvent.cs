using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class GuildMemberAddEvent : GuildMember
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
    }
}
