using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace FluxerFramework.Rest;

internal static class PollExtensions
{
    public static API.Rest.CreatePollParams ToModel(this PollProperties poll)
        => new()
        {
            AllowMultiselect = poll.AllowMultiselect,
            Duration = poll.Duration,
            LayoutType = poll.LayoutType == 0 ? PollLayout.Default : poll.LayoutType,
            AnonymousVoting = poll.AnonymousVoting ? true : Optional<bool>.Unspecified,
            ResultsVisibility = poll.ResultsVisibility.HasValue
                ? poll.ResultsVisibility.Value : Optional<PollResultsVisibility>.Unspecified,
            Question = new API.PollMedia { Text = poll.Question.Text.Trim() },
            Answers = poll.Answers.Select(x => new API.PollAnswer
            {
                PollMedia = new API.PollMedia
                {
                    Emoji = x.Emoji switch
                    {
                        Emote custom => new API.Emoji { Id = custom.Id, Name = custom.Name, Animated = custom.Animated },
                        Emoji unicode => new API.Emoji { Name = unicode.Name },
                        _ => Optional<API.Emoji>.Unspecified
                    },
                    Text = x.Text.Trim()
                }
            }).ToArray()
        };

    public static Poll ToEntity(this API.Poll poll, Poll? previous = null)
    {
        var results = poll.PollResults.GetValueOrDefault();
        PollResults? current = null;
        if (results != null)
        {
            // Gateway updates omit me_voted, and hidden votes may have only a total.
            bool erased = results.IsFinalized && poll.AnonymousVoting && !poll.ModeratorsSeeVotes;
            var mine = erased ? Array.Empty<ulong>() :
                results.MyAnswerIds ?? previous?.Results?.MyAnswerIds ?? Array.Empty<ulong>();
            IReadOnlyCollection<PollAnswerCounts> counts = results.AnswerCounts == null ? null : results.AnswerCounts.Select(x =>
                new PollAnswerCounts(x.Id, x.Count, !erased && (x.MeVoted ?? mine.Contains(x.Id)))).ToImmutableArray();
            current = new PollResults(results.IsFinalized, counts, results.TotalVotes,
                counts != null ? null : mine.ToImmutableArray());
        }

        return new Poll(
            new PollMedia(poll.Question.Text, poll.Question.Emoji.GetValueOrDefault()?.ToIEmote()),
            poll.Answers.Select(x => new PollAnswer(x.AnswerId,
                new PollMedia(x.PollMedia.Text, x.PollMedia.Emoji.GetValueOrDefault()?.ToIEmote()))).ToImmutableArray(),
            poll.Expiry, poll.AllowMultiselect, poll.LayoutType,
            poll.PollResults.IsSpecified ? current : previous?.Results, poll.AnonymousVoting,
            poll.ModeratorsSeeVotes, poll.ResultsVisibility);
    }
}
