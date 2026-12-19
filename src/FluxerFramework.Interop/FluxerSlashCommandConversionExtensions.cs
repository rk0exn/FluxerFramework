namespace FluxerFramework.Interop;

/// <summary>Copies slash-command builder values independently of server feature support.</summary>
public static class FluxerSlashCommandConversionExtensions
{
    public static FluxerFramework.SlashCommandBuilder ToFluxer(this Discord.SlashCommandBuilder value)
        => value.ToFluxer(MapDefaultChoice);

    /// <summary>Copies a command and explicitly maps its non-null choice values.</summary>
    public static FluxerFramework.SlashCommandBuilder ToFluxer(this Discord.SlashCommandBuilder value, Func<object, object> mapChoice)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapChoice);
#pragma warning disable CS0618 // Preserve the upstream public DM-permission property.
        var result = new FluxerFramework.SlashCommandBuilder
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
        if (value.Description is not null) result.Description = value.Description;
        if (value.NameLocalizations is not null)
            LocalizationCopy.Copy(value.NameLocalizations, x => result.WithNameLocalizations(x), () => result.NameLocalizations);
        if (value.DescriptionLocalizations is not null)
            LocalizationCopy.Copy(value.DescriptionLocalizations, x => result.WithDescriptionLocalizations(x), () => result.DescriptionLocalizations);
        if (value.Options is not null)
        {
            result.Options = [];
            var ancestors = new HashSet<Discord.SlashCommandOptionBuilder>(ReferenceEqualityComparer.Instance);
            foreach (var option in value.Options)
                result.Options.Add(option is null ? null! : ConvertOption(option, ancestors, mapChoice));
        }
        return result;
    }

    public static FluxerFramework.SlashCommandOptionBuilder ToFluxer(this Discord.SlashCommandOptionBuilder value)
        => value.ToFluxer(MapDefaultChoice);

    /// <summary>Copies an option graph and explicitly maps its non-null choice values.</summary>
    public static FluxerFramework.SlashCommandOptionBuilder ToFluxer(this Discord.SlashCommandOptionBuilder value, Func<object, object> mapChoice)
    {
        ArgumentNullException.ThrowIfNull(mapChoice);
        return ConvertOption(value, new HashSet<Discord.SlashCommandOptionBuilder>(ReferenceEqualityComparer.Instance), mapChoice);
    }

    public static FluxerFramework.ApplicationCommandOptionChoiceProperties ToFluxer(this Discord.ApplicationCommandOptionChoiceProperties value)
        => value.ToFluxer(MapDefaultChoice);

    /// <summary>Copies a choice using an explicit mapping for its non-null value.</summary>
    public static FluxerFramework.ApplicationCommandOptionChoiceProperties ToFluxer(this Discord.ApplicationCommandOptionChoiceProperties value, Func<object, object> mapValue)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapValue);
        var result = new FluxerFramework.ApplicationCommandOptionChoiceProperties
        {
            Name = value.Name,
            Value = value.Value is null ? null : mapValue(value.Value)
                ?? throw new FluxerMappingException("The command choice mapper returned null for a non-null value."),
            NameLocalizations = value.NameLocalizations is null ? null! : new Dictionary<string, string>()
        };
        if (value.NameLocalizations is not null)
            foreach (var entry in value.NameLocalizations) result.NameLocalizations.Add(entry.Key, entry.Value);
        return result;
    }

    private static object MapDefaultChoice(object value)
    {
        // A boxed Discord enum has a different CLR identity from a Fluxer enum.
        if (value.GetType().IsEnum)
            throw new NotSupportedException("Map an enum-valued command choice explicitly before conversion.");
        return value;
    }

    private static FluxerFramework.SlashCommandOptionBuilder ConvertOption(Discord.SlashCommandOptionBuilder value,
        HashSet<Discord.SlashCommandOptionBuilder> ancestors, Func<object, object> mapChoice)
    {
        ConversionGuard.Exact(value);
        if (!ancestors.Add(value)) throw new NotSupportedException("A cyclic Discord slash-command option graph cannot be converted.");
        try
        {
            var result = new FluxerFramework.SlashCommandOptionBuilder
            {
                Name = value.Name, Description = value.Description, Type = value.Type.ToFluxer(),
                IsDefault = value.IsDefault, IsRequired = value.IsRequired, IsAutocomplete = value.IsAutocomplete,
                MinValue = value.MinValue, MaxValue = value.MaxValue, MinLength = value.MinLength, MaxLength = value.MaxLength,
                Choices = value.Choices?.Select(choice => choice is null ? null! : choice.ToFluxer(mapChoice)).ToList(),
                ChannelTypes = value.ChannelTypes?.Select(static channel => channel.ToFluxer()).ToList()
            };
            if (value.NameLocalizations is not null)
                LocalizationCopy.Copy(value.NameLocalizations, x => result.WithNameLocalizations(x), () => result.NameLocalizations);
            if (value.DescriptionLocalizations is not null)
                LocalizationCopy.Copy(value.DescriptionLocalizations, x => result.WithDescriptionLocalizations(x), () => result.DescriptionLocalizations);
            if (value.Options is not null)
                result.Options = value.Options.Select(option => option is null ? null! : ConvertOption(option, ancestors, mapChoice)).ToList();
            return result;
        }
        finally { ancestors.Remove(value); }
    }
}
