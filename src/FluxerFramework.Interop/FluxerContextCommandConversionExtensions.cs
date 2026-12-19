namespace FluxerFramework.Interop;

/// <summary>
/// Copies command-builder data; support for the corresponding command remains
/// dependent on the target Fluxer instance.
/// </summary>
public static class FluxerContextCommandConversionExtensions
{
    public static FluxerFramework.UserCommandBuilder ToFluxer(this Discord.UserCommandBuilder value)
    {
        ConversionGuard.Exact(value);
#pragma warning disable CS0618 // Preserve the upstream public DM-permission property.
        var result = new FluxerFramework.UserCommandBuilder
        {
            IsDefaultPermission = value.IsDefaultPermission,
            IsDMEnabled = value.IsDMEnabled,
            IsNsfw = value.IsNsfw,
            DefaultMemberPermissions = value.DefaultMemberPermissions?.ToFluxer(),
            IntegrationTypes = value.IntegrationTypes?.Select(static x => x.ToFluxer()).ToHashSet(),
            ContextTypes = value.ContextTypes?.Select(static x => x.ToFluxer()).ToHashSet()
        };
#pragma warning restore CS0618
        if (value.Name is not null) result.Name = value.Name;
        if (value.NameLocalizations is not null)
            LocalizationCopy.Copy(value.NameLocalizations, x => result.WithNameLocalizations(x), () => result.NameLocalizations);
        return result;
    }

    public static FluxerFramework.MessageCommandBuilder ToFluxer(this Discord.MessageCommandBuilder value)
    {
        ConversionGuard.Exact(value);
#pragma warning disable CS0618 // Preserve the upstream public DM-permission property.
        var result = new FluxerFramework.MessageCommandBuilder
        {
            IsDefaultPermission = value.IsDefaultPermission,
            IsDMEnabled = value.IsDMEnabled,
            IsNsfw = value.IsNsfw,
            DefaultMemberPermissions = value.DefaultMemberPermissions?.ToFluxer(),
            IntegrationTypes = value.IntegrationTypes?.Select(static x => x.ToFluxer()).ToHashSet(),
            ContextTypes = value.ContextTypes?.Select(static x => x.ToFluxer()).ToHashSet()
        };
#pragma warning restore CS0618
        if (value.Name is not null) result.Name = value.Name;
        if (value.NameLocalizations is not null)
            LocalizationCopy.Copy(value.NameLocalizations, x => result.WithNameLocalizations(x), () => result.NameLocalizations);
        return result;
    }
}
