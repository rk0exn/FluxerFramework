using FluxerFramework.Net.Rest;

namespace FluxerFramework.Rest
{
    /// <summary>
    ///     Represents a configuration class for <see cref="DiscordRestClient"/>.
    /// </summary>
    public class DiscordRestConfig : DiscordConfig
    {
        /// <summary>The Fluxer instance origin used for endpoint discovery.</summary>
        public string InstanceOrigin { get; set; } = "https://fluxer.app";

        /// <summary> Gets or sets the provider used to generate new REST connections. </summary>
        public RestClientProvider RestClientProvider { get; set; } = DefaultRestClientProvider.Instance;

        public bool APIOnRestInteractionCreation { get; set; } = true;
    }
}
