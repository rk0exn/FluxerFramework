using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

/// <summary>
///     Contains a piece of audit log data related to an unpinned message.
/// </summary>
public class MessageUnpinAuditLogData : IAuditLogData
{
    private MessageUnpinAuditLogData(ulong messageId, ulong channelId, IUser user)
    {
        MessageId = messageId;
        ChannelId = channelId;
        Target = user;
    }

    internal static MessageUnpinAuditLogData Create(BaseDiscordClient discord, EntryModel entry, Model log)
    {
        return new MessageUnpinAuditLogData(entry.Options?.MessageId ?? entry.TargetId ?? 0,
            entry.Options?.ChannelId ?? 0, null);
    }

    /// <summary>
    ///     Gets the ID of the messages that was unpinned.
    /// </summary>
    /// <returns>
    ///     A <see cref="ulong"/> representing the snowflake identifier for the messages that was unpinned.
    /// </returns>
    public ulong MessageId { get; }
    /// <summary>
    ///     Gets the ID of the channel that the message was unpinned from.
    /// </summary>
    /// <returns>
    ///     A <see cref="ulong"/> representing the snowflake identifier for the channel that the message was unpinned from.
    /// </returns>
    public ulong ChannelId { get; }
    /// <summary>
    ///     Gets the user of the message that was unpinned if available.
    /// </summary>
    /// <remarks>
    ///     Fluxer records the message ID as the audit target and does not provide
    ///     the message author. This property is <see langword="null"/>.
    /// </remarks>
    /// <returns>
    ///     A user object representing the user that created the unpinned message or <see langword="null"/>.
    /// </returns>
    public IUser Target { get; }
}
