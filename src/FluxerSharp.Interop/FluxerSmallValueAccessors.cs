using System.Runtime.CompilerServices;

namespace Fluxer.Interop;

internal static class FluxerSmallValueAccessors
{
    // The public getters intentionally hide these setters. Typed access preserves
    // null collection states instead of normalizing them through the constructor.
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Status>k__BackingField")]
    internal static extern ref Fluxer.UserStatus Status(Fluxer.WebSocket.SocketPresence value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ActiveClients>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Fluxer.ClientType> Clients(Fluxer.WebSocket.SocketPresence value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Activities>k__BackingField")]
    internal static extern ref IReadOnlyCollection<Fluxer.IActivity> Activities(Fluxer.WebSocket.SocketPresence value);
}
