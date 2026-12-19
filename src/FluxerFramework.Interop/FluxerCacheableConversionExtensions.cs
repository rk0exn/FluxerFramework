namespace FluxerFramework.Interop;

/// <summary>Converts cache wrappers using caller-supplied entity and ID mappings.</summary>
public static class FluxerCacheableConversionExtensions
{
    /// <summary>
    /// Copies the cache state and wraps the original deferred download. The converter
    /// must map the downloaded Discord entity to the desired Fluxer entity; IDs are
    /// never assumed to be the same between services.
    /// </summary>
    public static FluxerFramework.Cacheable<TTarget, TTargetId> ToFluxer<TSource, TSourceId, TTarget, TTargetId>(
        this Discord.Cacheable<TSource, TSourceId> value,
        Func<TSource, TTarget> convert, Func<TSourceId, TTargetId> mapId)
        where TSource : Discord.IEntity<TSourceId>
        where TSourceId : IEquatable<TSourceId>
        where TTarget : FluxerFramework.IEntity<TTargetId>
        where TTargetId : IEquatable<TTargetId>
    {
        ArgumentNullException.ThrowIfNull(convert);
        ArgumentNullException.ThrowIfNull(mapId);
        var cached = value.Value is null ? default! : convert(value.Value);
        return new(cached, mapId(value.Id), value.HasValue, async () =>
        {
            var downloaded = await value.DownloadAsync().ConfigureAwait(false);
            return downloaded is null ? default! : convert(downloaded);
        });
    }

    /// <summary>
    /// Converts the separate cached and downloadable entity types using explicit
    /// mappings, retaining the source wrapper's cache state and deferred download.
    /// </summary>
    public static FluxerFramework.Cacheable<TTargetCached, TTargetDownloaded, TTargetRelationship, TTargetId>
        ToFluxer<TSourceCached, TSourceDownloaded, TSourceRelationship, TSourceId,
            TTargetCached, TTargetDownloaded, TTargetRelationship, TTargetId>(
            this Discord.Cacheable<TSourceCached, TSourceDownloaded, TSourceRelationship, TSourceId> value,
            Func<TSourceCached, TTargetCached> convertCached,
            Func<TSourceDownloaded, TTargetDownloaded> convertDownloaded,
            Func<TSourceId, TTargetId> mapId)
        where TSourceCached : Discord.IEntity<TSourceId>, TSourceRelationship
        where TSourceDownloaded : Discord.IEntity<TSourceId>, TSourceRelationship
        where TSourceId : IEquatable<TSourceId>
        where TTargetCached : FluxerFramework.IEntity<TTargetId>, TTargetRelationship
        where TTargetDownloaded : FluxerFramework.IEntity<TTargetId>, TTargetRelationship
        where TTargetId : IEquatable<TTargetId>
    {
        ArgumentNullException.ThrowIfNull(convertCached);
        ArgumentNullException.ThrowIfNull(convertDownloaded);
        ArgumentNullException.ThrowIfNull(mapId);
        var cached = value.Value is null ? default! : convertCached(value.Value);
        return new(cached, mapId(value.Id), value.HasValue, async () =>
        {
            var downloaded = await value.DownloadAsync().ConfigureAwait(false);
            return downloaded is null ? default! : convertDownloaded(downloaded);
        });
    }
}
