using D = Discord.Rest;
using F = FluxerFramework.Rest;
using DS = Discord.WebSocket;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>Copies audit entries onto an explicitly supplied target client.</summary>
public static class FluxerAuditLogEntryConversionExtensions
{
    public static F.RestAuditLogEntry ToFluxer(this D.RestAuditLogEntry value, F.BaseDiscordClient targetClient,
        FluxerAuditLogDataMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(targetClient);
        return new(targetClient, value.Id, value.Action.ToFluxer(),
            value.Data is null ? null : value.Data.ToFluxer(mapping),
            Map(value.User, mapping?.User), value.Reason, null);
    }

    public static FS.SocketAuditLogEntry ToFluxer(this DS.SocketAuditLogEntry value, FS.DiscordSocketClient targetClient,
        FluxerSocketAuditLogMapping? mapping = null)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(targetClient);
        return new(targetClient, value.Id, value.Action.ToFluxer(),
            value.Data is null ? null : value.Data.ToFluxer(mapping),
            Map(value.User, mapping?.CachedUser), value.Reason, null);
    }

    /// <summary>
    /// Preserves standard REST/Socket entry kinds. Original entries do not expose a raw target,
    /// so the target's additional RawTargetId remains null. Unknown implementations require CustomEntry.
    /// </summary>
    public static FluxerFramework.IAuditLogEntry ToFluxer(this Discord.IAuditLogEntry value, F.BaseDiscordClient targetClient,
        FluxerAuditLogEntryMapping? mapping = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(targetClient);
        return value switch
        {
            D.RestAuditLogEntry rest when value.GetType() == typeof(D.RestAuditLogEntry)
                => rest.ToFluxer(targetClient, mapping?.Data),
            DS.SocketAuditLogEntry socket when value.GetType() == typeof(DS.SocketAuditLogEntry)
                => socket.ToFluxer(targetClient as FS.DiscordSocketClient ??
                    throw new FluxerMappingException("A Socket audit entry requires a target DiscordSocketClient."),
                    mapping?.Socket ?? mapping?.Data?.Socket),
            _ => mapping?.CustomEntry is not null
                ? mapping.CustomEntry(value) ?? throw new FluxerMappingException("The custom audit-entry mapper returned null.")
                : throw new NotSupportedException($"An explicit mapper is required for audit entry {value.GetType().FullName}.")
        };
    }

    private static TTarget? Map<TSource, TTarget>(TSource? value, Func<TSource, TTarget>? map)
        where TSource : class where TTarget : class
    {
        if (value is null) return null;
        if (map is null)
            throw new NotSupportedException($"An explicit mapper is required for audit-entry {typeof(TSource).Name} references.");
        return map(value) ?? throw new FluxerMappingException("The audit-entry user mapper returned null.");
    }
}

