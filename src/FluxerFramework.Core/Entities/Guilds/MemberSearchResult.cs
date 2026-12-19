using System.Collections.Generic;
using System.Diagnostics;

namespace FluxerFramework;

public struct MemberSearchResult
{
    public ulong GuildId { get; }

    public IReadOnlyCollection<MemberSearchData> Members { get; }

    public int PageResultCount { get; }

    public int TotalResultCount { get; }

    /// <summary>
    ///     Gets whether Fluxer is still building the guild's member index.
    /// </summary>
    public bool IsIndexing { get; }

    public MemberSearchResult(ulong guildId, IReadOnlyCollection<MemberSearchData> members, int pageResultCount, int totalResultCount)
        : this(guildId, members, pageResultCount, totalResultCount, false)
    {
    }

    public MemberSearchResult(ulong guildId, IReadOnlyCollection<MemberSearchData> members, int pageResultCount, int totalResultCount, bool isIndexing)
    {
        GuildId = guildId;
        Members = members;
        PageResultCount = pageResultCount;
        TotalResultCount = totalResultCount;
        IsIndexing = isIndexing;
    }
}

[DebuggerDisplay(@"{DebuggerDisplay,nq}")]
public readonly struct MemberSearchData
{
    public IGuildUser User { get; }

    public string SourceInviteCode { get; }

    public JoinSourceType JoinSourceType { get; }

    public ulong? InviterId { get; }

    public MemberSearchData(IGuildUser user, string sourceInviteCode, JoinSourceType joinSourceType, ulong? inviterId)
    {
        User = user;
        SourceInviteCode = sourceInviteCode;
        JoinSourceType = joinSourceType;
        InviterId = inviterId;
    }

    private string DebuggerDisplay => $"{User.Username} ({User.Id})";
}
