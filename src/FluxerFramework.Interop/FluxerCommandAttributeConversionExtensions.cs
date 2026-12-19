using D = Discord.Commands;
using F = FluxerFramework.Commands;

namespace FluxerFramework.Interop;

/// <summary>Copies the closed set of command declaration and precondition attributes.</summary>
public static class FluxerCommandAttributeConversionExtensions
{
    public static F.AliasAttribute ToFluxer(this D.AliasAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(CopyAliases(value.Aliases)!);
    }

    public static F.CommandAttribute ToFluxer(this D.CommandAttribute value)
    {
        ConversionGuard.Exact(value);
        var target = value.IgnoreExtraArgs.HasValue
            ? new F.CommandAttribute(value.Text, value.IgnoreExtraArgs.Value)
            : new F.CommandAttribute(value.Text);
        target.RunMode = value.RunMode.ToFluxer();
        target.Summary = value.Summary;
        target.Aliases = CopyAliases(value.Aliases);
        target.Remarks = value.Remarks;
        return target;
    }

    public static F.DontAutoLoadAttribute ToFluxer(this D.DontAutoLoadAttribute value)
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static F.DontInjectAttribute ToFluxer(this D.DontInjectAttribute value)
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static F.GroupAttribute ToFluxer(this D.GroupAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Prefix);
    }

    public static F.NameAttribute ToFluxer(this D.NameAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Text);
    }

    public static F.NamedArgumentTypeAttribute ToFluxer(this D.NamedArgumentTypeAttribute value)
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static F.PriorityAttribute ToFluxer(this D.PriorityAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Priority);
    }

    public static F.RemainderAttribute ToFluxer(this D.RemainderAttribute value)
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static F.RemarksAttribute ToFluxer(this D.RemarksAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Text);
    }

    public static F.SummaryAttribute ToFluxer(this D.SummaryAttribute value)
    {
        ConversionGuard.Exact(value);
        return new(value.Text);
    }

    /// <summary>Maps the original reader type to the corresponding Fluxer reader type explicitly.</summary>
    public static F.OverrideTypeReaderAttribute ToFluxer(this D.OverrideTypeReaderAttribute value,
        Func<Type, Type>? mapTypeReader = null)
    {
        ConversionGuard.Exact(value);
        if (mapTypeReader is null)
            throw new NotSupportedException("An explicit mapper is required for a command type reader type.");
        var targetType = mapTypeReader(value.TypeReader)
            ?? throw new FluxerMappingException("The type reader mapper returned null.");
        // The target attribute validates that the supplied type inherits its own TypeReader.
        return new(targetType);
    }

    public static F.DoHierarchyCheckAttribute ToFluxer(this D.DoHierarchyCheckAttribute value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            NotAGuildErrorMessage = value.NotAGuildErrorMessage,
            ErrorMessage = value.ErrorMessage
        };
    }

    public static F.RequireBotPermissionAttribute ToFluxer(this D.RequireBotPermissionAttribute value)
    {
        ConversionGuard.Exact(value);
        F.RequireBotPermissionAttribute target;
        if (value.GuildPermission.HasValue)
            target = new(value.GuildPermission.Value.ToFluxer());
        else if (value.ChannelPermission.HasValue)
            target = new(value.ChannelPermission.Value.ToFluxer());
        else
            throw new FluxerMappingException("The bot permission attribute has no permission.");
        target.NotAGuildErrorMessage = value.NotAGuildErrorMessage;
        return CopyPrecondition(value, target);
    }

    public static F.RequireContextAttribute ToFluxer(this D.RequireContextAttribute value)
    {
        ConversionGuard.Exact(value);
        return CopyPrecondition(value, new F.RequireContextAttribute(value.Contexts.ToFluxer()));
    }

    public static F.RequireNsfwAttribute ToFluxer(this D.RequireNsfwAttribute value)
    {
        ConversionGuard.Exact(value);
        return CopyPrecondition(value, new F.RequireNsfwAttribute());
    }

    public static F.RequireOwnerAttribute ToFluxer(this D.RequireOwnerAttribute value)
    {
        ConversionGuard.Exact(value);
        return CopyPrecondition(value, new F.RequireOwnerAttribute());
    }

    /// <summary>
    /// Copies a role name as a label. Role IDs require an explicit mapper to the corresponding target role ID.
    /// </summary>
    public static F.RequireRoleAttribute ToFluxer(this D.RequireRoleAttribute value, Func<ulong, ulong>? mapRoleId = null)
    {
        ConversionGuard.Exact(value);
        F.RequireRoleAttribute target;
        if (value.RoleId.HasValue)
        {
            if (mapRoleId is null)
                throw new NotSupportedException("An explicit mapper is required for a command precondition role ID.");
            target = new(mapRoleId(value.RoleId.Value));
        }
        else
            target = new(value.RoleName);
        target.NotAGuildErrorMessage = value.NotAGuildErrorMessage;
        return CopyPrecondition(value, target);
    }

    public static F.RequireUserPermissionAttribute ToFluxer(this D.RequireUserPermissionAttribute value)
    {
        ConversionGuard.Exact(value);
        F.RequireUserPermissionAttribute target;
        if (value.GuildPermission.HasValue)
            target = new(value.GuildPermission.Value.ToFluxer());
        else if (value.ChannelPermission.HasValue)
            target = new(value.ChannelPermission.Value.ToFluxer());
        else
            throw new FluxerMappingException("The user permission attribute has no permission.");
        target.NotAGuildErrorMessage = value.NotAGuildErrorMessage;
        return CopyPrecondition(value, target);
    }

    /// <summary>
    /// Copies built-in preconditions. Unknown or derived preconditions require an explicit mapper for their behavior.
    /// </summary>
    public static F.PreconditionAttribute ToFluxer(this D.PreconditionAttribute value,
        Func<ulong, ulong>? mapRoleId = null, Func<D.PreconditionAttribute, F.PreconditionAttribute>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            D.RequireBotPermissionAttribute attribute when value.GetType() == typeof(D.RequireBotPermissionAttribute)
                => attribute.ToFluxer(),
            D.RequireContextAttribute attribute when value.GetType() == typeof(D.RequireContextAttribute)
                => attribute.ToFluxer(),
            D.RequireNsfwAttribute attribute when value.GetType() == typeof(D.RequireNsfwAttribute)
                => attribute.ToFluxer(),
            D.RequireOwnerAttribute attribute when value.GetType() == typeof(D.RequireOwnerAttribute)
                => attribute.ToFluxer(),
            D.RequireRoleAttribute attribute when value.GetType() == typeof(D.RequireRoleAttribute)
                => attribute.ToFluxer(mapRoleId),
            D.RequireUserPermissionAttribute attribute when value.GetType() == typeof(D.RequireUserPermissionAttribute)
                => attribute.ToFluxer(),
            _ => mapCustom is null
                ? throw new NotSupportedException($"An explicit mapper is required for command precondition {value.GetType().FullName}.")
                : mapCustom(value) ?? throw new FluxerMappingException("The custom command precondition mapper returned null.")
        };
    }

    /// <summary>
    /// Copies built-in parameter preconditions. Unknown or derived preconditions require an explicit mapper for their behavior.
    /// </summary>
    public static F.ParameterPreconditionAttribute ToFluxer(this D.ParameterPreconditionAttribute value,
        Func<D.ParameterPreconditionAttribute, F.ParameterPreconditionAttribute>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.GetType() == typeof(D.DoHierarchyCheckAttribute))
            return ((D.DoHierarchyCheckAttribute)value).ToFluxer();
        if (mapCustom is null)
            throw new NotSupportedException($"An explicit mapper is required for command parameter precondition {value.GetType().FullName}.");
        return mapCustom(value) ?? throw new FluxerMappingException("The custom command parameter precondition mapper returned null.");
    }

    private static T CopyPrecondition<T>(D.PreconditionAttribute source, T target) where T : F.PreconditionAttribute
    {
        target.Group = source.Group;
        target.ErrorMessage = source.ErrorMessage;
        return target;
    }

    private static string[]? CopyAliases(string[]? aliases) => aliases is null ? null : (string[])aliases.Clone();
}

