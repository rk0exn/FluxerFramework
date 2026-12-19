using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fluxer.Net.Rest
{
    // Discovery is intentionally represented as JsonElement so unknown instance metadata
    // remains ignorable without reflection-based serializer metadata.
    [JsonSerializable(typeof(JsonElement))]
    internal partial class FluxerDiscoveryJsonContext : JsonSerializerContext
    {
    }
}
