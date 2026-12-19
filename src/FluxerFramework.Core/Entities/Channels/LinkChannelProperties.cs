namespace FluxerFramework
{
    /// <summary>Properties used to create or modify a Fluxer link channel.</summary>
    public class LinkChannelProperties : GuildChannelProperties
    {
        /// <summary>The destination URL. Null clears it when modifying a channel.</summary>
        public Optional<string> Url { get; set; }
    }
}
