using Newtonsoft.Json;

namespace FluxerFramework.API.Rest
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class ModifyGuildRolesParams : ModifyGuildRoleParams
    {
        [JsonProperty("id")]
        public ulong Id { get; }
        [JsonProperty("position")]
        public int Position { get; }

        public ModifyGuildRolesParams(ulong id, int position)
        {
            Id = id;
            Position = position;
        }
    }
}
