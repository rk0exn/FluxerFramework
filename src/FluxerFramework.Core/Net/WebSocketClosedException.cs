using System;
namespace FluxerFramework.Net
{
    /// <summary>
    ///     The exception that is thrown when the WebSocket session is closed by Fluxer.
    /// </summary>
    public class WebSocketClosedException : Exception
    {
        /// <summary>
        ///     Gets the close code sent by Fluxer.
        /// </summary>
        /// <returns>
        ///     A 
        ///     <see href="https://discord.com/developers/docs/topics/opcodes-and-status-codes#gateway-gateway-close-event-codes">close code</see>
        ///     from Fluxer.
        /// </returns>
        public int CloseCode { get; }
        /// <summary>
        ///     Gets the reason of the interruption.
        /// </summary>
        public string Reason { get; }

        /// <summary>
        ///     Initializes a new instance of the <see cref="WebSocketClosedException" /> using a Discord close code
        ///     and an optional reason.
        /// </summary>
        public WebSocketClosedException(int closeCode, string reason = null)
            : this(closeCode, reason, null)
        {
        }

        internal WebSocketClosedException(int closeCode, string reason, Exception innerException)
            : base($"The server sent close {closeCode}{(reason != null ? $": \"{reason}\"" : "")}", innerException)
        {
            CloseCode = closeCode;
            Reason = reason;
        }
    }
}
