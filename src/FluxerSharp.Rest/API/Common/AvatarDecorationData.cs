using Newtonsoft.Json;

namespace Fluxer.API;

internal class AvatarDecorationData
{
    [JsonProperty("asset")]
    public string Asset { get; set; }

    [JsonProperty("sku_id")]
    public ulong SkuId { get; set; }
}
