using Newtonsoft.Json;

namespace FluxerFramework.API.Rest;

internal class ModifyGuildWelcomeScreenParams
{
    [JsonProperty("enabled")]
    public Optional<bool> Enabled { get; set; }

    [JsonProperty("welcome_channels")]
    public Optional<WelcomeScreenChannel[]> WelcomeChannels { get; set; }

    [JsonProperty("description")]
    public Optional<string> Description { get; set; }
}
