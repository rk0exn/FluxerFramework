using static FluxerFramework.Interop.FluxerManagementPropertiesConversionExtensions;

namespace FluxerFramework.Interop;

/// <summary>Copies search inputs and result containers. Resource IDs remain unchanged.</summary>
public static class FluxerSearchConversionExtensions
{
    public static FluxerFramework.MemberSearchPropertiesV2 ToFluxer(this Discord.MemberSearchPropertiesV2 value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            After = value.After?.ToFluxer(),
            Before = value.Before?.ToFluxer(),
            Sort = value.Sort?.ToFluxer(),
            AndQuery = value.AndQuery?.ToFluxer(),
            OrQuery = value.OrQuery?.ToFluxer()
        };
    }

    public static FluxerFramework.MemberSearchPaginationFilter ToFluxer(this Discord.MemberSearchPaginationFilter value)
        => new(value.UserId, value.GuildJoinedAt);

    public static FluxerFramework.MemberSearchFilter ToFluxer(this Discord.MemberSearchFilter value)
        => new()
        {
            SafetySignals = value.SafetySignals?.ToFluxer(),
            RoleIds = value.RoleIds?.ToFluxer(),
            UserId = value.UserId?.ToFluxer(),
            GuildJoinedAt = value.GuildJoinedAt?.ToFluxer(),
            SourceInviteCode = value.SourceInviteCode?.ToFluxer(),
            JoinSourceType = value.JoinSourceType?.ToFluxer(),
            DidRejoin = value.DidRejoin,
            IsPending = value.IsPending,
            Usernames = value.Usernames?.ToFluxer()
        };

    public static FluxerFramework.MemberSearchV2SafetySignalsProperties ToFluxer(this Discord.MemberSearchV2SafetySignalsProperties value)
        => new()
        {
            UnusualDmActivityUntil = value.UnusualDmActivityUntil?.ToFluxer(),
            CommunicationDisabledUntil = value.CommunicationDisabledUntil?.ToFluxer(),
            UnusualAccountActivity = value.UnusualAccountActivity,
            AutomodQuarantinedUsername = value.AutomodQuarantinedUsername
        };

    public static FluxerFramework.MemberSearchV2Range ToFluxer(this Discord.MemberSearchV2Range value)
        => new() { LessThanOrEqual = value.LessThanOrEqual, GreaterThanOrEqual = value.GreaterThanOrEqual };

    public static FluxerFramework.MemberSearchStringQuery ToFluxer(this Discord.MemberSearchStringQuery value)
        => new() { Range = value.Range?.ToFluxer(), AndQuery = value.AndQuery?.ToArray()!, OrQuery = value.OrQuery?.ToArray()! };

    public static FluxerFramework.MemberSearchIntQuery ToFluxer(this Discord.MemberSearchIntQuery value)
        => new() { Range = value.Range?.ToFluxer(), AndQuery = value.AndQuery?.ToArray()!, OrQuery = value.OrQuery?.ToArray()! };

    public static FluxerFramework.MemberSearchSnowflakeQuery ToFluxer(this Discord.MemberSearchSnowflakeQuery value)
        => new() { Range = value.Range?.ToFluxer(), AndQuery = value.AndQuery?.ToArray()!, OrQuery = value.OrQuery?.ToArray()! };

    public static FluxerFramework.IMemberSearchQuery ToFluxer(this Discord.IMemberSearchQuery value) => value switch
    {
        Discord.MemberSearchStringQuery query => query.ToFluxer(),
        Discord.MemberSearchIntQuery query => query.ToFluxer(),
        Discord.MemberSearchSnowflakeQuery query => query.ToFluxer(),
        null => throw new ArgumentNullException(nameof(value)),
        _ => throw new NotSupportedException($"Unsupported Discord member search query: {value.GetType().FullName}.")
    };

    public static FluxerFramework.MemberSearchData ToFluxer(this Discord.MemberSearchData value, Func<Discord.IGuildUser, FluxerFramework.IGuildUser> mapUser)
    {
        ArgumentNullException.ThrowIfNull(mapUser);
        return new(MapReference(value.User, mapUser), value.SourceInviteCode, value.JoinSourceType.ToFluxer(), value.InviterId);
    }

    public static FluxerFramework.MemberSearchResult ToFluxer(this Discord.MemberSearchResult value, Func<Discord.IGuildUser, FluxerFramework.IGuildUser> mapUser)
    {
        ArgumentNullException.ThrowIfNull(mapUser);
        return new(value.GuildId, value.Members?.Select(member => member.ToFluxer(mapUser)).ToArray()!,
            value.PageResultCount, value.TotalResultCount);
    }

    public static FluxerFramework.SearchGuildMessages ToFluxer(this Discord.SearchGuildMessages value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Limit = value.Limit.ToFluxer(static limit => limit),
            Offset = value.Offset.ToFluxer(static offset => offset),
            MinMessageId = value.MinMessageId.ToFluxer(static id => id),
            MaxMessageId = value.MaxMessageId.ToFluxer(static id => id),
            Slop = value.Slop.ToFluxer(static slop => slop),
            Content = value.Content.ToFluxer(static content => content),
            ChannelIds = CopyIds(value.ChannelIds),
            AuthorFilterUsers = value.AuthorFilterUsers.ToFluxer(static include => include),
            AuthorFilterBots = value.AuthorFilterBots.ToFluxer(static include => include),
            AuthorFilterWebhooks = value.AuthorFilterWebhooks.ToFluxer(static include => include),
            AuthorIds = CopyIds(value.AuthorIds),
            UserMentionIds = CopyIds(value.UserMentionIds),
            RoleMentionIds = CopyIds(value.RoleMentionIds),
            EveryoneMention = value.EveryoneMention.ToFluxer(static include => include),
            RepliedToUserIds = CopyIds(value.RepliedToUserIds),
            RepliedToMessageIds = CopyIds(value.RepliedToMessageIds),
            IsPinned = value.IsPinned.ToFluxer(static pinned => pinned),
            SortDirection = value.SortDirection.ToFluxer(static direction => direction.ToFluxer()),
            SortAlgorithm = value.SortAlgorithm.ToFluxer(static algorithm => algorithm.ToFluxer()),
            IncludeNsfw = value.IncludeNsfw.ToFluxer(static include => include)
        };
    }

    public static FluxerFramework.GuildMessageSearchData ToFluxer(this Discord.GuildMessageSearchData value,
        Func<Discord.IMessage, FluxerFramework.IMessage> mapMessage, Func<Discord.IThreadChannel, FluxerFramework.IThreadChannel> mapThread,
        Func<Discord.IThreadUser, FluxerFramework.IThreadUser> mapThreadMember)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapMessage);
        ArgumentNullException.ThrowIfNull(mapThread);
        ArgumentNullException.ThrowIfNull(mapThreadMember);
        return new()
        {
            DoingDeepHistoricalIndex = value.DoingDeepHistoricalIndex,
            DocumentsIndexed = value.DocumentsIndexed,
            TotalResults = value.TotalResults,
            Messages = value.Messages?.Select(message => MapReference(message, mapMessage)).ToArray()!,
            Threads = value.Threads?.Select(thread => MapReference(thread, mapThread)).ToArray()!,
            ThreadMembers = value.ThreadMembers?.Select(member => MapReference(member, mapThreadMember)).ToArray()!,
            IndexNotYetAvailable = value.IndexNotYetAvailable,
            RetryAfter = value.RetryAfter
        };
    }

    private static FluxerFramework.Optional<IEnumerable<ulong>> CopyIds(Discord.Optional<IEnumerable<ulong>> value)
        => value.ToFluxer(static ids => (IEnumerable<ulong>)ids?.ToArray()!);
}
