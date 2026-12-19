using FluxerFramework.API.Rest;
using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace FluxerFramework.Net.Rest;

internal static class FluxerRequestJson
{
    public static bool TrySerialize(object value, out string json)
    {
        var context = FluxerRequestJsonContext.Default;
        switch (value)
        {
            case CreateStickerParams createSticker:
                json = JsonSerializer.Serialize(createSticker, context.CreateStickerParams);
                return true;
            case ModifyStickerParams modifySticker:
                json = JsonSerializer.Serialize(modifySticker, context.ModifyStickerParams);
                return true;
            case DeleteMessagesParams delete when value.GetType() == typeof(DeleteMessagesParams):
                json = JsonSerializer.Serialize(new WireDeleteMessages(IdArray(delete.MessageIds)), context.WireDeleteMessages);
                return true;
            case CreateDMChannelParams dm when value.GetType() == typeof(CreateDMChannelParams):
                json = JsonSerializer.Serialize(new WireCreateDm(Id(dm.RecipientId)), context.WireCreateDm);
                return true;
            case ModifyChannelPermissionsParams permissions when value.GetType() == typeof(ModifyChannelPermissionsParams):
                json = JsonSerializer.Serialize(new WireChannelPermission(permissions.Type, permissions.Allow, permissions.Deny), context.WireChannelPermission);
                return true;
            case ModifyGuildEmoteParams emoji when value.GetType() == typeof(ModifyGuildEmoteParams):
                json = JsonSerializer.Serialize(new WireModifyEmoji
                {
                    Name = Element(emoji.Name, context.String),
                    Roles = IdArrayElement(emoji.RoleIds, context.StringArray)
                }, context.WireModifyEmoji);
                return true;
            case ModifyGuildRoleParams role when value.GetType() == typeof(ModifyGuildRoleParams) &&
                !role.Colors.IsSpecified && !role.Icon.IsSpecified:
                json = JsonSerializer.Serialize(new WireModifyRole
                {
                    Name = Element(role.Name, context.String),
                    Permissions = Element(role.Permissions, context.String),
                    Color = Element(role.Color, context.UInt32),
                    Hoist = Element(role.Hoist, context.Boolean),
                    Emoji = Element(role.Emoji, context.String),
                    Mentionable = Element(role.Mentionable, context.Boolean)
                }, context.WireModifyRole);
                return true;
            case CreateChannelInviteParams invite when value.GetType() == typeof(CreateChannelInviteParams):
                json = JsonSerializer.Serialize(new WireCreateInvite
                {
                    MaxAge = Element(invite.MaxAge, context.Int32),
                    MaxUses = Element(invite.MaxUses, context.Int32),
                    Temporary = Element(invite.IsTemporary, context.Boolean),
                    Unique = Element(invite.IsUnique, context.Boolean),
                    TargetType = invite.TargetType.IsSpecified
                        ? JsonSerializer.SerializeToElement((int)invite.TargetType.Value, context.Int32) : default,
                    TargetUserId = IdElement(invite.TargetUserId, context.String),
                    TargetApplicationId = IdElement(invite.TargetApplicationId, context.String),
                    RoleIds = IdArrayElement(invite.RoleIds, context.StringArray)
                }, context.WireCreateInvite);
                return true;
            case ModifyGuildChannelsParams[] channels when Array.TrueForAll(channels, x => x?.GetType() == typeof(ModifyGuildChannelsParams)):
                json = JsonSerializer.Serialize(Array.ConvertAll(channels, x => new WirePosition(Id(x.Id), x.Position)), context.WirePositionArray);
                return true;
            case ModifyGuildRolesParams[] roles when Array.TrueForAll(roles, IsPositionOnly):
                json = JsonSerializer.Serialize(Array.ConvertAll(roles, x => new WirePosition(Id(x.Id), x.Position)), context.WirePositionArray);
                return true;
            default:
                json = null;
                return false;
        }
    }

    private static bool IsPositionOnly(ModifyGuildRolesParams role)
        => role?.GetType() == typeof(ModifyGuildRolesParams) &&
            !role.Name.IsSpecified && !role.Permissions.IsSpecified && !role.Color.IsSpecified &&
            !role.Colors.IsSpecified && !role.Hoist.IsSpecified && !role.Icon.IsSpecified &&
            !role.Emoji.IsSpecified && !role.Mentionable.IsSpecified;

    private static JsonElement Element<T>(Optional<T> value, JsonTypeInfo<T> typeInfo)
        => value.IsSpecified ? JsonSerializer.SerializeToElement(value.Value, typeInfo) : default;

    private static JsonElement IdElement(Optional<ulong> value, JsonTypeInfo<string> typeInfo)
        => value.IsSpecified ? JsonSerializer.SerializeToElement(Id(value.Value), typeInfo) : default;

    private static JsonElement IdArrayElement(Optional<ulong[]> value, JsonTypeInfo<string[]> typeInfo)
        => value.IsSpecified ? JsonSerializer.SerializeToElement(IdArray(value.Value), typeInfo) : default;

    private static string Id(ulong value) => value.ToString(CultureInfo.InvariantCulture);
    private static string[] IdArray(ulong[] values) => values == null ? null : Array.ConvertAll(values, Id);
}

internal sealed record WireDeleteMessages([property: JsonPropertyName("messages")] string[] Messages);
internal sealed record WireCreateDm([property: JsonPropertyName("recipient_id")] string RecipientId);
internal sealed record WirePosition(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("position")] int Position);
internal sealed record WireChannelPermission(
    [property: JsonPropertyName("type")] int Type,
    [property: JsonPropertyName("allow")] string Allow,
    [property: JsonPropertyName("deny")] string Deny);

internal sealed class WireModifyEmoji
{
    [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Name { get; init; }
    [JsonPropertyName("roles"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Roles { get; init; }
}

internal sealed class WireModifyRole
{
    [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Name { get; init; }
    [JsonPropertyName("permissions"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Permissions { get; init; }
    [JsonPropertyName("color"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Color { get; init; }
    [JsonPropertyName("hoist"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Hoist { get; init; }
    [JsonPropertyName("unicode_emoji"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Emoji { get; init; }
    [JsonPropertyName("mentionable"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Mentionable { get; init; }
}

internal sealed class WireCreateInvite
{
    [JsonPropertyName("max_age"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement MaxAge { get; init; }
    [JsonPropertyName("max_uses"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement MaxUses { get; init; }
    [JsonPropertyName("temporary"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Temporary { get; init; }
    [JsonPropertyName("unique"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement Unique { get; init; }
    [JsonPropertyName("target_type"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement TargetType { get; init; }
    [JsonPropertyName("target_user_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement TargetUserId { get; init; }
    [JsonPropertyName("target_application_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement TargetApplicationId { get; init; }
    [JsonPropertyName("role_ids"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public JsonElement RoleIds { get; init; }
}

[JsonSerializable(typeof(string), TypeInfoPropertyName = "String")]
[JsonSerializable(typeof(string[]), TypeInfoPropertyName = "StringArray")]
[JsonSerializable(typeof(bool), TypeInfoPropertyName = "Boolean")]
[JsonSerializable(typeof(int), TypeInfoPropertyName = "Int32")]
[JsonSerializable(typeof(uint), TypeInfoPropertyName = "UInt32")]
[JsonSerializable(typeof(WireDeleteMessages))]
[JsonSerializable(typeof(WireCreateDm))]
[JsonSerializable(typeof(WirePosition[]), TypeInfoPropertyName = "WirePositionArray")]
[JsonSerializable(typeof(WireChannelPermission))]
[JsonSerializable(typeof(WireModifyEmoji))]
[JsonSerializable(typeof(WireModifyRole))]
[JsonSerializable(typeof(WireCreateInvite))]
[JsonSerializable(typeof(CreateStickerParams))]
[JsonSerializable(typeof(ModifyStickerParams))]
internal partial class FluxerRequestJsonContext : JsonSerializerContext { }
