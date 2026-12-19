using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class PresenceUpdateParams

    {
        [JsonProperty("status")]
        public UserStatus Status { get; set; }
        [JsonProperty("afk")]
        public bool IsAFK { get; set; }
        [JsonProperty("custom_status")]
        public Optional<CustomStatusParams> CustomStatus { get; set; }
    }

    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class CustomStatusParams
    {
        [JsonProperty("text")]
        public string Text { get; set; }
    }
}
