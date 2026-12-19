namespace FluxerFramework.Interop;

/// <summary>Maps application-defined audit info models through their empty public marker contract.</summary>
public static class FluxerAuditLogInfoModelConversionExtensions
{
    /// <summary>
    /// Maps an audit info model explicitly. IAuditLogInfoModel exposes no readable state and the pinned SDK
    /// has no public standard implementation; this overload does not infer or automatically copy model fields.
    /// Internal API DTOs are outside this public contract and are never inspected through reflection.
    /// </summary>
    public static FluxerFramework.IAuditLogInfoModel ToFluxer(this Discord.IAuditLogInfoModel value,
        Func<Discord.IAuditLogInfoModel, FluxerFramework.IAuditLogInfoModel> map)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(map);
        return map(value) ?? throw new FluxerMappingException("The audit info-model mapper returned null.");
    }
}

