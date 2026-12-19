using System;

namespace FluxerFramework
{
    public interface IEntity<TId>
        where TId : IEquatable<TId>
    {
        ///// <summary> Gets the IDiscordClient that created this object. </summary>
        //IDiscordClient Fluxer { get; }

        /// <summary>
        ///     Gets the unique identifier for this object.
        /// </summary>
        TId Id { get; }

    }
}
