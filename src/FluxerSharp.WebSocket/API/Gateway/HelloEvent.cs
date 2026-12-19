using Newtonsoft.Json;

namespace Fluxer.API.Gateway
{
    internal class HelloEvent
    {
        [JsonProperty("heartbeat_interval")]
        [System.Text.Json.Serialization.JsonPropertyName("heartbeat_interval")]
        public int HeartbeatInterval { get; set; }
    }
}
