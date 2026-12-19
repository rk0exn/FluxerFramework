#pragma warning disable CS1591
using Newtonsoft.Json;

namespace FluxerFramework.API.Rpc
{
    internal class SubscriptionResponse
    {
        [JsonProperty("evt")]
        public string Event { get; set; }
    }
}
