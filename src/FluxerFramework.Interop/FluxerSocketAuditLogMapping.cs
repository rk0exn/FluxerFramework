namespace FluxerFramework.Interop;

/// <summary>Maps live Socket audit cache components to the target service without sharing original transport.</summary>
public sealed class FluxerSocketAuditLogMapping
{
    /// <summary>Maps cached users. Required only when a non-null cached value is present.</summary>
    public Func<Discord.WebSocket.SocketUser, FluxerFramework.WebSocket.SocketUser>? CachedUser { get; init; }
    /// <summary>Maps a user cache ID to the target service, including explicitly handled unknown ID zero.</summary>
    public Func<ulong, ulong>? UserId { get; init; }
    /// <summary>Downloads users from the target service. The original downloader is never invoked or retained.</summary>
    public Func<ulong, Task<FluxerFramework.Rest.RestUser>>? DownloadUser { get; init; }
    /// <summary>Mappings for nested REST snapshots, emoji, and onboarding prompt references.</summary>
    public FluxerAuditLogDataMapping? Rest { get; init; }
    /// <summary>Maps unknown audit data and derived classes carrying additional state.</summary>
    public Func<Discord.WebSocket.ISocketAuditLogData, FluxerFramework.WebSocket.ISocketAuditLogData>? CustomData { get; init; }
}

