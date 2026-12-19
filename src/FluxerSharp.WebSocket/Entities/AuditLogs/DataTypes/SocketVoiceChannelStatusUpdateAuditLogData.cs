using EntryModel = Fluxer.API.AuditLogEntry;
using Model = Fluxer.API.AuditLog;

namespace Fluxer.WebSocket;

/// <summary>
///     Contains a piece of audit log data related to a voice channel status update.
/// </summary>
public class SocketVoiceChannelStatusUpdatedAuditLogData : ISocketAuditLogData
{
    private SocketVoiceChannelStatusUpdatedAuditLogData(string status, ulong channelId)
    {
        Status = status;
        ChannelId = channelId;
    }

    internal static SocketVoiceChannelStatusUpdatedAuditLogData Create(DiscordSocketClient discord, EntryModel entry)
    {
        return new (entry.Options.Status, entry.TargetId!.Value);
    }

    /// <summary>
    ///     Gets the status that was set in the voice channel.
    /// </summary>
    public string Status { get; }

    /// <summary>
    ///     Get the id of the channel status was updated in.
    /// </summary>
    public ulong ChannelId { get; }
}
