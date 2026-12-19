using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class RecipientEvent
    {
        [JsonProperty("user")]
        public User User { get; set; }
        [JsonProperty("channel_id")]
        public ulong ChannelId { get; set; }
    }
}
