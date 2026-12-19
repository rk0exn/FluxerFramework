using System;
using System.Threading.Tasks;

namespace FluxerFramework
{
    /// <summary>A Fluxer guild channel whose content is a link.</summary>
    public interface ILinkChannel : IGuildChannel
    {
        /// <summary>The destination URL, or null when no destination is configured.</summary>
        string Url { get; }

        /// <summary>Changes link-channel properties.</summary>
        Task ModifyAsync(Action<LinkChannelProperties> func, RequestOptions options = null);
    }
}
