using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class GuildEmojiUpdateEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("emojis")]
        public Emoji[] Emojis { get; set; }
    }
}
