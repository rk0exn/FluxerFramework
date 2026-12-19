using Newtonsoft.Json;

namespace Fluxer.API;

internal class PollMedia
{
    [JsonProperty("text")]
    public string Text { get; set; }

    [JsonProperty("emoji")]
    public Optional<Emoji> Emoji { get; set; }
}
