using System.Collections.Generic;

namespace Fluxer.Rpc
{
    public interface IRpcAudioChannel : IAudioChannel
    {
        IReadOnlyCollection<RpcVoiceState> VoiceStates { get; }
    }
}
