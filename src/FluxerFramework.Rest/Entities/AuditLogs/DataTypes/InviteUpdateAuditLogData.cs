using FluxerFramework.API.AuditLogs;

using System.Linq;
using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

/// <summary>
///     Contains a piece of audit log data relating to an invite update.
/// </summary>
public class InviteUpdateAuditLogData : IAuditLogData
{
    private InviteUpdateAuditLogData(InviteInfo before, InviteInfo after)
    {
        Before = before;
        After = after;
    }

    internal static InviteUpdateAuditLogData Create(BaseDiscordClient discord, EntryModel entry, Model log)
    {
        var (before, after) = AuditLogHelper.GetInviteChanges(entry);

        return new InviteUpdateAuditLogData(new(before), new(after));
    }

    /// <summary>
    ///     Gets the invite information before the changes.
    /// </summary>
    /// <returns>
    ///     An information object containing the original invite information before the changes were made.
    /// </returns>
    public InviteInfo Before { get; }

    /// <summary>
    ///     Gets the invite information after the changes.
    /// </summary>
    /// <returns>
    ///     An information object containing the invite information after the changes were made.
    /// </returns>
    public InviteInfo After { get; }
}
