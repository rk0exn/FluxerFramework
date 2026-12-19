using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class InstallParams
{
    [JsonProperty("scopes")]
    public string[] Scopes { get; set; }

    [JsonProperty("permissions")]
    public GuildPermission Permission { get; set; }
}
