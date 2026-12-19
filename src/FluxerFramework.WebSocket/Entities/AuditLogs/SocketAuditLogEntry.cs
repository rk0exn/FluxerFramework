using FluxerFramework.Rest;
using System;
using System.Linq;

using Model = FluxerFramework.API.AuditLog;
using EntryModel = FluxerFramework.API.Gateway.AuditLogCreatedEvent;

namespace FluxerFramework.WebSocket;

/// <summary>
///     Represents a Socket-based audit log entry.
/// </summary>
public class SocketAuditLogEntry : SocketEntity<ulong>, IAuditLogEntry
{
    internal SocketAuditLogEntry(DiscordSocketClient client, ulong id, ActionType action, ISocketAuditLogData data,
        SocketUser user, string reason, string rawTargetId) : base(client, id)
    {
        Action = action;
        Data = data;
        User = user;
        Reason = reason;
        RawTargetId = rawTargetId;
    }

    private SocketAuditLogEntry(DiscordSocketClient discord, EntryModel model)
        : base(discord, model.Id)
    {
        Action = model.Action;
        Data = SocketAuditLogHelper.CreateData(discord, model);
        Reason = model.Reason;
        RawTargetId = model.RawTargetId;

        var guild = discord.State.GetGuild(model.GuildId);
        User = guild?.GetUser(model.UserId ?? 0);
    }

    internal static SocketAuditLogEntry Create(DiscordSocketClient discord, EntryModel model)
    {
        return new SocketAuditLogEntry(discord, model);
    }

    /// <inheritdoc/>
    public DateTimeOffset CreatedAt => SnowflakeUtils.FromSnowflake(Id);

    /// <inheritdoc/>
    public ActionType Action { get; }

    /// <inheritdoc cref="IAuditLogEntry.Data"/>
    public ISocketAuditLogData Data { get; }

    /// <inheritdoc cref="IAuditLogEntry.User" />
    public SocketUser User { get; private set; }

    /// <inheritdoc/>
    public string Reason { get; }

    /// <summary>
    ///     Gets the target as recorded by Fluxer: an entity ID, an invite code,
    ///     or <see langword="null"/> when this action has no target.
    /// </summary>
    public string RawTargetId { get; }

    #region IAuditLogEntry

    /// <inheritdoc/>
    IUser IAuditLogEntry.User => User;

    /// <inheritdoc/>
    IAuditLogData IAuditLogEntry.Data => Data;

    #endregion
}
