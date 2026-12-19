using System;

namespace Fluxer.WebSocket
{
    public abstract class SocketEntity<T> : IEntity<T>
        where T : IEquatable<T>
    {
        internal DiscordSocketClient Fluxer { get; }
        /// <inheritdoc />
        public T Id { get; }

        internal SocketEntity(DiscordSocketClient discord, T id)
        {
            Fluxer = discord;
            Id = id;
        }
    }
}
