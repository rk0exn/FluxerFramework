using FluxerFramework.Rest;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Model = FluxerFramework.API.Channel;
using ThreadMember = FluxerFramework.API.ThreadMember;

namespace FluxerFramework.WebSocket
{
    /// <summary>
    ///     Represents a thread channel inside of a guild.
    /// </summary>
    [DebuggerDisplay(@"{DebuggerDisplay,nq}")]
    public class SocketThreadChannel : SocketTextChannel, IThreadChannel
    {
        /// <inheritdoc/>
        public ThreadType Type { get; private set; }

        /// <summary>
        ///     Gets the owner of the current thread.
        /// </summary>
        public SocketThreadUser Owner
        {
            get
            {
                if (GetUser(_ownerId) is { } member)
                    return member;

                // Ownership survives leaving a thread. Looking up the owner must not rejoin it.
                return Guild.GetUser(_ownerId) is { } owner ? SocketThreadUser.Create(Guild, this, owner) : null;
            }
        }

        /// <inheritdoc/>
        public SocketThreadUser CurrentUser
            => GetUser(Fluxer.CurrentUser.Id);

        /// <inheritdoc/>
        public bool HasJoined { get; private set; }

        /// <summary>
        ///     <see langword="true"/> if this thread is private, otherwise <see langword="false"/>
        /// </summary>
        public bool IsPrivateThread
            => Type == ThreadType.PrivateThread;

        /// <summary>
        ///     Gets the parent channel this thread resides in.
        /// </summary>
        public SocketGuildChannel ParentChannel { get; private set; }

        /// <inheritdoc/>
        public int MessageCount { get; private set; } = -1;

        /// <inheritdoc/>
        public int MemberCount { get; internal set; } = -1;

        /// <inheritdoc/>
        public bool IsArchived { get; private set; }

        /// <inheritdoc/>
        public DateTimeOffset ArchiveTimestamp { get; private set; }

        /// <inheritdoc/>
        public ThreadArchiveDuration AutoArchiveDuration { get; private set; }

        /// <inheritdoc/>
        public bool IsLocked { get; private set; }

        /// <inheritdoc/>
        public bool? IsInvitable { get; private set; }

        /// <inheritdoc/>
        public IReadOnlyCollection<ulong> AppliedTags { get; private set; }

        /// <inheritdoc cref="IThreadChannel.CreatedAt"/>
        public override DateTimeOffset CreatedAt { get; }

        /// <inheritdoc cref="IThreadChannel.OwnerId"/>
        ulong IThreadChannel.OwnerId => _ownerId;

        /// <summary>
        ///     Gets a collection of cached users within this thread.
        /// </summary>
        public new IReadOnlyCollection<SocketThreadUser> Users =>
            _members.Values.ToImmutableArray();

        private ConcurrentDictionary<ulong, SocketThreadUser> _members;

        private string DebuggerDisplay => $"{Name} ({Id}, Thread)";

        private bool _usersDownloaded;
        private bool _detached;

#if NET9_0_OR_GREATER
        private readonly Lock _memberLock = new();
#else
        private readonly object _memberLock = new();
#endif

        private ulong _ownerId;

        internal SocketThreadChannel(DiscordSocketClient discord, SocketGuild guild, ulong id, SocketGuildChannel parent,
            DateTimeOffset? createdAt)
            : base(discord, id, guild)
        {
            ParentChannel = parent;
            _members = new ConcurrentDictionary<ulong, SocketThreadUser>();
            CreatedAt = createdAt ?? new DateTimeOffset(2022, 1, 9, 0, 0, 0, TimeSpan.Zero);
        }

        internal new static SocketThreadChannel Create(SocketGuild guild, ClientState state, Model model)
        {
            var parent = model.CategoryId is ulong id ? state.GetChannel(id) as SocketGuildChannel : null;
            if (parent?.Guild.Id != guild.Id)
                parent = null;
            var entity = new SocketThreadChannel(guild.Fluxer, guild, model.Id, parent, model.ThreadMetadata.GetValueOrDefault()?.CreatedAt.GetValueOrDefault(null));
            entity.Update(state, model);
            return entity;
        }

        internal override void Update(ClientState state, Model model)
        {
            base.Update(state, model);

            Type = (ThreadType)model.Type;
            MessageCount = model.MessageCount.GetValueOrDefault(MessageCount);
            MemberCount = model.MemberCount.GetValueOrDefault(MemberCount);

            if (model.ThreadMetadata.IsSpecified)
            {
                IsInvitable = model.ThreadMetadata.Value.Invitable.ToNullable();
                IsArchived = model.ThreadMetadata.Value.Archived;
                ArchiveTimestamp = model.ThreadMetadata.Value.ArchiveTimestamp;
                AutoArchiveDuration = model.ThreadMetadata.Value.AutoArchiveDuration;
                IsLocked = model.ThreadMetadata.Value.Locked.GetValueOrDefault(false);
            }

            if (model.OwnerId.IsSpecified)
            {
                _ownerId = model.OwnerId.Value;
            }

            if (model.AppliedTags.IsSpecified || AppliedTags == null)
                AppliedTags = (model.AppliedTags.GetValueOrDefault() ?? Array.Empty<ulong>()).ToImmutableArray();
        }

        internal void ApplyCurrentMembership(ClientState state, ThreadMember model)
        {
            // READY builds a new state before publishing the new CurrentUser.
            var selfId = Fluxer.ApiClient.CurrentUserId ?? Fluxer.CurrentUser?.Id;
            if (selfId is not ulong id)
                return;
            if (model == null)
                RemoveUsers([id]);
            else
                AddOrUpdateThreadMember(model, state, id);
        }

        internal IReadOnlyCollection<SocketThreadUser> RemoveUsers(ulong[] users)
        {
            List<SocketThreadUser> threadUsers = new();
            lock (_memberLock)
            {
                foreach (var userId in users)
                {
                    if (_members.TryRemove(userId, out var user))
                    {
                        user.GlobalUser?.RemoveRef(Fluxer);
                        threadUsers.Add(user);
                    }
                    if ((Fluxer.ApiClient.CurrentUserId ?? Fluxer.CurrentUser?.Id) == userId) HasJoined = false;
                }
            }
            return threadUsers.ToImmutableArray();
        }

        internal SocketThreadUser AddOrUpdateThreadMember(ThreadMember model, ClientState state, ulong? selfId = null)
        {
            var embeddedUser = model.GuildMember.GetValueOrDefault()?.User;
            var userId = model.UserId.IsSpecified ? model.UserId.Value : embeddedUser?.Id ?? selfId
                ?? throw new InvalidOperationException("Thread member has no user ID.");
            if ((selfId.HasValue && selfId != userId) || (embeddedUser != null && embeddedUser.Id != userId))
                throw new InvalidOperationException("The thread member and guild user IDs do not match.");

            lock (_memberLock)
            {
                if (_detached)
                    return null;

                var guildMember = embeddedUser != null
                    ? Guild.AddOrUpdateUser(model.GuildMember.Value, state)
                    : Guild.GetUser(userId);
                if (_members.TryGetValue(userId, out var member))
                    member.Update(model, guildMember);
                else
                {
                    // A thread membership alone does not establish a new guild membership.
                    guildMember ??= SocketGuildUser.Create(Guild, state, new API.User { Id = userId });
                    member = SocketThreadUser.Create(Guild, this, model, userId, guildMember);
                    member.GlobalUser.AddRef();
                    _members[userId] = member;
                }
                if ((Fluxer.ApiClient.CurrentUserId ?? Fluxer.CurrentUser?.Id) == userId)
                    HasJoined = true;
                return member;
            }
        }

        internal void ReplaceMembers(ClientState state, ThreadMember[] members)
        {
            lock (_memberLock)
            {
                if (_detached)
                    return;
                var ids = new HashSet<ulong>();
                foreach (var model in members)
                    ids.Add(AddOrUpdateThreadMember(model, state).Id);
                RemoveUsers(_members.Keys.Where(id => !ids.Contains(id)).ToArray());
                MemberCount = Math.Min(ids.Count, 50);
                _usersDownloaded = true;
            }
        }

        internal void ClearMembers()
        {
            lock (_memberLock)
            {
                _detached = true;
                foreach (var user in _members.Values)
                    user.GlobalUser?.RemoveRef(Fluxer);
                _members.Clear();
                HasJoined = false;
            }
        }

        /// <inheritdoc cref="SocketGuildChannel.GetUser"/>
        public new SocketThreadUser GetUser(ulong id)
            => _members.TryGetValue(id, out var user) ? user : null;

        /// <summary>
        ///     Gets all users inside this thread.
        /// </summary>
        /// <remarks>
        ///     If all users are not downloaded then this method will call <see cref="DownloadUsersAsync(RequestOptions)"/> and return the result.
        /// </remarks>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>A task representing the download operation.</returns>
        public async Task<IReadOnlyCollection<SocketThreadUser>> GetUsersAsync(RequestOptions options = null)
        {
            // download all users if we haven't
            if (!_usersDownloaded)
                await DownloadUsersAsync(options).ConfigureAwait(false);

            return Users;
        }

        /// <summary>
        ///     Downloads all users that have access to this thread.
        /// </summary>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>A task representing the asynchronous download operation.</returns>
        public async Task DownloadUsersAsync(RequestOptions options = null)
        {
            ulong? cursor = null;
            while (true)
            {
                var users = await Fluxer.ApiClient.ListThreadMembersAsync(Id, cursor, DiscordConfig.MaxThreadMembersPerBatch, options).ConfigureAwait(false);
                foreach (var user in users)
                    if (AddOrUpdateThreadMember(user, Fluxer.State) == null)
                        return;
                if (users.Length < DiscordConfig.MaxThreadMembersPerBatch)
                    break;

                var next = users.Max(x => x.UserId.GetValueOrDefault());
                if (next <= cursor.GetValueOrDefault())
                    throw new InvalidOperationException("Thread member pagination did not advance.");
                cursor = next;
            }
            _usersDownloaded = true;
        }

        internal new SocketThreadChannel Clone()
        {
            var snapshot = (SocketThreadChannel)MemberwiseClone();
            snapshot._members = new ConcurrentDictionary<ulong, SocketThreadUser>(_members);
            snapshot._detached = true;
            return snapshot;
        }

        /// <inheritdoc/>
        public Task JoinAsync(RequestOptions options = null)
            => Fluxer.ApiClient.JoinThreadAsync(Id, options);

        /// <inheritdoc/>
        public Task LeaveAsync(RequestOptions options = null)
             => Fluxer.ApiClient.LeaveThreadAsync(Id, options);

        /// <summary>
        ///     Adds a user to this thread.
        /// </summary>
        /// <param name="user">The <see cref="IGuildUser"/> to add.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous operation of adding a member to a thread.
        /// </returns>
        public Task AddUserAsync(IGuildUser user, RequestOptions options = null)
            => Fluxer.ApiClient.AddThreadMemberAsync(Id, user.Id, options);

        /// <summary>
        ///     Removes a user from this thread.
        /// </summary>
        /// <param name="user">The <see cref="IGuildUser"/> to remove from this thread.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous operation of removing a user from this thread.
        /// </returns>
        public Task RemoveUserAsync(IGuildUser user, RequestOptions options = null)
            => Fluxer.ApiClient.RemoveThreadMemberAsync(Id, user.Id, options);

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task AddPermissionOverwriteAsync(IRole role, OverwritePermissions permissions, RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task AddPermissionOverwriteAsync(IUser user, OverwritePermissions permissions, RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task<IInviteMetadata> CreateInviteAsync(int? maxAge = 86400, int? maxUses = null, bool isTemporary = false, bool isUnique = false, RequestOptions options = null, IEnumerable<ulong> roleIds = null, IEnumerable<ulong> userIds = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task<IInviteMetadata> CreateInviteToApplicationAsync(ulong applicationId, int? maxAge, int? maxUses = null, bool isTemporary = false, bool isUnique = false, RequestOptions options = null, IEnumerable<ulong> userIds = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task<IInviteMetadata> CreateInviteToStreamAsync(IUser user, int? maxAge, int? maxUses = null, bool isTemporary = false, bool isUnique = false, RequestOptions options = null, IEnumerable<ulong> userIds = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task<RestWebhook> CreateWebhookAsync(string name, Stream avatar = null, RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task<IReadOnlyCollection<IInviteMetadata>> GetInvitesAsync(RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>Threads inherit permission overwrites from their parent channel.</remarks>
        public override OverwritePermissions? GetPermissionOverwrite(IRole role)
            => ParentChannel?.GetPermissionOverwrite(role);

        /// <inheritdoc/>
        /// <remarks>Threads inherit permission overwrites from their parent channel.</remarks>
        public override OverwritePermissions? GetPermissionOverwrite(IUser user)
            => ParentChannel?.GetPermissionOverwrite(user);

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task<RestWebhook> GetWebhookAsync(ulong id, RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task<IReadOnlyCollection<RestWebhook>> GetWebhooksAsync(RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        public override Task ModifyAsync(Action<TextChannelProperties> func, RequestOptions options = null)
            => ThreadHelper.ModifyAsync(this, Fluxer, func, options);

        /// <inheritdoc/>
        public Task ModifyAsync(Action<ThreadChannelProperties> func, RequestOptions options = null)
            => ThreadHelper.ModifyAsync(this, Fluxer, func, options);

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task RemovePermissionOverwriteAsync(IRole role, RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task RemovePermissionOverwriteAsync(IUser user, RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override IReadOnlyCollection<Overwrite> PermissionOverwrites
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/>
        /// <remarks>
        ///     <b>This method is not supported in threads.</b>
        /// </remarks>
        public override Task SyncPermissionsAsync(RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc/> <exception cref="NotSupportedException">This method is not supported in threads.</exception>
        public override Task<IReadOnlyCollection<RestThreadChannel>> GetActiveThreadsAsync(RequestOptions options = null)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc />
        /// <remarks>
        ///     This method is not supported in threads.
        /// </remarks>
        /// <exception cref="NotSupportedException">This method is not supported in threads.</exception>
        public override Task<IReadOnlyCollection<RestThreadChannel>> GetPublicArchivedThreadsAsync(int? limit, DateTimeOffset? before, RequestOptions options)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc />
        /// <remarks>
        ///     This method is not supported in threads.
        /// </remarks>
        /// <exception cref="NotSupportedException">This method is not supported in threads.</exception>
        public override Task<IReadOnlyCollection<RestThreadChannel>> GetPrivateArchivedThreadsAsync(int? limit, DateTimeOffset? before, RequestOptions options)
            => throw new NotSupportedException("This method is not supported in threads.");

        /// <inheritdoc />
        /// <remarks>
        ///     This method is not supported in threads.
        /// </remarks>
        /// <exception cref="NotSupportedException">This method is not supported in threads.</exception>
        public override Task<IReadOnlyCollection<RestThreadChannel>> GetJoinedPrivateArchivedThreadsAsync(int? limit, DateTimeOffset? before, RequestOptions options)
            => throw new NotSupportedException("This method is not supported in threads.");

        string IChannel.Name => Name;
    }
}
