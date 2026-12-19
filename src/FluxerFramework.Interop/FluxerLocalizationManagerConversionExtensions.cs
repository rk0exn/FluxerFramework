using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

/// <summary>Explicit destination dependencies for built-in localization providers.</summary>
public sealed class FluxerLocalizationResourceMapping
{
    /// <summary>Maps the JSON directory. If absent, the original external directory remains the lookup location.</summary>
    public Func<string, string>? JsonDirectory { get; init; }
    public Func<string, string>? JsonFileName { get; init; }
    /// <summary>Required for assembly-backed RESX resources, even when selecting the same application assembly.</summary>
    public Func<Assembly, Assembly>? ResourceAssembly { get; init; }
    public Func<string, string>? ResourceBaseName { get; init; }
    /// <summary>Required only when the original ResourceManager uses a custom resource-set type.</summary>
    public Func<Type, Type>? ResourceSetType { get; init; }
    /// <summary>Optionally maps a custom culture implementation. Standard CultureInfo values are cloned.</summary>
    public Func<CultureInfo, CultureInfo>? Culture { get; init; }
}

/// <summary>Copies built-in localization provider state without retaining the original provider instance.</summary>
public static class FluxerLocalizationManagerConversionExtensions
{
    /// <summary>Copies JSON lookup configuration. External JSON files are read on demand at the selected directory.</summary>
    public static F.JsonLocalizationManager ToFluxer(this D.JsonLocalizationManager value, FluxerLocalizationResourceMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        var path = Map(JsonPath(value), mapping?.JsonDirectory, "JSON directory");
        var name = Map(JsonName(value), mapping?.JsonFileName, "JSON file name");
        var result = new F.JsonLocalizationManager(path, name);
        var sourceRegex = JsonRegex(value);
        if (sourceRegex is not null && sourceRegex.GetType() != typeof(Regex))
            throw new NotSupportedException("A custom locale Regex implementation requires a dedicated localization provider adapter.");
        // RegexOptions.Compiled affects only execution strategy and cannot be used
        // by the target's NativeAOT-safe provider; matching options/timeouts remain.
        TargetJsonRegex(result) = sourceRegex is null ? null! : new Regex(sourceRegex.ToString(),
            sourceRegex.Options & ~RegexOptions.Compiled, sourceRegex.MatchTimeout);
        return result;
    }

    /// <summary>Creates an independent ResourceManager with explicitly selected destination assembly/type dependencies.</summary>
    public static F.ResxLocalizationManager ToFluxer(this D.ResxLocalizationManager value, FluxerLocalizationResourceMapping mapping)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapping);
        var source = SourceResources(value);
        if (source is not null && source.GetType() != typeof(ResourceManager))
            throw new NotSupportedException("A custom ResourceManager requires an application-specific localization provider adapter.");
        var locales = SourceLocales(value)?.Select(locale => CloneCulture(locale, mapping.Culture)).ToArray()!;
        if (source is null)
        {
            var empty = new F.ResxLocalizationManager("unused", typeof(F.ResxLocalizationManager).Assembly, locales);
            TargetResources(empty) = null!;
            TargetLocales(empty) = locales;
            return empty;
        }
        var sourceAssembly = ResourceAssembly(source) ?? throw new NotSupportedException("File-based or assembly-less RESX resources require a dedicated provider adapter.");
        if (mapping.ResourceAssembly is null)
            throw new NotSupportedException("RESX localization requires an explicit destination resource assembly mapping.");
        var assembly = mapping.ResourceAssembly(sourceAssembly) ?? throw new FluxerMappingException("The resource assembly mapper returned null.");
        var baseName = Map(source.BaseName, mapping.ResourceBaseName, "resource base name");
        var targetResources = new ResourceManager(baseName, assembly) { IgnoreCase = source.IgnoreCase };
        if (source.ResourceSetType != targetResources.ResourceSetType)
        {
            if (mapping.ResourceSetType is null)
                throw new NotSupportedException("A custom resource-set type requires an explicit destination type mapping.");
            var setType = mapping.ResourceSetType(source.ResourceSetType)
                ?? throw new FluxerMappingException("The resource-set type mapper returned null.");
            targetResources = new ResourceManager(baseName, assembly, setType) { IgnoreCase = source.IgnoreCase };
        }
        // Preserve explicitly configured fallback behavior as well as public options.
        TargetFallback(targetResources, SourceFallback(source));
        var result = new F.ResxLocalizationManager(baseName, assembly, locales);
        TargetResources(result) = targetResources;
        TargetLocales(result) = locales;
        return result;
    }

    private static string Map(string value, Func<string, string>? mapper, string name)
        => mapper is null ? value : mapper(value) ?? throw new FluxerMappingException($"The {name} mapper returned null.");

    private static CultureInfo CloneCulture(CultureInfo? culture, Func<CultureInfo, CultureInfo>? mapper)
    {
        if (culture is null) return null!;
        if (mapper is not null) return mapper(culture) ?? throw new FluxerMappingException("The culture mapper returned null.");
        if (culture.GetType() != typeof(CultureInfo)) throw new NotSupportedException("A custom culture implementation requires an explicit culture mapper.");
        var clone = (CultureInfo)culture.Clone();
        return culture.IsReadOnly ? CultureInfo.ReadOnly(clone) : clone;
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_basePath")]
    private static extern ref string JsonPath(D.JsonLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_fileName")]
    private static extern ref string JsonName(D.JsonLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_localeParserRegex")]
    private static extern ref Regex JsonRegex(D.JsonLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_localeParserRegex")]
    private static extern ref Regex TargetJsonRegex(F.JsonLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_resourceManager")]
    private static extern ref ResourceManager SourceResources(D.ResxLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_supportedLocales")]
    private static extern ref IEnumerable<CultureInfo> SourceLocales(D.ResxLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_resourceManager")]
    private static extern ref ResourceManager TargetResources(F.ResxLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_supportedLocales")]
    private static extern ref IEnumerable<CultureInfo> TargetLocales(F.ResxLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "MainAssembly")]
    private static extern ref Assembly ResourceAssembly(ResourceManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_FallbackLocation")]
    private static extern UltimateResourceFallbackLocation SourceFallback(ResourceManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_FallbackLocation")]
    private static extern void TargetFallback(ResourceManager value, UltimateResourceFallbackLocation location);
}
