using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Model = FluxerFramework.API.UserGuild;

namespace FluxerFramework.Rest
{
    [DebuggerDisplay(@"{DebuggerDisplay,nq}")]
    public class RestUserGuild : RestEntity<ulong>, IUserGuild
    {
        private string _iconId;

        /// <inheritdoc />
        public string Name { get; private set; }
        /// <inheritdoc />
        public bool IsOwner { get; private set; }
        /// <inheritdoc />
        public GuildPermissions Permissions { get; private set; }

        /// <inheritdoc />
        public DateTimeOffset CreatedAt => SnowflakeUtils.FromSnowflake(Id);
        /// <inheritdoc />
        public string IconUrl => CDN.WithMediaBase(CDN.GetGuildIconUrl(Id, _iconId), Fluxer?.ApiClient.DiscoveredMediaUrl);
        /// <inheritdoc />
        public GuildFeatures Features { get; private set; }

        /// <inheritdoc />
        public int? ApproximateMemberCount { get; private set; }

        /// <inheritdoc />
        public int? ApproximatePresenceCount { get; private set; }

        internal RestUserGuild(BaseDiscordClient discord, ulong id)
            : base(discord, id)
        {
        }
        internal static RestUserGuild Create(BaseDiscordClient discord, Model model)
        {
            var entity = new RestUserGuild(discord, model.Id);
            entity.Update(model);
            return entity;
        }

        internal void Update(Model model)
        {
            _iconId = model.Icon;
            IsOwner = model.Owner;
            Name = model.Name;
            Permissions = new GuildPermissions(model.Permissions);
            Features = model.Features;
            ApproximateMemberCount = model.ApproximateMemberCount.IsSpecified ? model.ApproximateMemberCount.Value : null;
            ApproximatePresenceCount = model.ApproximatePresenceCount.IsSpecified ? model.ApproximatePresenceCount.Value : null;
        }

        public Task LeaveAsync(RequestOptions options = null)
            => Fluxer.ApiClient.LeaveGuildAsync(Id, options);

        public async Task<RestGuildUser> GetCurrentUserGuildMemberAsync(RequestOptions options = null)
        {
            var user = await Fluxer.ApiClient.GetCurrentUserGuildMember(Id, options);
            return RestGuildUser.Create(Fluxer, null, user, Id);
        }

        /// <inheritdoc />
        public Task DeleteAsync(RequestOptions options = null)
            => Fluxer.ApiClient.DeleteGuildAsync(Id, options);

        public override string ToString() => Name;
        private string DebuggerDisplay => $"{Name} ({Id}{(IsOwner ? ", Owned" : "")})";
    }
}
