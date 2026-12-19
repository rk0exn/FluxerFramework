using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace FluxerFramework;

/// <summary>
///     Represents the results of a poll.
/// </summary>
public readonly struct PollResults
{
    /// <summary>
    ///     Gets whether the poll results are finalized.
    /// </summary>
    public readonly bool IsFinalized;

    /// <summary>
    ///     Gets the reported answer counts. Hidden counts and answers with no votes are omitted.
    /// </summary>
    public readonly IReadOnlyCollection<PollAnswerCounts> AnswerCounts;

    /// <summary>Total selections across all answers, including when counts are hidden.</summary>
    public ulong TotalVotes { get; }

    /// <summary>Whether the server disclosed the individual answer counts.</summary>
    public bool HasAnswerCounts { get; }

    /// <summary>IDs selected by the current account, if reported.</summary>
    public IReadOnlyCollection<ulong> MyAnswerIds { get; }

    internal PollResults(bool isFinalized, IReadOnlyCollection<PollAnswerCounts> answerCounts,
        ulong? totalVotes = null, IReadOnlyCollection<ulong> myAnswerIds = null)
    {
        IsFinalized = isFinalized;
        HasAnswerCounts = answerCounts != null;
        AnswerCounts = answerCounts ?? Array.Empty<PollAnswerCounts>();
        TotalVotes = totalVotes ?? AnswerCounts.Aggregate(0UL, (sum, count) => sum + count.Count);
        MyAnswerIds = myAnswerIds ?? AnswerCounts.Where(x => x.MeVoted).Select(x => x.AnswerId).ToImmutableArray();
    }
}
