using System.Runtime.CompilerServices;
using FluxerFramework.Rest;
using FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

// Exact, statically typed accessors for target SDK value objects. No runtime reflection or dynamic copying.
internal static class FluxerInteractionDataAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string? SocketMessageComponentDataCustomId(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref ComponentType SocketMessageComponentDataType(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Values>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? SocketMessageComponentDataValues(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Channels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketChannel>? SocketMessageComponentDataChannels(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    internal static extern ref IReadOnlyCollection<IUser>? SocketMessageComponentDataUsers(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketRole>? SocketMessageComponentDataRoles(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Members>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketGuildUser>? SocketMessageComponentDataMembers(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Value>k__BackingField")]
    internal static extern ref string? SocketMessageComponentDataValue(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<BoolValue>k__BackingField")]
    internal static extern ref bool? SocketMessageComponentDataBoolValue(FluxerFramework.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string? SocketModalDataCustomId(FluxerFramework.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Components>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketMessageComponentData>? SocketModalDataComponents(FluxerFramework.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Channels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketChannel>? SocketModalDataChannels(FluxerFramework.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    internal static extern ref IReadOnlyCollection<IUser>? SocketModalDataUsers(FluxerFramework.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketRole>? SocketModalDataRoles(FluxerFramework.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Members>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketGuildUser>? SocketModalDataMembers(FluxerFramework.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Attachments>k__BackingField")]
    internal static extern ref IReadOnlyCollection<IAttachment>? SocketModalDataAttachments(FluxerFramework.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandName>k__BackingField")]
    internal static extern ref string? SocketAutocompleteInteractionDataCommandName(FluxerFramework.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandId>k__BackingField")]
    internal static extern ref ulong SocketAutocompleteInteractionDataCommandId(FluxerFramework.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref ApplicationCommandType SocketAutocompleteInteractionDataType(FluxerFramework.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Version>k__BackingField")]
    internal static extern ref ulong SocketAutocompleteInteractionDataVersion(FluxerFramework.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Current>k__BackingField")]
    internal static extern ref AutocompleteOption? SocketAutocompleteInteractionDataCurrent(FluxerFramework.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<AutocompleteOption>? SocketAutocompleteInteractionDataOptions(FluxerFramework.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetSocketSlashCommandDataOptionName(FluxerFramework.WebSocket.SocketSlashCommandDataOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Value")]
    internal static extern void SetSocketSlashCommandDataOptionValue(FluxerFramework.WebSocket.SocketSlashCommandDataOption value, object? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetSocketSlashCommandDataOptionType(FluxerFramework.WebSocket.SocketSlashCommandDataOption value, ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetSocketSlashCommandDataOptionOptions(FluxerFramework.WebSocket.SocketSlashCommandDataOption value, IReadOnlyCollection<SocketSlashCommandDataOption>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetSocketApplicationCommandChoiceName(FluxerFramework.WebSocket.SocketApplicationCommandChoice value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Value")]
    internal static extern void SetSocketApplicationCommandChoiceValue(FluxerFramework.WebSocket.SocketApplicationCommandChoice value, object? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalizations")]
    internal static extern void SetSocketApplicationCommandChoiceNameLocalizations(FluxerFramework.WebSocket.SocketApplicationCommandChoice value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalized")]
    internal static extern void SetSocketApplicationCommandChoiceNameLocalized(FluxerFramework.WebSocket.SocketApplicationCommandChoice value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetSocketApplicationCommandOptionName(FluxerFramework.WebSocket.SocketApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetSocketApplicationCommandOptionType(FluxerFramework.WebSocket.SocketApplicationCommandOption value, ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Description")]
    internal static extern void SetSocketApplicationCommandOptionDescription(FluxerFramework.WebSocket.SocketApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsDefault")]
    internal static extern void SetSocketApplicationCommandOptionIsDefault(FluxerFramework.WebSocket.SocketApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsRequired")]
    internal static extern void SetSocketApplicationCommandOptionIsRequired(FluxerFramework.WebSocket.SocketApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsAutocomplete")]
    internal static extern void SetSocketApplicationCommandOptionIsAutocomplete(FluxerFramework.WebSocket.SocketApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MinValue")]
    internal static extern void SetSocketApplicationCommandOptionMinValue(FluxerFramework.WebSocket.SocketApplicationCommandOption value, double? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxValue")]
    internal static extern void SetSocketApplicationCommandOptionMaxValue(FluxerFramework.WebSocket.SocketApplicationCommandOption value, double? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MinLength")]
    internal static extern void SetSocketApplicationCommandOptionMinLength(FluxerFramework.WebSocket.SocketApplicationCommandOption value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxLength")]
    internal static extern void SetSocketApplicationCommandOptionMaxLength(FluxerFramework.WebSocket.SocketApplicationCommandOption value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Choices")]
    internal static extern void SetSocketApplicationCommandOptionChoices(FluxerFramework.WebSocket.SocketApplicationCommandOption value, IReadOnlyCollection<SocketApplicationCommandChoice>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetSocketApplicationCommandOptionOptions(FluxerFramework.WebSocket.SocketApplicationCommandOption value, IReadOnlyCollection<SocketApplicationCommandOption>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelTypes")]
    internal static extern void SetSocketApplicationCommandOptionChannelTypes(FluxerFramework.WebSocket.SocketApplicationCommandOption value, IReadOnlyCollection<ChannelType>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalizations")]
    internal static extern void SetSocketApplicationCommandOptionNameLocalizations(FluxerFramework.WebSocket.SocketApplicationCommandOption value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_DescriptionLocalizations")]
    internal static extern void SetSocketApplicationCommandOptionDescriptionLocalizations(FluxerFramework.WebSocket.SocketApplicationCommandOption value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalized")]
    internal static extern void SetSocketApplicationCommandOptionNameLocalized(FluxerFramework.WebSocket.SocketApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_DescriptionLocalized")]
    internal static extern void SetSocketApplicationCommandOptionDescriptionLocalized(FluxerFramework.WebSocket.SocketApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Id")]
    internal static extern void SetRestIntegrationAccountId(FluxerFramework.Rest.RestIntegrationAccount value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetRestIntegrationAccountName(FluxerFramework.Rest.RestIntegrationAccount value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetRestApplicationCommandOptionType(FluxerFramework.Rest.RestApplicationCommandOption value, ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetRestApplicationCommandOptionName(FluxerFramework.Rest.RestApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Description")]
    internal static extern void SetRestApplicationCommandOptionDescription(FluxerFramework.Rest.RestApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsDefault")]
    internal static extern void SetRestApplicationCommandOptionIsDefault(FluxerFramework.Rest.RestApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsRequired")]
    internal static extern void SetRestApplicationCommandOptionIsRequired(FluxerFramework.Rest.RestApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsAutocomplete")]
    internal static extern void SetRestApplicationCommandOptionIsAutocomplete(FluxerFramework.Rest.RestApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MinValue")]
    internal static extern void SetRestApplicationCommandOptionMinValue(FluxerFramework.Rest.RestApplicationCommandOption value, double? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxValue")]
    internal static extern void SetRestApplicationCommandOptionMaxValue(FluxerFramework.Rest.RestApplicationCommandOption value, double? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MinLength")]
    internal static extern void SetRestApplicationCommandOptionMinLength(FluxerFramework.Rest.RestApplicationCommandOption value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxLength")]
    internal static extern void SetRestApplicationCommandOptionMaxLength(FluxerFramework.Rest.RestApplicationCommandOption value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Choices")]
    internal static extern void SetRestApplicationCommandOptionChoices(FluxerFramework.Rest.RestApplicationCommandOption value, IReadOnlyCollection<RestApplicationCommandChoice>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetRestApplicationCommandOptionOptions(FluxerFramework.Rest.RestApplicationCommandOption value, IReadOnlyCollection<RestApplicationCommandOption>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelTypes")]
    internal static extern void SetRestApplicationCommandOptionChannelTypes(FluxerFramework.Rest.RestApplicationCommandOption value, IReadOnlyCollection<ChannelType>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalizations")]
    internal static extern void SetRestApplicationCommandOptionNameLocalizations(FluxerFramework.Rest.RestApplicationCommandOption value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_DescriptionLocalizations")]
    internal static extern void SetRestApplicationCommandOptionDescriptionLocalizations(FluxerFramework.Rest.RestApplicationCommandOption value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalized")]
    internal static extern void SetRestApplicationCommandOptionNameLocalized(FluxerFramework.Rest.RestApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_DescriptionLocalized")]
    internal static extern void SetRestApplicationCommandOptionDescriptionLocalized(FluxerFramework.Rest.RestApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string? RestMessageComponentDataCustomId(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref ComponentType RestMessageComponentDataType(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Values>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? RestMessageComponentDataValues(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Channels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestChannel>? RestMessageComponentDataChannels(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestUser>? RestMessageComponentDataUsers(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestRole>? RestMessageComponentDataRoles(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Members>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestGuildUser>? RestMessageComponentDataMembers(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Value>k__BackingField")]
    internal static extern ref string? RestMessageComponentDataValue(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<BoolValue>k__BackingField")]
    internal static extern ref bool? RestMessageComponentDataBoolValue(FluxerFramework.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string? RestModalDataCustomId(FluxerFramework.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Components>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestMessageComponentData>? RestModalDataComponents(FluxerFramework.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Channels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestChannel>? RestModalDataChannels(FluxerFramework.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestUser>? RestModalDataUsers(FluxerFramework.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestRole>? RestModalDataRoles(FluxerFramework.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Members>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestGuildUser>? RestModalDataMembers(FluxerFramework.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Attachments>k__BackingField")]
    internal static extern ref IReadOnlyCollection<IAttachment>? RestModalDataAttachments(FluxerFramework.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandName>k__BackingField")]
    internal static extern ref string? RestAutocompleteInteractionDataCommandName(FluxerFramework.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandId>k__BackingField")]
    internal static extern ref ulong RestAutocompleteInteractionDataCommandId(FluxerFramework.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref ApplicationCommandType RestAutocompleteInteractionDataType(FluxerFramework.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Version>k__BackingField")]
    internal static extern ref ulong RestAutocompleteInteractionDataVersion(FluxerFramework.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Current>k__BackingField")]
    internal static extern ref AutocompleteOption? RestAutocompleteInteractionDataCurrent(FluxerFramework.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<AutocompleteOption>? RestAutocompleteInteractionDataOptions(FluxerFramework.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetRestSlashCommandDataOptionName(FluxerFramework.Rest.RestSlashCommandDataOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Value")]
    internal static extern void SetRestSlashCommandDataOptionValue(FluxerFramework.Rest.RestSlashCommandDataOption value, object? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetRestSlashCommandDataOptionType(FluxerFramework.Rest.RestSlashCommandDataOption value, ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetRestSlashCommandDataOptionOptions(FluxerFramework.Rest.RestSlashCommandDataOption value, IReadOnlyCollection<RestSlashCommandDataOption>? field);
    internal static void SetRestCommandBaseDataName<T>(RestCommandBaseData<T> value, string? field) where T : IApplicationCommandInteractionDataOption
        => FluxerCommandDataNameAccessors<T>.SetRest(value, field);
    internal static void SetSocketCommandBaseDataName<T>(SocketCommandBaseData<T> value, string? field) where T : IApplicationCommandInteractionDataOption
        => FluxerCommandDataNameAccessors<T>.SetSocket(value, field);
}

internal static class FluxerCommandDataNameAccessors<T> where T : IApplicationCommandInteractionDataOption
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetRest(RestCommandBaseData<T> value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetSocket(SocketCommandBaseData<T> value, string? field);
}
