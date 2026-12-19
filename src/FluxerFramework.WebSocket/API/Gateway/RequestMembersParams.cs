using Newtonsoft.Json;
using System.Collections.Generic;

namespace FluxerFramework.API.Gateway
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class RequestMembersParams
    {
        [JsonProperty("query")]
        public string Query { get; set; }
        [JsonProperty("limit")]
        public int Limit { get; set; }

        [JsonProperty("guild_id")]
        public ulong GuildId { get; set; }
    }
}
