using Newtonsoft.Json;

namespace Fluxer.API.Voice
{
    internal class HelloEvent
    {
        [JsonProperty("heartbeat_interval")]
        public int HeartbeatInterval { get; set; }
    }
}
