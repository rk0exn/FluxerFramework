using FluxerFramework.Rest;
using System;
using System.Threading.Tasks;
using Model = FluxerFramework.API.Channel;

namespace FluxerFramework.WebSocket
{
    /// <summary>A Gateway-backed Fluxer link channel.</summary>
    public class SocketLinkChannel : SocketGuildChannel, ILinkChannel
    {
        /// <inheritdoc />
        public string Url { get; private set; }

        internal SocketLinkChannel(SocketGuild guild, ulong id) : base(guild.Fluxer, id, guild) { }

        internal static new SocketLinkChannel Create(SocketGuild guild, ClientState state, Model model)
        {
            var channel = new SocketLinkChannel(guild, model.Id);
            channel.Update(state, model);
            return channel;
        }

        internal override void Update(ClientState state, Model model)
        {
            base.Update(state, model);
            if (model.LinkUrl.IsSpecified)
                Url = model.LinkUrl.Value;
        }

        /// <inheritdoc />
        public Task ModifyAsync(Action<LinkChannelProperties> func, RequestOptions options = null)
            => ChannelHelper.ModifyAsync(this, Fluxer, func, options);
    }
}
