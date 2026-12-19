using System.Linq;
using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

/// <summary>
///     Contains a piece of audit log data related to a adding a bot to a guild.
/// </summary>
public class BotAddAuditLogData : IAuditLogData
{
    private BotAddAuditLogData(IUser bot)
    {
        Target = bot;
    }

    internal static BotAddAuditLogData Create(BaseDiscordClient discord, EntryModel entry, Model log)
    {
        var userInfo = log.Users.FirstOrDefault(x => x.Id == entry.TargetId);
        return new BotAddAuditLogData((userInfo != null) ? RestUser.Create(discord, userInfo) : null);
    }

    /// <summary>
    ///     Gets the bot that was added.
    /// </summary>
    /// <remarks>
    ///     Will be <see langword="null"/> if the bot is a 'Deleted User#....' because Discord does send user data for deleted users.
    /// </remarks>
    /// <returns>
    ///     A user object representing the bot.
    /// </returns>
    public IUser Target { get; }
}
