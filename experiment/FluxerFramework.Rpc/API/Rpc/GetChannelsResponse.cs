#pragma warning disable CS1591
using Newtonsoft.Json;
using System.Collections.Generic;

namespace FluxerFramework.API.Rpc
{
    internal class GetChannelsResponse
    {
        [JsonProperty("channels")]
        public IReadOnlyCollection<ChannelSummary> Channels { get; set; }
    }
}
