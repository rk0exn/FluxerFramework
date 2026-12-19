using Newtonsoft.Json;

namespace Fluxer.API.Voice;

internal class ClientsConnect
{
    [JsonProperty("user_ids")]
    public ulong[] UserIds { get; set; }
}
