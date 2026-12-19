#pragma warning disable CS1591
using Newtonsoft.Json;

namespace Fluxer.API.Rpc
{
    internal class GuildSubscriptionParams
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
    }
}
