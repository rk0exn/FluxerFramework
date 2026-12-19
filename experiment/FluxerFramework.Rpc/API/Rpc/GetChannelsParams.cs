#pragma warning disable CS1591
using Newtonsoft.Json;

namespace FluxerFramework.API.Rpc
{
    internal class GetChannelsParams
    {
        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
    }
}
