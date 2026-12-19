#pragma warning disable CS1591
using Newtonsoft.Json;

namespace Fluxer.API.Rpc
{
    internal class AuthenticateParams
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
    }
}
