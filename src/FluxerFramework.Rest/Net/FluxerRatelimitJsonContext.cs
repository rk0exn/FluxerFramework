using FluxerFramework.API;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest
{
    // Rate-limit responses have a fixed wire schema, so their metadata can be generated.
    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString)]
    [JsonSerializable(typeof(Ratelimit))]
    internal partial class FluxerRatelimitJsonContext : JsonSerializerContext
    {
    }
}
