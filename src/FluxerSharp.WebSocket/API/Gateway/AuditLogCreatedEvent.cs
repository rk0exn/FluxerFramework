using Newtonsoft.Json;

namespace Fluxer.API.Gateway;

internal class AuditLogCreatedEvent : AuditLogEntry
{
    [JsonProperty("guild_id")]
    public ulong GuildId { get; set; }
}
