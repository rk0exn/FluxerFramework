using Newtonsoft.Json;

namespace Fluxer.API.Rest;

internal class CreateGuildBanParams
{
    [JsonProperty("delete_message_seconds")]
    public uint DeleteMessageSeconds { get; set; }
}
