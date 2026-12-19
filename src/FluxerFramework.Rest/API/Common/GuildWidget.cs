using Newtonsoft.Json;

namespace FluxerFramework.API
{
    internal class GuildWidget
    {
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        [JsonProperty("channel_id")]
        public ulong? ChannelId { get; set; }
    }
}
