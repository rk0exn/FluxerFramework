using System.Collections.Generic;

namespace FluxerFramework.Rpc
{
    public interface IRpcMessageChannel : IMessageChannel
    {
        IReadOnlyCollection<RpcMessage> CachedMessages { get; }
    }
}
