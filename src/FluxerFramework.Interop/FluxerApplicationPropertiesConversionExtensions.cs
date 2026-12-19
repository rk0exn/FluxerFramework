namespace FluxerFramework.Interop;

/// <summary>Copies detached application settings without contacting either service.</summary>
public static class FluxerApplicationPropertiesConversionExtensions
{
    public static FluxerFramework.ApplicationInstallParams ToFluxer(this Discord.ApplicationInstallParams value)
    {
        ConversionGuard.Exact(value);
        return new(value.Scopes?.ToArray()!, value.Permission.ToFluxer());
    }

    public static FluxerFramework.ModifyApplicationProperties ToFluxer(this Discord.ModifyApplicationProperties value)
    {
        ConversionGuard.Exact(value);
        var target = new FluxerFramework.ModifyApplicationProperties
        {
            InteractionsEndpointUrl = value.InteractionsEndpointUrl.ToFluxer(static url => url),
            RoleConnectionsEndpointUrl = value.RoleConnectionsEndpointUrl.ToFluxer(static url => url),
            Description = value.Description.ToFluxer(static description => description),
            Tags = value.Tags.ToFluxer(static tags => tags?.ToArray()!),
            CustomInstallUrl = value.CustomInstallUrl.ToFluxer(static url => url),
            InstallParams = value.InstallParams.ToFluxer(static install => install?.ToFluxer()!),
            Flags = value.Flags.ToFluxer(static flags => flags.ToFluxer()),
            IntegrationTypesConfig = value.IntegrationTypesConfig.ToFluxer(static config =>
                config?.ToDictionary(static entry => entry.Key.ToFluxer(), static entry => entry.Value?.ToFluxer()!)!)
        };
        (target.Icon, target.CoverImage) = FluxerManagementPropertiesConversionExtensions.CopyImagePair(value.Icon, value.CoverImage);
        return target;
    }

    public static FluxerFramework.RoleConnection ToFluxer(this Discord.RoleConnection value)
    {
        ConversionGuard.Exact(value);
        return new(value.PlatformName, value.PlatformUsername, CopyDictionary(value.Metadata));
    }

    public static FluxerFramework.RoleConnectionProperties ToFluxer(this Discord.RoleConnectionProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            PlatformName = value.PlatformName,
            PlatformUsername = value.PlatformUsername,
            Metadata = CopyDictionary(value.Metadata)
        };
    }

    public static FluxerFramework.RoleConnectionMetadata ToFluxer(this Discord.RoleConnectionMetadata value)
    {
        ConversionGuard.Exact(value);
        return new(value.Type.ToFluxer(), value.Key, value.Name, value.Description,
            CopyDictionary(value.NameLocalizations), CopyDictionary(value.DescriptionLocalizations));
    }

    public static FluxerFramework.RoleConnectionMetadataProperties ToFluxer(this Discord.RoleConnectionMetadataProperties value)
    {
        ConversionGuard.Exact(value);
        var target = new FluxerFramework.RoleConnectionMetadataProperties { Type = value.Type.ToFluxer() };
        if (value.Key is not null) target.Key = value.Key;
        if (value.Name is not null) target.Name = value.Name;
        if (value.Description is not null) target.Description = value.Description;
        target.NameLocalizations = CopyDictionary(value.NameLocalizations);
        target.DescriptionLocalizations = CopyDictionary(value.DescriptionLocalizations);
        return target;
    }

    private static Dictionary<string, string> CopyDictionary(IReadOnlyDictionary<string, string>? value)
        => value switch
        {
            null => null!,
            Dictionary<string, string> dictionary => new(dictionary, dictionary.Comparer),
            _ => new(value)
        };
}
