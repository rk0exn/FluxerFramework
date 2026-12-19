using Newtonsoft.Json;

namespace FluxerFramework.API.Rest
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class CreateDMChannelParams
    {
        [JsonProperty("recipient_id")]
        public ulong RecipientId { get; }

        public CreateDMChannelParams(ulong recipientId)
        {
            RecipientId = recipientId;
        }
    }
}
