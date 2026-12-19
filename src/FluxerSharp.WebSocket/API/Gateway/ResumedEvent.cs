using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class ResumedEvent
    {
        [JsonProperty("heartbeat_interval")]
        public int HeartbeatInterval { get; set; }
    }
}
