using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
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
