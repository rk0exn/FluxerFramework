using System;

namespace Fluxer.Net
{
    /// <summary>
    ///     Represents a generic request to be sent to Fluxer.
    /// </summary>
    public interface IRequest
    {
        DateTimeOffset? TimeoutAt { get; }
        RequestOptions Options { get; }
    }
}
