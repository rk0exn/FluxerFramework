using Newtonsoft.Json;

namespace Fluxer.API.Rest
{
    internal class ModifyGuildApplicationCommandPermissionsParams
    {
        [JsonProperty("permissions")]
        public ApplicationCommandPermissions[] Permissions { get; set; }
    }
}
