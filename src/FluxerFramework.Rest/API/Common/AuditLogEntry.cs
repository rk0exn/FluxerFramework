using Newtonsoft.Json;
using System.Globalization;

namespace FluxerFramework.API
{
    internal class AuditLogEntry
    {
        [JsonProperty("target_id")]
        public string RawTargetId { get; set; }

        [JsonIgnore]
        public ulong? TargetId
        {
            get => ulong.TryParse(RawTargetId, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : null;
            set => RawTargetId = value?.ToString(CultureInfo.InvariantCulture);
        }
        [JsonProperty("user_id")]
        public ulong? UserId { get; set; }

        [JsonProperty("changes")]
        public AuditLogChange[] Changes { get; set; }
        [JsonProperty("options")]
        public AuditLogOptions Options { get; set; }

        [JsonProperty("id")]
        public ulong Id { get; set; }

        [JsonProperty("action_type")]
        public ActionType Action { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }
    }
}
