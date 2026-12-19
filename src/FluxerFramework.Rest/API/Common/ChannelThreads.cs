using Newtonsoft.Json;

namespace FluxerFramework.API.Rest
{
    internal class ChannelThreads
    {
        [JsonProperty("threads")]
        public Channel[] Threads { get; set; }

        [JsonProperty("members")]
        public ThreadMember[] Members { get; set; }
    }
}
