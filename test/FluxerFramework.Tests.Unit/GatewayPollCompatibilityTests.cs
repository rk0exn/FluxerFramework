using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FluxerFramework.API.Gateway;
using FluxerFramework.WebSocket;
using Newtonsoft.Json.Linq;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class GatewayPollCompatibilityTests
{
    [Fact]
    public async Task VotesAndBatchesUpdateCacheBeforeCompatibilityCallbacks()
    {
        using var client = new TestClient();
        var message = await CreateAsync(client);
        var added = new List<ulong>();
        var removed = new List<ulong>();
        var changes = new List<SocketPollVoteChange>();
        var totals = new List<ulong>();
        client.PollVoteChanged += change =>
        {
            changes.Add(change);
            totals.Add(change.Message.Poll.Value.Results.Value.TotalVotes);
            return Task.CompletedTask;
        };
        client.PollVoteAdded += (user, channel, cached, guild, answer) =>
        {
            if (user.HasValue && user.Value.Id == 901 && channel.Id == 20 &&
                cached.Value == message && guild?.Value.Id == 10)
                added.Add(answer);
            return Task.CompletedTask;
        };
        client.PollVoteRemoved += (_, _, _, _, id) => { removed.Add(id); return Task.CompletedTask; };
        await VoteAsync(client, "ADD_MANY", """{"votes":[{"user_id":"901","answer_id":2},{"user_id":"901","answer_id":1}]}""");
        await VoteAsync(client, "REMOVE", """{"user_id":"901","answer_id":2}""");
        Assert.Equal(new ulong[] { 2, 1 }, added);
        Assert.Equal(new ulong[] { 2 }, removed);
        Assert.Equal(new ulong[] { 1, 2, 1 }, totals);
        Assert.Equal(1UL, Assert.Single(message.Poll.Value.Results.Value.AnswerCounts).AnswerId);
        Assert.False(changes.Last().IsAdded);
        Assert.Equal(901UL, changes.Last().UserId);
        Assert.Equal(2UL, changes.Last().AnswerId);
    }

    [Fact]
    public async Task AnonymousAndHiddenVotesNeverInventVoterOrAnswerIds()
    {
        using var client = new TestClient();
        var message = await CreateAsync(client, hidden: true);
        var changes = new List<SocketPollVoteChange>();
        int identified = 0;
        client.PollVoteChanged += change => { changes.Add(change); return Task.CompletedTask; };
        client.PollVoteAdded += (_, _, _, _, _) => { identified++; return Task.CompletedTask; };
        client.PollVoteRemoved += (_, _, _, _, _) => { identified++; return Task.CompletedTask; };
        await VoteAsync(client, "ADD", "{}");
        await VoteAsync(client, "ADD_MANY", """{"votes":[{},{}]}""");
        await VoteAsync(client, "REMOVE_MANY", """{"votes":[{},{}]}""");
        var result = message.Poll.Value.Results.Value;
        Assert.Equal(1UL, result.TotalVotes);
        Assert.False(result.HasAnswerCounts);
        Assert.Empty(result.AnswerCounts);
        Assert.Equal(5, changes.Count);
        Assert.All(changes, change => { Assert.Null(change.UserId); Assert.Null(change.AnswerId); });
        Assert.Equal(0, identified);
        await Dispatch(client, GatewayOpCode.Dispatch, 3, "MESSAGE_POLL_OWN_VOTES_UPDATE",
            JObject.Parse("""{"channel_id":"20","guild_id":"10","message_id":"50","answer_ids":[2]}"""));
        Assert.Equal(2UL, Assert.Single(message.Poll.Value.Results.Value.MyAnswerIds));
        Assert.Equal(1UL, message.Poll.Value.Results.Value.TotalVotes);
        await VoteAsync(client, "REMOVE", "{}");
        await VoteAsync(client, "REMOVE", "{}");
        Assert.Equal(0UL, message.Poll.Value.Results.Value.TotalVotes);
    }

    [Fact]
    public async Task PublicAnonymousCountsAndOwnVotesSurviveMessageUpdateWithoutMeVoted()
    {
        using var client = new TestClient();
        var message = await CreateAsync(client, anonymous: true);
        SocketPollVoteChange change = default;
        client.PollVoteChanged += value => { change = value; return Task.CompletedTask; };
        await VoteAsync(client, "ADD", """{"answer_id":1}""");
        Assert.Null(change.UserId);
        Assert.Equal(1UL, change.AnswerId);
        Assert.Equal(1U, Assert.Single(message.Poll.Value.Results.Value.AnswerCounts).Count);
        await Dispatch(client, GatewayOpCode.Dispatch, 3, "MESSAGE_POLL_OWN_VOTES_UPDATE",
            JObject.Parse("""{"channel_id":"20","guild_id":"10","message_id":"50","answer_ids":[1]}"""));
        Assert.True(Assert.Single(message.Poll.Value.Results.Value.AnswerCounts).MeVoted);
        var update = Payload(false, true);
        update["poll"]["results"] = JObject.Parse("""{"is_finalized":false,"total_votes":2,"answer_counts":[{"id":1,"count":2}]}""");
        await Dispatch(client, GatewayOpCode.Dispatch, 4, "MESSAGE_UPDATE", update);
        var count = Assert.Single(message.Poll.Value.Results.Value.AnswerCounts);
        Assert.Equal(2U, count.Count);
        Assert.True(count.MeVoted);
        update["poll"]["results"]["is_finalized"] = true;
        await Dispatch(client, GatewayOpCode.Dispatch, 5, "MESSAGE_UPDATE", update);
        var final = message.Poll.Value.Results.Value;
        Assert.True(final.IsFinalized);
        Assert.False(Assert.Single(final.AnswerCounts).MeVoted);
        Assert.Empty(final.MyAnswerIds);
        update["poll"] = null;
        await Dispatch(client, GatewayOpCode.Dispatch, 6, "MESSAGE_UPDATE", update);
        Assert.Null(message.Poll);
    }

    [Fact]
    public async Task GatewayResultSystemMessageRetainsPollFieldsAndReference()
    {
        using var client = new TestClient();
        var sent = await CreateAsync(client);
        var payload = JObject.Parse("""
            {"id":"312","guild_id":"10","channel_id":"20","type":46,"content":"","timestamp":"2026-12-14T00:00:00Z",
             "author":{"id":"900","username":"testbot","discriminator":"0001","bot":true},
             "message_reference":{"guild_id":"10","channel_id":"20","message_id":"50"},
             "embeds":[{"type":"poll_result","fields":[{"name":"poll_question_text","value":"When?"},
                {"name":"total_votes","value":"3"},{"name":"victor_answer_votes","value":"3"}]}]}
            """);
        await Dispatch(client, GatewayOpCode.Dispatch, 2, "MESSAGE_CREATE", payload);
        var message = Assert.IsType<SocketSystemMessage>(sent.Channel.GetCachedMessage(312));
        Assert.Equal(MessageType.PollResult, message.Type);
        Assert.Equal(sent.Id, message.Reference.MessageId.Value);
        var embed = Assert.Single(message.Embeds);
        Assert.Equal(EmbedType.PollResult, embed.Type);
        Assert.Equal("When?", embed.Fields.Single(f => f.Name == "poll_question_text").Value);
    }

    [Fact]
    public async Task MissingMessageAndGuildCanStillReportVoteWithoutDownloading()
    {
        using var client = new TestClient();
        ulong? voter = null;
        bool unavailable = false;
        client.PollVoteAdded += (user, channel, message, guild, answer) =>
        {
            voter = user.Id;
            unavailable = !channel.HasValue && !message.HasValue && guild.HasValue && !guild.Value.HasValue;
            return Task.CompletedTask;
        };
        await VoteAsync(client, "ADD", """{"user_id":"999","answer_id":1}""");
        Assert.Equal(999UL, voter);
        Assert.True(unavailable);
    }

    [Fact]
    public void PollAndStagePermissionBitsSurviveOriginalModifyOverloads()
    {
        var guild = new GuildPermissions(seeVotesOnAnonymousPolls: true, moderateStage: true).Modify(sendPolls: true);
        var channel = new ChannelPermissions(seeVotesOnAnonymousPolls: true, moderateStage: true).Modify(sendPolls: true);
        Assert.Equal((1UL << 49) | (1UL << 55) | (1UL << 56), guild.RawValue);
        Assert.Equal(guild.RawValue, channel.RawValue);
        Assert.True(GuildPermissions.All.SendPolls && GuildPermissions.All.SeeVotesOnAnonymousPolls);
        Assert.True(GuildPermissions.All.ModerateStage && GuildPermissions.All.RequestToSpeak);
        Assert.True(ChannelPermissions.Text.SendPolls && ChannelPermissions.Text.SeeVotesOnAnonymousPolls);
        Assert.True(ChannelPermissions.Stage.ModerateStage && ChannelPermissions.Stage.RequestToSpeak);
        Assert.False(ChannelPermissions.Text.ModerateStage);
        var overwrite = new OverwritePermissions(seeVotesOnAnonymousPolls: PermValue.Deny)
            .Modify(moderateStage: PermValue.Allow).Modify(sendPolls: PermValue.Allow);
        Assert.Equal(PermValue.Deny, overwrite.SeeVotesOnAnonymousPolls);
        Assert.Equal(PermValue.Allow, overwrite.ModerateStage);
        Assert.Equal(PermValue.Allow, overwrite.SendPolls);
    }

    private static Task VoteAsync(TestClient client, string suffix, string fields)
    {
        var data = JObject.Parse(fields);
        data["guild_id"] = "10";
        data["channel_id"] = "20";
        data["message_id"] = "50";
        return Dispatch(client, GatewayOpCode.Dispatch, 2, "MESSAGE_POLL_VOTE_" + suffix, data);
    }

    private static JObject Payload(bool hidden, bool anonymous)
    {
        var data = JObject.Parse("""
            {"id":"50","guild_id":"10","channel_id":"20","type":0,"content":"","timestamp":"2026-12-14T00:00:00Z",
             "author":{"id":"900","username":"self","discriminator":"0001"},"attachments":[],"mentions":[],"embeds":[],
             "poll":{"question":{"text":"test"},"answers":[{"answer_id":1,"poll_media":{"text":"one"}},
                {"answer_id":2,"poll_media":{"text":"two"}}],"layout_type":1,"expiry":"2026-12-15T00:00:00Z",
                "allow_multiselect":true,"results":{"is_finalized":false,"total_votes":0}}}
            """);
        data["poll"]["anonymous_voting"] = anonymous;
        data["poll"]["results_visibility"] = hidden ? 2 : 0;
        if (!hidden) data["poll"]["results"]["answer_counts"] = new JArray();
        return data;
    }

    private static async Task<SocketUserMessage> CreateAsync(TestClient client, bool hidden = false, bool anonymous = false)
    {
        var guild = client.AddGuild(new ExtendedGuild
        {
            Id = 10, Name = "test", Channels = [new API.Channel { Id = 20, Name = "test", Type = ChannelType.Text }],
            Threads = [], Presences = [], VoiceStates = [], GuildScheduledEvents = [],
            Members = [new API.GuildMember { User = User(900), Roles = Array.Empty<ulong>() },
                new API.GuildMember { User = User(901), Roles = Array.Empty<ulong>() }]
        }, client.State);
        await guild.SyncPromise;
        await Dispatch(client, GatewayOpCode.Dispatch, 1, "MESSAGE_CREATE", Payload(hidden, anonymous));
        return Assert.IsType<SocketUserMessage>(guild.GetTextChannel(20).GetCachedMessage(50));
    }

    private static API.User User(ulong id) => new() { Id = id, Username = "user", Discriminator = "0001" };

    private sealed class TestClient : DiscordSocketClient
    {
        public TestClient() : base(new DiscordSocketConfig { MessageCacheSize = 20 })
            => CurrentUser = SocketSelfUser.Create(this, State, User(900));
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ProcessMessageAsync")]
    private static extern Task Dispatch(DiscordSocketClient client, GatewayOpCode opcode, int? sequence, string type, object payload);
}
