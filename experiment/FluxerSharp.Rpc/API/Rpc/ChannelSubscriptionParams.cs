#pragma warning disable CS1591
using Newtonsoft.Json;

namespace Fluxer.API.Rpc
{
    internal class ChannelSubscriptionParams
    {
        [JsonProperty("channel_id")]
        public ulong ChannelId { get; set; }
    }
}
