using Newtonsoft.Json;

namespace FluxerFramework.API
{
    internal class Ban
    {
        [JsonProperty("user")]
        public User User { get; set; }
        [JsonProperty("reason")]
        public string Reason { get; set; }
    }
}
