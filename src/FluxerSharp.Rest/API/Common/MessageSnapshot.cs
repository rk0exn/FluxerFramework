using Newtonsoft.Json;

namespace Fluxer.API;

internal class MessageSnapshot
{
    [JsonProperty("message")]
    public Message Message { get; set; }
}
