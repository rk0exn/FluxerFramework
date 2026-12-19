using Newtonsoft.Json;

namespace FluxerFramework.API.Rest
{
    internal class ModifyGuildApplicationCommandPermissionsParams
    {
        [JsonProperty("permissions")]
        public ApplicationCommandPermissions[] Permissions { get; set; }
    }
}
