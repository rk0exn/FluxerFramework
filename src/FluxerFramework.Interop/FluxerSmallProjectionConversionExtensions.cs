namespace FluxerFramework.Interop;

/// <summary>Explicitly selects a copy of only the declared interface values, including for richer implementations.</summary>
public enum FluxerInterfaceProjection
{
    DeclaredValues
}

/// <summary>Explicit projections whose result represents the declared interface contract, not the original concrete implementation.</summary>
public static class FluxerSmallProjectionConversionExtensions
{
    public static FluxerFramework.IRouteSegmentMatch ToFluxer(this Discord.IRouteSegmentMatch value, FluxerInterfaceProjection projection)
    {
        ArgumentNullException.ThrowIfNull(value);
        Check(projection);
        return new SegmentProjection(value.Value);
    }

    public static FluxerFramework.IRouteMatchContainer ToFluxer(this Discord.IRouteMatchContainer value, FluxerInterfaceProjection projection)
    {
        ArgumentNullException.ThrowIfNull(value);
        Check(projection);
        var target = new RouteProjection();
        target.SetSegmentMatches(value.SegmentMatches?.Select(segment => segment?.ToFluxer(projection)!).ToArray()!);
        return target;
    }

    /// <summary>Projects tag positions and values with explicit value and optional identity mapping.</summary>
    public static FluxerFramework.ITag ToFluxer(this Discord.ITag value, FluxerInterfaceProjection projection,
        Func<object, object> mapValue, Func<ulong, ulong>? mapKey = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(mapValue);
        Check(projection);
        return new FluxerFramework.Tag<object>(value.Type.ToFluxer(), value.Index, value.Length, mapKey is null ? value.Key : mapKey(value.Key),
            value.Value is null ? null! : mapValue(value.Value) ?? throw new FluxerMappingException("The tag value mapper returned null."));
    }

    /// <summary>Projects a message interaction using an explicit user mapper. Identity is copied unless mapId is supplied.</summary>
    public static FluxerFramework.IMessageInteraction ToFluxer(this Discord.IMessageInteraction value, FluxerInterfaceProjection projection,
        Func<Discord.IUser, FluxerFramework.IUser> mapUser, Func<ulong, ulong>? mapId = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(mapUser);
        Check(projection);
        return new FluxerFramework.MessageInteraction<FluxerFramework.IUser>(mapId is null ? value.Id : mapId(value.Id), value.Type.ToFluxer(), value.Name,
            value.User is null ? null! : mapUser(value.User) ?? throw new FluxerMappingException("The message-interaction user mapper returned null."));
    }

    private static void Check(FluxerInterfaceProjection projection)
    {
        if (projection != FluxerInterfaceProjection.DeclaredValues) throw new ArgumentOutOfRangeException(nameof(projection));
    }

    private sealed record SegmentProjection(string Value) : FluxerFramework.IRouteSegmentMatch;

    private sealed class RouteProjection : FluxerFramework.IRouteMatchContainer
    {
        public IEnumerable<FluxerFramework.IRouteSegmentMatch> SegmentMatches { get; private set; } = null!;
        public void SetSegmentMatches(IEnumerable<FluxerFramework.IRouteSegmentMatch> segmentMatches)
            => SegmentMatches = segmentMatches?.ToArray()!;
    }
}
