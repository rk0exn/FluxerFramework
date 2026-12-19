using System.Diagnostics;

namespace FluxerFramework.WebSocket
{
    /// <summary>
    ///     Represents a WebSocket-based voice server.
    /// </summary>
    [DebuggerDisplay(@"{DebuggerDisplay,nq}")]
    public class SocketVoiceServer
    {
        /// <summary>
        ///     Gets the guild associated with the voice server.
        /// </summary>
        /// <returns>
        ///     A cached entity of the guild.
        /// </returns>
        public Cacheable<IGuild, ulong> Guild { get; }
        /// <summary>
        ///     Gets the endpoint URL of the voice server host.
        /// </summary>
        /// <returns>
        ///     An URL representing the voice server host.
        /// </returns>
        public string Endpoint { get; }
        /// <summary>
        /// 	Gets the voice connection token.
        /// </summary>
        /// <returns>
        /// 	A voice connection token.
        /// </returns>
        public string Token { get; }
        /// <summary>Gets the channel this voice grant belongs to.</summary>
        public ulong ChannelId { get; }
        /// <summary>Gets the Fluxer voice connection identifier.</summary>
        public string ConnectionId { get; }
        /// <summary>Gets the server-issued media encryption key, when present.</summary>
        public string E2eeKey { get; }

        /// <summary>The LiveKit room, when present in the grant.</summary>
        public string Room { get; internal init; }
        /// <summary>The audience room number for a stage, or null for the main room.</summary>
        public int? Shard { get; internal init; }

        internal SocketVoiceServer(Cacheable<IGuild, ulong> guild, string endpoint, string token, ulong channelId = 0, string connectionId = null, string e2eeKey = null)
        {
            Guild = guild;
            Endpoint = endpoint;
            Token = token;
            ChannelId = channelId;
            ConnectionId = connectionId;
            E2eeKey = e2eeKey;
        }

        private string DebuggerDisplay => $"SocketVoiceServer ({Guild.Id})";
    }
}
