using System;
using System.Collections.Generic;

namespace FluxerFramework;

/// <summary>
///     Represents a poll object.
/// </summary>
public readonly struct Poll
{
    /// <summary>
    ///     Gets the question for the poll.
    /// </summary>
    public readonly PollMedia Question;

    /// <summary>
    ///     Gets the answers for the poll.
    /// </summary>
    public readonly IReadOnlyCollection<PollAnswer> Answers;

    /// <summary>
    ///     Gets the expiration date for the poll.
    /// </summary>
    public readonly DateTimeOffset ExpiresAt;

    /// <summary>
    ///     Gets whether the poll allows multiple answers.
    /// </summary>
    public readonly bool AllowMultiselect;

    /// <summary>
    ///     Gets the layout type for the poll.
    /// </summary>
    public readonly PollLayout LayoutType;

    /// <summary>
    ///     Gets the current results if supplied. Counts can be hidden or provisional.
    /// </summary>
    public readonly PollResults? Results;

    /// <summary>Whether the poll hides voter identities.</summary>
    public bool AnonymousVoting { get; }

    /// <summary>Whether authorized moderators can view the identities on this anonymous poll.</summary>
    public bool ModeratorsSeeVotes { get; }

    /// <summary>When answer counts become visible to a voter.</summary>
    public PollResultsVisibility ResultsVisibility { get; }

    internal Poll(PollMedia question, IReadOnlyCollection<PollAnswer> answers, DateTimeOffset expiresAt, bool allowMultiselect,
        PollLayout layoutType, PollResults? results, bool anonymousVoting = false, bool moderatorsSeeVotes = false,
        PollResultsVisibility resultsVisibility = PollResultsVisibility.Always)
    {
        AnonymousVoting = anonymousVoting;
        ModeratorsSeeVotes = moderatorsSeeVotes;
        ResultsVisibility = resultsVisibility;
        Question = question;
        Answers = answers;
        ExpiresAt = expiresAt;
        AllowMultiselect = allowMultiselect;
        LayoutType = layoutType;
        Results = results;
    }

    internal Poll WithResults(PollResults results)
        => new(Question, Answers, ExpiresAt, AllowMultiselect, LayoutType, results, AnonymousVoting, ModeratorsSeeVotes, ResultsVisibility);
}
