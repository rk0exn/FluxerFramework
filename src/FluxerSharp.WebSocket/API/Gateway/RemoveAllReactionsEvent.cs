using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class RemoveAllReactionsEvent
    {
        [JsonProperty("channel_id")]
        public ulong ChannelId { get; set; }
        [JsonProperty("message_id")]
        public ulong MessageId { get; set; }
        [JsonProperty("guild_id")]
        public Optional<ulong> GuildId { get; set; }
    }
}
