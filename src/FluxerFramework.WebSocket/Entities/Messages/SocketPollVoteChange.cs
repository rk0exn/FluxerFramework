namespace FluxerFramework.WebSocket;

/// <summary>One Gateway poll change. Omitted identities and choices remain null.</summary>
/// <param name="ChannelId">The channel that contains the poll.</param>
/// <param name="MessageId">The message containing the poll.</param>
/// <param name="GuildId">The guild, if any.</param>
/// <param name="UserId">The voter ID, if disclosed.</param>
/// <param name="AnswerId">The answer ID, if disclosed.</param>
/// <param name="IsAdded">True for a vote, false for a removal.</param>
/// <param name="Message">The updated cached message, when available.</param>
public readonly record struct SocketPollVoteChange(ulong ChannelId, ulong MessageId, ulong? GuildId,
    ulong? UserId, ulong? AnswerId, bool IsAdded, SocketUserMessage Message);
