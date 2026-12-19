namespace FluxerFramework.Interop;

/// <summary>Copies built message components, including their received data.</summary>
public static class FluxerBuiltComponentConversionExtensions
{
    public static FluxerFramework.MessageComponent ToFluxer(this Discord.MessageComponent value)
    {
        ConversionGuard.Exact(value);
        return new(ConvertChildren(value.Components, NewPath()));
    }

    public static FluxerFramework.IMessageComponent ToFluxer(this Discord.IMessageComponent value)
        => ConvertComponent(value, NewPath());

    public static FluxerFramework.ActionRowComponent ToFluxer(this Discord.ActionRowComponent value)
        => (FluxerFramework.ActionRowComponent)((Discord.IMessageComponent)value).ToFluxer();

    public static FluxerFramework.ContainerComponent ToFluxer(this Discord.ContainerComponent value)
        => (FluxerFramework.ContainerComponent)((Discord.IMessageComponent)value).ToFluxer();

    public static FluxerFramework.SectionComponent ToFluxer(this Discord.SectionComponent value)
        => (FluxerFramework.SectionComponent)((Discord.IMessageComponent)value).ToFluxer();

    public static FluxerFramework.LabelComponent ToFluxer(this Discord.LabelComponent value)
        => (FluxerFramework.LabelComponent)((Discord.IMessageComponent)value).ToFluxer();

    public static FluxerFramework.ButtonComponent ToFluxer(this Discord.ButtonComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Style.ToFluxer(), value.Label, value.Emote?.ToFluxer()!, value.CustomId, value.Url,
            value.IsDisabled, value.SkuId, value.Id);
    }

    public static FluxerFramework.SelectMenuComponent ToFluxer(this Discord.SelectMenuComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.Options?.Select(static option => option?.ToFluxer()!).ToList()!, value.Placeholder,
            value.MinValues, value.MaxValues, value.IsRequired, value.IsDisabled, value.Type.ToFluxer(), value.Id,
            value.ChannelTypes?.Select(static type => type.ToFluxer())!, value.DefaultValues?.Select(static item => item.ToFluxer())!);
    }

    public static FluxerFramework.SelectMenuOption ToFluxer(this Discord.SelectMenuOption value)
    {
        ConversionGuard.Exact(value);
        return new(value.Label, value.Value, value.Description, value.Emote?.ToFluxer()!, value.IsDefault);
    }

    public static FluxerFramework.TextInputComponent ToFluxer(this Discord.TextInputComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.CustomId, value.Label, value.Placeholder, value.MinLength, value.MaxLength,
            value.Style.ToFluxer(), value.Required, value.Value, value.Id);
    }

    public static FluxerFramework.CheckboxComponent ToFluxer(this Discord.CheckboxComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.CustomId, value.DefaultState);
    }

    public static FluxerFramework.CheckboxGroupComponent ToFluxer(this Discord.CheckboxGroupComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.CustomId, value.Options?.Select(static option => option.ToFluxer()).ToArray()!,
            value.MinValues, value.MaxValues, value.IsRequired);
    }

    public static FluxerFramework.CheckboxGroupOption ToFluxer(this Discord.CheckboxGroupOption value)
        => new(value.Value, value.Label, value.Description, value.DefaultState);

    public static FluxerFramework.RadioGroupComponent ToFluxer(this Discord.RadioGroupComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.CustomId, value.Options?.Select(static option => option.ToFluxer()).ToArray()!, value.IsRequired);
    }

    public static FluxerFramework.RadioGroupOption ToFluxer(this Discord.RadioGroupOption value)
        => new(value.Value, value.Label, value.Description, value.IsDefault);

    public static FluxerFramework.FileUploadComponent ToFluxer(this Discord.FileUploadComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.CustomId, value.MinValues, value.MaxValues, value.IsRequired, value.FileTypes?.ToArray()!);
    }

    public static FluxerFramework.FileComponent ToFluxer(this Discord.FileComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.File?.ToFluxer()!, value.IsSpoiler, value.Id, value.Name, value.Size);
    }

    public static FluxerFramework.TextDisplayComponent ToFluxer(this Discord.TextDisplayComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Content, value.Id);
    }

    public static FluxerFramework.SeparatorComponent ToFluxer(this Discord.SeparatorComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.IsDivider, value.Spacing?.ToFluxer(), value.Id);
    }

    public static FluxerFramework.ThumbnailComponent ToFluxer(this Discord.ThumbnailComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.Media?.ToFluxer()!, value.Description, value.IsSpoiler);
    }

    public static FluxerFramework.MediaGalleryComponent ToFluxer(this Discord.MediaGalleryComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Items?.Select(static item => item.ToFluxer()).ToArray()!, value.Id);
    }

    public static FluxerFramework.MediaGalleryItem ToFluxer(this Discord.MediaGalleryItem value)
        => new(value.Media?.ToFluxer()!, value.Description, value.IsSpoiler);

    public static FluxerFramework.UnfurledMediaItem ToFluxer(this Discord.UnfurledMediaItem value)
    {
        if (value is Discord.ResolvedUnfurledMediaItem resolved)
            return resolved.ToFluxer();
        ConversionGuard.Exact(value);
        return new(value.Url);
    }

    public static FluxerFramework.ResolvedUnfurledMediaItem ToFluxer(this Discord.ResolvedUnfurledMediaItem value)
    {
        ConversionGuard.Exact(value);
        return new(value.Url, value.ProxyUrl, value.Height, value.Width, value.ContentType, value.LoadingState.ToFluxer());
    }

    public static FluxerFramework.UnknownComponent ToFluxer(this Discord.UnknownComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.RawType, value.RawJson, value.Id);
    }

    private static HashSet<Discord.IMessageComponent> NewPath() => new(ReferenceEqualityComparer.Instance);

    private static List<FluxerFramework.IMessageComponent> ConvertChildren(IReadOnlyCollection<Discord.IMessageComponent> children,
        HashSet<Discord.IMessageComponent> path)
        => children?.Select(child => child is null ? null! : ConvertComponent(child, path)).ToList()!;

    private static FluxerFramework.IMessageComponent ConvertComponent(Discord.IMessageComponent value,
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
                    return new FluxerFramework.ActionRowComponent(ConvertChildren(row.Components, path), row.Id);
                case Discord.ContainerComponent container:
                    ConversionGuard.Exact(container);
                    return new FluxerFramework.ContainerComponent(ConvertChildren(container.Components, path), container.AccentColor?.ToFluxer(),
                        container.IsSpoiler, container.Id);
                case Discord.SectionComponent section:
                    ConversionGuard.Exact(section);
                    return new FluxerFramework.SectionComponent(section.Id, ConvertChildren(section.Components, path),
                        section.Accessory is null ? null! : ConvertComponent(section.Accessory, path));
                case Discord.LabelComponent label:
                    ConversionGuard.Exact(label);
                    return new FluxerFramework.LabelComponent(label.Id, label.Label, label.Description,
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
