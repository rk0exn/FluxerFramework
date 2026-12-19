using FluxerFramework.Net.Rest;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.API.Gateway;

// Only documented voice envelopes are decoded here. Unfamiliar fields or
// member shapes retain the existing JSON fallback rather than being discarded.
internal static class FluxerVoiceEventJson
{
    internal static bool TryDeserialize(string type, JsonElement element, out object result)
    {
        result = null;
        try
        {
            switch (type)
            {
                case "VOICE_STATE_UPDATE":
                    if (!TryState(JsonSerializer.Deserialize(element, FluxerVoiceEventJsonContext.Default.WireVoiceState), out var state)) return false;
                    result = state;
                    return true;
                case "VOICE_SERVER_UPDATE":
                    if (!TryServer(JsonSerializer.Deserialize(element, FluxerVoiceEventJsonContext.Default.WireVoiceServer), out var server)) return false;
                    result = server;
                    return true;
                case "VOICE_CHANNEL_STATUS_UPDATE":
                    if (!TryStatus(JsonSerializer.Deserialize(element, FluxerVoiceEventJsonContext.Default.WireVoiceStatus), out var status)) return false;
                    result = status;
                    return true;
                default:
                    return false;
            }
        }
        catch (JsonException) { return false; }
    }

    private static bool TryState(WireVoiceState data, out API.VoiceState state)
    {
        state = null;
        if (data == null || data.Extra is { Count: > 0 } ||
            !TryNullableId(data.GuildId, out var guildId) || !TryNullableId(data.ChannelId, out var channelId) ||
            !TryId(data.UserId, out var userId) || !TryString(data.SessionId, out var sessionId) ||
            !TryString(data.ConnectionId, out var connectionId) || !TryBool(data.Deaf, out var deaf) ||
            !TryBool(data.Mute, out var mute) || !TryBool(data.SelfDeaf, out var selfDeaf) ||
            !TryBool(data.SelfMute, out var selfMute) || !TryBool(data.Suppress, out var suppress) ||
            !TryBool(data.SelfStream, out var selfStream) || !TryBool(data.SelfVideo, out var selfVideo))
            return false;

        Optional<API.GuildMember> member = default;
        if (data.Member.ValueKind == JsonValueKind.Null) member = new Optional<API.GuildMember>(null);
        else if (Set(data.Member))
        {
            if (data.Member.ValueKind != JsonValueKind.Object || !FluxerGuildEntityJson.TryMember(data.Member, out var value)) return false;
            member = value;
        }

        Optional<DateTimeOffset?> requested = default;
        if (data.RequestToSpeakTimestamp.ValueKind == JsonValueKind.Null) requested = new Optional<DateTimeOffset?>(null);
        else if (Set(data.RequestToSpeakTimestamp))
        {
            if (data.RequestToSpeakTimestamp.ValueKind != JsonValueKind.String ||
                !data.RequestToSpeakTimestamp.TryGetDateTimeOffset(out var timestamp)) return false;
            requested = new Optional<DateTimeOffset?>(timestamp);
        }

        state = new API.VoiceState
        {
            GuildId = guildId, ChannelId = channelId, UserId = userId, Member = member,
            SessionId = sessionId, ConnectionId = connectionId, Deaf = deaf, Mute = mute,
            SelfDeaf = selfDeaf, SelfMute = selfMute, Suppress = suppress,
            SelfStream = selfStream, SelfVideo = selfVideo, RequestToSpeakTimestamp = requested
        };
        return true;
    }

    private static bool TryServer(WireVoiceServer data, out VoiceServerUpdateEvent server)
    {
        server = null;
        if (data == null || data.Extra is { Count: > 0 } ||
            !TryOptionalId(data.GuildId, out var guildId) || !TryOptionalId(data.ChannelId, out var channelId) ||
            !TryString(data.ConnectionId, out var connectionId) || !TryString(data.Endpoint, out var endpoint) ||
            !TryString(data.Token, out var token) || !TryString(data.E2eeKey, out var key) ||
            !TryBool(data.PeerToPeer, out var p2p)) return false;
        if (!TryString(data.Room, out var room)) return false;
        int? shard = null;
        if (data.Shard.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null))
        {
            if (data.Shard.ValueKind != JsonValueKind.Number || !data.Shard.TryGetInt32(out var number))
                return false;
            shard = number;
        }
        server = new VoiceServerUpdateEvent
        {
            GuildId = guildId, ChannelId = channelId, ConnectionId = connectionId,
            Endpoint = endpoint, Token = token, E2eeKey = key, PeerToPeer = p2p, Room = room, Shard = shard
        };
        return true;
    }

    private static bool TryStatus(WireVoiceStatus data, out VoiceChannelStatusUpdateEvent status)
    {
        status = null;
        if (data == null || data.Extra is { Count: > 0 } || !TryOptionalId(data.Id, out var id) ||
            !TryOptionalId(data.GuildId, out var guildId) || !TryString(data.Status, out var text)) return false;
        status = new VoiceChannelStatusUpdateEvent { Id = id, GuildId = guildId, Status = text };
        return true;
    }

    private static bool Set(JsonElement element) => element.ValueKind != JsonValueKind.Undefined;
    private static bool TryId(JsonElement element, out ulong value)
    {
        if (element.ValueKind == JsonValueKind.String)
            return ulong.TryParse(element.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out value);
        if (element.ValueKind == JsonValueKind.Number) return element.TryGetUInt64(out value);
        value = 0;
        return false;
    }
    private static bool TryOptionalId(JsonElement element, out ulong value)
    {
        value = 0;
        return !Set(element) || TryId(element, out value);
    }
    private static bool TryNullableId(JsonElement element, out ulong? value)
    {
        value = null;
        if (element.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) return true;
        if (!TryId(element, out var id)) return false;
        value = id;
        return true;
    }
    private static bool TryString(JsonElement element, out string value)
    {
        value = element.ValueKind == JsonValueKind.String ? element.GetString() : null;
        return element.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null or JsonValueKind.String;
    }
    private static bool TryBool(JsonElement element, out bool value)
    {
        value = element.ValueKind == JsonValueKind.True;
        return element.ValueKind is JsonValueKind.Undefined or JsonValueKind.True or JsonValueKind.False;
    }
}

internal sealed class WireVoiceState
{
    [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
    [JsonPropertyName("channel_id")] public JsonElement ChannelId { get; set; }
    [JsonPropertyName("user_id")] public JsonElement UserId { get; set; }
    [JsonPropertyName("member")] public JsonElement Member { get; set; }
    [JsonPropertyName("session_id")] public JsonElement SessionId { get; set; }
    [JsonPropertyName("connection_id")] public JsonElement ConnectionId { get; set; }
    [JsonPropertyName("deaf")] public JsonElement Deaf { get; set; }
    [JsonPropertyName("mute")] public JsonElement Mute { get; set; }
    [JsonPropertyName("self_deaf")] public JsonElement SelfDeaf { get; set; }
    [JsonPropertyName("self_mute")] public JsonElement SelfMute { get; set; }
    [JsonPropertyName("suppress")] public JsonElement Suppress { get; set; }
    [JsonPropertyName("self_stream")] public JsonElement SelfStream { get; set; }
    [JsonPropertyName("self_video")] public JsonElement SelfVideo { get; set; }
    [JsonPropertyName("request_to_speak_timestamp")] public JsonElement RequestToSpeakTimestamp { get; set; }
    // Fluxer fields not exposed by the existing API.VoiceState model.
    [JsonPropertyName("is_mobile")] public JsonElement IsMobile { get; set; }
    [JsonPropertyName("viewer_stream_keys")] public JsonElement ViewerStreamKeys { get; set; }
    [JsonPropertyName("e2ee_capable")] public JsonElement E2eeCapable { get; set; }
    [JsonPropertyName("p2p")] public JsonElement PeerToPeer { get; set; }
    [JsonPropertyName("version")] public JsonElement Version { get; set; }
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
}

internal sealed class WireVoiceServer
{
    [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
    [JsonPropertyName("channel_id")] public JsonElement ChannelId { get; set; }
    [JsonPropertyName("connection_id")] public JsonElement ConnectionId { get; set; }
    [JsonPropertyName("endpoint")] public JsonElement Endpoint { get; set; }
    [JsonPropertyName("token")] public JsonElement Token { get; set; }
    [JsonPropertyName("e2ee_key")] public JsonElement E2eeKey { get; set; }
    [JsonPropertyName("p2p")] public JsonElement PeerToPeer { get; set; }
    [JsonPropertyName("room")] public JsonElement Room { get; set; }
    [JsonPropertyName("shard")] public JsonElement Shard { get; set; }
    [JsonPropertyName("ice_servers")] public JsonElement IceServers { get; set; }
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
}

internal sealed class WireVoiceStatus
{
    [JsonPropertyName("id")] public JsonElement Id { get; set; }
    [JsonPropertyName("guild_id")] public JsonElement GuildId { get; set; }
    [JsonPropertyName("status")] public JsonElement Status { get; set; }
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; set; }
}

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(WireVoiceState))]
[JsonSerializable(typeof(WireVoiceServer))]
[JsonSerializable(typeof(WireVoiceStatus))]
internal partial class FluxerVoiceEventJsonContext : JsonSerializerContext { }
