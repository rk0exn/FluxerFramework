namespace FluxerFramework.Interop;

public static partial class DiscordAdditionalConversionExtensions
{
    public static FluxerFramework.ComponentBuilderV2 ToFluxer(this Discord.ComponentBuilderV2 value)
    {
        ConversionGuard.Exact(value);
        var ancestors = new HashSet<Discord.IMessageComponentBuilder>(ReferenceEqualityComparer.Instance);
        return new()
        {
            Components = value.Components.Select(item => item is null ? null! : ConvertComponent(item, ancestors)).ToList()
        };
    }

    public static FluxerFramework.ContainerBuilder ToFluxer(this Discord.ContainerBuilder value)
        => (FluxerFramework.ContainerBuilder)((Discord.IMessageComponentBuilder)value).ToFluxer();

    public static FluxerFramework.SectionBuilder ToFluxer(this Discord.SectionBuilder value)
        => (FluxerFramework.SectionBuilder)((Discord.IMessageComponentBuilder)value).ToFluxer();

    public static FluxerFramework.LabelBuilder ToFluxer(this Discord.LabelBuilder value)
        => (FluxerFramework.LabelBuilder)((Discord.IMessageComponentBuilder)value).ToFluxer();

    public static FluxerFramework.CheckboxGroupBuilder ToFluxer(this Discord.CheckboxGroupBuilder value)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.CheckboxGroupBuilder
        {
            Id = value.Id, CustomId = value.CustomId, MinValues = value.MinValues,
            MaxValues = value.MaxValues, IsRequired = value.IsRequired
        };
        if (value.Options is null) result.Options = null!;
        else result.Options.AddRange(value.Options.Select(static item => item.ToFluxer()));
        return result;
    }

    public static FluxerFramework.RadioGroupBuilder ToFluxer(this Discord.RadioGroupBuilder value)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.RadioGroupBuilder { Id = value.Id, CustomId = value.CustomId, IsRequired = value.IsRequired };
        if (value.Options is null) result.Options = null!;
        else result.Options.AddRange(value.Options.Select(static item => item.ToFluxer()));
        return result;
    }

    public static FluxerFramework.FileComponentBuilder ToFluxer(this Discord.FileComponentBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { Id = value.Id, File = value.File.ToFluxer(), IsSpoiler = value.IsSpoiler };
    }

    public static FluxerFramework.ThumbnailBuilder ToFluxer(this Discord.ThumbnailBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { Id = value.Id, Media = value.Media.ToFluxer(), Description = value.Description, IsSpoiler = value.IsSpoiler };
    }

    public static FluxerFramework.MediaGalleryBuilder ToFluxer(this Discord.MediaGalleryBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { Id = value.Id, Items = value.Items?.Select(static item => item.ToFluxer()).ToList()! };
    }

    private static FluxerFramework.IMessageComponentBuilder ConvertComponent(Discord.IMessageComponentBuilder value,
        HashSet<Discord.IMessageComponentBuilder> ancestors)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!ancestors.Add(value))
            throw new NotSupportedException("A cyclic Discord component builder graph cannot be converted.");
        try
        {
            switch (value)
            {
                case Discord.ButtonBuilder button: return button.ToFluxer();
                case Discord.SelectMenuBuilder menu: return menu.ToFluxer();
                case Discord.TextInputBuilder text: return text.ToFluxer();
                case Discord.CheckboxBuilder checkbox: return checkbox.ToFluxer();
                case Discord.CheckboxGroupBuilder group: return group.ToFluxer();
                case Discord.RadioGroupBuilder radio: return radio.ToFluxer();
                case Discord.FileUploadComponentBuilder upload: return upload.ToFluxer();
                case Discord.TextDisplayBuilder display: return display.ToFluxer();
                case Discord.SeparatorBuilder separator: return separator.ToFluxer();
                case Discord.FileComponentBuilder file: return file.ToFluxer();
                case Discord.ThumbnailBuilder thumbnail: return thumbnail.ToFluxer();
                case Discord.MediaGalleryBuilder gallery: return gallery.ToFluxer();
                case Discord.ActionRowBuilder row:
                    ConversionGuard.Exact(row);
                    return new FluxerFramework.ActionRowBuilder
                    {
                        Id = row.Id,
                        Components = row.Components.Select(item => item is null ? null! : ConvertComponent(item, ancestors)).ToList()
                    };
                case Discord.ContainerBuilder container:
                    ConversionGuard.Exact(container);
                    return new FluxerFramework.ContainerBuilder
                    {
                        Id = container.Id, AccentColor = container.AccentColor?.ToFluxer(), IsSpoiler = container.IsSpoiler,
                        Components = container.Components.Select(item => item is null ? null! : ConvertComponent(item, ancestors)).ToList()
                    };
                case Discord.SectionBuilder section:
                    ConversionGuard.Exact(section);
                    return new FluxerFramework.SectionBuilder
                    {
                        Id = section.Id,
                        Accessory = section.Accessory is null ? null! : ConvertComponent(section.Accessory, ancestors),
                        Components = section.Components.Select(item => item is null ? null! : ConvertComponent(item, ancestors)).ToList()
                    };
                case Discord.LabelBuilder label:
                    ConversionGuard.Exact(label);
                    return new FluxerFramework.LabelBuilder
                    {
                        Id = label.Id, Label = label.Label, Description = label.Description,
                        Component = label.Component is null ? null! : ConvertComponent(label.Component, ancestors)
                    };
                default:
                    throw new NotSupportedException($"Unsupported Discord component builder: {value.GetType().FullName}.");
            }
        }
        finally { ancestors.Remove(value); }
    }
}
