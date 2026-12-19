using System;

namespace FluxerFramework.Rest
{
    public abstract class RestEntity<T> : IEntity<T>
        where T : IEquatable<T>
    {
        internal BaseDiscordClient Fluxer { get; }
        public T Id { get; }

        internal RestEntity(BaseDiscordClient discord, T id)
        {
            Fluxer = discord;
            Id = id;
        }
    }
}
