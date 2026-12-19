using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class GuildStickerUpdateEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }

        [JsonProperty("stickers")]
        public Sticker[] Stickers { get; set; }
    }
}
