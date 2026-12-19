using FluxerFramework.Rest;
using System.Collections.Generic;
using System.Linq;
using EntryModel = FluxerFramework.API.AuditLogEntry;

namespace FluxerFramework.WebSocket;

/// <summary>
///     Contains a piece of audit log data related to a change in a guild member's roles.
/// </summary>
public class SocketMemberRoleAuditLogData : ISocketAuditLogData
{
    private SocketMemberRoleAuditLogData(IReadOnlyCollection<SocketMemberRoleEditInfo> roles, Cacheable<SocketUser, RestUser, IUser, ulong> target, string integrationType)
    {
        Roles = roles;
        Target = target;
        IntegrationType = integrationType;
    }

    internal static SocketMemberRoleAuditLogData Create(DiscordSocketClient discord, EntryModel entry)
    {
        var guild = entry is API.Gateway.AuditLogCreatedEvent gatewayEntry ? discord.GetGuild(gatewayEntry.GuildId) : null;
        var roleInfos = AuditLogHelper.GetMemberRoleChanges(entry)
            .Select(x => new SocketMemberRoleEditInfo(x.Name ?? guild?.GetRole(x.RoleId)?.Name, x.RoleId, x.Added, x.Removed))
            .ToList();

        ulong targetId = entry.TargetId ?? 0;
        var cachedUser = targetId == 0 ? null : discord.GetUser(targetId);
        var cacheableUser = new Cacheable<SocketUser, RestUser, IUser, ulong>(
            cachedUser,
            targetId,
            cachedUser is not null,
            async () =>
            {
                if (targetId == 0) return null;
                var user = await discord.ApiClient.GetUserAsync(targetId);
                return user is not null ? RestUser.Create(discord, user) : null;
            });

        return new SocketMemberRoleAuditLogData(roleInfos.ToReadOnlyCollection(), cacheableUser, entry.Options?.IntegrationType);
    }

    /// <summary>
    ///     Gets a collection of role changes that were performed on the member.
    /// </summary>
    /// <returns>
    ///     A read-only collection of <see cref="SocketMemberRoleEditInfo"/>, containing the roles that were changed on
    ///     the member.
    /// </returns>
    public IReadOnlyCollection<SocketMemberRoleEditInfo> Roles { get; }

    /// <summary>
    ///     Gets the user that the roles changes were performed on.
    /// </summary>
    /// <returns>
    ///     A cacheable user object representing the user that the role changes were performed on.
    /// </returns>
    public Cacheable<SocketUser, RestUser, IUser, ulong> Target { get; }

    /// <summary>
    ///     Gets the type of integration which performed the action. <see langword="null"/> if the action was performed by a user.
    /// </summary>
    public string IntegrationType { get; }
}
