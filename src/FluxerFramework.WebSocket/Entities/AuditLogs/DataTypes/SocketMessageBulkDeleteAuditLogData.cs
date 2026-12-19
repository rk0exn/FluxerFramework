using EntryModel = FluxerFramework.API.AuditLogEntry;

namespace FluxerFramework.WebSocket;

/// <summary>
///     Contains a piece of audit log data related to message deletion(s).
/// </summary>
public class SocketMessageBulkDeleteAuditLogData : ISocketAuditLogData
{
    private SocketMessageBulkDeleteAuditLogData(ulong channelId, int count)
    {
        ChannelId = channelId;
        MessageCount = count;
    }

    internal static SocketMessageBulkDeleteAuditLogData Create(DiscordSocketClient discord, EntryModel entry)
    {
        return new SocketMessageBulkDeleteAuditLogData(entry.Options?.ChannelId ?? 0, entry.Options?.Count ?? 0);
    }

    /// <summary>
    ///     Gets the ID of the channel that the messages were deleted from.
    /// </summary>
    /// <returns>
    ///     A <see cref="ulong"/> representing the snowflake identifier for the channel that the messages were
    ///     deleted from.
    /// </returns>
    public ulong ChannelId { get; }

    /// <summary>
    ///     Gets the number of messages that were deleted.
    /// </summary>
    /// <returns>
    ///     An <see cref="int"/> representing the number of messages that were deleted from the channel.
    /// </returns>
    public int MessageCount { get; }
}
