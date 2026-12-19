using Newtonsoft.Json;

namespace FluxerFramework.API.Voice
{
    internal class HelloEvent
    {
        [JsonProperty("heartbeat_interval")]
        public int HeartbeatInterval { get; set; }
    }
}
