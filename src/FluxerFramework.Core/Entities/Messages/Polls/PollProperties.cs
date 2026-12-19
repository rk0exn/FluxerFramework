using System.Collections.Generic;

namespace FluxerFramework;

/// <summary>
///     Properties used to create a poll.
/// </summary>
public class PollProperties
{
    /// <summary>
    ///     Gets or sets the question for the poll.
    /// </summary>
    public PollMediaProperties Question { get; set; }

    /// <summary>
    ///     Gets or sets the answers for the poll.
    /// </summary>
    public List<PollMediaProperties> Answers { get; set; }

    /// <summary>
    ///     Gets or sets the duration for the poll in hours. Max duration is 768 hours (32 days).
    /// </summary>
    public uint Duration { get; set; } = 24;

    /// <summary>
    ///     Gets or sets whether the poll allows multiple answers.
    /// </summary>
    public bool AllowMultiselect { get; set; }

    /// <summary>
    ///     Gets or sets the layout type for the poll.
    /// </summary>
    public PollLayout LayoutType { get; set; } = PollLayout.Default;

    /// <summary>Whether to hide voters' identities from other participants.</summary>
    public bool AnonymousVoting { get; set; }

    /// <summary>When to reveal answer counts. Null uses the server default for this poll.</summary>
    public PollResultsVisibility? ResultsVisibility { get; set; }
}
