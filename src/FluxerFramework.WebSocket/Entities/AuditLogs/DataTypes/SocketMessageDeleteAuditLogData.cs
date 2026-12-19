using FluxerFramework.Rest;
using System;
using EntryModel = FluxerFramework.API.AuditLogEntry;

namespace FluxerFramework.WebSocket;

/// <summary>
///     Contains a piece of audit log data related to message deletion(s).
/// </summary>
public class SocketMessageDeleteAuditLogData : ISocketAuditLogData
{
    private SocketMessageDeleteAuditLogData(ulong channelId, int count, ulong? messageId, Cacheable<SocketUser, RestUser, IUser, ulong> user)
    {
        ChannelId = channelId;
        MessageCount = count;
        MessageId = messageId;
        Target = user;
    }

    internal static SocketMessageDeleteAuditLogData Create(DiscordSocketClient discord, EntryModel entry)
    {
        return new SocketMessageDeleteAuditLogData(entry.Options?.ChannelId ?? 0, entry.Options?.Count ?? 1,
            entry.TargetId ?? entry.Options?.MessageId,
            SocketAuditLogHelper.GetMessageAuthor(discord, entry) ?? SocketAuditLogHelper.UnknownMessageAuthor());
    }

    /// <summary>Gets the deleted message ID when it was recorded by Fluxer.</summary>
    public ulong? MessageId { get; }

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
    ///     Gets the user of the messages that were deleted.
    /// </summary>
    /// <remarks>
    ///     Fluxer records a message ID rather than its author's ID. When the message is not cached,
    ///     this value has ID 0, has no cached value, and downloading it returns null.
    /// </remarks>
    /// <returns>
    ///     A user object representing the user that created the deleted messages.
    /// </returns>
    public Cacheable<SocketUser, RestUser, IUser, ulong> Target { get; }
}
