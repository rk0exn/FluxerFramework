using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluxerFramework.Net.Rest;
using Newtonsoft.Json.Linq;

namespace FluxerFramework.API.Gateway
{
    // The outgoing Gateway packets below have closed, documented shapes. They use
    // generated metadata rather than the dynamic Newtonsoft contract resolver.
    internal static class FluxerGatewayJson
    {
        // Only the outer frame and Hello have fixed, migrated shapes. Dispatch
        // data remains a JToken until its event-specific models are migrated.
        public static API.SocketFrame DeserializeFrame(string json)
        {
            var context = FluxerGatewayJsonContext.Default;
            var envelope = JsonSerializer.Deserialize(json, context.GatewayInboundEnvelope);
            if (envelope == null) return null;

            object payload = envelope.Data.ValueKind switch
            {
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Hello =>
                    JsonSerializer.Deserialize(envelope.Data, context.HelloEvent),
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type == "READY" && FluxerReadyJson.TryDeserialize(envelope.Data, out var ready) => ready,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type is "MESSAGE_CREATE" or "MESSAGE_UPDATE" or "MESSAGE_DELETE" &&
                    FluxerIncomingMessageJson.TryDeserialize(envelope.Data, out var message) => message,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type == "GUILD_UPDATE" && FluxerGuildJson.TryDeserialize(envelope.Data, out var guild) => guild,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type is "CHANNEL_CREATE" or "CHANNEL_UPDATE" or "CHANNEL_DELETE" &&
                    FluxerChannelJson.TryDeserialize(envelope.Data, out var channel) => channel,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type == "USER_UPDATE" && FluxerUserJson.TryDeserialize(envelope.Data, out var user) => user,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type is "GUILD_ROLE_CREATE" or "GUILD_ROLE_UPDATE" or "GUILD_ROLE_DELETE" &&
                    FluxerRoleEventJson.TryDeserialize(envelope.Type, envelope.Data, out var roleEvent) => roleEvent,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type is "CHANNEL_UPDATE_BULK" or "GUILD_ROLE_UPDATE_BULK" &&
                    FluxerBulkEventJson.TryDeserialize(envelope.Type, envelope.Data, out var bulkEvent) => bulkEvent,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type is "GUILD_DELETE" or "MESSAGE_DELETE_BULK" &&
                    FluxerDeleteEventJson.TryDeserialize(envelope.Type, envelope.Data, out var deleteEvent) => deleteEvent,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type is "GUILD_MEMBER_REMOVE" or "GUILD_BAN_ADD" or "GUILD_BAN_REMOVE" or
                        "CHANNEL_RECIPIENT_ADD" or "CHANNEL_RECIPIENT_REMOVE" or "GUILD_MEMBERS_CHUNK" &&
                    FluxerGuildUserEventJson.TryDeserialize(envelope.Type, envelope.Data, out var guildUserEvent) => guildUserEvent,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type is "MESSAGE_REACTION_ADD" or "MESSAGE_REACTION_REMOVE" or "MESSAGE_REACTION_REMOVE_ALL" or
                        "MESSAGE_REACTION_REMOVE_EMOJI" or "TYPING_START" &&
                    FluxerGatewayActivityJson.TryDeserialize(envelope.Type, envelope.Data, out var activityEvent) => activityEvent,
                JsonValueKind.Object when envelope.Operation == (int)GatewayOpCode.Dispatch &&
                    envelope.Type is "VOICE_STATE_UPDATE" or "VOICE_SERVER_UPDATE" or "VOICE_CHANNEL_STATUS_UPDATE" &&
                    FluxerVoiceEventJson.TryDeserialize(envelope.Type, envelope.Data, out var voiceEvent) => voiceEvent,
                JsonValueKind.Object or JsonValueKind.Array => JToken.Parse(envelope.Data.GetRawText()),
                JsonValueKind.String => envelope.Data.GetString(),
                JsonValueKind.Number when envelope.Data.TryGetInt64(out var integer) => integer,
                JsonValueKind.Number => envelope.Data.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null
            };
            return new API.SocketFrame { Operation = envelope.Operation, Type = envelope.Type, Sequence = envelope.Sequence, Payload = payload };
        }

        public static bool TrySerialize(GatewayOpCode operation, object payload, out byte[] bytes)
        {
            var context = FluxerGatewayJsonContext.Default;
            switch (operation)
            {
                case GatewayOpCode.Heartbeat when payload == null || payload is int:
                    bytes = JsonSerializer.SerializeToUtf8Bytes(
                        new GatewayEnvelope<int?> { Operation = (int)operation, Data = (int?)payload },
                        context.GatewayEnvelopeNullableInt32);
                    return true;
                case GatewayOpCode.Resume when payload is ResumeParams resume:
                    bytes = JsonSerializer.SerializeToUtf8Bytes(
                        new GatewayEnvelope<GatewayResume> { Operation = (int)operation, Data = new GatewayResume
                        {
                            Token = resume.Token,
                            SessionId = resume.SessionId,
                            Sequence = resume.Sequence
                        } }, context.GatewayEnvelopeGatewayResume);
                    return true;
                case GatewayOpCode.Identify when payload is IdentifyParams identify:
                    if (!TryMapIdentifyProperties(identify.Properties, out var properties))
                    {
                        bytes = null;
                        return false;
                    }
                    var identifyData = new GatewayIdentify { Token = identify.Token, Properties = properties };
                    if (identify.ShardingParams.IsSpecified)
                        identifyData.Shard = JsonSerializer.SerializeToElement(identify.ShardingParams.Value, context.Int32Array);
                    if (identify.Presence.IsSpecified)
                        identifyData.Presence = JsonSerializer.SerializeToElement(
                            MapPresence(identify.Presence.Value), context.GatewayPresence);
                    bytes = JsonSerializer.SerializeToUtf8Bytes(
                        new GatewayEnvelope<GatewayIdentify> { Operation = (int)operation, Data = identifyData },
                        context.GatewayEnvelopeGatewayIdentify);
                    return true;
                case GatewayOpCode.PresenceUpdate when payload is PresenceUpdateParams presence:
                    bytes = JsonSerializer.SerializeToUtf8Bytes(
                        new GatewayEnvelope<GatewayPresence> { Operation = (int)operation, Data = MapPresence(presence) },
                        context.GatewayEnvelopeGatewayPresence);
                    return true;
                case GatewayOpCode.RequestGuildMembers when payload is RequestMembersParams members:
                    bytes = JsonSerializer.SerializeToUtf8Bytes(
                        new GatewayEnvelope<GatewayRequestMembers> { Operation = (int)operation, Data = new GatewayRequestMembers
                        {
                            Query = members.Query,
                            Limit = members.Limit,
                            GuildId = members.GuildId.ToString(CultureInfo.InvariantCulture)
                        } }, context.GatewayEnvelopeGatewayRequestMembers);
                    return true;
                case GatewayOpCode.VoiceStateUpdate when payload is VoiceStateUpdateParams voice:
                    bytes = JsonSerializer.SerializeToUtf8Bytes(
                        new GatewayEnvelope<GatewayVoiceStateUpdate> { Operation = (int)operation, Data = new GatewayVoiceStateUpdate
                        {
                            GuildId = voice.GuildId?.ToString(CultureInfo.InvariantCulture),
                            ChannelId = voice.ChannelId?.ToString(CultureInfo.InvariantCulture),
                            ConnectionId = voice.ConnectionId,
                            SelfMute = voice.SelfMute,
                            SelfDeaf = voice.SelfDeaf
                        } }, context.GatewayEnvelopeGatewayVoiceStateUpdate);
                    return true;
                default:
                    bytes = null;
                    return false;
            }
        }

        private static bool TryMapIdentifyProperties(IDictionary<string, object> properties, out Dictionary<string, JsonElement> result)
        {
            result = null;
            if (properties == null)
                return true;

            result = new Dictionary<string, JsonElement>(properties.Count);
            foreach (var property in properties)
            {
                switch (property.Value)
                {
                    case string value:
                        result.Add(property.Key, JsonSerializer.SerializeToElement(value, FluxerGatewayJsonContext.Default.String));
                        break;
                    case bool value:
                        result.Add(property.Key, JsonSerializer.SerializeToElement(value, FluxerGatewayJsonContext.Default.Boolean));
                        break;
                    case null:
                        result.Add(property.Key, JsonSerializer.SerializeToElement((string)null, FluxerGatewayJsonContext.Default.String));
                        break;
                    default:
                        return false;
                }
            }
            return true;
        }

        private static GatewayPresence MapPresence(PresenceUpdateParams presence)
        {
            if (presence == null)
                return null;
            var result = new GatewayPresence
            {
                Status = presence.Status switch
                {
                    UserStatus.Online => "online",
                    UserStatus.Idle or UserStatus.AFK => "idle",
                    UserStatus.DoNotDisturb => "dnd",
                    UserStatus.Invisible => "invisible",
                    UserStatus.Offline => "offline",
                    _ => throw new ArgumentOutOfRangeException(nameof(presence), "Invalid user status.")
                },
                Afk = presence.IsAFK
            };
            if (presence.CustomStatus.IsSpecified)
                result.CustomStatus = JsonSerializer.SerializeToElement(
                    presence.CustomStatus.Value == null ? null : new GatewayCustomStatus { Text = presence.CustomStatus.Value.Text },
                    FluxerGatewayJsonContext.Default.GatewayCustomStatus);
            return result;
        }
    }

    internal sealed class GatewayEnvelope<T>
    {
        [JsonPropertyName("op")] public int Operation { get; set; }
        [JsonPropertyName("d")] public T Data { get; set; }
    }

    internal sealed class GatewayInboundEnvelope
    {
        [JsonPropertyName("op")] public int Operation { get; set; }
        [JsonPropertyName("t")] public string Type { get; set; }
        [JsonPropertyName("s")] public int? Sequence { get; set; }
        [JsonPropertyName("d")] public JsonElement Data { get; set; }
    }

    internal sealed class GatewayIdentify
    {
        [JsonPropertyName("token")] public string Token { get; set; }
        [JsonPropertyName("properties")] public Dictionary<string, JsonElement> Properties { get; set; }
        [JsonPropertyName("shard"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Shard { get; set; }
        [JsonPropertyName("presence"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Presence { get; set; }
    }

    internal sealed class GatewayResume
    {
        [JsonPropertyName("token")] public string Token { get; set; }
        [JsonPropertyName("session_id")] public string SessionId { get; set; }
        [JsonPropertyName("seq")] public int Sequence { get; set; }
    }

    internal sealed class GatewayPresence
    {
        [JsonPropertyName("status")] public string Status { get; set; }
        [JsonPropertyName("afk")] public bool Afk { get; set; }
        [JsonPropertyName("custom_status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement CustomStatus { get; set; }
    }

    internal sealed class GatewayCustomStatus
    {
        [JsonPropertyName("text")] public string Text { get; set; }
    }

    internal sealed class GatewayRequestMembers
    {
        [JsonPropertyName("query")] public string Query { get; set; }
        [JsonPropertyName("limit")] public int Limit { get; set; }
        [JsonPropertyName("guild_id")] public string GuildId { get; set; }
    }

    internal sealed class GatewayVoiceStateUpdate
    {
        [JsonPropertyName("guild_id")] public string GuildId { get; set; }
        [JsonPropertyName("channel_id")] public string ChannelId { get; set; }
        [JsonPropertyName("connection_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string ConnectionId { get; set; }
        [JsonPropertyName("self_mute")] public bool SelfMute { get; set; }
        [JsonPropertyName("self_deaf")] public bool SelfDeaf { get; set; }
    }

    [JsonSerializable(typeof(int[]), TypeInfoPropertyName = "Int32Array")]
    [JsonSerializable(typeof(string), TypeInfoPropertyName = "String")]
    [JsonSerializable(typeof(bool), TypeInfoPropertyName = "Boolean")]
    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString)]
    [JsonSerializable(typeof(HelloEvent), TypeInfoPropertyName = "HelloEvent")]
    [JsonSerializable(typeof(GatewayInboundEnvelope), TypeInfoPropertyName = "GatewayInboundEnvelope")]
    [JsonSerializable(typeof(GatewayCustomStatus), TypeInfoPropertyName = "GatewayCustomStatus")]
    [JsonSerializable(typeof(GatewayPresence), TypeInfoPropertyName = "GatewayPresence")]
    [JsonSerializable(typeof(GatewayEnvelope<int?>), TypeInfoPropertyName = "GatewayEnvelopeNullableInt32")]
    [JsonSerializable(typeof(GatewayEnvelope<GatewayIdentify>), TypeInfoPropertyName = "GatewayEnvelopeGatewayIdentify")]
    [JsonSerializable(typeof(GatewayEnvelope<GatewayResume>), TypeInfoPropertyName = "GatewayEnvelopeGatewayResume")]
    [JsonSerializable(typeof(GatewayEnvelope<GatewayPresence>), TypeInfoPropertyName = "GatewayEnvelopeGatewayPresence")]
    [JsonSerializable(typeof(GatewayEnvelope<GatewayRequestMembers>), TypeInfoPropertyName = "GatewayEnvelopeGatewayRequestMembers")]
    [JsonSerializable(typeof(GatewayEnvelope<GatewayVoiceStateUpdate>), TypeInfoPropertyName = "GatewayEnvelopeGatewayVoiceStateUpdate")]
    internal partial class FluxerGatewayJsonContext : JsonSerializerContext
    {
    }
}
