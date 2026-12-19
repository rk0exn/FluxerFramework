using Newtonsoft.Json;
using System.Collections.Generic;

namespace FluxerFramework.API.Gateway
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class IdentifyParams
    {
        [JsonProperty("token")]
        public string Token { get; set; }
        [JsonProperty("properties")]
        public IDictionary<string, object> Properties { get; set; }
        [JsonProperty("shard")]
        public Optional<int[]> ShardingParams { get; set; }
        [JsonProperty("presence")]
        public Optional<PresenceUpdateParams> Presence { get; set; }
    }
}
