using System;

namespace FluxerFramework.Net
{
    /// <summary>
    ///     The exception that is thrown when the user is being rate limited by Fluxer.
    /// </summary>
    public class RateLimitedException : TimeoutException
    {
        /// <summary>
        ///     Gets the request object used to send the request.
        /// </summary>
        public IRequest Request { get; }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RateLimitedException" /> class using the
        ///     <paramref name="request"/> sent.
        /// </summary>
        public RateLimitedException(IRequest request)
            : this(request, null)
        {
        }

        internal RateLimitedException(IRequest request, Exception innerException)
            : base("You are being rate limited.", innerException)
        {
            Request = request;
        }
    }
}
