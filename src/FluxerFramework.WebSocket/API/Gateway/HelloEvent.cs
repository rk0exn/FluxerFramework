using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    internal class HelloEvent
    {
        [JsonProperty("heartbeat_interval")]
        [System.Text.Json.Serialization.JsonPropertyName("heartbeat_interval")]
        public int HeartbeatInterval { get; set; }
    }
}
