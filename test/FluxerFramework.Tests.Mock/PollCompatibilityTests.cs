using System.Text.Json;
using FluxerFramework;
using FluxerFramework.Rest;
using Xunit;

namespace FluxerMockTests;

public sealed partial class SearchInviteThreadCompatibilityTests
{
    [Fact]
    public async Task HiddenResultsUseTotalOnlyAndEndReturnsTheNewSnapshot()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        var message = await channel.SendMessageAsync(poll: new PollProperties
        {
            Question = new() { Text = "  When? " },
            Answers = [new() { Text = " morning ", Emoji = new Emoji("🌤️") }, new() { Text = "evening" }],
            AnonymousVoting = true,
            ResultsVisibility = PollResultsVisibility.AfterEnd
        });
        var post = Assert.Single(server.Requests, request => request.Method == "POST");
        using var json = JsonDocument.Parse(post.Body);
        var sent = json.RootElement.GetProperty("poll");
        Assert.True(sent.GetProperty("anonymous_voting").GetBoolean());
        Assert.Equal(2, sent.GetProperty("results_visibility").GetInt32());
        Assert.Equal(24, sent.GetProperty("duration").GetInt32());
        Assert.Equal(1, sent.GetProperty("layout_type").GetInt32());
        Assert.Equal("When?", sent.GetProperty("question").GetProperty("text").GetString());
        Assert.False(sent.GetProperty("answers")[0].TryGetProperty("answer_id", out _));
        Assert.Equal("morning", sent.GetProperty("answers")[0].GetProperty("poll_media").GetProperty("text").GetString());
        var poll = message.Poll!.Value;
        Assert.True(poll.AnonymousVoting);
        Assert.False(poll.ModeratorsSeeVotes);
        Assert.Equal(PollResultsVisibility.AfterEnd, poll.ResultsVisibility);
        Assert.Equal(3UL, poll.Results!.Value.TotalVotes);
        Assert.False(poll.Results.Value.HasAnswerCounts);
        Assert.Empty(poll.Results.Value.AnswerCounts);
        Assert.Equal(2UL, Assert.Single(poll.Results.Value.MyAnswerIds));

        await message.EndPollAsync(null);
        var ended = message.Poll!.Value.Results!.Value;
        Assert.True(ended.IsFinalized);
        Assert.True(ended.HasAnswerCounts);
        Assert.Equal(3U, Assert.Single(ended.AnswerCounts).Count);
        Assert.Empty(ended.MyAnswerIds);
        Assert.Contains(server.Requests, x => x.Method == "POST" && x.Path.EndsWith("/polls/310/expire", StringComparison.Ordinal));
    }

    [Fact]
    public async Task RestResultSystemMessageRetainsPollFieldsAndReference()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        var result = Assert.IsType<RestSystemMessage>(await channel.GetMessageAsync(312));
        Assert.Equal(MessageType.PollResult, result.Type);
        Assert.Equal(310UL, result.Reference.MessageId.Value);
        var embed = Assert.Single(result.Embeds);
        Assert.Equal(EmbedType.PollResult, embed.Type);
        Assert.Equal("3", embed.Fields.Single(f => f.Name == "total_votes").Value);
    }

    [Fact]
    public async Task VoterPagesUseTheAfterCursorAndRemainingLimit()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        var message = Assert.IsType<RestUserMessage>(await channel.GetMessageAsync(311));
        Assert.False(message.Poll!.Value.AnonymousVoting);
        Assert.Equal(102UL, message.Poll.Value.Results!.Value.TotalVotes);
        var voters = (await message.GetPollAnswerVotersAsync(1, 101, 1).FlattenAsync()).ToArray();
        Assert.Equal(101, voters.Length);
        Assert.Equal(2UL, voters[0].Id);
        Assert.Equal(102UL, voters[^1].Id);
        var requests = server.Requests.Where(r => r.Path.Contains("/polls/", StringComparison.Ordinal)).ToArray();
        Assert.Equal(2, requests.Length);
        Assert.Equal("?limit=100&after=1", requests[0].Query);
        Assert.Equal("?limit=1&after=101", requests[1].Query);
        Assert.Empty(await message.GetPollAnswerVotersAsync(1, 0).FlattenAsync());
        Assert.Throws<ArgumentOutOfRangeException>(() => message.GetPollAnswerVotersAsync(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => message.GetPollAnswerVotersAsync(1, -1));
    }

    [Fact]
    public async Task InvalidQuestionAndIndividualAnswersFailBeforeHttp()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        var poll = new PollProperties { Question = new() { Text = "test" }, Answers = [new() { Text = "yes" }, new()] };
        await Assert.ThrowsAsync<ArgumentException>(() => channel.SendMessageAsync(poll: poll));
        poll.Answers[1] = null!;
        await Assert.ThrowsAsync<ArgumentException>(() => channel.SendMessageAsync(poll: poll));
        poll.Answers = [new() { Text = "ok" }];
        poll.Question = new();
        await Assert.ThrowsAsync<ArgumentException>(() => channel.SendMessageAsync(poll: poll));
        poll.Question.Text = "test";
        poll.LayoutType = (PollLayout)99;
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => channel.SendMessageAsync(poll: poll));
        poll.LayoutType = PollLayout.Default;
        poll.Answers = null!;
        await Assert.ThrowsAsync<ArgumentNullException>(() => channel.SendMessageAsync(poll: poll));
        Assert.DoesNotContain(server.Requests, r => r.Method == "POST");
    }

    [Fact]
    public async Task PollFeatureRejectionKeepsTheFluxerCode()
    {
        await using var server = new CompatibilityServer();
        using var client = await server.CreateClientAsync();
        var channel = Assert.IsType<RestTextChannel>(await client.GetChannelAsync(200));
        var error = await Assert.ThrowsAsync<FluxerFramework.Net.HttpException>(() => channel.SendMessageAsync(poll: new PollProperties
        {
            Question = new() { Text = "poll-unavailable" },
            Answers = [new() { Text = "yes" }, new() { Text = "no" }]
        }));
        Assert.Equal("POLLS_UNAVAILABLE", error.FluxerCode);
    }

    private static string PollMessage(bool ended, bool visible = false)
        => JsonSerializer.Serialize(new
        {
            id = visible ? "311" : "310", channel_id = "200", guild_id = "400", type = 0, content = "",
            timestamp = "2026-12-14T00:00:00Z",
            author = new { id = "100", username = "testbot", discriminator = "0001", bot = true },
            poll = new
            {
                question = new { text = "When?" },
                answers = new[] {
                    new { answer_id = 1, poll_media = new { text = "morning", emoji = (object?)null } },
                    new { answer_id = 2, poll_media = new { text = "evening", emoji = (object?)null } }
                },
                expiry = "2026-12-15T00:00:00Z", layout_type = 1, anonymous_voting = !visible,
                moderators_see_votes = false, results_visibility = visible ? 0 : 2,
                results = visible
                    ? (object)new { is_finalized = false, total_votes = 102, answer_counts = new[] { new { id = 1, count = 102 } } }
                    : ended
                    ? (object)new { is_finalized = true, total_votes = 3, answer_counts = new[] { new { id = 1, count = 3 } } }
                    : new { is_finalized = false, total_votes = 3, me_answer_ids = new[] { 2 } }
            }
        });
}
