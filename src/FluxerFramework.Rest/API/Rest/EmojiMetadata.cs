using Newtonsoft.Json;

namespace FluxerFramework.API.Rest;

internal sealed class EmojiMetadata : Emoji
{
    [JsonProperty("guild_id")]
    public ulong GuildId { get; set; }
}
