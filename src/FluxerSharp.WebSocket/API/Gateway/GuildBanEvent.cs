using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class GuildBanEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("user")]
        public User User { get; set; }
    }
}
