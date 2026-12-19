#pragma warning disable CS1591
using Newtonsoft.Json;

namespace FluxerFramework.API.Rpc
{
    internal class SetLocalVolumeResponse
    {
        [JsonProperty("user_id")]
        public ulong UserId { get; set; }
        [JsonProperty("volume")]
        public int Volume { get; set; }
    }
}
