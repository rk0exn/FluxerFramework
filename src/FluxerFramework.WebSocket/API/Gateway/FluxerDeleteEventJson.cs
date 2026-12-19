using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.API.Gateway
{
    // Deleted entities have small, stable envelopes. Richer or unexpected shapes
    // fall back to the existing deserializer with the original payload.
    internal static class FluxerDeleteEventJson
    {
        public static bool TryDeserialize(string type, JsonElement element, out object result)
        {
            result = null;
            WireDeleteEvent data;
            try { data = JsonSerializer.Deserialize(element, FluxerDeleteEventJsonContext.Default.WireDeleteEvent); }
            catch (JsonException) { return false; }
            if (data == null || data.Extra is { Count: > 0 }) return false;
            switch (type)
            {
                case "GUILD_DELETE":
                {
                    if (Set(data.ChannelId) || Set(data.Ids)) return false;
                    ulong id = 0;
                    if (Set(data.Id) && !TryId(data.Id, out id)) return false;
                    bool? unavailable = null;
                    if (Set(data.Unavailable) && data.Unavailable.ValueKind != JsonValueKind.Null)
                    {
                        if (data.Unavailable.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return false;
                        unavailable = data.Unavailable.GetBoolean();
                    }
                    result = new ExtendedGuild { Id = id, Unavailable = unavailable };
                    return true;
                }
                case "MESSAGE_DELETE_BULK":
                {
                    // Fluxer may include guild_id; the legacy bulk-message model
                    // ignores it, so do not require Newtonsoft merely for that field.
                    if (Set(data.Id) || Set(data.Unavailable) || Set(data.UnavailableHidden)) return false;
                    ulong channelId = 0;
                    if (Set(data.ChannelId) && !TryId(data.ChannelId, out channelId)) return false;
                    ulong[] ids = null;
                    if (Set(data.Ids) && data.Ids.ValueKind != JsonValueKind.Null)
                    {
                        if (data.Ids.ValueKind != JsonValueKind.Array) return false;
                        var parsed = new List<ulong>(data.Ids.GetArrayLength());
                        foreach (var item in data.Ids.EnumerateArray())
                        {
                            if (!TryId(item, out var value)) return false;
                            parsed.Add(value);
                        }
                        ids = parsed.ToArray();
                    }
                    result = new MessageDeleteBulkEvent { ChannelId = channelId, Ids = ids };
                    return true;
                }
                default:
                    return false;
            }
        }

        private static bool Set(JsonElement value) => value.ValueKind != JsonValueKind.Undefined;

        private static bool TryId(JsonElement value, out ulong result)
        {
            if (value.ValueKind == JsonValueKind.String)
                return ulong.TryParse(value.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out result);
            if (value.ValueKind == JsonValueKind.Number) return value.TryGetUInt64(out result);
            result = 0;
            return false;
        }
    }

    internal sealed class WireDeleteEvent
    {
        [JsonPropertyName("id")] public JsonElement Id { get; set; }
        // Guild deletion may include these Fluxer-specific fields, ignored by the legacy model.
        [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
        [JsonPropertyName("unavailable")] public JsonElement Unavailable { get; set; }
        [JsonPropertyName("unavailable_hidden")] public JsonElement UnavailableHidden { get; set; }
        [JsonPropertyName("channel_id")] public JsonElement ChannelId { get; set; }
        [JsonPropertyName("ids")] public JsonElement Ids { get; set; }
        [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
    }

    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(WireDeleteEvent), TypeInfoPropertyName = "WireDeleteEvent")]
    internal partial class FluxerDeleteEventJsonContext : JsonSerializerContext { }
}
