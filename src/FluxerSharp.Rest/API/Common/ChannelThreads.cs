using Newtonsoft.Json;

namespace Fluxer.API.Rest
{
    internal class ChannelThreads
    {
        [JsonProperty("threads")]
        public Channel[] Threads { get; set; }

        [JsonProperty("members")]
        public ThreadMember[] Members { get; set; }
    }
}
