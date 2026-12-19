using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

/// <summary>
///     Contains a piece of audit log data related to disconnecting members from voice channels.
/// </summary>
public class MemberDisconnectAuditLogData : IAuditLogData
{
    private MemberDisconnectAuditLogData(int count)
    {
        MemberCount = count;
    }

    internal static MemberDisconnectAuditLogData Create(BaseDiscordClient discord, EntryModel entry, Model log)
    {
        return new MemberDisconnectAuditLogData(entry.Options.Count.Value);
    }

    /// <summary>
    ///     Gets the number of members that were disconnected.
    /// </summary>
    /// <returns>
    ///     An <see cref="int"/> representing the number of members that were disconnected from a voice channel.
    /// </returns>
    public int MemberCount { get; }
}
