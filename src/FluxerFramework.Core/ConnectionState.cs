namespace FluxerFramework
{
    /// <summary> Specifies the connection state of a client. </summary>
    public enum ConnectionState : byte
    {
        /// <summary> The client has disconnected from Fluxer. </summary>
        Disconnected,
        /// <summary> The client is connecting to Fluxer. </summary>
        Connecting,
        /// <summary> The client has established a connection to Fluxer. </summary>
        Connected,
        /// <summary> The client is disconnecting from Fluxer. </summary>
        Disconnecting
    }
}
