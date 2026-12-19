using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

using Model = FluxerFramework.API.Invite;

namespace FluxerFramework.Rest
{
    [DebuggerDisplay(@"{DebuggerDisplay,nq}")]
    public class RestInvite : RestEntity<string>, IInvite, IUpdateable
    {
        public ChannelType ChannelType { get; private set; }
        /// <inheritdoc />
        public string ChannelName { get; private set; }
        /// <inheritdoc />
        public string GuildName { get; private set; }
        /// <inheritdoc />
        public int? PresenceCount { get; private set; }
        /// <inheritdoc />
        public int? MemberCount { get; private set; }
        /// <inheritdoc />
        public ulong ChannelId { get; private set; }
        /// <inheritdoc />
        public ulong? GuildId { get; private set; }
        /// <inheritdoc />
        public IUser Inviter { get; private set; }
        /// <inheritdoc />
        public IUser TargetUser { get; private set; }
        /// <inheritdoc />
        public TargetUserType TargetUserType { get; private set; }

        /// <summary>
        ///     Gets the guild this invite is linked to.
        /// </summary>
        /// <returns>
        ///     A partial guild object representing the guild that the invite points to.
        /// </returns>
        public PartialGuild PartialGuild { get; private set; }

        /// <inheritdoc cref="IInvite.Application" />
        public RestApplication Application { get; private set; }

        /// <inheritdoc />
        public DateTimeOffset? ExpiresAt { get; private set; }

        /// <summary>
        ///     Gets guild scheduled event data. <see langword="null" /> if event id was invalid.
        /// </summary>
        public RestGuildEvent ScheduledEvent { get; private set; }

        /// <summary>
        ///     Gets the roles assigned to the user upon accepting the invite.
        /// </summary>
        public IReadOnlyCollection<RestRole> Roles { get; private set; }

        internal IChannel Channel { get; }

        internal IGuild Guild { get; }

        /// <inheritdoc />
        public string Code => Id;
        /// <inheritdoc />
        public string Url => Fluxer.ApiClient.DiscoveredInviteUrl is string inviteBase ? $"{inviteBase}{Uri.EscapeDataString(Code)}" : null;

        internal RestInvite(BaseDiscordClient discord, IGuild guild, IChannel channel, string id)
            : base(discord, id)
        {
            Guild = guild;
            Channel = channel;
        }
        internal static RestInvite Create(BaseDiscordClient discord, IGuild guild, IChannel channel, Model model)
        {
            var entity = new RestInvite(discord, guild, channel, model.Code);
            entity.Update(model);
            return entity;
        }
        internal void Update(Model model)
        {
            var inviteGuild = model.Guild.GetValueOrDefault(null);
            GuildId = inviteGuild?.Id;
            ChannelId = model.Channel.Id;
            GuildName = inviteGuild?.Name;
            ChannelName = model.Channel.Name;
            MemberCount = model.MemberCount.IsSpecified ? model.MemberCount.Value : null;
            PresenceCount = model.PresenceCount.IsSpecified ? model.PresenceCount.Value : null;
            ChannelType = (ChannelType)model.Channel.Type;
            Inviter = model.Inviter.IsSpecified && model.Inviter.Value != null ? RestUser.Create(Fluxer, model.Inviter.Value) : null;
            TargetUser = model.TargetUser.IsSpecified && model.TargetUser.Value != null ? RestUser.Create(Fluxer, model.TargetUser.Value) : null;
            TargetUserType = model.TargetUserType.IsSpecified ? model.TargetUserType.Value : TargetUserType.Undefined;

            PartialGuild = inviteGuild != null ? PartialGuildExtensions.Create(inviteGuild, Fluxer?.ApiClient.DiscoveredMediaUrl) : null;
            Application = model.Application.IsSpecified && model.Application.Value != null
                ? RestApplication.Create(Fluxer, model.Application.Value) : null;

            ExpiresAt = model.ExpiresAt.IsSpecified ? model.ExpiresAt.Value : null;

            ScheduledEvent = model.ScheduledEvent.IsSpecified && model.ScheduledEvent.Value != null
                ? RestGuildEvent.Create(Fluxer, Guild, model.ScheduledEvent.Value) : null;

            Roles = model.Roles.IsSpecified && model.Roles.Value != null
                ? [..model.Roles.Value.Select(x => RestRole.Create(Fluxer, Guild, x))]
                : ImmutableArray<RestRole>.Empty;
        }

        /// <inheritdoc />
        public async Task UpdateAsync(RequestOptions options = null)
        {
            var model = await Fluxer.ApiClient.GetInviteAsync(Code, options).ConfigureAwait(false);
            Update(model);
        }
        /// <inheritdoc />
        public Task DeleteAsync(RequestOptions options = null)
            => InviteHelper.DeleteAsync(this, Fluxer, options);

        /// <inheritdoc />
        public Task<TargetUsersJobStatus> GetTargetUsersJobStatusAsync(RequestOptions options = null)
            => InviteHelper.GetTargetUsersJobStatusAsync(Fluxer, Code, options);

        /// <inheritdoc />
        public Task<IReadOnlyCollection<ulong>> GetTargetUsersAsync(RequestOptions options = null)
            => InviteHelper.GetInviteTargetUsersAsync(Fluxer, Code, options);

        /// <inheritdoc />
        public Task ModifyTargetUsersAsync(IEnumerable<ulong> userIds, RequestOptions options = null)
            => InviteHelper.ModifyInviteTargetUsersAsync(Fluxer, Code, userIds, options);

        /// <summary>
        ///     Gets the URL of the invite.
        /// </summary>
        /// <returns>
        ///     A string that resolves to the Url of the invite.
        /// </returns>
        public override string ToString() => Url;
        private string DebuggerDisplay => $"{Url} ({GuildName} / {ChannelName})";

        #region IInvite

        /// <inheritdoc />
        IGuild IInvite.Guild
        {
            get
            {
                if (Guild != null)
                    return Guild;
                if (Channel is IGuildChannel guildChannel)
                    return guildChannel.Guild; //If it fails, it'll still return this exception
                throw new InvalidOperationException("Unable to return this entity's parent unless it was fetched through that object.");
            }
        }
        /// <inheritdoc />
        IChannel IInvite.Channel
        {
            get
            {
                if (Channel != null)
                    return Channel;
                throw new InvalidOperationException("Unable to return this entity's parent unless it was fetched through that object.");
            }
        }

        /// <inheritdoc />
        IApplication IInvite.Application => Application;
        
        #endregion
    }
}
