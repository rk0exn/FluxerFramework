using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

/// <summary>
///     Contains a piece of audit log data related to message deletion(s).
/// </summary>
public class MessageDeleteAuditLogData : IAuditLogData
{
    private MessageDeleteAuditLogData(ulong channelId, int count, ulong? messageId)
    {
        ChannelId = channelId;
        MessageCount = count;
        MessageId = messageId;
    }

    internal static MessageDeleteAuditLogData Create(BaseDiscordClient discord, EntryModel entry, Model log)
    {
        return new MessageDeleteAuditLogData(entry.Options?.ChannelId ?? 0,
            entry.Options?.Count ?? 1, entry.Options?.MessageId ?? entry.TargetId);
    }

    /// <summary>
    ///     Gets the number of messages that were deleted.
    /// </summary>
    /// <returns>
    ///     An <see cref="int"/> representing the number of messages that were deleted from the channel.
    /// </returns>
    public int MessageCount { get; }
    /// <summary>
    ///     Gets the ID of the channel that the messages were deleted from.
    /// </summary>
    /// <returns>
    ///     A <see cref="ulong"/> representing the snowflake identifier for the channel that the messages were
    ///     deleted from.
    /// </returns>
    public ulong ChannelId { get; }

    /// <summary>
    ///     Gets the deleted message ID, when recorded by Fluxer.
    /// </summary>
    public ulong? MessageId { get; }
    /// <summary>
    ///     Gets the user of the messages that were deleted.
    /// </summary>
    /// <remarks>
    ///     Fluxer records the message ID as the audit target and does not provide
    ///     the message author. This property is <see langword="null"/>.
    /// </remarks>
    /// <returns>
    ///     A user object representing the user that created the deleted messages.
    /// </returns>
    public IUser Target { get; }
}
