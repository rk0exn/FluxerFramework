using Newtonsoft.Json;

namespace FluxerFramework.API.Rest
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    internal class DeleteMessagesParams
    {
        [JsonProperty("messages")]
        public ulong[] MessageIds { get; }

        public DeleteMessagesParams(ulong[] messageIds)
        {
            MessageIds = messageIds;
        }
    }
}
