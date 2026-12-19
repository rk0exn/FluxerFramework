#pragma warning disable CS1591
using Newtonsoft.Json;

namespace FluxerFramework.API.Rpc
{
    internal class SetLocalVolumeParams
    {
        [JsonProperty("volume")]
        public int Volume { get; set; }
    }
}
