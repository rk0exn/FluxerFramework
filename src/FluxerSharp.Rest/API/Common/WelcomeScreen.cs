using Newtonsoft.Json;

namespace Fluxer.API;

internal class WelcomeScreen
{
    [JsonProperty("description")]
    public Optional<string> Description { get; set; }

    [JsonProperty("welcome_channels")]
    public WelcomeScreenChannel[] WelcomeChannels { get; set; }
}
