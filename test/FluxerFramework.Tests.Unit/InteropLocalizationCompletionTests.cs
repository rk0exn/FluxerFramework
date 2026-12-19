#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using FluxerFramework.Interop;
using Xunit;
using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Tests;

public class InteropLocalizationCompletionTests
{
    [Fact]
    public void JsonProviderRetainsItsTypeAndClonesConfigurationWithMappedResourceDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "fluxer-localization-" + Guid.NewGuid().ToString("N"));
        var sourceDirectory = Path.Combine(directory, "source");
        var targetDirectory = Path.Combine(directory, "target");
        Directory.CreateDirectory(sourceDirectory);
        Directory.CreateDirectory(targetDirectory);
        try
        {
            File.WriteAllText(Path.Combine(sourceDirectory, "commands.ja.json"), "{\"command\":{\"name\":\"source\",\"description\":\"source description\"}}");
            File.WriteAllText(Path.Combine(targetDirectory, "commands.ja.json"), "{\"command\":{\"name\":\"target\",\"description\":\"target description\"}}");
            var source = new D.JsonLocalizationManager(sourceDirectory, "commands");
            var mapping = new FluxerLocalizationResourceMapping { JsonDirectory = _ => targetDirectory };
            var target = Assert.IsType<F.JsonLocalizationManager>(((D.ILocalizationManager)source).ToFluxer(mapping));
            Assert.NotSame(SourceRegex(source), TargetRegex(target));
            Assert.Equal(SourceRegex(source).ToString(), TargetRegex(target).ToString());
            Assert.False(TargetRegex(target).Options.HasFlag(RegexOptions.Compiled));
            Assert.Equal("target", target.GetAllNames(new[] { "command" }, default)["ja"]);
            Assert.Equal("target description", target.GetAllDescriptions(new[] { "command" }, default)["ja"]);
            File.WriteAllText(Path.Combine(sourceDirectory, "commands.ja.json"), "{}");
            Assert.Equal("target", target.GetAllNames(new[] { "command" }, default)["ja"]);
            Assert.IsType<F.JsonLocalizationManager>(new D.InteractionServiceConfig { LocalizationManager = source }.ToFluxer().LocalizationManager);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void ResxProviderRequiresResourceMappingAndClonesManagerOptionsAndCultures()
    {
        var culture = new CultureInfo("ja-JP");
        culture.NumberFormat.NumberDecimalSeparator = "!";
        var cultures = new[] { culture };
        var source = new D.ResxLocalizationManager("source.resources", typeof(InteropLocalizationCompletionTests).Assembly, cultures);
        SourceResources(source).IgnoreCase = true;
        var mapping = new FluxerLocalizationResourceMapping
        {
            ResourceAssembly = assembly => assembly,
            ResourceBaseName = _ => "FluxerFramework.Tests.Unit.LocalizationCompletionResources"
        };
        Assert.Throws<NotSupportedException>(() => ((D.ILocalizationManager)source).ToFluxer());
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(new FluxerLocalizationResourceMapping()));
        var target = Assert.IsType<F.ResxLocalizationManager>(((D.ILocalizationManager)source).ToFluxer(mapping));
        Assert.NotSame(SourceResources(source), TargetResources(target));
        Assert.True(TargetResources(target).IgnoreCase);
        Assert.NotSame(cultures, TargetCultures(target));
        var copiedCulture = Assert.Single(TargetCultures(target));
        Assert.NotSame(culture, copiedCulture);
        Assert.Equal("!", copiedCulture.NumberFormat.NumberDecimalSeparator);
        culture.NumberFormat.NumberDecimalSeparator = "?";
        cultures[0] = new CultureInfo("en-US");
        Assert.Equal("!", copiedCulture.NumberFormat.NumberDecimalSeparator);
        Assert.Equal("ja-JP", copiedCulture.Name);
        Assert.Equal("localized name", target.GetAllNames(new[] { "COMMAND" }, default)["ja-JP"]);
        Assert.Equal("localized description", target.GetAllDescriptions(new[] { "command" }, default)["ja-JP"]);
    }

    [Fact]
    public void ResxRejectsCustomResourceManagerAndRequiresCustomResourceSetTypeMapping()
    {
        var assembly = typeof(InteropLocalizationCompletionTests).Assembly;
        var source = new D.ResxLocalizationManager("source.resources", assembly, CultureInfo.InvariantCulture);
        var resources = new FluxerLocalizationResourceMapping { ResourceAssembly = value => value };
        SourceResources(source) = new CustomResourceManager();
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(resources));
        SourceResources(source) = new ResourceManager("source.resources", assembly, typeof(CustomResourceSet));
        Assert.Throws<NotSupportedException>(() => source.ToFluxer(resources));
        var mapped = source.ToFluxer(new FluxerLocalizationResourceMapping
        {
            ResourceAssembly = value => value,
            ResourceSetType = type => type
        });
        Assert.Equal(typeof(CustomResourceSet), TargetResources(mapped).ResourceSetType);
        Assert.True(Assert.Single(TargetCultures(mapped)).IsReadOnly);
    }

    [Fact]
    public void ResxRetainsNullLocaleState()
    {
        var source = new D.ResxLocalizationManager("source.resources", typeof(InteropLocalizationCompletionTests).Assembly, null!);
        var target = source.ToFluxer(new FluxerLocalizationResourceMapping { ResourceAssembly = value => value });
        Assert.Null(TargetCultures(target));
    }

    private sealed class CustomResourceManager : ResourceManager { }
    public sealed class CustomResourceSet : ResourceSet { }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_localeParserRegex")]
    private static extern ref Regex SourceRegex(D.JsonLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_localeParserRegex")]
    private static extern ref Regex TargetRegex(F.JsonLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_resourceManager")]
    private static extern ref ResourceManager SourceResources(D.ResxLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_resourceManager")]
    private static extern ref ResourceManager TargetResources(F.ResxLocalizationManager value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_supportedLocales")]
    private static extern ref IEnumerable<CultureInfo> TargetCultures(F.ResxLocalizationManager value);
}
