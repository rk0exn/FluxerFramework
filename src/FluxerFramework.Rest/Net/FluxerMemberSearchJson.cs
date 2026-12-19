using FluxerFramework.API;
using FluxerFramework.API.Rest;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluxerFramework.Net.Rest;

// Discord's member-search predicates and cursor are not Fluxer's wire contract.
// Translate only representable predicates instead of allowing the server to ignore them.
internal static class FluxerMemberSearchJson
{
    internal static string Serialize(SearchGuildMembersParamsV2 args, int offset = 0, int? pageLimit = null)
    {
        ArgumentNullException.ThrowIfNull(args);
        if (args.After.IsSpecified && args.After.Value != null || args.Before.IsSpecified && args.Before.Value != null)
            throw Unsupported("Composite member-search cursors");
        if (args.OrQuery.IsSpecified && args.OrQuery.Value != null && !IsEmpty(args.OrQuery.Value))
            throw Unsupported("OR groups across member-search fields");

        var request = new WireMemberSearchRequest { Offset = offset == 0 ? null : offset };
        if (args.Limit.IsSpecified && args.Limit.Value.HasValue)
        {
            int limit = args.Limit.Value.Value;
            if (limit < 1 || limit > DiscordConfig.MaxUsersPerBatch)
                throw new ArgumentOutOfRangeException(nameof(args), "Member-search limits must be between 1 and 1000.");
            request.Limit = Math.Min(limit, 100);
        }
        if (pageLimit.HasValue)
            request.Limit = pageLimit;

        if (args.Sort.IsSpecified)
        {
            request.SortBy = "joinedAt";
            request.SortOrder = args.Sort.Value switch
            {
                MemberSearchV2SortType.MemberSinceNewestFirst => "desc",
                MemberSearchV2SortType.MemberSinceOldestFirst => "asc",
                _ => throw Unsupported("Sorting members by account creation time")
            };
        }

        if (args.AndQuery.IsSpecified && args.AndQuery.Value != null)
        {
            var filter = args.AndQuery.Value;
            if (filter.SafetySignals.IsSpecified || filter.DidRejoin.IsSpecified || filter.IsPending.IsSpecified)
                throw Unsupported("Safety-signal, rejoin, and pending-membership filters");
            if (filter.UserId.IsSpecified)
                throw Unsupported("Exact user-ID predicates and user-ID ranges");

            if (filter.RoleIds.IsSpecified && filter.RoleIds.Value != null)
            {
                var roles = filter.RoleIds.Value;
                RejectRange(roles, "Role-ID ranges");
                var all = Values<ulong>(roles.AndQuery, "Role IDs");
                var any = Values<ulong>(roles.OrQuery, "Role IDs");
                if (any.Length > 1)
                    throw Unsupported("OR predicates for multiple role IDs");
                var combined = all.Concat(any).Distinct().ToArray();
                if (combined.Length > 10 || combined.Any(id => id == 0))
                    throw new ArgumentException("Fluxer member search accepts at most ten nonzero role IDs.", nameof(args));
                if (combined.Length != 0)
                    request.RoleIds = combined.Select(id => id.ToString(CultureInfo.InvariantCulture)).ToArray();
            }

            if (filter.Usernames.IsSpecified && filter.Usernames.Value != null)
            {
                var names = filter.Usernames.Value;
                RejectRange(names, "Username ranges");
                var all = Values<string>(names.AndQuery, "Usernames");
                var any = Values<string>(names.OrQuery, "Usernames");
                if (all.Length != 0 || any.Length > 1)
                    throw Unsupported("Compound username predicates");
                if (any.Length == 1)
                {
                    if (any[0] == null || any[0].Length > 100)
                        throw new ArgumentException("A Fluxer member-search query must contain at most 100 characters.", nameof(args));
                    request.Query = any[0];
                }
            }

            if (filter.GuildJoinedAt.IsSpecified && filter.GuildJoinedAt.Value != null)
            {
                var joined = filter.GuildJoinedAt.Value;
                RejectValues(joined, "Non-range membership-date predicates");
                if (joined.Range.IsSpecified && joined.Range.Value != null)
                {
                    var range = joined.Range.Value;
                    // The public Discord.NET shape uses milliseconds; Fluxer indexes seconds.
                    if (range.GreaterThanOrEqual.IsSpecified)
                        request.JoinedAtGte = CeilingSeconds(range.GreaterThanOrEqual.Value);
                    if (range.LessThanOrEqual.IsSpecified)
                        request.JoinedAtLte = FloorSeconds(range.LessThanOrEqual.Value);
                    if (request.JoinedAtGte.HasValue && request.JoinedAtLte.HasValue && request.JoinedAtGte > request.JoinedAtLte)
                        throw new ArgumentException("The membership-date range contains no whole Unix second.", nameof(args));
                }
            }

            if (filter.SourceInviteCode.IsSpecified && filter.SourceInviteCode.Value != null)
            {
                var codes = filter.SourceInviteCode.Value;
                RejectRange(codes, "Invite-code ranges");
                if (Values<string>(codes.AndQuery, "Invite codes").Length != 0)
                    throw Unsupported("AND predicates for invite codes");
                var values = Values<string>(codes.OrQuery, "Invite codes").Distinct().ToArray();
                if (values.Length > 10 || values.Any(string.IsNullOrEmpty))
                    throw new ArgumentException("Fluxer member search accepts at most ten nonempty invite codes.", nameof(args));
                if (values.Length != 0)
                    request.SourceInviteCodes = values;
            }

            if (filter.JoinSourceType.IsSpecified && filter.JoinSourceType.Value != null)
            {
                var sources = filter.JoinSourceType.Value;
                RejectRange(sources, "Join-source ranges");
                if (Values<int>(sources.AndQuery, "Join sources").Length != 0)
                    throw Unsupported("AND predicates for join sources");
                var values = Values<int>(sources.OrQuery, "Join sources").Select(ToNativeJoinSource).Distinct().ToArray();
                if (values.Length > 10)
                    throw new ArgumentException("Fluxer member search accepts at most ten join sources.", nameof(args));
                if (values.Length != 0)
                    request.JoinSourceTypes = values;
            }
        }

        return JsonSerializer.Serialize(request, FluxerMemberSearchJsonContext.Default.WireMemberSearchRequest);
    }

    internal static GuildMemberSearchResponse Deserialize(Stream stream)
    {
        var data = JsonSerializer.Deserialize(stream, FluxerMemberSearchJsonContext.Default.WireMemberSearchResponse)
            ?? throw new JsonException("Fluxer returned an empty member-search response.");
        return new GuildMemberSearchResponse
        {
            GuildId = data.GuildId,
            Members = (data.Members ?? Array.Empty<WireMemberSearchUser>()).Select(ToMember).ToArray(),
            PageResultCount = data.PageResultCount,
            TotalResultCount = data.TotalResultCount,
            Indexing = data.Indexing
        };
    }

    private static SupplementalGuildUser ToMember(WireMemberSearchUser data)
    {
        if (data == null || data.UserId == 0)
            throw new JsonException("Fluxer returned a member-search result without a user ID.");
        return new SupplementalGuildUser
        {
            Member = new GuildMember
            {
                User = new User
                {
                    Id = data.UserId,
                    Username = data.Username,
                    Discriminator = data.Discriminator,
                    GlobalName = data.GlobalName,
                    Bot = data.IsBot
                },
                Nick = data.Nickname,
                Roles = data.RoleIds ?? Array.Empty<ulong>(),
                JoinedAt = DateTimeOffset.FromUnixTimeSeconds(data.JoinedAt)
            },
            InviteCode = data.Supplemental?.SourceInviteCode,
            InviterId = data.Supplemental?.InviterId,
            JoinSourceType = data.Supplemental?.JoinSourceType switch
            {
                0 => JoinSourceType.GuildCreator,
                1 => JoinSourceType.InviteCode,
                2 => JoinSourceType.VanityUrl,
                3 => JoinSourceType.BotInvite,
                4 => JoinSourceType.AdminForceAdd,
                6 => JoinSourceType.ServerDiscovery,
                _ => JoinSourceType.Unknown
            }
        };
    }

    private static int ToNativeJoinSource(int value) => (JoinSourceType)value switch
    {
        JoinSourceType.GuildCreator => 0,
        JoinSourceType.InviteCode => 1,
        JoinSourceType.VanityUrl => 2,
        JoinSourceType.BotInvite => 3,
        JoinSourceType.AdminForceAdd => 4,
        JoinSourceType.ServerDiscovery => 6,
        _ => throw Unsupported($"Join source {(JoinSourceType)value}")
    };

    private static T[] Values<T>(Optional<System.Collections.Generic.IEnumerable<object>> values, string name)
    {
        if (!values.IsSpecified || values.Value == null)
            return Array.Empty<T>();
        return values.Value.Select(value => value is T typed ? typed : throw new ArgumentException($"{name} must contain {typeof(T).Name} values.")).ToArray();
    }

    private static void RejectRange(SearchQueryProperties query, string feature)
    {
        if (query.Range.IsSpecified && query.Range.Value != null)
            throw Unsupported(feature);
    }

    private static void RejectValues(SearchQueryProperties query, string feature)
    {
        if (query.AndQuery.IsSpecified && query.AndQuery.Value?.Any() == true ||
            query.OrQuery.IsSpecified && query.OrQuery.Value?.Any() == true)
            throw Unsupported(feature);
    }

    private static bool IsEmpty(API.Rest.MemberSearchFilter filter)
        => !filter.SafetySignals.IsSpecified && !filter.RoleIds.IsSpecified && !filter.UserId.IsSpecified &&
           !filter.GuildJoinedAt.IsSpecified && !filter.SourceInviteCode.IsSpecified && !filter.JoinSourceType.IsSpecified &&
           !filter.DidRejoin.IsSpecified && !filter.IsPending.IsSpecified && !filter.Usernames.IsSpecified;

    private static long CeilingSeconds(long milliseconds)
        => milliseconds / 1000 + (milliseconds % 1000 > 0 ? 1 : 0);

    private static long FloorSeconds(long milliseconds)
        => milliseconds / 1000 - (milliseconds % 1000 < 0 ? 1 : 0);

    private static NotSupportedException Unsupported(string feature)
        => new($"{feature} cannot be represented by Fluxer's member-search API.");
}

internal sealed class WireMemberSearchRequest
{
    [JsonPropertyName("query")] public string Query { get; set; }
    [JsonPropertyName("limit")] public int? Limit { get; set; }
    [JsonPropertyName("offset")] public int? Offset { get; set; }
    [JsonPropertyName("role_ids")] public string[] RoleIds { get; set; }
    [JsonPropertyName("joined_at_gte")] public long? JoinedAtGte { get; set; }
    [JsonPropertyName("joined_at_lte")] public long? JoinedAtLte { get; set; }
    [JsonPropertyName("join_source_type")] public int[] JoinSourceTypes { get; set; }
    [JsonPropertyName("source_invite_code")] public string[] SourceInviteCodes { get; set; }
    [JsonPropertyName("sort_by")] public string SortBy { get; set; }
    [JsonPropertyName("sort_order")] public string SortOrder { get; set; }
}

internal sealed class WireMemberSearchResponse
{
    [JsonPropertyName("guild_id"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] public ulong GuildId { get; set; }
    [JsonPropertyName("members")] public WireMemberSearchUser[] Members { get; set; }
    [JsonPropertyName("page_result_count")] public int PageResultCount { get; set; }
    [JsonPropertyName("total_result_count")] public int TotalResultCount { get; set; }
    [JsonPropertyName("indexing")] public bool Indexing { get; set; }
}

internal sealed class WireMemberSearchUser
{
    [JsonPropertyName("user_id"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] public ulong UserId { get; set; }
    [JsonPropertyName("username")] public string Username { get; set; }
    [JsonPropertyName("discriminator")] public string Discriminator { get; set; }
    [JsonPropertyName("global_name")] public string GlobalName { get; set; }
    [JsonPropertyName("nickname")] public string Nickname { get; set; }
    [JsonPropertyName("role_ids"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] public ulong[] RoleIds { get; set; }
    [JsonPropertyName("joined_at")] public long JoinedAt { get; set; }
    [JsonPropertyName("is_bot")] public bool IsBot { get; set; }
    [JsonPropertyName("supplemental")] public WireMemberSearchSupplemental Supplemental { get; set; }
}

internal sealed class WireMemberSearchSupplemental
{
    [JsonPropertyName("join_source_type")] public int? JoinSourceType { get; set; }
    [JsonPropertyName("source_invite_code")] public string SourceInviteCode { get; set; }
    [JsonPropertyName("inviter_id"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] public ulong? InviterId { get; set; }
}

[JsonSourceGenerationOptions(DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(WireMemberSearchRequest))]
[JsonSerializable(typeof(WireMemberSearchResponse))]
internal partial class FluxerMemberSearchJsonContext : JsonSerializerContext
{
}
