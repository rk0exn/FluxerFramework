namespace FluxerFramework;

/// <summary>Controls when Fluxer reveals the counts for individual poll answers.</summary>
public enum PollResultsVisibility
{
    /// <summary>Counts are visible while voting is open.</summary>
    Always = 0,
    /// <summary>Counts are visible after voting or after the poll ends.</summary>
    AfterVoting = 1,
    /// <summary>Counts are visible after the poll ends.</summary>
    AfterEnd = 2
}
