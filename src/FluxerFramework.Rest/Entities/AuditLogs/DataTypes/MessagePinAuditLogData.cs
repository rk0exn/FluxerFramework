using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

/// <summary>
///     Contains a piece of audit log data related to a pinned message.
/// </summary>
public class MessagePinAuditLogData : IAuditLogData
{
    private MessagePinAuditLogData(ulong messageId, ulong channelId, IUser user)
    {
        MessageId = messageId;
        ChannelId = channelId;
        Target = user;
    }

    internal static MessagePinAuditLogData Create(BaseDiscordClient discord, EntryModel entry, Model log)
    {
        return new MessagePinAuditLogData(entry.Options?.MessageId ?? entry.TargetId ?? 0,
            entry.Options?.ChannelId ?? 0, null);
    }

    /// <summary>
    ///     Gets the ID of the messages that was pinned.
    /// </summary>
    /// <returns>
    ///     A <see cref="ulong"/> representing the snowflake identifier for the messages that was pinned.
    /// </returns>
    public ulong MessageId { get; }

    /// <summary>
    ///     Gets the ID of the channel that the message was pinned from.
    /// </summary>
    /// <returns>
    ///     A <see cref="ulong"/> representing the snowflake identifier for the channel that the message was pinned from.
    /// </returns>
    public ulong ChannelId { get; }

    /// <summary>
    ///     Gets the user of the message that was pinned if available.
    /// </summary>
    /// <remarks>
    ///     Fluxer records the message ID as the audit target and does not provide
    ///     the message author. This property is <see langword="null"/>.
    /// </remarks>
    /// <returns>
    ///     A user object representing the user that created the pinned message or <see langword="null"/>.
    /// </returns>
    public IUser Target { get; }
}
