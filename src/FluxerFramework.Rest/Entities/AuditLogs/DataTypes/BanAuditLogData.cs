using System.Linq;
using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

/// <summary>
///     Contains a piece of audit log data related to a ban.
/// </summary>
public class BanAuditLogData : IAuditLogData
{
    private BanAuditLogData(IUser user)
    {
        Target = user;
    }

    internal static BanAuditLogData Create(BaseDiscordClient discord, EntryModel entry, Model log = null)
    {
        var userInfo = log.Users.FirstOrDefault(x => x.Id == entry.TargetId);
        return new BanAuditLogData((userInfo != null) ? RestUser.Create(discord, userInfo) : null);
    }

    /// <summary>
    ///     Gets the user that was banned.
    /// </summary>
    /// <remarks>
    ///     Will be <see langword="null"/> if the user is a 'Deleted User#....' because Discord does send user data for deleted users.
    /// </remarks>
    /// <returns>
    ///     A user object representing the banned user.
    /// </returns>
    public IUser Target { get; }
}
