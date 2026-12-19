using FluxerFramework.Rest;
using EntryModel = FluxerFramework.API.AuditLogEntry;

namespace FluxerFramework.WebSocket;

/// <summary>
///     Contains a piece of audit log data related to a pinned message.
/// </summary>
public class SocketMessagePinAuditLogData : ISocketAuditLogData
{
    private SocketMessagePinAuditLogData(ulong messageId, ulong channelId, Cacheable<SocketUser, RestUser, IUser, ulong>? user)
    {
        MessageId = messageId;
        ChannelId = channelId;
        Target = user;
    }

    internal static SocketMessagePinAuditLogData Create(DiscordSocketClient discord, EntryModel entry)
    {
        return new SocketMessagePinAuditLogData(entry.Options?.MessageId ?? entry.TargetId ?? 0,
            entry.Options?.ChannelId ?? 0, SocketAuditLogHelper.GetMessageAuthor(discord, entry));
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
    ///     Fluxer does not include the author in this entry. The author is available only when the message is cached.
    /// </remarks>
    /// <returns>
    ///     A user object representing the user that created the pinned message or <see langword="null"/>.
    /// </returns>
    public Cacheable<SocketUser, RestUser, IUser, ulong>? Target { get; }
}
