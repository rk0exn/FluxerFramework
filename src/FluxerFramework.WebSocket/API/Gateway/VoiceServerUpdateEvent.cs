using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class VoiceServerUpdateEvent
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
        [JsonProperty("channel_id")]
        public ulong ChannelId { get; set; }
        [JsonProperty("connection_id")]
        public string ConnectionId { get; set; }
        [JsonProperty("endpoint")]
        public string Endpoint { get; set; }
        [JsonProperty("token")]
        public string Token { get; set; }
        [JsonProperty("room")]
        public string Room { get; set; }
        [JsonProperty("shard")]
        public int? Shard { get; set; }
        [JsonProperty("e2ee_key")]
        public string E2eeKey { get; set; }
        [JsonProperty("p2p")]
        public bool PeerToPeer { get; set; }
    }
}
