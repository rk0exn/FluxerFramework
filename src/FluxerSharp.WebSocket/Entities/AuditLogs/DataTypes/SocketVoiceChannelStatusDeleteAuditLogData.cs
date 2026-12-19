using EntryModel = Fluxer.API.AuditLogEntry;
using Model = Fluxer.API.AuditLog;

namespace Fluxer.WebSocket;

/// <summary>
///     Contains a piece of audit log data related to a voice channel status delete.
/// </summary>
public class SocketVoiceChannelStatusDeleteAuditLogData : ISocketAuditLogData
{
    private SocketVoiceChannelStatusDeleteAuditLogData(ulong channelId)
    {
        ChannelId = channelId;
    }

    internal static SocketVoiceChannelStatusDeleteAuditLogData Create(DiscordSocketClient discord, EntryModel entry)
    {
        return new (entry.TargetId!.Value);
    }

    /// <summary>
    ///     Get the id of the channel status was removed in.
    /// </summary>
    public ulong ChannelId { get; }
}
