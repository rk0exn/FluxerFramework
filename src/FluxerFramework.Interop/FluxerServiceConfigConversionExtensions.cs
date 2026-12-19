namespace FluxerFramework.Interop;

/// <summary>Copies command service configurations and adapts localization lookups.</summary>
public static class FluxerServiceConfigConversionExtensions
{
    private static readonly Discord.Interactions.RestResponseCallback DefaultSourceResponseCallback =
        new Discord.Interactions.InteractionServiceConfig().RestResponseCallback;

    /// <summary>Copies command parser settings, including an independent quotation alias map.</summary>
    public static FluxerFramework.Commands.CommandServiceConfig ToFluxer(this Discord.Commands.CommandServiceConfig value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            DefaultRunMode = value.DefaultRunMode.ToFluxer(),
            SeparatorChar = value.SeparatorChar,
            CaseSensitiveCommands = value.CaseSensitiveCommands,
            LogLevel = value.LogLevel.ToFluxer(),
            ThrowOnError = value.ThrowOnError,
            QuotationMarkAliasMap = value.QuotationMarkAliasMap is null ? null! : new(value.QuotationMarkAliasMap, value.QuotationMarkAliasMap.Comparer),
            IgnoreExtraArgs = value.IgnoreExtraArgs
        };
    }

    /// <summary>
    /// Copies compatibility interaction service settings. Custom response callbacks require
    /// an explicit mapper because their original context belongs to Discord. The default
    /// no-op callback and null remain a no-op and null respectively. Built-in JSON localization
    /// providers are copied; RESX resources require explicit destination resource mapping.
    /// Custom localization providers retain their existing shared lookup adapter semantics.
    /// </summary>
    public static FluxerFramework.Interactions.InteractionServiceConfig ToFluxer(this Discord.Interactions.InteractionServiceConfig value,
        Func<Discord.Interactions.RestResponseCallback, FluxerFramework.Interactions.RestResponseCallback>? mapResponseCallback = null,
        Func<Discord.Interactions.ILocalizationManager, FluxerFramework.Interactions.ILocalizationManager>? mapLocalizationManager = null)
    {
        ConversionGuard.Exact(value);
        var result = new FluxerFramework.Interactions.InteractionServiceConfig
        {
            LogLevel = value.LogLevel.ToFluxer(),
            DefaultRunMode = value.DefaultRunMode.ToFluxer(),
            ThrowOnError = value.ThrowOnError,
            InteractionCustomIdDelimiters = value.InteractionCustomIdDelimiters?.ToArray()!,
            WildCardExpression = value.WildCardExpression,
            UseCompiledLambda = value.UseCompiledLambda,
            EnableAutocompleteHandlers = value.EnableAutocompleteHandlers,
            AutoServiceScopes = value.AutoServiceScopes,
            ExitOnMissingModalField = value.ExitOnMissingModalField
        };
        if (value.LocalizationManager is null)
            result.LocalizationManager = null!;
        else if (mapLocalizationManager is not null)
            result.LocalizationManager = mapLocalizationManager(value.LocalizationManager)
                ?? throw new InvalidOperationException("The localization provider mapper returned null for a non-null source provider.");
        else
            result.LocalizationManager = value.LocalizationManager.ToFluxer();
        if (value.RestResponseCallback is null)
            result.RestResponseCallback = null!;
        else if (mapResponseCallback is not null)
            result.RestResponseCallback = mapResponseCallback(value.RestResponseCallback)
                ?? throw new InvalidOperationException("The response callback mapper returned null for a non-null source callback.");
        else if (!value.RestResponseCallback.Equals(DefaultSourceResponseCallback))
            throw new NotSupportedException("A custom interaction response callback requires an explicit callback mapper for Fluxer contexts.");
        return result;
    }

    /// <summary>Preserves the baseline command execution mode value.</summary>
    public static FluxerFramework.Commands.RunMode ToFluxer(this Discord.Commands.RunMode value) => (FluxerFramework.Commands.RunMode)(int)value;

    /// <summary>Preserves the baseline compatibility interaction execution mode value.</summary>
    public static FluxerFramework.Interactions.RunMode ToFluxer(this Discord.Interactions.RunMode value) => (FluxerFramework.Interactions.RunMode)(int)value;

    /// <summary>Preserves the baseline localization target value.</summary>
    public static FluxerFramework.Interactions.LocalizationTarget ToFluxer(this Discord.Interactions.LocalizationTarget value)
        => (FluxerFramework.Interactions.LocalizationTarget)(int)value;

    /// <summary>
    /// Copies built-in providers, preserving their concrete types. For custom providers, lookup calls,
    /// state, BCL input key lists and result dictionaries remain shared to preserve custom behavior.
    /// </summary>
    public static FluxerFramework.Interactions.ILocalizationManager ToFluxer(this Discord.Interactions.ILocalizationManager value,
        FluxerLocalizationResourceMapping? resources = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value switch
        {
            Discord.Interactions.JsonLocalizationManager json => json.ToFluxer(resources),
            Discord.Interactions.ResxLocalizationManager resx => resx.ToFluxer(resources ??
                throw new NotSupportedException("RESX localization requires explicit destination resource mapping.")),
            _ => new LocalizationAdapter(value)
        };
    }

    private sealed class LocalizationAdapter(Discord.Interactions.ILocalizationManager source) : FluxerFramework.Interactions.ILocalizationManager
    {
        public IDictionary<string, string> GetAllNames(IList<string> key, FluxerFramework.Interactions.LocalizationTarget destinationType)
            => source.GetAllNames(key, (Discord.Interactions.LocalizationTarget)(int)destinationType);

        public IDictionary<string, string> GetAllDescriptions(IList<string> key, FluxerFramework.Interactions.LocalizationTarget destinationType)
            => source.GetAllDescriptions(key, (Discord.Interactions.LocalizationTarget)(int)destinationType);
    }
}
