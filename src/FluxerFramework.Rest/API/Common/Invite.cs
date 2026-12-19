using Newtonsoft.Json;
using System;

namespace FluxerFramework.API;

internal class Invite
{
    [JsonProperty("code")]
    public string Code { get; set; }

    [JsonProperty("guild")]
    public Optional<PartialGuild> Guild { get; set; }

    [JsonProperty("channel")]
    public InviteChannel Channel { get; set; }

    [JsonProperty("inviter")]
    public Optional<User> Inviter { get; set; }

    [JsonProperty("presence_count")]
    public Optional<int?> NativePresenceCount { get; set; }

    [JsonProperty("member_count")]
    public Optional<int?> NativeMemberCount { get; set; }

    [JsonProperty("approximate_presence_count")]
    public Optional<int?> LegacyPresenceCount { get; set; }

    [JsonProperty("approximate_member_count")]
    public Optional<int?> LegacyMemberCount { get; set; }

    [JsonIgnore]
    public Optional<int?> PresenceCount
    {
        get => NativePresenceCount.IsSpecified ? NativePresenceCount : LegacyPresenceCount;
        set => NativePresenceCount = value;
    }

    [JsonIgnore]
    public Optional<int?> MemberCount
    {
        get => NativeMemberCount.IsSpecified ? NativeMemberCount : LegacyMemberCount;
        set => NativeMemberCount = value;
    }

    [JsonProperty("target_user")]
    public Optional<User> TargetUser { get; set; }

    [JsonProperty("target_type")]
    public Optional<TargetUserType> TargetUserType { get; set; }

    [JsonProperty("target_application")]
    public Optional<Application> Application { get; set; }

    [JsonProperty("expires_at")]
    public Optional<DateTimeOffset?> ExpiresAt { get; set; }

    [JsonProperty("guild_scheduled_event")]
    public Optional<GuildScheduledEvent> ScheduledEvent { get; set; }

    [JsonProperty("roles")]
    public Optional<Role[]> Roles { get; set; }
}
