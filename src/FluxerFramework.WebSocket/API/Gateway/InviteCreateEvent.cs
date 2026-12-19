using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway;

// Fluxer sends a complete invite with nested channel/guild objects and metadata.
// Keep the Discord-shaped flat IDs for older payloads and existing initializers.
internal class InviteCreateEvent : InviteMetadata
{
    [JsonProperty("channel_id")]
    public ulong LegacyChannelId { get; set; }

    [JsonIgnore]
    public ulong ChannelId
    {
        get => Channel?.Id ?? LegacyChannelId;
        set => LegacyChannelId = value;
    }

    [JsonProperty("guild_id")]
    public Optional<ulong> LegacyGuildId { get; set; }

    [JsonIgnore]
    public Optional<ulong> GuildId
    {
        get => Guild.IsSpecified
            ? Guild.Value != null ? new Optional<ulong>(Guild.Value.Id) : default
            : LegacyGuildId;
        set => LegacyGuildId = value;
    }
}
