using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class ResumedEvent
    {
        [JsonProperty("heartbeat_interval")]
        public int HeartbeatInterval { get; set; }
    }
}
