using Newtonsoft.Json;

namespace Fluxer.API.Rest;

internal sealed class EmojiMetadata : Emoji
{
    [JsonProperty("guild_id")]
    public ulong GuildId { get; set; }
}
