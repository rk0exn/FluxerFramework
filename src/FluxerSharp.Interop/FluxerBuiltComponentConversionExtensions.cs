namespace Fluxer.Interop;

/// <summary>Copies built message components, including their received data.</summary>
public static class FluxerBuiltComponentConversionExtensions
{
    public static Fluxer.MessageComponent ToFluxer(this Discord.MessageComponent value)
    {
        ConversionGuard.Exact(value);
        return new(ConvertChildren(value.Components, NewPath()));
    }

    public static Fluxer.IMessageComponent ToFluxer(this Discord.IMessageComponent value)
        => ConvertComponent(value, NewPath());

    public static Fluxer.ActionRowComponent ToFluxer(this Discord.ActionRowComponent value)
        => (Fluxer.ActionRowComponent)((Discord.IMessageComponent)value).ToFluxer();

    public static Fluxer.ContainerComponent ToFluxer(this Discord.ContainerComponent value)
        => (Fluxer.ContainerComponent)((Discord.IMessageComponent)value).ToFluxer();

    public static Fluxer.SectionComponent ToFluxer(this Discord.SectionComponent value)
        => (Fluxer.SectionComponent)((Discord.IMessageComponent)value).ToFluxer();

    public static Fluxer.LabelComponent ToFluxer(this Discord.LabelComponent value)
        => (Fluxer.LabelComponent)((Discord.IMessageComponent)value).ToFluxer();

    public static Fluxer.ButtonComponent ToFluxer(this Discord.ButtonComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Style.ToFluxer(), value.Label, value.Emote?.ToFluxer()!, value.CustomId, value.Url,
            value.IsDisabled, value.SkuId, value.Id);
    }

    public static Fluxer.SelectMenuComponent ToFluxer(this Discord.SelectMenuComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.Options?.Select(static option => option?.ToFluxer()!).ToList()!, value.Placeholder,
            value.MinValues, value.MaxValues, value.IsRequired, value.IsDisabled, value.Type.ToFluxer(), value.Id,
            value.ChannelTypes?.Select(static type => type.ToFluxer())!, value.DefaultValues?.Select(static item => item.ToFluxer())!);
    }

    public static Fluxer.SelectMenuOption ToFluxer(this Discord.SelectMenuOption value)
    {
        ConversionGuard.Exact(value);
        return new(value.Label, value.Value, value.Description, value.Emote?.ToFluxer()!, value.IsDefault);
    }

    public static Fluxer.TextInputComponent ToFluxer(this Discord.TextInputComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.Label, value.Placeholder, value.MinLength, value.MaxLength,
            value.Style.ToFluxer(), value.Required, value.Value, value.Id);
    }

    public static Fluxer.CheckboxComponent ToFluxer(this Discord.CheckboxComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.CustomId, value.DefaultState);
    }

    public static Fluxer.CheckboxGroupComponent ToFluxer(this Discord.CheckboxGroupComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.CustomId, value.Options?.Select(static option => option.ToFluxer()).ToArray()!,
            value.MinValues, value.MaxValues, value.IsRequired);
    }

    public static Fluxer.CheckboxGroupOption ToFluxer(this Discord.CheckboxGroupOption value)
        => new(value.Value, value.Label, value.Description, value.DefaultState);

    public static Fluxer.RadioGroupComponent ToFluxer(this Discord.RadioGroupComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.CustomId, value.Options?.Select(static option => option.ToFluxer()).ToArray()!, value.IsRequired);
    }

    public static Fluxer.RadioGroupOption ToFluxer(this Discord.RadioGroupOption value)
        => new(value.Value, value.Label, value.Description, value.IsDefault);

    public static Fluxer.FileUploadComponent ToFluxer(this Discord.FileUploadComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.CustomId, value.MinValues, value.MaxValues, value.IsRequired, value.FileTypes?.ToArray()!);
    }

    public static Fluxer.FileComponent ToFluxer(this Discord.FileComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.File?.ToFluxer()!, value.IsSpoiler, value.Id, value.Name, value.Size);
    }

    public static Fluxer.TextDisplayComponent ToFluxer(this Discord.TextDisplayComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Content, value.Id);
    }

    public static Fluxer.SeparatorComponent ToFluxer(this Discord.SeparatorComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.IsDivider, value.Spacing?.ToFluxer(), value.Id);
    }

    public static Fluxer.ThumbnailComponent ToFluxer(this Discord.ThumbnailComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.Media?.ToFluxer()!, value.Description, value.IsSpoiler);
    }

    public static Fluxer.MediaGalleryComponent ToFluxer(this Discord.MediaGalleryComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Items?.Select(static item => item.ToFluxer()).ToArray()!, value.Id);
    }

    public static Fluxer.MediaGalleryItem ToFluxer(this Discord.MediaGalleryItem value)
        => new(value.Media?.ToFluxer()!, value.Description, value.IsSpoiler);

    public static Fluxer.UnfurledMediaItem ToFluxer(this Discord.UnfurledMediaItem value)
    {
        if (value is Discord.ResolvedUnfurledMediaItem resolved)
            return resolved.ToFluxer();
        ConversionGuard.Exact(value);
        return new(value.Url);
    }

    public static Fluxer.ResolvedUnfurledMediaItem ToFluxer(this Discord.ResolvedUnfurledMediaItem value)
    {
        ConversionGuard.Exact(value);
        return new(value.Url, value.ProxyUrl, value.Height, value.Width, value.ContentType, value.LoadingState.ToFluxer());
    }

    public static Fluxer.UnknownComponent ToFluxer(this Discord.UnknownComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.RawType, value.RawJson, value.Id);
    }

    private static HashSet<Discord.IMessageComponent> NewPath() => new(ReferenceEqualityComparer.Instance);

    private static List<Fluxer.IMessageComponent> ConvertChildren(IReadOnlyCollection<Discord.IMessageComponent> children,
        HashSet<Discord.IMessageComponent> path)
        => children?.Select(child => child is null ? null! : ConvertComponent(child, path)).ToList()!;

    private static Fluxer.IMessageComponent ConvertComponent(Discord.IMessageComponent value,
        HashSet<Discord.IMessageComponent> path)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!path.Add(value))
            throw new NotSupportedException("A cyclic Discord component graph cannot be converted.");

        try
        {
            switch (value)
            {
                case Discord.ActionRowComponent row:
                    ConversionGuard.Exact(row);
                    return new Fluxer.ActionRowComponent(ConvertChildren(row.Components, path), row.Id);
                case Discord.ContainerComponent container:
                    ConversionGuard.Exact(container);
                    return new Fluxer.ContainerComponent(ConvertChildren(container.Components, path), container.AccentColor?.ToFluxer(),
                        container.IsSpoiler, container.Id);
                case Discord.SectionComponent section:
                    ConversionGuard.Exact(section);
                    return new Fluxer.SectionComponent(section.Id, ConvertChildren(section.Components, path),
                        section.Accessory is null ? null! : ConvertComponent(section.Accessory, path));
                case Discord.LabelComponent label:
                    ConversionGuard.Exact(label);
                    return new Fluxer.LabelComponent(label.Id, label.Label, label.Description,
                        label.Component is null ? null! : ConvertComponent(label.Component, path));
                case Discord.ButtonComponent button: return button.ToFluxer();
                case Discord.SelectMenuComponent menu: return menu.ToFluxer();
                case Discord.TextInputComponent input: return input.ToFluxer();
                case Discord.CheckboxComponent checkbox: return checkbox.ToFluxer();
                case Discord.CheckboxGroupComponent checkboxGroup: return checkboxGroup.ToFluxer();
                case Discord.RadioGroupComponent radioGroup: return radioGroup.ToFluxer();
                case Discord.FileUploadComponent upload: return upload.ToFluxer();
                case Discord.FileComponent file: return file.ToFluxer();
                case Discord.TextDisplayComponent display: return display.ToFluxer();
                case Discord.SeparatorComponent separator: return separator.ToFluxer();
                case Discord.ThumbnailComponent thumbnail: return thumbnail.ToFluxer();
                case Discord.MediaGalleryComponent gallery: return gallery.ToFluxer();
                case Discord.UnknownComponent unknown: return unknown.ToFluxer();
                default: throw new NotSupportedException($"Unsupported Discord component: {value.GetType().FullName}.");
            }
        }
        finally
        {
            path.Remove(value);
        }
    }
}
