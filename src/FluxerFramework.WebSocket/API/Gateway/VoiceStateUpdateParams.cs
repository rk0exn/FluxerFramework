using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class VoiceStateUpdateParams
    {
        [JsonProperty("self_mute")]
        public bool SelfMute { get; set; }
        [JsonProperty("self_deaf")]
        public bool SelfDeaf { get; set; }

        [JsonProperty("guild_id")]
        public ulong? GuildId { get; set; }
        [JsonProperty("channel_id")]
        public ulong? ChannelId { get; set; }
        [JsonProperty("connection_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ConnectionId { get; set; }
    }
}
