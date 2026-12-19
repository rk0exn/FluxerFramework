using System.Text.Json.Serialization;

namespace FluxerFramework.API.Rest
{
    internal sealed class ModifyStickerParams
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("tags")]
        public string[] Tags { get; set; }
    }
}
