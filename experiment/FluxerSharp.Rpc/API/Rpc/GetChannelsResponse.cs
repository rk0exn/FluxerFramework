#pragma warning disable CS1591
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fluxer.API.Rpc
{
    internal class GetChannelsResponse
    {
        [JsonProperty("channels")]
        public IReadOnlyCollection<ChannelSummary> Channels { get; set; }
    }
}
