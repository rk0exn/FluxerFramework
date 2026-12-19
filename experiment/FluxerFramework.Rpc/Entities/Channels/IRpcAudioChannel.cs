using System.Collections.Generic;

namespace FluxerFramework.Rpc
{
    public interface IRpcAudioChannel : IAudioChannel
    {
        IReadOnlyCollection<RpcVoiceState> VoiceStates { get; }
    }
}
