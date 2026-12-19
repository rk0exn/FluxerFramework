using Newtonsoft.Json;
using System.Collections.Generic;

namespace FluxerFramework.API
{
    internal class NitroStickerPacks
    {
        [JsonProperty("sticker_packs")]
        public List<StickerPack> StickerPacks { get; set; }
    }
}
