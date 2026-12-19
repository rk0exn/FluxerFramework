using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class ChannelBulkUpdateEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("channels")]
        public Channel[] Channels { get; set; }
    }
}
