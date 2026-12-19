using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace FluxerFramework.API
{
    internal class Sticker
    {
        private StickerFormatType _formatType;
        private bool? _animated;

        [JsonProperty("id")]
        public ulong Id { get; set; }
        [JsonProperty("pack_id")]
        public ulong PackId { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("tags")]
        [JsonConverter(typeof(StickerTagsConverter))]
        public IReadOnlyList<string> Tags { get; set; }
        [JsonProperty("type")]
        public StickerType Type { get; set; } = StickerType.Guild;
        [JsonProperty("format_type")]
        public StickerFormatType FormatType
        {
            get => _animated.HasValue ? (_animated.Value ? StickerFormatType.Gif : StickerFormatType.Png) : _formatType;
            set => _formatType = value;
        }
        [JsonProperty("animated")]
        private bool Animated { set => _animated = value; }
        [JsonProperty("available")]
        public bool? Available { get; set; }
        [JsonProperty("guild_id")]
        public Optional<ulong> GuildId { get; set; }
        [JsonProperty("user")]
        public Optional<User> User { get; set; }
        [JsonProperty("sort_value")]
        public int? SortValue { get; set; }
    }

    internal sealed class StickerTagsConverter : JsonConverter<IReadOnlyList<string>>
    {
        public override IReadOnlyList<string> ReadJson(JsonReader reader, Type objectType, IReadOnlyList<string> existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            // Fluxer sends a tag array. Accept the comma-separated string used by Discord payloads.
            if (reader.TokenType == JsonToken.String)
                return ((string)reader.Value).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            return serializer.Deserialize<string[]>(reader);
        }

        public override void WriteJson(JsonWriter writer, IReadOnlyList<string> value, JsonSerializer serializer)
            => serializer.Serialize(writer, value);
    }
}
