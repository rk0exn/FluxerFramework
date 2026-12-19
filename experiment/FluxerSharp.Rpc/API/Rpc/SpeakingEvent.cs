#pragma warning disable CS1591
using Newtonsoft.Json;

namespace Fluxer.API.Rpc
{
    internal class SpeakingEvent
    {
        [JsonProperty("user_id")]
        public ulong UserId { get; set; }
    }
}
