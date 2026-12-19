using System.Text.Json.Serialization;

namespace FluxerFramework.API.Rest
{
    internal sealed class CreateStickerParams
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("tags")]
        public string[] Tags { get; set; }
        [JsonPropertyName("image")]
        public byte[] Image { get; set; }
    }
}
