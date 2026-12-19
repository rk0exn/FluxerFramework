namespace FluxerFramework.Interop;

/// <summary>Mappings for nested audit data and application-defined audit entries.</summary>
public sealed class FluxerAuditLogEntryMapping
{
    public FluxerAuditLogDataMapping? Data { get; init; }
    public FluxerSocketAuditLogMapping? Socket { get; init; }
    public Func<Discord.IAuditLogEntry, FluxerFramework.IAuditLogEntry>? CustomEntry { get; init; }
}

