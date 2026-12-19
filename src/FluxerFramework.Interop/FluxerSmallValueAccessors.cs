using System.Runtime.CompilerServices;

namespace FluxerFramework.Interop;

internal static class FluxerSmallValueAccessors
{
    // The public getters intentionally hide these setters. Typed access preserves
    // null collection states instead of normalizing them through the constructor.
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref FluxerFramework.UserStatus Status(FluxerFramework.WebSocket.SocketPresence value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ActiveClients>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.ClientType> Clients(FluxerFramework.WebSocket.SocketPresence value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Activities>k__BackingField")]
    internal static extern ref IReadOnlyCollection<FluxerFramework.IActivity> Activities(FluxerFramework.WebSocket.SocketPresence value);
}
