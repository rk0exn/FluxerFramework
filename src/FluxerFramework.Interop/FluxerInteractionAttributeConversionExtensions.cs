using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

/// <summary>Copies standard interaction declaration attributes without transferring custom behavior.</summary>
public static class FluxerInteractionAttributeConversionExtensions
{
    public static F.AutocompleteAttribute ToFluxer(this D.AutocompleteAttribute value,
        Func<Type, Type>? mapHandlerType = null)
    {
        ConversionGuard.Exact(value);
        if (value.AutocompleteHandlerType is null)
            return new();
        if (mapHandlerType is null)
            throw new NotSupportedException("An explicit mapper is required for an autocomplete handler type.");
        return new(mapHandlerType(value.AutocompleteHandlerType)
            ?? throw new FluxerMappingException("The autocomplete handler type mapper returned null."));
    }

    /// <summary>Maps handler types explicitly at compile time, including in NativeAOT callers.</summary>
    public static F.AutocompleteAttribute<TTargetHandler> ToFluxer<TSourceHandler, TTargetHandler>(
        this D.AutocompleteAttribute<TSourceHandler> value)
        where TSourceHandler : class, D.IAutocompleteHandler
        where TTargetHandler : class, F.IAutocompleteHandler
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static F.AutocompleteCommandAttribute ToFluxer(this D.AutocompleteCommandAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.ParameterName, value.CommandName, value.RunMode.ToFluxer());
    }

    public static F.ChannelTypesAttribute ToFluxer(this D.ChannelTypesAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.ChannelTypes.Select(static type => type.ToFluxer()).ToArray());
    }

    public static F.ChoiceAttribute ToFluxer(this D.ChoiceAttribute value)
    {
        ConversionGuard.Exact(value);
        return (value.Type, value.Value) switch
        {
            (D.SlashCommandChoiceType.String, string text) => new(value.Name, text),
            (D.SlashCommandChoiceType.String, null) => new(value.Name, (string)null!),
            (D.SlashCommandChoiceType.Integer, int integer) => new(value.Name, integer),
            (D.SlashCommandChoiceType.Number, double number) => new(value.Name, number),
            _ => throw new NotSupportedException("The choice type and value do not match a standard choice constructor.")
        };
    }

    public static F.ChoiceDisplayAttribute ToFluxer(this D.ChoiceDisplayAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Name);
    }

    public static F.CommandContextTypeAttribute ToFluxer(this D.CommandContextTypeAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.ContextTypes.Select(static type => type.ToFluxer()).ToArray());
    }

    public static F.ComplexParameterAttribute ToFluxer(this D.ComplexParameterAttribute value,
        Func<Type, Type>? mapParameterType = null)
    {
        ConversionGuard.Exact(value);
        if (value.PrioritizedCtorSignature is null)
            return new();
        var types = new Type[value.PrioritizedCtorSignature.Length];
        for (var index = 0; index < types.Length; index++)
        {
            if (mapParameterType is null)
                throw new NotSupportedException("An explicit mapper is required for complex constructor parameter types.");
            types[index] = mapParameterType(value.PrioritizedCtorSignature[index])
                ?? throw new FluxerMappingException("The constructor parameter type mapper returned null.");
        }
        return new(types);
    }

    public static F.ComplexParameterCtorAttribute ToFluxer(this D.ComplexParameterCtorAttribute value)
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static F.ComponentInteractionAttribute ToFluxer(this D.ComponentInteractionAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.IgnoreGroupNames, value.RunMode.ToFluxer()) { TreatAsRegex = value.TreatAsRegex };
    }

    public static F.ContextCommandAttribute ToFluxer(this D.ContextCommandAttribute value,
        Func<D.ContextCommandAttribute, F.ContextCommandAttribute>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            D.MessageCommandAttribute item when item.GetType() == typeof(D.MessageCommandAttribute) => item.ToFluxer(),
            D.UserCommandAttribute item when item.GetType() == typeof(D.UserCommandAttribute) => item.ToFluxer(),
            _ => MapCustom(value, mapCustom)
        };
    }

    public static F.DefaultMemberPermissionsAttribute ToFluxer(this D.DefaultMemberPermissionsAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Permissions.ToFluxer());
    }

#pragma warning disable CS0618 // Original SDK declaration is retained for migration of existing attributes.
    public static F.DefaultPermissionAttribute ToFluxer(this D.DefaultPermissionAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.IsDefaultPermission);
    }

    public static F.EnabledInDmAttribute ToFluxer(this D.EnabledInDmAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.IsEnabled);
    }
#pragma warning restore CS0618

    public static F.DoHierarchyCheckAttribute ToFluxer(this D.DoHierarchyCheckAttribute value)
    {
        ConversionGuard.Exact(value);
        return new() { NotAGuildErrorMessage = value.NotAGuildErrorMessage };
    }

    public static F.DontAutoRegisterAttribute ToFluxer(this D.DontAutoRegisterAttribute value)
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static F.EnumOptionAttribute ToFluxer(this D.EnumOptionAttribute value)
    {
        ConversionGuard.Exact(value);
        return new() { Description = value.Description, IsDefault = value.IsDefault, Emote = value.Emote };
    }

    public static F.GroupAttribute ToFluxer(this D.GroupAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Name, value.Description);
    }

    public static F.HideAttribute ToFluxer(this D.HideAttribute value)
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static F.InputLabelAttribute ToFluxer(this D.InputLabelAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Label, value.Description);
    }

    public static F.IntegrationTypeAttribute ToFluxer(this D.IntegrationTypeAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.IntegrationTypes.Select(static type => type.ToFluxer()).ToArray());
    }

    public static F.MaxLengthAttribute ToFluxer(this D.MaxLengthAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Length);
    }

    public static F.MaxValueAttribute ToFluxer(this D.MaxValueAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Value);
    }

    public static F.MessageCommandAttribute ToFluxer(this D.MessageCommandAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Name, value.RunMode.ToFluxer());
    }

    public static F.MinLengthAttribute ToFluxer(this D.MinLengthAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Length);
    }

    public static F.MinValueAttribute ToFluxer(this D.MinValueAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Value);
    }

    public static F.ModalChannelSelectAttribute ToFluxer(this D.ModalChannelSelectAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.MinValues, value.MaxValues, value.Id) { Placeholder = value.Placeholder };
    }

    public static F.ModalCheckboxAttribute ToFluxer(this D.ModalCheckboxAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.Id);
    }

    public static F.ModalCheckboxGroupAttribute ToFluxer(this D.ModalCheckboxGroupAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.MinValues, value.MaxValues, value.Id);
    }

    public static F.ModalCheckboxGroupOptionAttribute ToFluxer(this D.ModalCheckboxGroupOptionAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Label, value.Value, value.Description, value.DefaultState);
    }

    public static F.ModalComponentAttribute ToFluxer(this D.ModalComponentAttribute value,
        Func<D.ModalComponentAttribute, F.ModalComponentAttribute>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return ConvertStandardModal(value) ?? MapCustom(value, mapCustom);
    }

    public static F.ModalFileTypeAttribute ToFluxer(this D.ModalFileTypeAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.FileType);
    }

    public static F.ModalFileUploadAttribute ToFluxer(this D.ModalFileUploadAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.MinValues, value.MaxValues, value.Id);
    }

    public static F.ModalInputAttribute ToFluxer(this D.ModalInputAttribute value,
        Func<D.ModalInputAttribute, F.ModalInputAttribute>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return ConvertStandardModal(value) as F.ModalInputAttribute ?? MapCustom(value, mapCustom);
    }

    public static F.ModalInteractionAttribute ToFluxer(this D.ModalInteractionAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.IgnoreGroupNames, value.RunMode.ToFluxer()) { TreatAsRegex = value.TreatAsRegex };
    }

    public static F.ModalMentionableSelectAttribute ToFluxer(this D.ModalMentionableSelectAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.MinValues, value.MaxValues, value.Id) { Placeholder = value.Placeholder };
    }

    public static F.ModalRadioGroupAttribute ToFluxer(this D.ModalRadioGroupAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.Id);
    }

    public static F.ModalRadioGroupOptionAttribute ToFluxer(this D.ModalRadioGroupOptionAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Label, value.Value, value.Description, value.IsDefault);
    }

    public static F.ModalRoleSelectAttribute ToFluxer(this D.ModalRoleSelectAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.MinValues, value.MaxValues, value.Id) { Placeholder = value.Placeholder };
    }

    public static F.ModalSelectComponentAttribute ToFluxer(this D.ModalSelectComponentAttribute value,
        Func<D.ModalSelectComponentAttribute, F.ModalSelectComponentAttribute>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return ConvertStandardModal(value) as F.ModalSelectComponentAttribute ?? MapCustom(value, mapCustom);
    }

    public static F.ModalSelectMenuAttribute ToFluxer(this D.ModalSelectMenuAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.MinValues, value.MaxValues, value.Id) { Placeholder = value.Placeholder };
    }

    public static F.ModalSelectMenuOptionAttribute ToFluxer(this D.ModalSelectMenuOptionAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Label, value.Value, value.Description, value.Emote, value.IsDefault);
    }

    public static F.ModalTextDisplayAttribute ToFluxer(this D.ModalTextDisplayAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Content, value.Id);
    }

    public static F.ModalTextInputAttribute ToFluxer(this D.ModalTextInputAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.Style.ToFluxer(), value.Placeholder, value.MinLength, value.MaxLength, value.InitialValue, value.Id);
    }

    public static F.ModalUserSelectAttribute ToFluxer(this D.ModalUserSelectAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.MinValues, value.MaxValues, value.Id) { Placeholder = value.Placeholder };
    }

    public static F.NsfwCommandAttribute ToFluxer(this D.NsfwCommandAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.IsNsfw);
    }

    public static F.ParameterPreconditionAttribute ToFluxer(this D.ParameterPreconditionAttribute value,
        Func<D.ParameterPreconditionAttribute, F.ParameterPreconditionAttribute>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.GetType() == typeof(D.DoHierarchyCheckAttribute)
            ? ((D.DoHierarchyCheckAttribute)value).ToFluxer()
            : MapCustom(value, mapCustom);
    }

    public static F.PreconditionAttribute ToFluxer(this D.PreconditionAttribute value,
        Func<ulong, ulong>? mapRoleId = null, Func<D.PreconditionAttribute, F.PreconditionAttribute>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            D.RequireBotPermissionAttribute item when item.GetType() == typeof(D.RequireBotPermissionAttribute) => item.ToFluxer(),
            D.RequireContextAttribute item when item.GetType() == typeof(D.RequireContextAttribute) => item.ToFluxer(),
            D.RequireContextPermissionAttribute item when item.GetType() == typeof(D.RequireContextPermissionAttribute) => item.ToFluxer(),
            D.RequireNsfwAttribute item when item.GetType() == typeof(D.RequireNsfwAttribute) => item.ToFluxer(),
            D.RequireOwnerAttribute item when item.GetType() == typeof(D.RequireOwnerAttribute) => item.ToFluxer(),
            D.RequireRoleAttribute item when item.GetType() == typeof(D.RequireRoleAttribute) => item.ToFluxer(mapRoleId),
            D.RequireTeamAttribute item when item.GetType() == typeof(D.RequireTeamAttribute) => item.ToFluxer(),
            D.RequireUserPermissionAttribute item when item.GetType() == typeof(D.RequireUserPermissionAttribute) => item.ToFluxer(),
            _ => MapCustom(value, mapCustom)
        };
    }

    public static F.RequireBotPermissionAttribute ToFluxer(this D.RequireBotPermissionAttribute value)
    {
        ConversionGuard.Exact(value);
        var target = value.GuildPermission.HasValue ? new F.RequireBotPermissionAttribute(value.GuildPermission.Value.ToFluxer())
            : new F.RequireBotPermissionAttribute(value.ChannelPermission!.Value.ToFluxer());
        target.NotAGuildErrorMessage = value.NotAGuildErrorMessage;
        target.Group = value.Group;
        return target;
    }

    public static F.RequireContextAttribute ToFluxer(this D.RequireContextAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Contexts.ToFluxer()) { Group = value.Group };
    }

    public static F.RequireContextPermissionAttribute ToFluxer(this D.RequireContextPermissionAttribute value)
    {
        ConversionGuard.Exact(value);
        var target = value.GuildPermission.HasValue ? new F.RequireContextPermissionAttribute(value.GuildPermission.Value.ToFluxer())
            : new F.RequireContextPermissionAttribute(value.ChannelPermission!.Value.ToFluxer());
        target.NotAGuildErrorMessage = value.NotAGuildErrorMessage;
        target.Group = value.Group;
        return target;
    }

    public static F.RequireNsfwAttribute ToFluxer(this D.RequireNsfwAttribute value)
    {
        ConversionGuard.Exact(value);
        return new() { Group = value.Group };
    }

    public static F.RequireOwnerAttribute ToFluxer(this D.RequireOwnerAttribute value)
    {
        ConversionGuard.Exact(value);
        return new() { Group = value.Group };
    }

    public static F.RequireRoleAttribute ToFluxer(this D.RequireRoleAttribute value, Func<ulong, ulong>? mapRoleId = null)
    {
        ConversionGuard.Exact(value);
        F.RequireRoleAttribute target;
        if (value.RoleId.HasValue)
        {
            if (mapRoleId is null)
                throw new NotSupportedException("An explicit mapper is required for a role ID in an interaction precondition.");
            target = new(mapRoleId(value.RoleId.Value));
        }
        else
            target = new(value.RoleName);
        target.Group = value.Group;
        target.NotAGuildErrorMessage = value.NotAGuildErrorMessage;
        return target;
    }

    public static F.RequireTeamAttribute ToFluxer(this D.RequireTeamAttribute value)
    {
        ConversionGuard.Exact(value);
        return new((string[])value.TeamRoles.Clone()) { Group = value.Group };
    }

    public static F.RequireUserPermissionAttribute ToFluxer(this D.RequireUserPermissionAttribute value)
    {
        ConversionGuard.Exact(value);
        var target = value.GuildPermission.HasValue ? new F.RequireUserPermissionAttribute(value.GuildPermission.Value.ToFluxer())
            : new F.RequireUserPermissionAttribute(value.ChannelPermission!.Value.ToFluxer());
        target.NotAGuildErrorMessage = value.NotAGuildErrorMessage;
        target.Group = value.Group;
        return target;
    }

    public static F.RequiredInputAttribute ToFluxer(this D.RequiredInputAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.IsRequired);
    }

    public static F.SlashCommandAttribute ToFluxer(this D.SlashCommandAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Name, value.Description, value.IgnoreGroupNames, value.RunMode.ToFluxer());
    }

    public static F.SummaryAttribute ToFluxer(this D.SummaryAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Name, value.Description);
    }

    public static F.UserCommandAttribute ToFluxer(this D.UserCommandAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Name, value.RunMode.ToFluxer());
    }

    private static F.ModalComponentAttribute? ConvertStandardModal(D.ModalComponentAttribute value) => value switch
    {
        D.ModalChannelSelectAttribute item when item.GetType() == typeof(D.ModalChannelSelectAttribute) => item.ToFluxer(),
        D.ModalCheckboxAttribute item when item.GetType() == typeof(D.ModalCheckboxAttribute) => item.ToFluxer(),
        D.ModalCheckboxGroupAttribute item when item.GetType() == typeof(D.ModalCheckboxGroupAttribute) => item.ToFluxer(),
        D.ModalFileUploadAttribute item when item.GetType() == typeof(D.ModalFileUploadAttribute) => item.ToFluxer(),
        D.ModalMentionableSelectAttribute item when item.GetType() == typeof(D.ModalMentionableSelectAttribute) => item.ToFluxer(),
        D.ModalRadioGroupAttribute item when item.GetType() == typeof(D.ModalRadioGroupAttribute) => item.ToFluxer(),
        D.ModalRoleSelectAttribute item when item.GetType() == typeof(D.ModalRoleSelectAttribute) => item.ToFluxer(),
        D.ModalSelectMenuAttribute item when item.GetType() == typeof(D.ModalSelectMenuAttribute) => item.ToFluxer(),
        D.ModalTextDisplayAttribute item when item.GetType() == typeof(D.ModalTextDisplayAttribute) => item.ToFluxer(),
        D.ModalTextInputAttribute item when item.GetType() == typeof(D.ModalTextInputAttribute) => item.ToFluxer(),
        D.ModalUserSelectAttribute item when item.GetType() == typeof(D.ModalUserSelectAttribute) => item.ToFluxer(),
        _ => null
    };

    private static TTarget MapCustom<TSource, TTarget>(TSource value, Func<TSource, TTarget>? mapper) where TTarget : class
    {
        if (mapper is null)
            throw new NotSupportedException($"An explicit mapper is required for custom interaction attribute {value!.GetType().FullName}.");
        return mapper(value) ?? throw new FluxerMappingException("The custom interaction attribute mapper returned null.");
    }
}
