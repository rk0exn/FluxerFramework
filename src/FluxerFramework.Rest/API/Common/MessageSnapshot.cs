using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class MessageSnapshot
{
    [JsonProperty("message")]
    public Message Message { get; set; }
}
