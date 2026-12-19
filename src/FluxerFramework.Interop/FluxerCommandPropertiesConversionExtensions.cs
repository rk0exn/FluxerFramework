namespace FluxerFramework.Interop;

/// <summary>Copies detached application command and autocomplete data.</summary>
public static class FluxerCommandPropertiesConversionExtensions
{
    public static FluxerFramework.ApplicationCommandProperties ToFluxer(this Discord.ApplicationCommandProperties value,
        Func<object, object>? mapChoice = null) => value switch
    {
        Discord.SlashCommandProperties slash => slash.ToFluxer(mapChoice),
        Discord.UserCommandProperties user => user.ToFluxer(),
        Discord.MessageCommandProperties message => message.ToFluxer(),
        null => throw new ArgumentNullException(nameof(value)),
        _ => throw new NotSupportedException($"Unsupported Discord command properties: {value.GetType().FullName}.")
    };

    public static FluxerFramework.UserCommandProperties ToFluxer(this Discord.UserCommandProperties value)
    {
        ConversionGuard.Exact(value);
        return CopyCommon(value, new FluxerFramework.UserCommandProperties());
    }

    public static FluxerFramework.MessageCommandProperties ToFluxer(this Discord.MessageCommandProperties value)
    {
        ConversionGuard.Exact(value);
        return CopyCommon(value, new FluxerFramework.MessageCommandProperties());
    }

    public static FluxerFramework.SlashCommandProperties ToFluxer(this Discord.SlashCommandProperties value,
        Func<object, object>? mapChoice = null)
    {
        ConversionGuard.Exact(value);
        var path = new HashSet<Discord.ApplicationCommandOptionProperties>(ReferenceEqualityComparer.Instance);
        return CopyCommon(value, new FluxerFramework.SlashCommandProperties
        {
            Description = value.Description.ToFluxer(static description => description),
            Options = value.Options.ToFluxer(options => ConvertOptions(options, path, mapChoice))
        });
    }

    public static FluxerFramework.ApplicationCommandOptionProperties ToFluxer(this Discord.ApplicationCommandOptionProperties value,
        Func<object, object>? mapChoice = null)
        => ConvertOption(value, new HashSet<Discord.ApplicationCommandOptionProperties>(ReferenceEqualityComparer.Instance), mapChoice);

    public static FluxerFramework.AutocompleteResult ToFluxer(this Discord.AutocompleteResult value, Func<object, object>? mapValue = null)
    {
        ConversionGuard.Exact(value);
        var target = new FluxerFramework.AutocompleteResult();
        if (value.Name is not null) target.Name = value.Name;
        if (value.Value is not null) target.Value = MapValue(value.Value, mapValue);
        return target;
    }

    public static FluxerFramework.AutocompleteOption ToFluxer(this Discord.AutocompleteOption value, Func<object, object>? mapValue = null)
    {
        ConversionGuard.Exact(value);
        return new(value.Type.ToFluxer(), value.Name, value.Value is null ? null! : MapValue(value.Value, mapValue), value.Focused);
    }

    private static T CopyCommon<T>(Discord.ApplicationCommandProperties value, T target) where T : FluxerFramework.ApplicationCommandProperties
    {
        target.Name = value.Name.ToFluxer(static name => name);
        target.IsDefaultPermission = value.IsDefaultPermission.ToFluxer(static isDefault => isDefault);
        target.IsDMEnabled = value.IsDMEnabled.ToFluxer(static enabled => enabled);
        target.IsNsfw = value.IsNsfw.ToFluxer(static nsfw => nsfw);
        target.DefaultMemberPermissions = value.DefaultMemberPermissions.ToFluxer(static permissions => permissions.ToFluxer());
        target.IntegrationTypes = value.IntegrationTypes.ToFluxer(static types => types?.Select(static type => type.ToFluxer()).ToHashSet()!);
        target.ContextTypes = value.ContextTypes.ToFluxer(static types => types?.Select(static type => type.ToFluxer()).ToHashSet()!);
        target.NameLocalizations = CopyLocalizations(value.NameLocalizations);
        target.DescriptionLocalizations = CopyLocalizations(value.DescriptionLocalizations);
        return target;
    }

    private static List<FluxerFramework.ApplicationCommandOptionProperties> ConvertOptions(List<Discord.ApplicationCommandOptionProperties>? options,
        HashSet<Discord.ApplicationCommandOptionProperties> path, Func<object, object>? mapChoice)
        => options?.Select(option => option is null ? null! : ConvertOption(option, path, mapChoice)).ToList()!;

    private static FluxerFramework.ApplicationCommandOptionProperties ConvertOption(Discord.ApplicationCommandOptionProperties value,
        HashSet<Discord.ApplicationCommandOptionProperties> path, Func<object, object>? mapChoice)
    {
        ConversionGuard.Exact(value);
        if (!path.Add(value))
            throw new NotSupportedException("A cyclic Discord command option graph cannot be converted.");

        try
        {
            var target = new FluxerFramework.ApplicationCommandOptionProperties
            {
                Type = value.Type.ToFluxer(),
                IsDefault = value.IsDefault,
                IsRequired = value.IsRequired,
                IsAutocomplete = value.IsAutocomplete,
                MinValue = value.MinValue,
                MaxValue = value.MaxValue,
                MinLength = value.MinLength,
                MaxLength = value.MaxLength,
                Choices = value.Choices?.Select(choice => choice is null ? null! :
                    mapChoice is null ? choice.ToFluxer() : choice.ToFluxer(mapChoice)).ToList()!,
                Options = ConvertOptions(value.Options, path, mapChoice),
                ChannelTypes = value.ChannelTypes?.Select(static type => type.ToFluxer()).ToList()!,
                NameLocalizations = CopyLocalizations(value.NameLocalizations),
                DescriptionLocalizations = CopyLocalizations(value.DescriptionLocalizations)
            };
            if (value.Name is not null) target.Name = value.Name;
            if (value.Description is not null) target.Description = value.Description;
            return target;
        }
        finally
        {
            path.Remove(value);
        }
    }

    private static object MapValue(object value, Func<object, object>? mapValue)
    {
        if (mapValue is not null)
            return mapValue(value) ?? throw new FluxerMappingException("The autocomplete mapper returned null for a non-null value.");
        if (value is string or bool or byte or sbyte or short or ushort or int or uint or long or ulong or float or double or decimal)
            return value;
        throw new NotSupportedException("An explicit mapper is required for this autocomplete value type.");
    }

    private static Dictionary<string, string> CopyLocalizations(IEnumerable<KeyValuePair<string, string>>? value)
        => value switch
        {
            null => null!,
            Dictionary<string, string> dictionary => new(dictionary, dictionary.Comparer),
            _ => new(value)
        };
}
