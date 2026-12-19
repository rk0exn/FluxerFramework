using System.Collections.Generic;

namespace Fluxer.Rpc
{
    public interface IRpcMessageChannel : IMessageChannel
    {
        IReadOnlyCollection<RpcMessage> CachedMessages { get; }
    }
}
