using System.Runtime.CompilerServices;
using Fluxer.Rest;
using Fluxer.WebSocket;

namespace Fluxer.Interop;

// Exact, statically typed accessors for target SDK value objects. No runtime reflection or dynamic copying.
internal static class FluxerInteractionDataAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string? SocketMessageComponentDataCustomId(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref ComponentType SocketMessageComponentDataType(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Values>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? SocketMessageComponentDataValues(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Channels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketChannel>? SocketMessageComponentDataChannels(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    internal static extern ref IReadOnlyCollection<IUser>? SocketMessageComponentDataUsers(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketRole>? SocketMessageComponentDataRoles(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Members>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketGuildUser>? SocketMessageComponentDataMembers(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Value>k__BackingField")]
    internal static extern ref string? SocketMessageComponentDataValue(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<BoolValue>k__BackingField")]
    internal static extern ref bool? SocketMessageComponentDataBoolValue(Fluxer.WebSocket.SocketMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string? SocketModalDataCustomId(Fluxer.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Components>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketMessageComponentData>? SocketModalDataComponents(Fluxer.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Channels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketChannel>? SocketModalDataChannels(Fluxer.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    internal static extern ref IReadOnlyCollection<IUser>? SocketModalDataUsers(Fluxer.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketRole>? SocketModalDataRoles(Fluxer.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Members>k__BackingField")]
    internal static extern ref IReadOnlyCollection<SocketGuildUser>? SocketModalDataMembers(Fluxer.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Attachments>k__BackingField")]
    internal static extern ref IReadOnlyCollection<IAttachment>? SocketModalDataAttachments(Fluxer.WebSocket.SocketModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandName>k__BackingField")]
    internal static extern ref string? SocketAutocompleteInteractionDataCommandName(Fluxer.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandId>k__BackingField")]
    internal static extern ref ulong SocketAutocompleteInteractionDataCommandId(Fluxer.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref ApplicationCommandType SocketAutocompleteInteractionDataType(Fluxer.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Version>k__BackingField")]
    internal static extern ref ulong SocketAutocompleteInteractionDataVersion(Fluxer.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Current>k__BackingField")]
    internal static extern ref AutocompleteOption? SocketAutocompleteInteractionDataCurrent(Fluxer.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<AutocompleteOption>? SocketAutocompleteInteractionDataOptions(Fluxer.WebSocket.SocketAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetSocketSlashCommandDataOptionName(Fluxer.WebSocket.SocketSlashCommandDataOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Value")]
    internal static extern void SetSocketSlashCommandDataOptionValue(Fluxer.WebSocket.SocketSlashCommandDataOption value, object? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetSocketSlashCommandDataOptionType(Fluxer.WebSocket.SocketSlashCommandDataOption value, ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetSocketSlashCommandDataOptionOptions(Fluxer.WebSocket.SocketSlashCommandDataOption value, IReadOnlyCollection<SocketSlashCommandDataOption>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetSocketApplicationCommandChoiceName(Fluxer.WebSocket.SocketApplicationCommandChoice value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Value")]
    internal static extern void SetSocketApplicationCommandChoiceValue(Fluxer.WebSocket.SocketApplicationCommandChoice value, object? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalizations")]
    internal static extern void SetSocketApplicationCommandChoiceNameLocalizations(Fluxer.WebSocket.SocketApplicationCommandChoice value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalized")]
    internal static extern void SetSocketApplicationCommandChoiceNameLocalized(Fluxer.WebSocket.SocketApplicationCommandChoice value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetSocketApplicationCommandOptionName(Fluxer.WebSocket.SocketApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetSocketApplicationCommandOptionType(Fluxer.WebSocket.SocketApplicationCommandOption value, ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Description")]
    internal static extern void SetSocketApplicationCommandOptionDescription(Fluxer.WebSocket.SocketApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsDefault")]
    internal static extern void SetSocketApplicationCommandOptionIsDefault(Fluxer.WebSocket.SocketApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsRequired")]
    internal static extern void SetSocketApplicationCommandOptionIsRequired(Fluxer.WebSocket.SocketApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsAutocomplete")]
    internal static extern void SetSocketApplicationCommandOptionIsAutocomplete(Fluxer.WebSocket.SocketApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MinValue")]
    internal static extern void SetSocketApplicationCommandOptionMinValue(Fluxer.WebSocket.SocketApplicationCommandOption value, double? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxValue")]
    internal static extern void SetSocketApplicationCommandOptionMaxValue(Fluxer.WebSocket.SocketApplicationCommandOption value, double? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MinLength")]
    internal static extern void SetSocketApplicationCommandOptionMinLength(Fluxer.WebSocket.SocketApplicationCommandOption value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxLength")]
    internal static extern void SetSocketApplicationCommandOptionMaxLength(Fluxer.WebSocket.SocketApplicationCommandOption value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Choices")]
    internal static extern void SetSocketApplicationCommandOptionChoices(Fluxer.WebSocket.SocketApplicationCommandOption value, IReadOnlyCollection<SocketApplicationCommandChoice>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetSocketApplicationCommandOptionOptions(Fluxer.WebSocket.SocketApplicationCommandOption value, IReadOnlyCollection<SocketApplicationCommandOption>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelTypes")]
    internal static extern void SetSocketApplicationCommandOptionChannelTypes(Fluxer.WebSocket.SocketApplicationCommandOption value, IReadOnlyCollection<ChannelType>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalizations")]
    internal static extern void SetSocketApplicationCommandOptionNameLocalizations(Fluxer.WebSocket.SocketApplicationCommandOption value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_DescriptionLocalizations")]
    internal static extern void SetSocketApplicationCommandOptionDescriptionLocalizations(Fluxer.WebSocket.SocketApplicationCommandOption value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalized")]
    internal static extern void SetSocketApplicationCommandOptionNameLocalized(Fluxer.WebSocket.SocketApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_DescriptionLocalized")]
    internal static extern void SetSocketApplicationCommandOptionDescriptionLocalized(Fluxer.WebSocket.SocketApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Id")]
    internal static extern void SetRestIntegrationAccountId(Fluxer.Rest.RestIntegrationAccount value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetRestIntegrationAccountName(Fluxer.Rest.RestIntegrationAccount value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetRestApplicationCommandOptionType(Fluxer.Rest.RestApplicationCommandOption value, ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetRestApplicationCommandOptionName(Fluxer.Rest.RestApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Description")]
    internal static extern void SetRestApplicationCommandOptionDescription(Fluxer.Rest.RestApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsDefault")]
    internal static extern void SetRestApplicationCommandOptionIsDefault(Fluxer.Rest.RestApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsRequired")]
    internal static extern void SetRestApplicationCommandOptionIsRequired(Fluxer.Rest.RestApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_IsAutocomplete")]
    internal static extern void SetRestApplicationCommandOptionIsAutocomplete(Fluxer.Rest.RestApplicationCommandOption value, bool? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MinValue")]
    internal static extern void SetRestApplicationCommandOptionMinValue(Fluxer.Rest.RestApplicationCommandOption value, double? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxValue")]
    internal static extern void SetRestApplicationCommandOptionMaxValue(Fluxer.Rest.RestApplicationCommandOption value, double? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MinLength")]
    internal static extern void SetRestApplicationCommandOptionMinLength(Fluxer.Rest.RestApplicationCommandOption value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaxLength")]
    internal static extern void SetRestApplicationCommandOptionMaxLength(Fluxer.Rest.RestApplicationCommandOption value, int? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Choices")]
    internal static extern void SetRestApplicationCommandOptionChoices(Fluxer.Rest.RestApplicationCommandOption value, IReadOnlyCollection<RestApplicationCommandChoice>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetRestApplicationCommandOptionOptions(Fluxer.Rest.RestApplicationCommandOption value, IReadOnlyCollection<RestApplicationCommandOption>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ChannelTypes")]
    internal static extern void SetRestApplicationCommandOptionChannelTypes(Fluxer.Rest.RestApplicationCommandOption value, IReadOnlyCollection<ChannelType>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalizations")]
    internal static extern void SetRestApplicationCommandOptionNameLocalizations(Fluxer.Rest.RestApplicationCommandOption value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_DescriptionLocalizations")]
    internal static extern void SetRestApplicationCommandOptionDescriptionLocalizations(Fluxer.Rest.RestApplicationCommandOption value, IReadOnlyDictionary<string, string>? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_NameLocalized")]
    internal static extern void SetRestApplicationCommandOptionNameLocalized(Fluxer.Rest.RestApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_DescriptionLocalized")]
    internal static extern void SetRestApplicationCommandOptionDescriptionLocalized(Fluxer.Rest.RestApplicationCommandOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string? RestMessageComponentDataCustomId(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref ComponentType RestMessageComponentDataType(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Values>k__BackingField")]
    internal static extern ref IReadOnlyCollection<string>? RestMessageComponentDataValues(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Channels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestChannel>? RestMessageComponentDataChannels(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestUser>? RestMessageComponentDataUsers(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestRole>? RestMessageComponentDataRoles(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Members>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestGuildUser>? RestMessageComponentDataMembers(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Value>k__BackingField")]
    internal static extern ref string? RestMessageComponentDataValue(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<BoolValue>k__BackingField")]
    internal static extern ref bool? RestMessageComponentDataBoolValue(Fluxer.Rest.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string? RestModalDataCustomId(Fluxer.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Components>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestMessageComponentData>? RestModalDataComponents(Fluxer.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Channels>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestChannel>? RestModalDataChannels(Fluxer.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestUser>? RestModalDataUsers(Fluxer.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Roles>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestRole>? RestModalDataRoles(Fluxer.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Members>k__BackingField")]
    internal static extern ref IReadOnlyCollection<RestGuildUser>? RestModalDataMembers(Fluxer.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Attachments>k__BackingField")]
    internal static extern ref IReadOnlyCollection<IAttachment>? RestModalDataAttachments(Fluxer.Rest.RestModalData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandName>k__BackingField")]
    internal static extern ref string? RestAutocompleteInteractionDataCommandName(Fluxer.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandId>k__BackingField")]
    internal static extern ref ulong RestAutocompleteInteractionDataCommandId(Fluxer.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref ApplicationCommandType RestAutocompleteInteractionDataType(Fluxer.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Version>k__BackingField")]
    internal static extern ref ulong RestAutocompleteInteractionDataVersion(Fluxer.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Current>k__BackingField")]
    internal static extern ref AutocompleteOption? RestAutocompleteInteractionDataCurrent(Fluxer.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Options>k__BackingField")]
    internal static extern ref IReadOnlyCollection<AutocompleteOption>? RestAutocompleteInteractionDataOptions(Fluxer.Rest.RestAutocompleteInteractionData value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetRestSlashCommandDataOptionName(Fluxer.Rest.RestSlashCommandDataOption value, string? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Value")]
    internal static extern void SetRestSlashCommandDataOptionValue(Fluxer.Rest.RestSlashCommandDataOption value, object? field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetRestSlashCommandDataOptionType(Fluxer.Rest.RestSlashCommandDataOption value, ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetRestSlashCommandDataOptionOptions(Fluxer.Rest.RestSlashCommandDataOption value, IReadOnlyCollection<RestSlashCommandDataOption>? field);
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
