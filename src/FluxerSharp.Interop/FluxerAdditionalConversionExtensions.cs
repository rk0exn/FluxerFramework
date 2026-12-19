namespace Fluxer.Interop;

/// <summary>Converts detached values and selected builders. Resource IDs remain unchanged.</summary>
public static partial class DiscordAdditionalConversionExtensions
{
    public static Fluxer.ChannelPermissions ToFluxer(this Discord.ChannelPermissions value) => new(value.RawValue);
    public static Fluxer.GuildPermissions ToFluxer(this Discord.GuildPermissions value)
        => value.RawValue == ulong.MaxValue ? Fluxer.GuildPermissions.All : new(value.RawValue);
    public static Fluxer.OverwritePermissions ToFluxer(this Discord.OverwritePermissions value) => new(value.AllowValue, value.DenyValue);

    /// <summary>
    /// Converts an optional value using the supplied conversion function. Unspecified remains
    /// unspecified; specified null is passed to the function, so callers can preserve it.
    /// </summary>
    public static Fluxer.Optional<TResult> ToFluxer<TSource, TResult>(this Discord.Optional<TSource> value, Func<TSource, TResult> convert)
    {
        ArgumentNullException.ThrowIfNull(convert);
        return value.IsSpecified ? new(convert(value.Value)) : default;
    }

    public static Fluxer.Optional<Fluxer.Color> ToFluxer(this Discord.Optional<Discord.Color> value)
        => value.IsSpecified ? new(value.Value.ToFluxer()) : default;
    public static Fluxer.Optional<Fluxer.GuildPermissions> ToFluxer(this Discord.Optional<Discord.GuildPermissions> value)
        => value.IsSpecified ? new(value.Value.ToFluxer()) : default;
    public static Fluxer.Optional<Fluxer.ChannelPermissions> ToFluxer(this Discord.Optional<Discord.ChannelPermissions> value)
        => value.IsSpecified ? new(value.Value.ToFluxer()) : default;
    public static Fluxer.Optional<Fluxer.OverwritePermissions> ToFluxer(this Discord.Optional<Discord.OverwritePermissions> value)
        => value.IsSpecified ? new(value.Value.ToFluxer()) : default;

    public static Fluxer.ButtonBuilder ToFluxer(this Discord.ButtonBuilder value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Label = value.Label, CustomId = value.CustomId, Style = value.Style.ToFluxer(),
            Emote = value.Emote?.ToFluxer(), Url = value.Url, IsDisabled = value.IsDisabled,
            SkuId = value.SkuId, Id = value.Id
        };
    }

    public static Fluxer.SelectMenuOptionBuilder ToFluxer(this Discord.SelectMenuOptionBuilder value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Label = value.Label, Value = value.Value, Description = value.Description,
            Emote = value.Emote?.ToFluxer(), IsDefault = value.IsDefault
        };
    }

    public static Fluxer.CheckboxBuilder ToFluxer(this Discord.CheckboxBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { CustomId = value.CustomId, DefaultState = value.DefaultState, Id = value.Id };
    }

    public static Fluxer.TextInputBuilder ToFluxer(this Discord.TextInputBuilder value)
    {
        ConversionGuard.Exact(value);
#pragma warning disable CS0618 // Preserve the obsolete but still public Label property.
        return new()
        {
            CustomId = value.CustomId, Style = value.Style.ToFluxer(), Label = value.Label,
            Placeholder = value.Placeholder, Value = value.Value, MinLength = value.MinLength, MaxLength = value.MaxLength,
            Required = value.Required, Id = value.Id
        };
#pragma warning restore CS0618
    }

    public static Fluxer.SelectMenuDefaultValue ToFluxer(this Discord.SelectMenuDefaultValue value)
        => new(value.Id, value.Type.ToFluxer());

    public static Fluxer.SelectMenuBuilder ToFluxer(this Discord.SelectMenuBuilder value)
    {
        ConversionGuard.Exact(value);
        var result = new Fluxer.SelectMenuBuilder
        {
            CustomId = value.CustomId, Type = value.Type.ToFluxer(), Placeholder = value.Placeholder,
            MinValues = value.MinValues, MaxValues = value.MaxValues,
            IsRequired = value.IsRequired, IsDisabled = value.IsDisabled, Id = value.Id,
            ChannelTypes = value.ChannelTypes?.Select(static item => item.ToFluxer()).ToList()
        };
        // Populate existing lists directly: source lists can be mutated past setter limits.
        if (value.Options is null) result.Options = null!;
        else result.Options.AddRange(value.Options.Select(static item => item?.ToFluxer()!));
        if (value.DefaultValues is null) result.DefaultValues = null!;
        else result.DefaultValues.AddRange(value.DefaultValues.Select(static item => item.ToFluxer()));
        return result;
    }

    public static Fluxer.IMessageComponentBuilder ToFluxer(this Discord.IMessageComponentBuilder value)
        => ConvertComponent(value, new HashSet<Discord.IMessageComponentBuilder>(ReferenceEqualityComparer.Instance));

    public static Fluxer.ActionRowBuilder ToFluxer(this Discord.ActionRowBuilder value)
    {
        return (Fluxer.ActionRowBuilder)((Discord.IMessageComponentBuilder)value).ToFluxer();
    }

    public static Fluxer.ComponentBuilder ToFluxer(this Discord.ComponentBuilder value)
    {
        ConversionGuard.Exact(value);
        var result = new Fluxer.ComponentBuilder();
        // The exposed list may contain more items than the setter accepts.
        if (value.ActionRows is not null)
        {
            result.ActionRows = [];
            var ancestors = new HashSet<Discord.IMessageComponentBuilder>(ReferenceEqualityComparer.Instance);
            result.ActionRows.AddRange(value.ActionRows.Select(item => item is null ? null! : (Fluxer.ActionRowBuilder)ConvertComponent(item, ancestors)));
        }
        return result;
    }

    public static Fluxer.TextDisplayBuilder ToFluxer(this Discord.TextDisplayBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { Content = value.Content, Id = value.Id };
    }

    public static Fluxer.SeparatorBuilder ToFluxer(this Discord.SeparatorBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { IsDivider = value.IsDivider, Spacing = value.Spacing?.ToFluxer(), Id = value.Id };
    }

    public static Fluxer.FileUploadComponentBuilder ToFluxer(this Discord.FileUploadComponentBuilder value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            CustomId = value.CustomId, MinValues = value.MinValues, MaxValues = value.MaxValues,
            IsRequired = value.IsRequired, Id = value.Id,
            FileTypes = value.FileTypes is null ? null! : [.. value.FileTypes]
        };
    }
}
