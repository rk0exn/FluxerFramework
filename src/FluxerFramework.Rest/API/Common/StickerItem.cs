using Newtonsoft.Json;

namespace FluxerFramework.API
{
    internal class StickerItem
    {
        private StickerFormatType _formatType;
        private bool? _animated;

        [JsonProperty("id")]
        public ulong Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("format_type")]
        public StickerFormatType FormatType
        {
            get => _animated.HasValue ? (_animated.Value ? StickerFormatType.Gif : StickerFormatType.Png) : _formatType;
            set => _formatType = value;
        }

        [JsonProperty("animated")]
        private bool Animated { set => _animated = value; }
    }
}
