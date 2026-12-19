using FluxerFramework.API.Rest;
using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest
{
    // The plain-message subset has a closed schema. Complex embeds, components,
    // polls and stickers remain on the existing serializer until migrated.
    internal static class FluxerMessageJson
    {
        public static bool TrySerialize(object value, out string json)
        {
            if (value is ModifyMessageParams edit && value.GetType() == typeof(ModifyMessageParams) &&
                !edit.Embeds.IsSpecified && !edit.Components.IsSpecified)
                return TrySerializeEdit(edit.Content, edit.AllowedMentions, edit.Flags, out json);

            if (value is ModifyWebhookMessageParams webhookEdit && value.GetType() == typeof(ModifyWebhookMessageParams) &&
                !webhookEdit.Embeds.IsSpecified && !webhookEdit.Components.IsSpecified)
                return TrySerializeEdit(webhookEdit.Content, webhookEdit.AllowedMentions, default, out json);

            if (value is not CreateMessageParams args || value.GetType() != typeof(CreateMessageParams) ||
                args.Embeds.IsSpecified || args.Components.IsSpecified || args.Stickers.IsSpecified || args.Poll.IsSpecified)
            {
                json = null;
                return false;
            }

            var context = FluxerMessageJsonContext.Default;
            var message = new WireCreateMessage();
            if (args.Content.IsSpecified) message.Content = JsonSerializer.SerializeToElement(args.Content.Value, context.String);
            if (args.Nonce.IsSpecified) message.Nonce = JsonSerializer.SerializeToElement(args.Nonce.Value, context.String);
            if (args.IsTTS.IsSpecified) message.Tts = JsonSerializer.SerializeToElement(args.IsTTS.Value, context.Boolean);
            if (args.Flags.IsSpecified) message.Flags = JsonSerializer.SerializeToElement((int)args.Flags.Value, context.Int32);
            if (args.AllowedMentions.IsSpecified)
                message.AllowedMentions = JsonSerializer.SerializeToElement(MapMentions(args.AllowedMentions.Value), context.WireAllowedMentions);
            if (args.MessageReference.IsSpecified)
                message.MessageReference = JsonSerializer.SerializeToElement(MapReference(args.MessageReference.Value), context.WireMessageReference);

            json = JsonSerializer.Serialize(message, context.WireCreateMessage);
            return true;
        }

        private static bool TrySerializeEdit(Optional<string> content, Optional<API.AllowedMentions> mentions,
            Optional<MessageFlags?> flags, out string json)
        {
            var context = FluxerMessageJsonContext.Default;
            var message = new WireModifyMessage();
            if (content.IsSpecified) message.Content = JsonSerializer.SerializeToElement(content.Value, context.String);
            if (mentions.IsSpecified)
                message.AllowedMentions = JsonSerializer.SerializeToElement(MapMentions(mentions.Value), context.WireAllowedMentions);
            if (flags.IsSpecified)
                message.Flags = JsonSerializer.SerializeToElement((int?)flags.Value, context.NullableInt32);

            json = JsonSerializer.Serialize(message, context.WireModifyMessage);
            return true;
        }

        private static WireAllowedMentions MapMentions(API.AllowedMentions value)
        {
            if (value == null) return null;
            var context = FluxerMessageJsonContext.Default;
            var result = new WireAllowedMentions();
            if (value.Parse.IsSpecified) result.Parse = JsonSerializer.SerializeToElement(value.Parse.Value, context.StringArray);
            if (value.Roles.IsSpecified) result.Roles = JsonSerializer.SerializeToElement(ToStrings(value.Roles.Value), context.StringArray);
            if (value.Users.IsSpecified) result.Users = JsonSerializer.SerializeToElement(ToStrings(value.Users.Value), context.StringArray);
            if (value.RepliedUser.IsSpecified) result.RepliedUser = JsonSerializer.SerializeToElement(value.RepliedUser.Value, context.Boolean);
            return result;
        }

        private static WireMessageReference MapReference(API.MessageReference value)
        {
            if (value == null) return null;
            var context = FluxerMessageJsonContext.Default;
            var result = new WireMessageReference();
            if (value.Type.IsSpecified) result.Type = JsonSerializer.SerializeToElement((int)value.Type.Value, context.Int32);
            if (value.MessageId.IsSpecified) result.MessageId = JsonSerializer.SerializeToElement(ToWireId(value.MessageId.Value), context.String);
            if (value.ChannelId.IsSpecified) result.ChannelId = JsonSerializer.SerializeToElement(ToWireId(value.ChannelId.Value), context.String);
            if (value.GuildId.IsSpecified) result.GuildId = JsonSerializer.SerializeToElement(ToWireId(value.GuildId.Value), context.String);
            if (value.FailIfNotExists.IsSpecified) result.FailIfNotExists = JsonSerializer.SerializeToElement(value.FailIfNotExists.Value, context.Boolean);
            return result;
        }

        private static string ToWireId(ulong id) => id.ToString(CultureInfo.InvariantCulture);
        private static string[] ToStrings(ulong[] values) => values == null ? null : Array.ConvertAll(values, ToWireId);
    }

    internal sealed class WireCreateMessage
    {
        [JsonPropertyName("content"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Content { get; set; }
        [JsonPropertyName("nonce"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Nonce { get; set; }
        [JsonPropertyName("tts"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Tts { get; set; }
        [JsonPropertyName("allowed_mentions"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement AllowedMentions { get; set; }
        [JsonPropertyName("message_reference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement MessageReference { get; set; }
        [JsonPropertyName("flags"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Flags { get; set; }
    }

    internal sealed class WireModifyMessage
    {
        [JsonPropertyName("content"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Content { get; set; }
        [JsonPropertyName("allowed_mentions"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement AllowedMentions { get; set; }
        [JsonPropertyName("flags"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Flags { get; set; }
    }

    internal sealed class WireAllowedMentions
    {
        [JsonPropertyName("parse"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Parse { get; set; }
        [JsonPropertyName("roles"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Roles { get; set; }
        [JsonPropertyName("users"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Users { get; set; }
        [JsonPropertyName("replied_user"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement RepliedUser { get; set; }
    }

    internal sealed class WireMessageReference
    {
        [JsonPropertyName("type"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Type { get; set; }
        [JsonPropertyName("message_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement MessageId { get; set; }
        [JsonPropertyName("channel_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement ChannelId { get; set; }
        [JsonPropertyName("guild_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement GuildId { get; set; }
        [JsonPropertyName("fail_if_not_exists"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement FailIfNotExists { get; set; }
    }

    [JsonSerializable(typeof(string), TypeInfoPropertyName = "String")]
    [JsonSerializable(typeof(string[]), TypeInfoPropertyName = "StringArray")]
    [JsonSerializable(typeof(bool), TypeInfoPropertyName = "Boolean")]
    [JsonSerializable(typeof(int), TypeInfoPropertyName = "Int32")]
    [JsonSerializable(typeof(int?), TypeInfoPropertyName = "NullableInt32")]
    [JsonSerializable(typeof(WireCreateMessage), TypeInfoPropertyName = "WireCreateMessage")]
    [JsonSerializable(typeof(WireModifyMessage), TypeInfoPropertyName = "WireModifyMessage")]
    [JsonSerializable(typeof(WireAllowedMentions), TypeInfoPropertyName = "WireAllowedMentions")]
    [JsonSerializable(typeof(WireMessageReference), TypeInfoPropertyName = "WireMessageReference")]
    internal partial class FluxerMessageJsonContext : JsonSerializerContext
    {
    }
}
