using Newtonsoft.Json;

namespace FluxerFramework.API.Voice;

internal class ClientsConnect
{
    [JsonProperty("user_ids")]
    public ulong[] UserIds { get; set; }
}
