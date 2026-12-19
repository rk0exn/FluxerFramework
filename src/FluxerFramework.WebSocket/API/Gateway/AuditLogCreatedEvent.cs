using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway;

internal class AuditLogCreatedEvent : AuditLogEntry
{
    [JsonProperty("guild_id")]
    public ulong GuildId { get; set; }
}
