#pragma warning disable CS1591
using Newtonsoft.Json;

namespace FluxerFramework.API.Rpc
{
    internal class SelectChannelParams
    {
        [JsonProperty("channel_id")]
        public ulong? ChannelId { get; set; }
        [JsonProperty("force")]
        public Optional<bool> Force { get; set; }
    }
}
