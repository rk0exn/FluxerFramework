namespace Fluxer.Interop;

/// <summary>Mappings for nested audit data and application-defined audit entries.</summary>
public sealed class FluxerAuditLogEntryMapping
{
    public FluxerAuditLogDataMapping? Data { get; init; }
    public FluxerSocketAuditLogMapping? Socket { get; init; }
    public Func<Discord.IAuditLogEntry, Fluxer.IAuditLogEntry>? CustomEntry { get; init; }
}

