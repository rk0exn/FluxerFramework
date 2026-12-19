using System;
using System.Threading.Tasks;
using Model = FluxerFramework.API.Channel;

namespace FluxerFramework.Rest
{
    /// <summary>A REST-backed Fluxer link channel.</summary>
    public class RestLinkChannel : RestGuildChannel, ILinkChannel
    {
        /// <inheritdoc />
        public string Url { get; private set; }

        internal RestLinkChannel(BaseDiscordClient client, IGuild guild, ulong id, ulong guildId)
            : base(client, guild, id, guildId) { }

        internal static new RestLinkChannel Create(BaseDiscordClient client, IGuild guild, Model model)
        {
            var channel = new RestLinkChannel(client, guild, model.Id, guild?.Id ?? model.GuildId.Value);
            channel.Update(model);
            return channel;
        }

        internal override void Update(Model model)
        {
            base.Update(model);
            if (model.LinkUrl.IsSpecified)
                Url = model.LinkUrl.Value;
        }

        /// <inheritdoc />
        public async Task ModifyAsync(Action<LinkChannelProperties> func, RequestOptions options = null)
        {
            var model = await ChannelHelper.ModifyAsync(this, Fluxer, func, options).ConfigureAwait(false);
            Update(model);
        }
    }
}
