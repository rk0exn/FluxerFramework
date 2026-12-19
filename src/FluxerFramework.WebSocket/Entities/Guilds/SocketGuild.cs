using FluxerFramework.API.Gateway;
using FluxerFramework.Audio;
using FluxerFramework.Rest;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using AutoModRuleModel = FluxerFramework.API.AutoModerationRule;
using ChannelModel = FluxerFramework.API.Channel;
using EmojiUpdateModel = FluxerFramework.API.Gateway.GuildEmojiUpdateEvent;
using EventModel = FluxerFramework.API.GuildScheduledEvent;
using ExtendedModel = FluxerFramework.API.Gateway.ExtendedGuild;
using GuildSyncModel = FluxerFramework.API.Gateway.GuildSyncEvent;
using MemberModel = FluxerFramework.API.GuildMember;
using Model = FluxerFramework.API.Guild;
using PresenceModel = FluxerFramework.API.Presence;
using RoleModel = FluxerFramework.API.Role;
using StickerModel = FluxerFramework.API.Sticker;
using UserModel = FluxerFramework.API.User;
using VoiceStateModel = FluxerFramework.API.VoiceState;

namespace FluxerFramework.WebSocket
{
    /// <summary>
    ///     Represents a WebSocket-based guild object.
    /// </summary>
    [DebuggerDisplay(@"{DebuggerDisplay,nq}")]
    public class SocketGuild : SocketEntity<ulong>, IGuild, IDisposable
    {
        #region SocketGuild
#pragma warning disable IDISP002, IDISP006
        private readonly SemaphoreSlim _audioLock;
        private TaskCompletionSource<bool> _syncPromise, _downloaderPromise;
        private TaskCompletionSource<IAudioClient> _audioConnectPromise;
        private CancellationTokenSource _audioConnectCancellation;
        private readonly VoiceReconnectWindow _voiceReconnect = new();
        private ConcurrentDictionary<ulong, SocketGuildChannel> _channels;
        private ConcurrentDictionary<ulong, SocketGuildUser> _members;
        private ConcurrentDictionary<ulong, SocketRole> _roles;
        private ConcurrentDictionary<ulong, SocketVoiceState> _voiceStates;
        private ConcurrentDictionary<ulong, SocketCustomSticker> _stickers;
        private ConcurrentDictionary<ulong, SocketGuildEvent> _events;
        private ConcurrentDictionary<ulong, SocketAutoModRule> _automodRules;
        private ImmutableArray<GuildEmote> _emotes;

        private readonly AuditLogCache _auditLogs;

        private FluxerLiveKitAudioClient _audioClient;
        private VoiceStateUpdateParams _voiceStateUpdateParams;
#pragma warning restore IDISP002, IDISP006

        /// <inheritdoc />
        public string Name { get; private set; }
        /// <inheritdoc />
        public int AFKTimeout { get; private set; }
        /// <inheritdoc />
        public bool IsWidgetEnabled { get; private set; }
        /// <inheritdoc />
        public VerificationLevel VerificationLevel { get; private set; }
        /// <inheritdoc />
        public MfaLevel MfaLevel { get; private set; }
        /// <inheritdoc />
        public DefaultMessageNotifications DefaultMessageNotifications { get; private set; }
        /// <inheritdoc />
        public ExplicitContentFilterLevel ExplicitContentFilter { get; private set; }
        /// <summary>
        ///     Gets the number of members.
        /// </summary>
        /// <remarks>
        ///     This property retrieves the number of members returned by Fluxer.
        ///     <note type="tip">
        ///     <para>
        ///         Due to how this property is returned by Discord instead of relying on the WebSocket cache, the
        ///         number here is the most accurate in terms of counting the number of users within this guild.
        ///     </para>
        ///     <para>
        ///         Use this instead of enumerating the count of the
        ///         <see cref="FluxerFramework.WebSocket.SocketGuild.Users" /> collection, as you may see discrepancy
        ///         between that and this property.
        ///     </para>
        ///     </note>
        /// </remarks>
        public int MemberCount { get; internal set; }
        /// <summary> Gets the number of members downloaded to the local guild cache. </summary>
        public int DownloadedMemberCount { get; private set; }
        internal bool IsAvailable { get; private set; }
        /// <summary> Indicates whether the client is connected to this guild. </summary>
        public bool IsConnected { get; internal set; }
        /// <inheritdoc />
        public ulong? ApplicationId { get; internal set; }

        internal ulong? AFKChannelId { get; private set; }
        internal ulong? WidgetChannelId { get; private set; }
        internal ulong? SafetyAlertsChannelId { get; private set; }
        internal ulong? SystemChannelId { get; private set; }
        internal ulong? RulesChannelId { get; private set; }
        internal ulong? PublicUpdatesChannelId { get; private set; }
        /// <inheritdoc />
        public ulong OwnerId { get; private set; }
        /// <summary> Gets the user that owns this guild. </summary>
        public SocketGuildUser Owner => GetUser(OwnerId);
        /// <inheritdoc />
        public string VoiceRegionId { get; private set; }
        /// <inheritdoc />
        public string IconId { get; private set; }
        /// <inheritdoc />
        public string SplashId { get; private set; }
        /// <inheritdoc />
        public string DiscoverySplashId { get; private set; }
        /// <inheritdoc />
        public PremiumTier PremiumTier { get; private set; }
        /// <inheritdoc />
        public string BannerId { get; private set; }
        /// <inheritdoc />
        public string VanityURLCode { get; private set; }
        /// <inheritdoc />
        public SystemChannelMessageDeny SystemChannelFlags { get; private set; }
        /// <inheritdoc />
        public string Description { get; private set; }
        /// <inheritdoc />
        public int PremiumSubscriptionCount { get; private set; }
        /// <inheritdoc />
        public string PreferredLocale { get; private set; } = string.Empty;
        /// <inheritdoc />
        public int? MaxPresences { get; private set; }
        /// <inheritdoc />
        public int? MaxMembers { get; private set; }
        /// <inheritdoc />
        public int? MaxVideoChannelUsers { get; private set; }
        /// <inheritdoc />
        public int? MaxStageVideoChannelUsers { get; private set; }
        /// <inheritdoc />
        public NsfwLevel NsfwLevel { get; private set; }
        /// <inheritdoc />
        public CultureInfo PreferredCulture { get; private set; } = CultureInfo.InvariantCulture;
        /// <inheritdoc />
        public bool IsBoostProgressBarEnabled { get; private set; }
        /// <inheritdoc />
        public GuildFeatures Features { get; private set; } = new(GuildFeature.None, Array.Empty<string>());
        /// <inheritdoc/>
        public GuildIncidentsData IncidentsData { get; private set; }

        /// <inheritdoc />
        public GuildInventorySettings? InventorySettings { get; private set; }

        /// <inheritdoc />
        public DateTimeOffset CreatedAt => SnowflakeUtils.FromSnowflake(Id);
        /// <inheritdoc />
        public string IconUrl => CDN.WithMediaBase(CDN.GetGuildIconUrl(Id, IconId), Fluxer?.ApiClient.DiscoveredMediaUrl);
        /// <inheritdoc />
        public string SplashUrl => CDN.WithMediaBase(CDN.GetGuildSplashUrl(Id, SplashId), Fluxer?.ApiClient.DiscoveredMediaUrl);
        /// <inheritdoc />
        public string DiscoverySplashUrl => CDN.GetGuildDiscoverySplashUrl(Id, DiscoverySplashId);
        /// <inheritdoc />
        public string BannerUrl => CDN.WithMediaBase(CDN.GetGuildBannerUrl(Id, BannerId, ImageFormat.Auto), Fluxer?.ApiClient.DiscoveredMediaUrl);
        /// <summary> Indicates whether the client has all the members downloaded to the local guild cache. </summary>
        public bool HasAllMembers => MemberCount <= DownloadedMemberCount;// _downloaderPromise.Task.IsCompleted;
        /// <summary> Indicates whether the guild cache is synced to this guild. </summary>
        public bool IsSynced => _syncPromise.Task.IsCompleted;
        public Task SyncPromise => _syncPromise.Task;
        public Task DownloaderPromise => _downloaderPromise.Task;
        /// <summary>
        ///     Gets the <see cref="IAudioClient" /> associated with this guild.
        /// </summary>
        public IAudioClient AudioClient => _audioClient;
        internal bool HasVoiceConnection => Volatile.Read(ref _voiceStateUpdateParams) != null;
        /// <summary>
        ///     Gets the default channel in this guild.
        /// </summary>
        /// <remarks>
        ///     This property retrieves the first viewable text channel for this guild.
        ///     <note type="warning">
        ///         This channel does not guarantee the user can send message to it, as it only looks for the first viewable
        ///         text channel.
        ///     </note>
        /// </remarks>
        /// <returns>
        ///     A <see cref="SocketTextChannel"/> representing the first viewable channel that the user has access to.
        /// </returns>
        public SocketTextChannel DefaultChannel => TextChannels
            .Where(c => CurrentUser.GetPermissions(c).ViewChannel && c is not IThreadChannel)
            .OrderBy(c => c.Position)
            .FirstOrDefault();
        /// <summary>
        ///     Gets the AFK voice channel in this guild.
        /// </summary>
        /// <returns>
        ///     A <see cref="SocketVoiceChannel" /> that the AFK users will be moved to after they have idled for too
        ///     long; <see langword="null"/> if none is set.
        /// </returns>
        public SocketVoiceChannel AFKChannel
        {
            get
            {
                var id = AFKChannelId;
                return id.HasValue ? GetVoiceChannel(id.Value) : null;
            }
        }
        /// <inheritdoc/>
        public int MaxBitrate
            => GuildHelper.GetMaxBitrate(PremiumTier);
        /// <inheritdoc/>
        public ulong MaxUploadLimit
            => GuildHelper.GetUploadLimit(PremiumTier);
        /// <summary>
        ///     Gets the widget channel (i.e. the channel set in the guild's widget settings) in this guild.
        /// </summary>
        /// <returns>
        ///     A channel set within the server's widget settings; <see langword="null"/> if none is set.
        /// </returns>
        public SocketGuildChannel WidgetChannel
        {
            get
            {
                var id = WidgetChannelId;
                return id.HasValue ? GetChannel(id.Value) : null;
            }
        }

        /// <summary>
        ///     Gets the safety alerts channel in this guild.
        /// </summary>
        /// <returns>
        ///     The channel set for receiving safety alerts channel; <see langword="null"/> if none is set.
        /// </returns>
        public SocketGuildChannel SafetyAlertsChannel
        {
            get
            {
                var id = SafetyAlertsChannelId;
                return id.HasValue ? GetChannel(id.Value) : null;
            }
        }

        /// <summary>
        ///     Gets the system channel where randomized welcome messages are sent in this guild.
        /// </summary>
        /// <returns>
        ///     A text channel where randomized welcome messages will be sent to; <see langword="null"/> if none is set.
        /// </returns>
        public SocketTextChannel SystemChannel
        {
            get
            {
                var id = SystemChannelId;
                return id.HasValue ? GetTextChannel(id.Value) : null;
            }
        }
        /// <summary>
        ///     Gets the channel with the guild rules.
        /// </summary>
        /// <returns>
        ///     A text channel with the guild rules; <see langword="null"/> if none is set.
        /// </returns>
        public SocketTextChannel RulesChannel
        {
            get
            {
                var id = RulesChannelId;
                return id.HasValue ? GetTextChannel(id.Value) : null;
            }
        }
        /// <summary>
        ///     Gets the channel where admins and moderators of Community guilds receive
        ///     notices from Fluxer.
        /// </summary>
        /// <returns>
        ///     A text channel where admins and moderators of Community guilds receive
        ///     notices from Fluxer; <see langword="null"/> if none is set.
        /// </returns>
        public SocketTextChannel PublicUpdatesChannel
        {
            get
            {
                var id = PublicUpdatesChannelId;
                return id.HasValue ? GetTextChannel(id.Value) : null;
            }
        }
        /// <summary>
        ///     Gets a collection of all text channels in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of message channels found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketTextChannel> TextChannels
            => Channels.OfType<SocketTextChannel>().ToImmutableArray();
        /// <summary>
        ///     Gets a collection of all voice channels in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of voice channels found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketVoiceChannel> VoiceChannels
            => Channels.OfType<SocketVoiceChannel>().ToImmutableArray();
        /// <summary>
        ///     Gets a collection of all stage channels in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of stage channels found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketStageChannel> StageChannels
            => Channels.OfType<SocketStageChannel>().ToImmutableArray();
        /// <summary>
        ///     Gets a collection of all category channels in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of category channels found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketCategoryChannel> CategoryChannels
            => Channels.OfType<SocketCategoryChannel>().ToImmutableArray();
        /// <summary>
        ///     Gets a collection of all thread channels in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of thread channels found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketThreadChannel> ThreadChannels
            => Channels.OfType<SocketThreadChannel>().ToImmutableArray();

        /// <summary>
        ///     Gets a collection of all forum channels in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of forum channels found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketForumChannel> ForumChannels
            => Channels.OfType<SocketForumChannel>().ToImmutableArray();

        /// <summary>
        ///     Gets a collection of all media channels in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of forum channels found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketMediaChannel> MediaChannels
            => Channels.OfType<SocketMediaChannel>().ToImmutableArray();

        /// <summary>
        ///     Gets the current logged-in user.
        /// </summary>
        public SocketGuildUser CurrentUser => _members.TryGetValue(Fluxer.CurrentUser.Id, out SocketGuildUser member) ? member : null;
        /// <summary>
        ///     Gets the built-in role containing all users in this guild.
        /// </summary>
        /// <returns>
        ///     A role object that represents an <c>@everyone</c> role in this guild.
        /// </returns>
        public SocketRole EveryoneRole => GetRole(Id);
        /// <summary>
        ///     Gets a collection of all channels in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of generic channels found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketGuildChannel> Channels
        {
            get
            {
                var channels = _channels;
                var state = Fluxer.State;
                return channels.Select(x => x.Value).Where(x => x != null).ToReadOnlyCollection(channels);
            }
        }
        /// <inheritdoc />
        public IReadOnlyCollection<GuildEmote> Emotes => _emotes;
        /// <summary>
        ///     Gets a collection of all custom stickers for this guild.
        /// </summary>
        public IReadOnlyCollection<SocketCustomSticker> Stickers
            => _stickers.Select(x => x.Value).ToImmutableArray();
        /// <summary>
        ///     Gets a collection of users in this guild.
        /// </summary>
        /// <remarks>
        ///     This property retrieves all users found within this guild.
        ///     <note type="warning">
        ///         <para>
        ///             This property may not always return all the members for large guilds (i.e. guilds containing
        ///             100+ users). If you are simply looking to get the number of users present in this guild,
        ///             consider using <see cref="MemberCount"/> instead.
        ///         </para>
        ///         <para>
        ///             Otherwise, you may need to enable <see cref="DiscordSocketConfig.AlwaysDownloadUsers"/> to fetch
        ///             the full user list upon startup, or use <see cref="DownloadUsersAsync"/> to manually download
        ///             the users.
        ///         </para>
        ///     </note>
        /// </remarks>
        /// <returns>
        ///     A collection of guild users found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketGuildUser> Users => _members.ToReadOnlyCollection();
        /// <summary>
        ///     Gets a collection of all roles in this guild.
        /// </summary>
        /// <returns>
        ///     A read-only collection of roles found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketRole> Roles => _roles.ToReadOnlyCollection();

        /// <summary>
        ///     Gets a collection of all events within this guild.
        /// </summary>
        /// <remarks>
        ///     This field is based off of caching alone, since there is no events returned on the guild model.
        /// </remarks>
        /// <returns>
        ///     A read-only collection of guild events found within this guild.
        /// </returns>
        public IReadOnlyCollection<SocketGuildEvent> Events => _events.ToReadOnlyCollection();

        internal SocketGuild(DiscordSocketClient client, ulong id)
            : base(client, id)
        {
            _audioLock = new SemaphoreSlim(1, 1);
            _emotes = ImmutableArray.Create<GuildEmote>();
            _members = new ConcurrentDictionary<ulong, SocketGuildUser>();
            _automodRules = new ConcurrentDictionary<ulong, SocketAutoModRule>();
            _auditLogs = new AuditLogCache(client);
        }
        internal static SocketGuild Create(DiscordSocketClient discord, ClientState state, ExtendedModel model)
        {
            var entity = new SocketGuild(discord, model.Id);
            entity.Update(state, model);
            return entity;
        }
        internal void Update(ClientState state, ExtendedModel model)
        {
            IsAvailable = !(model.Unavailable ?? false);
            if (!IsAvailable)
            {
                if (_events == null)
                    _events = new ConcurrentDictionary<ulong, SocketGuildEvent>();
                if (_channels == null)
                    _channels = new ConcurrentDictionary<ulong, SocketGuildChannel>();
                if (_members == null)
                    _members = new ConcurrentDictionary<ulong, SocketGuildUser>();
                if (_roles == null)
                    _roles = new ConcurrentDictionary<ulong, SocketRole>();
                _stickers ??= new ConcurrentDictionary<ulong, SocketCustomSticker>();
                _voiceStates ??= new ConcurrentDictionary<ulong, SocketVoiceState>();
                /*if (Emojis == null)
                    _emojis = ImmutableArray.Create<Emoji>();
                if (Features == null)
                    _features = ImmutableArray.Create<string>();*/
                _syncPromise = new TaskCompletionSource<bool>();
                _downloaderPromise ??= new TaskCompletionSource<bool>();
                return;
            }

            Update(state, model as Model);

            var channels = new ConcurrentDictionary<ulong, SocketGuildChannel>(ConcurrentHashSet.DefaultConcurrencyLevel, (int)(model.Channels.Length * 1.05));
            {
                for (int i = 0; i < model.Channels.Length; i++)
                {
                    var channel = SocketGuildChannel.Create(this, state, model.Channels[i]);
                    state.AddChannel(channel);
                    channels.TryAdd(channel.Id, channel);
                }

                for (int i = 0; i < model.Threads.Length; i++)
                {
                    var threadChannel = SocketThreadChannel.Create(this, state, model.Threads[i]);
                    state.AddChannel(threadChannel);
                    channels.TryAdd(threadChannel.Id, threadChannel);
                }
            }

            // A Fluxer guild snapshot replaces the channel collection. Remove
            // channels missing from the new snapshot from the client-wide cache too.
            if (_channels != null)
                foreach (var oldChannel in _channels)
                    if (!channels.ContainsKey(oldChannel.Key))
                        state.RemoveChannel(oldChannel.Key);
            _channels = channels;
            foreach (var stage in model.StageInstances ?? [])
                if (stage.GuildId == Id)
                    (channels.GetValueOrDefault(stage.ChannelId) as SocketStageChannel)?.Update(stage, true);
            foreach (var item in model.StageCounts ?? [])
                if (channels.GetValueOrDefault(item.ChannelId) is SocketStageChannel stage)
                    stage.Counts = item.ToEntity();

            // Guild Create/Sync contains only a partial member list. Preserve
            // members learned through earlier events or member downloads.
            var members = _members ?? new ConcurrentDictionary<ulong, SocketGuildUser>(ConcurrentHashSet.DefaultConcurrencyLevel, (int)(model.Members.Length * 1.05));
            {
                for (int i = 0; i < model.Members.Length; i++)
                {
                    var memberModel = model.Members[i];
                    if (members.TryGetValue(memberModel.User.Id, out var existing))
                        existing.Update(state, memberModel);
                    else
                    {
                        var member = SocketGuildUser.Create(this, state, memberModel);
                        if (members.TryAdd(member.Id, member))
                            member.GlobalUser.AddRef();
                    }
                }
                DownloadedMemberCount = members.Count;

                for (int i = 0; i < model.Presences.Length; i++)
                {
                    if (members.TryGetValue(model.Presences[i].User.Id, out SocketGuildUser member))
                        member.Update(state, model.Presences[i], true);
                }
            }
            _members = members;
            MemberCount = model.MemberCount;
            foreach (var thread in model.Threads)
                if (thread.ThreadMember.GetValueOrDefault() is { } membership && channels[thread.Id] is SocketThreadChannel entity)
                    entity.ApplyCurrentMembership(state, membership);

            var voiceStates = new ConcurrentDictionary<ulong, SocketVoiceState>(ConcurrentHashSet.DefaultConcurrencyLevel, (int)(model.VoiceStates.Length * 1.05));
            {
                for (int i = 0; i < model.VoiceStates.Length; i++)
                {
                    SocketVoiceChannel channel = null;
                    if (model.VoiceStates[i].ChannelId.HasValue)
                        channel = state.GetChannel(model.VoiceStates[i].ChannelId.Value) as SocketVoiceChannel;
                    var voiceState = SocketVoiceState.Create(channel, model.VoiceStates[i]);
                    voiceStates.TryAdd(model.VoiceStates[i].UserId, voiceState);
                }
            }
            _voiceStates = voiceStates;

            var events = new ConcurrentDictionary<ulong, SocketGuildEvent>(ConcurrentHashSet.DefaultConcurrencyLevel, (int)(model.GuildScheduledEvents.Length * 1.05));
            {
                for (int i = 0; i < model.GuildScheduledEvents.Length; i++)
                {
                    var guildEvent = SocketGuildEvent.Create(Fluxer, this, model.GuildScheduledEvents[i]);
                    events.TryAdd(guildEvent.Id, guildEvent);
                }
            }
            _events = events;


            _syncPromise ??= new TaskCompletionSource<bool>();
            _downloaderPromise ??= new TaskCompletionSource<bool>();
            var _ = _syncPromise.TrySetResultAsync(true);
            /*if (!model.Large)
                _ = _downloaderPromise.TrySetResultAsync(true);*/
        }
        internal void Update(ClientState state, Model model)
        {
            AFKChannelId = model.AFKChannelId;
            if (model.WidgetChannelId.IsSpecified)
                WidgetChannelId = model.WidgetChannelId.Value;
            if (model.SafetyAlertsChannelId.IsSpecified)
                SafetyAlertsChannelId = model.SafetyAlertsChannelId.Value;
            SystemChannelId = model.SystemChannelId;
            RulesChannelId = model.RulesChannelId;
            PublicUpdatesChannelId = model.PublicUpdatesChannelId;
            AFKTimeout = model.AFKTimeout;
            if (model.WidgetEnabled.IsSpecified)
                IsWidgetEnabled = model.WidgetEnabled.Value;
            IconId = model.Icon;
            Name = model.Name;
            OwnerId = model.OwnerId;
            VoiceRegionId = model.Region;
            SplashId = model.Splash;
            DiscoverySplashId = model.DiscoverySplash;
            VerificationLevel = model.VerificationLevel;
            MfaLevel = model.MfaLevel;
            DefaultMessageNotifications = model.DefaultMessageNotifications;
            ExplicitContentFilter = model.ExplicitContentFilter;
            ApplicationId = model.ApplicationId;
            PremiumTier = model.PremiumTier;
            VanityURLCode = model.VanityURLCode;
            BannerId = model.Banner;
            SystemChannelFlags = model.SystemChannelFlags;
            Description = model.Description;
            if (model.PremiumSubscriptionCount.HasValue)
                PremiumSubscriptionCount = model.PremiumSubscriptionCount.Value;
            NsfwLevel = model.NsfwLevel;
            if (model.MaxPresences.IsSpecified)
                MaxPresences = model.MaxPresences.Value ?? 25000;
            if (model.MaxMembers.IsSpecified)
                MaxMembers = model.MaxMembers.Value;
            if (model.MaxVideoChannelUsers.IsSpecified)
                MaxVideoChannelUsers = model.MaxVideoChannelUsers.Value;
            if (model.MaxStageVideoChannelUsers.IsSpecified)
                MaxStageVideoChannelUsers = model.MaxStageVideoChannelUsers.Value;
            if (model.PreferredLocale != null)
            {
                PreferredLocale = model.PreferredLocale;
                try { PreferredCulture = CultureInfo.GetCultureInfo(PreferredLocale); }
                catch (CultureNotFoundException) { PreferredCulture = CultureInfo.InvariantCulture; }
            }
            if (model.IsBoostProgressBarEnabled.IsSpecified)
                IsBoostProgressBarEnabled = model.IsBoostProgressBarEnabled.Value;
            if (model.InventorySettings.IsSpecified)
                InventorySettings = model.InventorySettings.Value is null ? null : new(model.InventorySettings.Value.IsEmojiPackCollectible.GetValueOrDefault(false));

            IncidentsData = model.IncidentsData is not null
                ? new GuildIncidentsData { DmsDisabledUntil = model.IncidentsData.DmsDisabledUntil, InvitesDisabledUntil = model.IncidentsData.InvitesDisabledUntil }
                : IncidentsData ?? new GuildIncidentsData();
            if (model.Emojis != null)
            {
                var emojis = ImmutableArray.CreateBuilder<GuildEmote>(model.Emojis.Length);
                for (int i = 0; i < model.Emojis.Length; i++)
                    emojis.Add(model.Emojis[i].ToEntity(Fluxer?.ApiClient.DiscoveredMediaUrl));
                _emotes = emojis.ToImmutable();
            }
            if (model.Features != null)
                Features = model.Features;

            if (model.Roles != null)
            {
                var roles = new ConcurrentDictionary<ulong, SocketRole>(ConcurrentHashSet.DefaultConcurrencyLevel, (int)(model.Roles.Length * 1.05));
                for (int i = 0; i < model.Roles.Length; i++)
                {
                    var role = SocketRole.Create(this, state, model.Roles[i]);
                    roles.TryAdd(role.Id, role);
                }
                _roles = roles;
            }
            else
                _roles ??= new ConcurrentDictionary<ulong, SocketRole>();

            if (model.Stickers != null)
            {
                var stickers = new ConcurrentDictionary<ulong, SocketCustomSticker>(ConcurrentHashSet.DefaultConcurrencyLevel, (int)(model.Stickers.Length * 1.05));
                for (int i = 0; i < model.Stickers.Length; i++)
                {
                    var sticker = model.Stickers[i];
                    if (sticker.User.IsSpecified && sticker.User.Value != null)
                        AddOrUpdateUser(sticker.User.Value, state);

                    var entity = SocketCustomSticker.Create(Fluxer, sticker, this, sticker.User.IsSpecified ? sticker.User.Value?.Id : null);

                    stickers.TryAdd(sticker.Id, entity);
                }

                _stickers = stickers;
            }
            else
                _stickers ??= new ConcurrentDictionary<ulong, SocketCustomSticker>(ConcurrentHashSet.DefaultConcurrencyLevel, 7);
        }
        /*internal void Update(ClientState state, GuildSyncModel model) //TODO remove? userbot related
        {
            var members = new ConcurrentDictionary<ulong, SocketGuildUser>(ConcurrentHashSet.DefaultConcurrencyLevel, (int)(model.Members.Length * 1.05));
            {
                for (int i = 0; i < model.Members.Length; i++)
                {
                    var member = SocketGuildUser.Create(this, state, model.Members[i]);
                    members.TryAdd(member.Id, member);
                }
                DownloadedMemberCount = members.Count;

                for (int i = 0; i < model.Presences.Length; i++)
                {
                    if (members.TryGetValue(model.Presences[i].User.Id, out SocketGuildUser member))
                        member.Update(state, model.Presences[i], true);
                }
            }
            _members = members;

            var _ = _syncPromise.TrySetResultAsync(true);
            //if (!model.Large)
            //    _ = _downloaderPromise.TrySetResultAsync(true);
        }*/

        internal void Update(ClientState state, EmojiUpdateModel model)
        {
            var emotes = ImmutableArray.CreateBuilder<GuildEmote>(model.Emojis.Length);
            for (int i = 0; i < model.Emojis.Length; i++)
                emotes.Add(model.Emojis[i].ToEntity(Fluxer?.ApiClient.DiscoveredMediaUrl));
            _emotes = emotes.ToImmutable();
        }
        #endregion

        #region General
        /// <inheritdoc />
        public Task DeleteAsync(RequestOptions options = null)
            => GuildHelper.DeleteAsync(this, Fluxer, options);

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public Task ModifyAsync(Action<GuildProperties> func, RequestOptions options = null)
            => GuildHelper.ModifyAsync(this, Fluxer, func, options);

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public Task ModifyWidgetAsync(Action<GuildWidgetProperties> func, RequestOptions options = null)
            => GuildHelper.ModifyWidgetAsync(this, Fluxer, func, options);
        /// <inheritdoc />
        public Task ReorderChannelsAsync(IEnumerable<ReorderChannelProperties> args, RequestOptions options = null)
            => GuildHelper.ReorderChannelsAsync(this, Fluxer, args, options);
        /// <inheritdoc />
        public Task ReorderRolesAsync(IEnumerable<ReorderRoleProperties> args, RequestOptions options = null)
            => GuildHelper.ReorderRolesAsync(this, Fluxer, args, options);

        /// <inheritdoc />
        public Task LeaveAsync(RequestOptions options = null)
            => GuildHelper.LeaveAsync(this, Fluxer, options);

        /// <inheritdoc />
        public Task<GuildIncidentsData> ModifyIncidentActionsAsync(Action<GuildIncidentsDataProperties> props, RequestOptions options = null)
            => GuildHelper.ModifyGuildIncidentActionsAsync(this, Fluxer, props, options);

        /// <inheritdoc />
        public Task<GuildMessageSearchData> SearchMessagesAsync(SearchGuildMessages args, CacheMode guildMemberCacheMode = CacheMode.CacheOnly, RequestOptions options = null)
            => GuildHelper.SearchMessagesAsync(this, Fluxer, args, guildMemberCacheMode, options);

        #endregion

        #region Bans

        /// <inheritdoc cref="IGuild.GetBansAsync(int, RequestOptions)" />
        public IAsyncEnumerable<IReadOnlyCollection<RestBan>> GetBansAsync(int limit = DiscordConfig.MaxBansPerBatch, RequestOptions options = null)
            => GuildHelper.GetBansAsync(this, Fluxer, null, Direction.Before, limit, options);

        /// <inheritdoc cref="IGuild.GetBansAsync(ulong, Direction, int, RequestOptions)" />
        public IAsyncEnumerable<IReadOnlyCollection<RestBan>> GetBansAsync(ulong fromUserId, Direction dir, int limit = DiscordConfig.MaxBansPerBatch, RequestOptions options = null)
            => GuildHelper.GetBansAsync(this, Fluxer, fromUserId, dir, limit, options);

        /// <inheritdoc cref="IGuild.GetBansAsync(IUser, Direction, int, RequestOptions)" />
        public IAsyncEnumerable<IReadOnlyCollection<RestBan>> GetBansAsync(IUser fromUser, Direction dir, int limit = DiscordConfig.MaxBansPerBatch, RequestOptions options = null)
            => GuildHelper.GetBansAsync(this, Fluxer, fromUser.Id, dir, limit, options);

        /// <summary>
        ///     Gets a ban object for a banned user.
        /// </summary>
        /// <param name="user">The banned user.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a ban object, which
        ///     contains the user information and the reason for the ban; <see langword="null"/> if the ban entry cannot be found.
        /// </returns>
        public Task<RestBan> GetBanAsync(IUser user, RequestOptions options = null)
            => GuildHelper.GetBanAsync(this, Fluxer, user.Id, options);
        /// <summary>
        ///     Gets a ban object for a banned user.
        /// </summary>
        /// <param name="userId">The snowflake identifier for the banned user.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a ban object, which
        ///     contains the user information and the reason for the ban; <see langword="null"/> if the ban entry cannot be found.
        /// </returns>
        public Task<RestBan> GetBanAsync(ulong userId, RequestOptions options = null)
            => GuildHelper.GetBanAsync(this, Fluxer, userId, options);

        /// <inheritdoc />
        public Task AddBanAsync(IUser user, int pruneDays = 0, string reason = null, RequestOptions options = null)
            => GuildHelper.AddBanAsync(this, Fluxer, user.Id, pruneDays, reason, options);
        /// <inheritdoc />
        public Task AddBanAsync(ulong userId, int pruneDays = 0, string reason = null, RequestOptions options = null)
            => GuildHelper.AddBanAsync(this, Fluxer, userId, pruneDays, reason, options);

        /// <inheritdoc />
        public Task BanUserAsync(IUser user, uint pruneSeconds = 0, RequestOptions options = null)
            => GuildHelper.AddBanAsync(this, Fluxer, user.Id, pruneSeconds, options);
        /// <inheritdoc />
        public Task BanUserAsync(ulong userId, uint pruneSeconds = 0, RequestOptions options = null)
            => GuildHelper.AddBanAsync(this, Fluxer, userId, pruneSeconds, options);

        /// <inheritdoc />
        public Task RemoveBanAsync(IUser user, RequestOptions options = null)
            => GuildHelper.RemoveBanAsync(this, Fluxer, user.Id, options);
        /// <inheritdoc />
        public Task RemoveBanAsync(ulong userId, RequestOptions options = null)
            => GuildHelper.RemoveBanAsync(this, Fluxer, userId, options);

        /// <inheritdoc />
        public Task<BulkBanResult> BulkBanAsync(IEnumerable<ulong> userIds, int? deleteMessageSeconds = null, RequestOptions options = null)
            => GuildHelper.BulkBanAsync(this, Fluxer, userIds.ToArray(), deleteMessageSeconds, options);
        #endregion

        #region Channels
        /// <summary>
        ///     Gets a channel in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the channel.</param>
        /// <returns>
        ///     A generic channel associated with the specified <paramref name="id" />; <see langword="null"/> if none is found.
        /// </returns>
        public SocketGuildChannel GetChannel(ulong id)
        {
            var channel = Fluxer.State.GetChannel(id) as SocketGuildChannel;
            if (channel?.Guild.Id == Id)
                return channel;
            return null;
        }
        /// <summary>
        ///     Gets a text channel in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the text channel.</param>
        /// <returns>
        ///     A text channel associated with the specified <paramref name="id" />; <see langword="null"/> if none is found.
        /// </returns>
        public SocketTextChannel GetTextChannel(ulong id)
            => GetChannel(id) as SocketTextChannel;
        /// <summary>
        ///     Gets a thread in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the thread.</param>
        /// <returns>
        ///     A thread channel associated with the specified <paramref name="id" />; <see langword="null"/> if none is found.
        /// </returns>
        public SocketThreadChannel GetThreadChannel(ulong id)
            => GetChannel(id) as SocketThreadChannel;
        /// <summary>
        ///     Gets a forum channel in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the forum channel.</param>
        /// <returns>
        ///     A forum channel associated with the specified <paramref name="id" />; <see langword="null"/> if none is found.
        /// </returns>
        public SocketForumChannel GetForumChannel(ulong id)
            => GetChannel(id) as SocketForumChannel;
        /// <summary>
        ///     Gets a voice channel in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the voice channel.</param>
        /// <returns>
        ///     A voice channel associated with the specified <paramref name="id" />; <see langword="null"/> if none is found.
        /// </returns>
        public SocketVoiceChannel GetVoiceChannel(ulong id)
            => GetChannel(id) as SocketVoiceChannel;
        /// <summary>
        ///     Gets a stage channel in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the stage channel.</param>
        /// <returns>
        ///     A stage channel associated with the specified <paramref name="id" />; <see langword="null"/> if none is found.
        /// </returns>
        public SocketStageChannel GetStageChannel(ulong id)
            => GetChannel(id) as SocketStageChannel;
        /// <summary>
        ///     Gets a category channel in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the category channel.</param>
        /// <returns>
        ///     A category channel associated with the specified <paramref name="id" />; <see langword="null"/> if none is found.
        /// </returns>
        public SocketCategoryChannel GetCategoryChannel(ulong id)
            => GetChannel(id) as SocketCategoryChannel;

        /// <summary>
        ///     Gets a media channel in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the stage channel.</param>
        /// <returns>
        ///     A stage channel associated with the specified <paramref name="id" />; <see langword="null"/> if none is found.
        /// </returns>
        public SocketMediaChannel GetMediaChannel(ulong id)
            => GetChannel(id) as SocketMediaChannel;

        /// <summary>
        ///     Creates a new text channel in this guild.
        /// </summary>
        /// <example>
        ///     The following example creates a new text channel under an existing category named <c>Wumpus</c> with a set topic.
        ///     <code language="cs">
        ///     var categories = await guild.GetCategoriesAsync();
        ///     var targetCategory = categories.FirstOrDefault(x => x.Name == "wumpus");
        ///     if (targetCategory == null) return;
        ///     await Context.Guild.CreateTextChannelAsync(name, x =>
        ///     {
        ///         x.CategoryId = targetCategory.Id;
        ///         x.Topic = $"This channel was created at {DateTimeOffset.UtcNow} by {user}.";
        ///     });
        ///     </code>
        /// </example>
        /// <param name="name">The new name for the text channel.</param>
        /// <param name="func">The delegate containing the properties to be applied to the channel upon its creation.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the newly created
        ///     text channel.
        /// </returns>
        public Task<RestTextChannel> CreateTextChannelAsync(string name, Action<TextChannelProperties> func = null, RequestOptions options = null)
            => GuildHelper.CreateTextChannelAsync(this, Fluxer, name, options, func);

        /// <summary>Creates a Fluxer link channel.</summary>
        public Task<RestLinkChannel> CreateLinkChannelAsync(string name, string url = null, Action<LinkChannelProperties> func = null, RequestOptions options = null)
            => GuildHelper.CreateLinkChannelAsync(this, Fluxer, name, url, options, func);

        async Task<ILinkChannel> IGuild.CreateLinkChannelAsync(string name, string url, Action<LinkChannelProperties> func, RequestOptions options)
            => await CreateLinkChannelAsync(name, url, func, options).ConfigureAwait(false);

        /// <inheritdoc cref="IGuild.CreateNewsChannelAsync"/>
        public Task<RestNewsChannel> CreateNewsChannelAsync(string name, Action<TextChannelProperties> func = null, RequestOptions options = null)
            => GuildHelper.CreateNewsChannelAsync(this, Fluxer, name, options, func);

        /// <summary>
        ///     Creates a new voice channel in this guild.
        /// </summary>
        /// <param name="name">The new name for the voice channel.</param>
        /// <param name="func">The delegate containing the properties to be applied to the channel upon its creation.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the newly created
        ///     voice channel.
        /// </returns>
        public Task<RestVoiceChannel> CreateVoiceChannelAsync(string name, Action<VoiceChannelProperties> func = null, RequestOptions options = null)
            => GuildHelper.CreateVoiceChannelAsync(this, Fluxer, name, options, func);

        /// <summary>
        ///     Creates a new stage channel in this guild.
        /// </summary>
        /// <param name="name">The new name for the stage channel.</param>
        /// <param name="func">The delegate containing the properties to be applied to the channel upon its creation.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the newly created
        ///     stage channel.
        /// </returns>
        public Task<RestStageChannel> CreateStageChannelAsync(string name, Action<VoiceChannelProperties> func = null, RequestOptions options = null)
            => GuildHelper.CreateStageChannelAsync(this, Fluxer, name, options, func);

        /// <summary>
        ///     Creates a new channel category in this guild.
        /// </summary>
        /// <param name="name">The new name for the category.</param>
        /// <param name="func">The delegate containing the properties to be applied to the channel upon its creation.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the newly created
        ///     category channel.
        /// </returns>
        public Task<RestCategoryChannel> CreateCategoryChannelAsync(string name, Action<GuildChannelProperties> func = null, RequestOptions options = null)
            => GuildHelper.CreateCategoryChannelAsync(this, Fluxer, name, options, func);

        /// <summary>
        ///     Creates a new forum channel in this guild.
        /// </summary>
        /// <param name="name">The new name for the forum.</param>
        /// <param name="func">The delegate containing the properties to be applied to the channel upon its creation.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the newly created
        ///     forum channel.
        /// </returns>
        public Task<RestForumChannel> CreateForumChannelAsync(string name, Action<ForumChannelProperties> func = null, RequestOptions options = null)
            => GuildHelper.CreateForumChannelAsync(this, Fluxer, name, options, func);

        /// <summary>
        ///     Creates a new media channel in this guild.
        /// </summary>
        /// <param name="name">The new name for the media channel.</param>
        /// <param name="func">The delegate containing the properties to be applied to the channel upon its creation.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the newly created
        ///     media channel.
        /// </returns>
        public Task<RestMediaChannel> CreateMediaChannelAsync(string name, Action<ForumChannelProperties> func = null, RequestOptions options = null)
            => GuildHelper.CreateMediaChannelAsync(this, Fluxer, name, options, func);

        internal SocketGuildChannel AddChannel(ClientState state, ChannelModel model)
        {
            var channel = SocketGuildChannel.Create(this, state, model);
            _channels.TryAdd(model.Id, channel);
            state.AddChannel(channel);
            return channel;
        }

        internal SocketGuildChannel AddOrUpdateChannel(ClientState state, ChannelModel model)
        {
            if (_channels.TryGetValue(model.Id, out SocketGuildChannel channel))
                channel.Update(state, model);
            else
            {
                channel = SocketGuildChannel.Create(this, state, model);
                _channels[channel.Id] = channel;
                state.AddChannel(channel);
            }
            return channel;
        }

        internal SocketGuildChannel RemoveChannel(ClientState state, ulong id)
        {
            if (_channels.TryRemove(id, out var _))
                return state.RemoveChannel(id) as SocketGuildChannel;
            return null;
        }
        internal void PurgeChannelCache(ClientState state)
        {
            foreach (var channelId in _channels)
                state.RemoveChannel(channelId.Key);

            _channels.Clear();
        }
        #endregion

        #region Voice Regions
        /// <summary>
        ///     Gets a collection of all the voice regions this guild can access.
        /// </summary>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a read-only collection of
        ///     voice regions the guild can access.
        /// </returns>
        public Task<IReadOnlyCollection<RestVoiceRegion>> GetVoiceRegionsAsync(RequestOptions options = null)
            => GuildHelper.GetVoiceRegionsAsync(this, Fluxer, options);
        #endregion
        
        #region Integrations
        public Task<IReadOnlyCollection<RestIntegration>> GetIntegrationsAsync(RequestOptions options = null)
            => GuildHelper.GetIntegrationsAsync(this, Fluxer, options);
        public Task DeleteIntegrationAsync(ulong id, RequestOptions options = null)
            => GuildHelper.DeleteIntegrationAsync(this, Fluxer, id, options);
        #endregion

        #region Interactions
        /// <summary>
        ///     Deletes all application commands in the current guild.
        /// </summary>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous delete operation.
        /// </returns>
        public Task DeleteApplicationCommandsAsync(RequestOptions options = null)
            => InteractionHelper.DeleteAllGuildCommandsAsync(Fluxer, Id, options);

        /// <summary>
        ///     Gets a collection of slash commands created by the current user in this guild.
        /// </summary>
        /// <param name="withLocalizations">Whether to include full localization dictionaries in the returned objects, instead of the name localized and description localized fields.</param>
        /// <param name="locale">The target locale of the localized name and description fields. Sets <c>X-Discord-Locale</c> header, which takes precedence over <c>Accept-Language</c>.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a read-only collection of
        ///     slash commands created by the current user.
        /// </returns>
        public async Task<IReadOnlyCollection<SocketApplicationCommand>> GetApplicationCommandsAsync(bool withLocalizations = false, string locale = null, RequestOptions options = null)
        {
            var commands = (await Fluxer.ApiClient.GetGuildApplicationCommandsAsync(Id, withLocalizations, locale, options))
                .Select(x => SocketApplicationCommand.Create(Fluxer, x, Id));

            foreach (var command in commands)
            {
                Fluxer.State.AddCommand(command);
            }

            return commands.ToImmutableArray();
        }

        /// <summary>
        ///     Gets an application command within this guild with the specified id.
        /// </summary>
        /// <param name="id">The id of the application command to get.</param>
        /// <param name="mode">The <see cref="CacheMode" /> that determines whether the object should be fetched from cache.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A ValueTask that represents the asynchronous get operation. The task result contains a <see cref="IApplicationCommand"/>
        ///     if found, otherwise <see langword="null"/>.
        /// </returns>
        public async ValueTask<SocketApplicationCommand> GetApplicationCommandAsync(ulong id, CacheMode mode = CacheMode.AllowDownload, RequestOptions options = null)
        {
            var command = Fluxer.State.GetCommand(id);

            if (command != null)
                return command;

            if (mode == CacheMode.CacheOnly)
                return null;

            var model = await Fluxer.ApiClient.GetGuildApplicationCommandAsync(Id, id, options);

            if (model == null)
                return null;

            command = SocketApplicationCommand.Create(Fluxer, model, Id);

            Fluxer.State.AddCommand(command);

            return command;
        }

        /// <summary>
        ///     Creates an application command within this guild.
        /// </summary>
        /// <param name="properties">The properties to use when creating the command.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the command that was created.
        /// </returns>
        public async Task<SocketApplicationCommand> CreateApplicationCommandAsync(ApplicationCommandProperties properties, RequestOptions options = null)
        {
            var model = await InteractionHelper.CreateGuildCommandAsync(Fluxer, Id, properties, options);

            var entity = Fluxer.State.GetOrAddCommand(model.Id, (id) => SocketApplicationCommand.Create(Fluxer, model, Id));

            entity.Update(model);

            return entity;
        }

        /// <summary>
        ///     Overwrites the application commands within this guild.
        /// </summary>
        /// <param name="properties">A collection of properties to use when creating the commands.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains a collection of commands that was created.
        /// </returns>
        public async Task<IReadOnlyCollection<SocketApplicationCommand>> BulkOverwriteApplicationCommandAsync(ApplicationCommandProperties[] properties,
            RequestOptions options = null)
        {
            var models = await InteractionHelper.BulkOverwriteGuildCommandsAsync(Fluxer, Id, properties, options);

            var entities = models.Select(x => SocketApplicationCommand.Create(Fluxer, x, Id));

            Fluxer.State.PurgeCommands(x => !x.IsGlobalCommand && x.Guild.Id == Id);

            foreach (var entity in entities)
            {
                Fluxer.State.AddCommand(entity);
            }

            return entities.ToImmutableArray();
        }
        #endregion

        #region Invites
        /// <summary>
        ///     Gets a collection of all invites in this guild.
        /// </summary>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a read-only collection of
        ///     invite metadata, each representing information for an invite found within this guild.
        /// </returns>
        public Task<IReadOnlyCollection<RestInviteMetadata>> GetInvitesAsync(RequestOptions options = null)
            => GuildHelper.GetInvitesAsync(this, Fluxer, options);
        /// <summary>
        ///     Gets the vanity invite URL of this guild.
        /// </summary>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains the partial metadata of
        ///     the vanity invite found within this guild; <see langword="null"/> if none is found.
        /// </returns>
        public Task<RestInviteMetadata> GetVanityInviteAsync(RequestOptions options = null)
            => GuildHelper.GetVanityInviteAsync(this, Fluxer, options);
        #endregion

        #region Roles
        /// <summary>
        ///     Gets a role in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the role.</param>
        /// <returns>
        ///     A role that is associated with the specified <paramref name="id"/>; <see langword="null"/> if none is found.
        /// </returns>
        public SocketRole GetRole(ulong id)
        {
            if (_roles.TryGetValue(id, out SocketRole value))
                return value;
            return null;
        }

        /// <summary>
        ///     Creates a new role with the provided name.
        /// </summary>
        /// <param name="name">The new name for the role.</param>
        /// <param name="permissions">The guild permission that the role should possess.</param>
        /// <param name="color">The color of the role.</param>
        /// <param name="isHoisted">Whether the role is separated from others on the sidebar.</param>
        /// <param name="isMentionable">Whether the role can be mentioned.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <param name="icon">The icon for the role.</param>
        /// <param name="emoji">The unicode emoji to be used as an icon for the role.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the newly created
        ///     role.
        /// </returns>
        public Task<RestRole> CreateRoleAsync(string name, GuildPermissions? permissions = null, RoleColors? color = null,
            bool isHoisted = false, bool isMentionable = false, RequestOptions options = null, Image? icon = null, Emoji emoji = null)
            => GuildHelper.CreateRoleAsync(this, Fluxer, name, permissions, color, isHoisted, isMentionable, options, icon, emoji);

        internal SocketRole AddRole(RoleModel model)
        {
            var role = SocketRole.Create(this, Fluxer.State, model);
            _roles[model.Id] = role;
            return role;
        }
        internal SocketRole RemoveRole(ulong id)
        {
            if (_roles.TryRemove(id, out SocketRole role))
                return role;
            return null;
        }

        internal SocketRole AddOrUpdateRole(RoleModel model)
        {
            if (_roles.TryGetValue(model.Id, out SocketRole role))
                _roles[model.Id].Update(Fluxer.State, model);
            else
                role = AddRole(model);

            return role;
        }

        internal SocketCustomSticker AddSticker(StickerModel model)
        {
            var author = model.User.GetValueOrDefault();
            if (author != null)
                AddOrUpdateUser(author);

            var sticker = SocketCustomSticker.Create(Fluxer, model, this, author?.Id);
            _stickers[model.Id] = sticker;
            return sticker;
        }

        internal SocketCustomSticker AddOrUpdateSticker(StickerModel model)
        {
            if (_stickers.TryGetValue(model.Id, out SocketCustomSticker sticker))
            {
                if (model.User.GetValueOrDefault() is { } author)
                {
                    AddOrUpdateUser(author);
                    sticker.AuthorId = author.Id;
                }

                sticker.Update(model);
            }
            else
                sticker = AddSticker(model);

            return sticker;
        }

        internal SocketCustomSticker RemoveSticker(ulong id)
        {
            if (_stickers.TryRemove(id, out SocketCustomSticker sticker))
                return sticker;
            return null;
        }
        /// <inheritdoc />
        public Task<ImmutableDictionary<ulong, int>> GetRoleUserCountsAsync(RequestOptions options = null)
            => GuildHelper.GetRoleUserCountsAsync(this, Fluxer, options);
        #endregion

        #region Users
        /// <inheritdoc />
        public Task<RestGuildUser> AddGuildUserAsync(ulong id, string accessToken, Action<AddGuildUserProperties> func = null, RequestOptions options = null)
            => GuildHelper.AddGuildUserAsync(this, Fluxer, id, accessToken, func, options);

        /// <summary>
        ///     Gets a user from this guild.
        /// </summary>
        /// <remarks>
        ///     This method retrieves a user found within this guild.
        ///     <note>
        ///         This may return <see langword="null"/> in the WebSocket implementation due to incomplete user collection in
        ///         large guilds.
        ///     </note>
        /// </remarks>
        /// <param name="id">The snowflake identifier of the user.</param>
        /// <returns>
        ///     A guild user associated with the specified <paramref name="id"/>; <see langword="null"/> if none is found.
        /// </returns>
        public SocketGuildUser GetUser(ulong id)
        {
            if (_members.TryGetValue(id, out SocketGuildUser member))
                return member;
            return null;
        }
        /// <inheritdoc />
        public Task<int> PruneUsersAsync(int days = 30, bool simulate = false, RequestOptions options = null, IEnumerable<ulong> includeRoleIds = null)
            => GuildHelper.PruneUsersAsync(this, Fluxer, days, simulate, options, includeRoleIds);

        internal SocketGuildUser AddOrUpdateUser(UserModel model, ClientState state = null)
        {
            state ??= Fluxer.State;
            if (_members.TryGetValue(model.Id, out SocketGuildUser member))
                member.GlobalUser?.Update(state, model);
            else
            {
                member = SocketGuildUser.Create(this, state, model);
                member.GlobalUser.AddRef();
                _members[member.Id] = member;
                DownloadedMemberCount++;
            }
            return member;
        }
        internal SocketGuildUser AddOrUpdateUser(MemberModel model)
            => AddOrUpdateUser(model, Fluxer.State);

        internal SocketGuildUser AddOrUpdateUser(MemberModel model, ClientState state)
        {
            if (_members.TryGetValue(model.User.Id, out SocketGuildUser member))
                member.Update(state, model);
            else
            {
                member = SocketGuildUser.Create(this, state, model);
                member.GlobalUser.AddRef();
                _members[member.Id] = member;
                DownloadedMemberCount++;
            }
            return member;
        }
        internal SocketGuildUser AddOrUpdateUser(PresenceModel model)
        {
            if (_members.TryGetValue(model.User.Id, out SocketGuildUser member))
                member.Update(Fluxer.State, model, false);
            else
            {
                member = SocketGuildUser.Create(this, Fluxer.State, model);
                member.GlobalUser.AddRef();
                _members[member.Id] = member;
                DownloadedMemberCount++;
            }
            return member;
        }
        internal SocketGuildUser RemoveUser(ulong id)
        {
            if (_members.TryRemove(id, out SocketGuildUser member))
            {
                DownloadedMemberCount--;
                member.GlobalUser.RemoveRef(Fluxer);
                return member;
            }
            return null;
        }

        /// <summary>
        ///     Purges this guild's user cache.
        /// </summary>
        public void PurgeUserCache() => PurgeUserCache(_ => true);
        /// <summary>
        ///     Purges this guild's user cache.
        /// </summary>
        /// <param name="predicate">The predicate used to select which users to clear.</param>
        public void PurgeUserCache(Func<SocketGuildUser, bool> predicate)
        {
            var membersToPurge = Users.Where(x => predicate.Invoke(x) && x?.Id != Fluxer.CurrentUser.Id);
            var membersToKeep = Users.Where(x => !predicate.Invoke(x) || x?.Id == Fluxer.CurrentUser.Id);

            foreach (var member in membersToPurge)
                if (_members.TryRemove(member.Id, out _))
                    member.GlobalUser.RemoveRef(Fluxer);

            foreach (var member in membersToKeep)
                _members.TryAdd(member.Id, member);

            _downloaderPromise = new TaskCompletionSource<bool>();
            DownloadedMemberCount = _members.Count;
        }

        /// <summary>
        ///     Gets a collection of all users in this guild.
        /// </summary>
        /// <remarks>
        ///     <para>This method retrieves all users found within this guild through REST.</para>
        ///     <para>Users returned by this method are not cached.</para>
        /// </remarks>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a collection of guild
        ///     users found within this guild.
        /// </returns>
        public IAsyncEnumerable<IReadOnlyCollection<IGuildUser>> GetUsersAsync(RequestOptions options = null)
        {
            if (HasAllMembers)
                return ImmutableArray.Create(Users).ToAsyncEnumerable<IReadOnlyCollection<IGuildUser>>();
            return GuildHelper.GetUsersAsync(this, Fluxer, null, null, options);
        }

        /// <inheritdoc />
        public Task DownloadUsersAsync()
            => Fluxer.DownloadUsersAsync(new[] { this });

        internal void CompleteDownloadUsers()
        {
            _downloaderPromise.TrySetResultAsync(true);
        }

        /// <summary>
        ///     Gets a collection of users in this guild that the name or nickname starts with the
        ///     provided <see cref="string"/> at <paramref name="query"/>.
        /// </summary>
        /// <remarks>
        ///     The <paramref name="limit"/> can not be higher than <see cref="DiscordConfig.MaxUsersPerBatch"/>.
        /// </remarks>
        /// <param name="query">The partial name or nickname to search.</param>
        /// <param name="limit">The maximum number of users to be gotten.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a collection of guild
        ///     users that the name or nickname starts with the provided <see cref="string"/> at <paramref name="query"/>.
        /// </returns>
        public Task<IReadOnlyCollection<RestGuildUser>> SearchUsersAsync(string query, int limit = DiscordConfig.MaxUsersPerBatch, RequestOptions options = null)
            => GuildHelper.SearchUsersAsync(this, Fluxer, query, limit, options);

        /// <inheritdoc />
        public Task<MemberSearchResult> SearchUsersAsyncV2(int limit = DiscordConfig.MaxUsersPerBatch, MemberSearchPropertiesV2 args = null, RequestOptions options = null)
            => GuildHelper.SearchUsersAsyncV2(this, Fluxer, limit, args, options);

        /// <inheritdoc />
        public Task ModifyCurrentUserAsync(Action<SelfGuildUserProperties> props, RequestOptions options = null)
        {
            var args = new SelfGuildUserProperties();
            props(args);
            return UserHelper.ModifyCurrentUserAsync(this, Fluxer.CurrentUser, Fluxer, args, options);
        }

        #endregion

        #region Guild Events

        /// <summary>
        ///     Gets an event in this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the event.</param>
        /// <returns>
        ///     An event that is associated with the specified <paramref name="id"/>; <see langword="null"/> if none is found.
        /// </returns>
        public SocketGuildEvent GetEvent(ulong id)
        {
            if (_events.TryGetValue(id, out SocketGuildEvent value))
                return value;
            return null;
        }

        internal SocketGuildEvent RemoveEvent(ulong id)
        {
            if (_events.TryRemove(id, out SocketGuildEvent value))
                return value;
            return null;
        }

        internal SocketGuildEvent AddOrUpdateEvent(EventModel model)
        {
            if (_events.TryGetValue(model.Id, out SocketGuildEvent value))
                value.Update(model);
            else
            {
                value = SocketGuildEvent.Create(Fluxer, this, model);
                _events[model.Id] = value;
            }
            return value;
        }

        /// <summary>
        ///     Gets an event within this guild.
        /// </summary>
        /// <param name="id">The snowflake identifier for the event.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation.
        /// </returns>
        public Task<RestGuildEvent> GetEventAsync(ulong id, RequestOptions options = null)
            => GuildHelper.GetGuildEventAsync(Fluxer, id, this, options);

        /// <summary>
        ///     Gets all active events within this guild.
        /// </summary>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation.
        /// </returns>
        public Task<IReadOnlyCollection<RestGuildEvent>> GetEventsAsync(RequestOptions options = null)
            => GuildHelper.GetGuildEventsAsync(Fluxer, this, options);

        /// <summary>
        ///     Creates an event within this guild.
        /// </summary>
        /// <param name="name">The name of the event.</param>
        /// <param name="privacyLevel">The privacy level of the event.</param>
        /// <param name="startTime">The start time of the event.</param>
        /// <param name="type">The type of the event.</param>
        /// <param name="description">The description of the event.</param>
        /// <param name="endTime">The end time of the event.</param>
        /// <param name="channelId">
        ///     The channel id of the event.
        ///     <remarks>
        ///     The event must have a type of <see cref="GuildScheduledEventType.Stage"/> or <see cref="GuildScheduledEventType.Voice"/>
        ///     in order to use this property.
        ///     </remarks>
        /// </param>
        /// <param name="location">The location of the event; links are supported</param>
        /// <param name="coverImage">The optional banner image for the event.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <param name="recurrenceRule">The definition for how often this event should recur.</param>
        /// <returns>
        ///     A task that represents the asynchronous create operation.
        /// </returns>
        public Task<RestGuildEvent> CreateEventAsync(
            string name,
            DateTimeOffset startTime,
            GuildScheduledEventType type,
            GuildScheduledEventPrivacyLevel privacyLevel = GuildScheduledEventPrivacyLevel.Private,
            string description = null,
            DateTimeOffset? endTime = null,
            ulong? channelId = null,
            string location = null,
            Image? coverImage = null,
            RequestOptions options = null,
            GuildScheduledEventRecurrenceRuleProperties recurrenceRule = null)
        {
            // requirements taken from https://discord.com/developers/docs/resources/guild-scheduled-event#guild-scheduled-event-permissions-requirements
            switch (type)
            {
                case GuildScheduledEventType.Stage:
                    CurrentUser.GuildPermissions.Ensure(GuildPermission.ManageEvents | GuildPermission.ManageChannels | GuildPermission.MuteMembers | GuildPermission.MoveMembers);
                    break;
                case GuildScheduledEventType.Voice:
                    CurrentUser.GuildPermissions.Ensure(GuildPermission.ManageEvents | GuildPermission.ViewChannel | GuildPermission.Connect);
                    break;
                case GuildScheduledEventType.External:
                    CurrentUser.GuildPermissions.Ensure(GuildPermission.ManageEvents);
                    break;
            }

            return GuildHelper.CreateGuildEventAsync(Fluxer, this, name, privacyLevel, startTime, type, description, endTime, channelId, location, coverImage, options, recurrenceRule);
        }


        #endregion

        #region Audit logs
        /// <summary>
        ///     Gets the specified number of audit log entries for this guild.
        /// </summary>
        /// <param name="limit">The number of audit log entries to fetch.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <param name="beforeId">The audit log entry ID to filter entries before.</param>
        /// <param name="actionType">The type of actions to filter.</param>
        /// <param name="userId">The user ID to filter entries for.</param>
        /// <param name="afterId">The audit log entry ID to filter entries after.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a read-only collection
        ///     of the requested audit log entries.
        /// </returns>
        public IAsyncEnumerable<IReadOnlyCollection<RestAuditLogEntry>> GetAuditLogsAsync(int limit, RequestOptions options = null, ulong? beforeId = null, ulong? userId = null, ActionType? actionType = null, ulong? afterId = null)
            => GuildHelper.GetAuditLogsAsync(this, Fluxer, beforeId, limit, options, userId: userId, actionType: actionType, afterId: afterId);

        /// <summary>
        ///     Gets all cached audit log entries from this guild.
        /// </summary>
        public IReadOnlyCollection<SocketAuditLogEntry> CachedAuditLogs => _auditLogs?.AuditLogs ?? ImmutableArray.Create<SocketAuditLogEntry>();

        /// <summary>
        ///     Gets cached audit log entry with the provided id.
        /// </summary>
        /// <remarks>
        ///     Returns <see langword="null"/> if no entry with provided id was found in cache.
        /// </remarks>
        public SocketAuditLogEntry GetCachedAuditLog(ulong id)
            => _auditLogs.Get(id);

        /// <summary>
        ///     Gets audit log entries with the specified type from cache.
        /// </summary>
        public IReadOnlyCollection<SocketAuditLogEntry> GetCachedAuditLogs(int limit = DiscordConfig.MaxAuditLogEntriesPerBatch, ActionType? action = null,
            ulong? fromEntryId = null, Direction direction = Direction.Before)
        {
            return _auditLogs.GetMany(fromEntryId, direction, limit, action);
        }

        internal void AddAuditLog(SocketAuditLogEntry entry)
            => _auditLogs.Add(entry);

        #endregion

        #region Webhooks
        /// <summary>
        ///     Gets a webhook found within this guild.
        /// </summary>
        /// <param name="id">The identifier for the webhook.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains the webhook with the
        ///     specified <paramref name="id"/>; <see langword="null"/> if none is found.
        /// </returns>
        public Task<RestWebhook> GetWebhookAsync(ulong id, RequestOptions options = null)
            => GuildHelper.GetWebhookAsync(this, Fluxer, id, options);
        /// <summary>
        ///     Gets a collection of all webhook from this guild.
        /// </summary>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a read-only collection
        ///     of webhooks found within the guild.
        /// </returns>
        public Task<IReadOnlyCollection<RestWebhook>> GetWebhooksAsync(RequestOptions options = null)
            => GuildHelper.GetWebhooksAsync(this, Fluxer, options);
        #endregion

        #region Emotes
        /// <inheritdoc />
        public Task<IReadOnlyCollection<GuildEmote>> GetEmotesAsync(RequestOptions options = null)
            => GuildHelper.GetEmotesAsync(this, Fluxer, options);
        /// <inheritdoc />
        public Task<GuildEmote> GetEmoteAsync(ulong id, RequestOptions options = null)
            => GuildHelper.GetEmoteAsync(this, Fluxer, id, options);
        /// <inheritdoc />
        public Task<GuildEmote> CreateEmoteAsync(string name, Image image, Optional<IEnumerable<IRole>> roles = default(Optional<IEnumerable<IRole>>), RequestOptions options = null)
            => GuildHelper.CreateEmoteAsync(this, Fluxer, name, image, roles, options);
        /// <inheritdoc />
        /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
        public Task<GuildEmote> ModifyEmoteAsync(GuildEmote emote, Action<EmoteProperties> func, RequestOptions options = null)
            => GuildHelper.ModifyEmoteAsync(this, Fluxer, emote.Id, func, options);
        /// <inheritdoc />
        public Task DeleteEmoteAsync(GuildEmote emote, RequestOptions options = null)
            => GuildHelper.DeleteEmoteAsync(this, Fluxer, emote.Id, options);

        /// <summary>
        /// Moves the user to the voice channel.
        /// </summary>
        /// <param name="user">The user to move.</param>
        /// <param name="targetChannel">the channel where the user gets moved to.</param>
        /// <returns>A task that represents the asynchronous operation for moving a user.</returns>
        public Task MoveAsync(IGuildUser user, IVoiceChannel targetChannel)
            => user.ModifyAsync(x => x.Channel = new Optional<IVoiceChannel>(targetChannel));

        /// <summary>
        /// Disconnects the user from its current voice channel
        /// </summary>
        /// <param name="user">The user to disconnect.</param>
        /// <returns>A task that represents the asynchronous operation for disconnecting a user.</returns>
        Task IGuild.DisconnectAsync(IGuildUser user)
            => user.ModifyAsync(x => x.Channel = null);
        #endregion

        #region Stickers
        /// <summary>
        ///     Gets a specific sticker within this guild.
        /// </summary>
        /// <param name="id">The id of the sticker to get.</param>
        /// <param name="mode">The <see cref="CacheMode" /> that determines whether the object should be fetched from cache.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains the sticker found with the
        ///     specified <paramref name="id"/>; <see langword="null" /> if none is found.
        /// </returns>
        public async ValueTask<SocketCustomSticker> GetStickerAsync(ulong id, CacheMode mode = CacheMode.AllowDownload, RequestOptions options = null)
        {
            var sticker = _stickers?.FirstOrDefault(x => x.Key == id);

            if (sticker?.Value != null)
                return sticker?.Value;

            if (mode == CacheMode.CacheOnly)
                return null;

            var model = await Fluxer.ApiClient.GetGuildStickerAsync(Id, id, options).ConfigureAwait(false);

            if (model == null)
                return null;

            return AddOrUpdateSticker(model);
        }
        /// <summary>
        ///     Gets a specific sticker within this guild.
        /// </summary>
        /// <param name="id">The id of the sticker to get.</param>
        /// <returns>A sticker, if none is found then <see langword="null"/>.</returns>
        public SocketCustomSticker GetSticker(ulong id)
            => GetStickerAsync(id, CacheMode.CacheOnly).GetAwaiter().GetResult();
        /// <summary>
        ///     Gets a collection of all stickers within this guild.
        /// </summary>
        /// <param name="mode">The <see cref="CacheMode" /> that determines whether the object should be fetched from cache.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous get operation. The task result contains a read-only collection
        ///     of stickers found within the guild.
        /// </returns>
        public async ValueTask<IReadOnlyCollection<SocketCustomSticker>> GetStickersAsync(CacheMode mode = CacheMode.AllowDownload,
            RequestOptions options = null)
        {
            if (Stickers.Count > 0)
                return Stickers;

            if (mode == CacheMode.CacheOnly)
                return ImmutableArray.Create<SocketCustomSticker>();

            var models = await Fluxer.ApiClient.ListGuildStickersAsync(Id, options).ConfigureAwait(false);

            List<SocketCustomSticker> stickers = new();

            foreach (var model in models)
            {
                stickers.Add(AddOrUpdateSticker(model));
            }

            return stickers;
        }
        /// <summary>
        ///     Creates a new sticker in this guild.
        /// </summary>
        /// <param name="name">The name of the sticker.</param>
        /// <param name="description">The description of the sticker.</param>
        /// <param name="tags">The tags of the sticker.</param>
        /// <param name="image">The image of the new emote.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the created sticker.
        /// </returns>
        public async Task<SocketCustomSticker> CreateStickerAsync(string name,  Image image, IEnumerable<string> tags, string description = null,
            RequestOptions options = null)
        {
            var model = await GuildHelper.CreateStickerAsync(Fluxer, this, name, image, tags, description, options).ConfigureAwait(false);

            return AddOrUpdateSticker(model);
        }
        /// <summary>
        ///     Creates a new sticker in this guild
        /// </summary>
        /// <param name="name">The name of the sticker.</param>
        /// <param name="description">The description of the sticker.</param>
        /// <param name="tags">The tags of the sticker.</param>
        /// <param name="path">The path of the file to upload.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the created sticker.
        /// </returns>
        public async Task<SocketCustomSticker> CreateStickerAsync(string name,  string path, IEnumerable<string> tags, string description = null,
            RequestOptions options = null)
        {
            using var fs = File.OpenRead(path);
            return await CreateStickerAsync(name,  fs, Path.GetFileName(fs.Name), tags, description, options);
        }
        /// <summary>
        ///     Creates a new sticker in this guild
        /// </summary>
        /// <param name="name">The name of the sticker.</param>
        /// <param name="description">The description of the sticker.</param>
        /// <param name="tags">The tags of the sticker.</param>
        /// <param name="stream">The stream containing the file data.</param>
        /// <param name="filename">The name of the file <b>with</b> the extension, ex: image.png.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous creation operation. The task result contains the created sticker.
        /// </returns>
        public async Task<SocketCustomSticker> CreateStickerAsync(string name, Stream stream, string filename, IEnumerable<string> tags, string description = null,
             RequestOptions options = null)
        {
            var model = await GuildHelper.CreateStickerAsync(Fluxer, this, name, stream, filename, tags, description, options).ConfigureAwait(false);

            return AddOrUpdateSticker(model);
        }
        /// <summary>
        ///     Deletes a sticker within this guild.
        /// </summary>
        /// <param name="sticker">The sticker to delete.</param>
        /// <param name="options">The options to be used when sending the request.</param>
        /// <returns>
        ///     A task that represents the asynchronous removal operation.
        /// </returns>
        public Task DeleteStickerAsync(SocketCustomSticker sticker, RequestOptions options = null)
            => sticker.DeleteAsync(options);
        #endregion

        #region Voice States
        internal Task<SocketVoiceState> AddOrUpdateVoiceStateAsync(ClientState state, VoiceStateModel model)
        {
            var voiceChannel = state.GetChannel(model.ChannelId.Value) as SocketVoiceChannel;
            var after = SocketVoiceState.Create(voiceChannel, model);
            if (model.UserId == Fluxer.CurrentUser?.Id)
                _voiceReconnect.Confirm(model.ConnectionId);
            _voiceStates[model.UserId] = after;
            return Task.FromResult(after);
        }
        internal void SyncStageVoiceStates(SocketStageChannel channel, VoiceStateModel[] states)
        {
            if (states == null) return;
            var currentId = Fluxer.CurrentUser?.Id;
            var next = new Dictionary<ulong, SocketVoiceState>();
            foreach (var state in states)
            {
                if (state == null || state.UserId == 0 || state.ChannelId != channel.Id ||
                    (state.GuildId.HasValue && state.GuildId.Value != Id))
                    return; // Never purge on a malformed or cross-channel snapshot.
                if (state.UserId == currentId) continue;
                next[state.UserId] = SocketVoiceState.Create(channel, state);
            }

            // A member may be visible for the first time in the stage snapshot.
            // Validate the whole snapshot before changing either cache.
            foreach (var state in states)
                if (state.UserId != currentId && GetUser(state.UserId) == null &&
                    state.Member.IsSpecified && state.Member.Value?.User?.Id == state.UserId)
                    AddOrUpdateUser(state.Member.Value);

            foreach (var pair in _voiceStates)
                if (pair.Key != currentId && pair.Value.VoiceChannelId == channel.Id && !next.ContainsKey(pair.Key))
                    _voiceStates.TryRemove(pair);
            foreach (var pair in next)
                _voiceStates[pair.Key] = pair.Value;
        }

        internal SocketVoiceState? GetVoiceState(ulong id)
        {
            if (_voiceStates.TryGetValue(id, out SocketVoiceState voiceState))
                return voiceState;
            return null;
        }
        internal async Task<SocketVoiceState?> RemoveVoiceStateAsync(ulong id, string connectionId = null)
        {
            if (id == Fluxer.CurrentUser?.Id && connectionId != null)
            {
                // An older leave acknowledgement may arrive while another join is acquiring the lock.
                await _audioLock.WaitAsync().ConfigureAwait(false);
                try
                {
                    if (connectionId == _voiceStateUpdateParams?.ConnectionId && !_voiceReconnect.IsPending(connectionId))
                    {
                        // During a full RTC restart Fluxer can announce a leave
                        // before the same connection comes back. Publish the
                        // Gateway change immediately but let LiveKit finish.
                        if (_audioClient?.IsReconnecting == true)
                        {
                            var pending = _voiceReconnect.Begin(connectionId);
                            _ = ExpireVoiceReconnectAsync(pending, _audioConnectCancellation.Token);
                        }
                        else
                            await DisconnectAudioInternalAsync(sendLeave: false).ConfigureAwait(false);
                    }
                }
                finally { _audioLock.Release(); }
            }

            if (_voiceStates.TryGetValue(id, out var current) && connectionId != null &&
                current.ConnectionId != null && current.ConnectionId != connectionId)
                return null;

            return _voiceStates.TryRemove(id, out var voiceState) ? voiceState : null;
        }

        private async Task ExpireVoiceReconnectAsync(VoiceReconnectWindow.Attempt pending, CancellationToken token)
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(15), token).ConfigureAwait(false);
                await _audioLock.WaitAsync(token).ConfigureAwait(false);
                try
                {
                    if (_voiceReconnect.Expire(pending) && pending.ConnectionId == _voiceStateUpdateParams?.ConnectionId)
                        await DisconnectAudioInternalAsync(sendLeave: false,
                            new IOException("The Gateway did not confirm the voice connection after LiveKit restarted.")).ConfigureAwait(false);
                }
                finally { _audioLock.Release(); }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception ex) { await Fluxer.LogManager.WarningAsync("Could not finish voice recovery.", ex).ConfigureAwait(false); }
        }

        /// <inheritdoc cref="IGuild.GetMyVoiceStateAsync"/>
        public Task<RestVoiceState> GetMyVoiceStateAsync(RequestOptions options = null)
            => GuildHelper.GetMyVoiceStateAsync(this, Fluxer, options);

        /// <inheritdoc cref="IGuild.GetUserVoiceStateAsync"/>
        public Task<RestVoiceState> GetUserVoiceStateAsync(ulong userId, RequestOptions options = null)
            => GuildHelper.GetUserVoiceStateAsync(this, Fluxer, userId, options);
        #endregion

        #region Audio
        internal AudioInStream GetAudioStream(ulong userId)
        {
            return _audioClient?.GetInputStream(userId);
        }
        internal async Task<IAudioClient> ConnectAudioAsync(ulong channelId, bool selfDeaf, bool selfMute, bool external, bool disconnect = true)
        {
            if (Fluxer.CurrentUser == null || !ReferenceEquals(Fluxer.GetGuild(Id), this) ||
                Fluxer.ConnectionState != ConnectionState.Connected || Fluxer.ConnectionCancelToken.IsCancellationRequested)
                throw new InvalidOperationException("Joining voice requires an active guild in the current Gateway session.");

            var promise = new TaskCompletionSource<IAudioClient>(TaskCreationOptions.RunContinuationsAsynchronously);
            VoiceStateUpdateParams request;
            CancellationToken token;
            await _audioLock.WaitAsync().ConfigureAwait(false);
            try
            {
                if (!ReferenceEquals(Fluxer.GetGuild(Id), this) || Fluxer.ConnectionCancelToken.IsCancellationRequested)
                    throw new InvalidOperationException("This guild is no longer on the active Gateway connection.");

                if (disconnect || !external)
                    await DisconnectAudioInternalAsync(sendLeave: true).ConfigureAwait(false);
                else if (_voiceStateUpdateParams != null)
                    throw new InvalidOperationException("This guild already has a voice connection managed by this client.");

                _audioConnectPromise = promise;
                // A LiveKit connection can outlive a Gateway socket. Only
                // the initial join belongs to the current transport.
                _audioConnectCancellation = new CancellationTokenSource();
                token = _audioConnectCancellation.Token;
                request = _voiceStateUpdateParams = new VoiceStateUpdateParams
                {
                    GuildId = Id,
                    ChannelId = channelId,
                    SelfDeaf = selfDeaf,
                    SelfMute = selfMute
                };

                if (!external)
                {
                    var audioClient = new FluxerLiveKitAudioClient(channelId,
                        () => SendVoiceLeaveAsync(request.ConnectionId),
                        Fluxer.LogManager.CreateLogger($"Audio #{Fluxer.GetAudioId()}"),
                        Fluxer.LiveKitSinglePeerConnection);
                    audioClient.Disconnected += exception =>
                    {
                        if (exception == null)
                            promise.TrySetCanceled();
                        else
                            promise.TrySetException(exception);
                        if (ReferenceEquals(_audioClient, audioClient))
                            _ = CleanupDisconnectedAudioAsync(audioClient);
                        return Task.CompletedTask;
                    };
                    _audioClient = audioClient;
                }
            }
            catch
            {
                if (ReferenceEquals(_audioConnectPromise, promise))
                    await DisconnectAudioInternalAsync(sendLeave: true).ConfigureAwait(false);
                throw;
            }
            finally { _audioLock.Release(); }

            // External transports expect ConnectAsync to return when the initial request was sent.
            // Keep tracking its grant in the background so queueing and refusals still work.
            var join = JoinVoiceAsync(request, promise, external, token);
            if (!external) await join.ConfigureAwait(false);
            return await promise.Task.ConfigureAwait(false);
        }

        private async Task JoinVoiceAsync(VoiceStateUpdateParams request, TaskCompletionSource<IAudioClient> promise,
            bool external, CancellationToken token)
        {
            try
            {
                using var attempt = CancellationTokenSource.CreateLinkedTokenSource(token, Fluxer.ConnectionCancelToken);
                var joinToken = attempt.Token;
                await Fluxer.VoiceJoins.JoinAsync(Id, request.ChannelId.Value, async () =>
                {
                    await _audioLock.WaitAsync(joinToken).ConfigureAwait(false);
                    try
                    {
                        joinToken.ThrowIfCancellationRequested();
                        if (!ReferenceEquals(request, _voiceStateUpdateParams) || request.ConnectionId != null)
                            throw new OperationCanceledException(joinToken);
                        await Fluxer.ApiClient.SendVoiceStateUpdateAsync(request, new RequestOptions { CancelToken = joinToken })
                            .ConfigureAwait(false);
                        if (external) promise.TrySetResult(null);
                    }
                    finally { _audioLock.Release(); }
                }, joinToken).ConfigureAwait(false);
                if (!external)
                    await promise.Task.WaitAsync(TimeSpan.FromSeconds(30), token).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                bool delivered = ex is OperationCanceledException
                    ? promise.TrySetCanceled(token)
                    : promise.TrySetException(ex);
                if (external && !delivered && ex is not (OperationCanceledException or VoiceStateUpdateException))
                    await Fluxer.LogManager.WarningAsync("External voice join did not receive a grant.", ex).ConfigureAwait(false);
                await _audioLock.WaitAsync().ConfigureAwait(false);
                try
                {
                    if (ReferenceEquals(_audioConnectPromise, promise))
                        await DisconnectAudioInternalAsync(sendLeave: true).ConfigureAwait(false);
                }
                catch (Exception cleanupError)
                {
                    await Fluxer.LogManager.WarningAsync("Could not clean up a failed voice join.", cleanupError)
                        .ConfigureAwait(false);
                }
                finally { _audioLock.Release(); }
            }
        }

        internal async Task DisconnectAudioAsync(bool sendLeave = true)
        {
            await _audioLock.WaitAsync().ConfigureAwait(false);
            try
            {
                await DisconnectAudioInternalAsync(sendLeave).ConfigureAwait(false);
            }
            finally { _audioLock.Release(); }
        }

        private async Task DisconnectAudioInternalAsync(bool sendLeave, Exception reason = null)
        {
            _voiceReconnect.Reset();
            var client = _audioClient;
            var connectionId = _voiceStateUpdateParams?.ConnectionId ?? client?.ConnectionId;
            _audioClient = null;
            _voiceStateUpdateParams = null;
            _audioConnectPromise?.TrySetCanceled();
            _audioConnectPromise = null;
            var cancellation = _audioConnectCancellation;
            _audioConnectCancellation = null;
            cancellation?.Cancel();
            cancellation?.Dispose();

            try
            {
                if (client != null)
                    await client.StopFromGuildAsync(reason).ConfigureAwait(false);
            }
            finally
            {
                try { client?.Dispose(); }
                finally
                {
                    if (sendLeave && client != null)
                        await client.LeaveOnceAsync().ConfigureAwait(false);
                    else if (sendLeave)
                        await SendVoiceLeaveAsync(connectionId).ConfigureAwait(false);
                }
            }
        }

        private Task SendVoiceLeaveAsync(string connectionId)
            => Fluxer.LeaveVoiceAsync(this, connectionId);

        private async Task CleanupDisconnectedAudioAsync(FluxerLiveKitAudioClient client)
        {
            try
            {
                await _audioLock.WaitAsync().ConfigureAwait(false);
                try
                {
                    if (ReferenceEquals(_audioClient, client))
                        await DisconnectAudioInternalAsync(sendLeave: true).ConfigureAwait(false);
                }
                finally { _audioLock.Release(); }
            }
            catch
            {
                await Fluxer.LogManager.WarningAsync("Could not clean up a disconnected voice connection.", null).ConfigureAwait(false);
            }
        }

        internal async Task ModifyAudioAsync(ulong channelId, Action<AudioChannelProperties> func, RequestOptions options)
        {
            await _audioLock.WaitAsync().ConfigureAwait(false);
            try
            {
                if (_voiceStateUpdateParams?.ChannelId != channelId || _voiceStateUpdateParams.ConnectionId == null)
                    throw new InvalidOperationException("Cannot modify properties of an audio channel before connecting.");

                var props = new AudioChannelProperties();
                func(props);
                var update = new VoiceStateUpdateParams
                {
                    GuildId = Id,
                    ChannelId = channelId,
                    ConnectionId = _voiceStateUpdateParams.ConnectionId,
                    SelfDeaf = props.SelfDeaf.GetValueOrDefault(_voiceStateUpdateParams.SelfDeaf),
                    SelfMute = props.SelfMute.GetValueOrDefault(_voiceStateUpdateParams.SelfMute)
                };
                await Fluxer.ApiClient.SendVoiceStateUpdateAsync(update, options).ConfigureAwait(false);
                _voiceStateUpdateParams.SelfDeaf = update.SelfDeaf;
                _voiceStateUpdateParams.SelfMute = update.SelfMute;
                if (_audioClient != null)
                    await _audioClient.SetVoiceFlagsAsync(_voiceStateUpdateParams.SelfMute, _voiceStateUpdateParams.SelfDeaf).ConfigureAwait(false);
            }
            finally { _audioLock.Release(); }
        }

        internal async Task FinishConnectAudio(VoiceServerUpdateEvent grant)
        {
            FluxerLiveKitAudioClient client;
            TaskCompletionSource<IAudioClient> promise;
            CancellationToken cancellationToken;
            bool selfMute, selfDeaf;
            await _audioLock.WaitAsync().ConfigureAwait(false);
            try
            {
                var request = _voiceStateUpdateParams;
                if (request == null ||
                    (request.ConnectionId != null && request.ConnectionId != grant.ConnectionId) ||
                    (request.ConnectionId == null && request.ChannelId != grant.ChannelId))
                {
                    await SendVoiceLeaveAsync(grant.ConnectionId).ConfigureAwait(false);
                    return;
                }

                if (request.ConnectionId == null && !Fluxer.VoiceJoins.Respond(Id, grant.ChannelId))
                {
                    // A cancelled, queued or superseded attempt cannot claim a late grant.
                    await SendVoiceLeaveAsync(grant.ConnectionId).ConfigureAwait(false);
                    return;
                }
                request.ChannelId = grant.ChannelId;
                request.ConnectionId = grant.ConnectionId;
                client = _audioClient;
                promise = _audioConnectPromise;
                cancellationToken = _audioConnectCancellation.Token;
                selfMute = request.SelfMute;
                selfDeaf = request.SelfDeaf;
                if (client == null)
                    return; // An external voice implementation handles this grant.
                client.ChannelId = grant.ChannelId;
            }
            finally { _audioLock.Release(); }

            try
            {
                if (grant.PeerToPeer)
                    throw new NotSupportedException("Fluxer bot voice connections require a LiveKit grant.");
                if (string.IsNullOrEmpty(grant.ConnectionId))
                    throw new InvalidOperationException("The voice grant did not include a connection identifier.");

                await client.ConnectAsync(grant.Endpoint, grant.Token, grant.ConnectionId, grant.E2eeKey,
                    selfMute, selfDeaf, cancellationToken, isAudienceRoom: grant.Shard.HasValue).ConfigureAwait(false);
                promise.TrySetResult(client);
            }
            catch (Exception exception)
            {
                promise.TrySetException(exception);
                await _audioLock.WaitAsync().ConfigureAwait(false);
                try
                {
                    if (ReferenceEquals(_audioClient, client))
                        await DisconnectAudioInternalAsync(sendLeave: true).ConfigureAwait(false);
                }
                finally { _audioLock.Release(); }
            }
        }

        /// <summary>
        ///     Gets the name of the guild.
        /// </summary>
        /// <returns>
        ///     A string that resolves to <see cref="FluxerFramework.WebSocket.SocketGuild.Name"/>.
        /// </returns>
        public override string ToString() => Name;
        private string DebuggerDisplay => $"{Name} ({Id})";
        internal SocketGuild Clone() => MemberwiseClone() as SocketGuild;
        #endregion

        #region AutoMod

        internal SocketAutoModRule AddOrUpdateAutoModRule(AutoModRuleModel model)
        {
            if (_automodRules.TryGetValue(model.Id, out var rule))
            {
                rule.Update(model);
                return rule;
            }

            var socketRule = SocketAutoModRule.Create(Fluxer, this, model);
            _automodRules.TryAdd(model.Id, socketRule);
            return socketRule;
        }

        /// <summary>
        ///     Gets a single rule configured in a guild from cache. Returns <see langword="null"/> if the rule was not found.
        /// </summary>
        public SocketAutoModRule GetAutoModRule(ulong id)
        {
            return _automodRules.TryGetValue(id, out var rule) ? rule : null;
        }

        internal SocketAutoModRule RemoveAutoModRule(ulong id)
        {
            return _automodRules.TryRemove(id, out var rule) ? rule : null;
        }

        internal SocketAutoModRule RemoveAutoModRule(AutoModRuleModel model)
        {
            if (_automodRules.TryRemove(model.Id, out var rule))
            {
                rule.Update(model);
            }

            return rule ?? SocketAutoModRule.Create(Fluxer, this, model);
        }

        /// <inheritdoc cref="IGuild.GetAutoModRuleAsync"/>
        public async Task<SocketAutoModRule> GetAutoModRuleAsync(ulong ruleId, RequestOptions options = null)
        {
            var rule = await GuildHelper.GetAutoModRuleAsync(ruleId, this, Fluxer, options);

            return AddOrUpdateAutoModRule(rule);
        }

        /// <inheritdoc cref="IGuild.GetAutoModRulesAsync"/>
        public async Task<SocketAutoModRule[]> GetAutoModRulesAsync(RequestOptions options = null)
        {
            var rules = await GuildHelper.GetAutoModRulesAsync(this, Fluxer, options);

            return rules.Select(AddOrUpdateAutoModRule).ToArray();
        }

        /// <inheritdoc cref="IGuild.CreateAutoModRuleAsync"/>
        public async Task<SocketAutoModRule> CreateAutoModRuleAsync(Action<AutoModRuleProperties> props, RequestOptions options = null)
        {
            var rule = await GuildHelper.CreateAutoModRuleAsync(this, props, Fluxer, options);

            return AddOrUpdateAutoModRule(rule);
        }

        /// <summary>
        ///     Gets the auto moderation rules defined in this guild.
        /// </summary>
        /// <remarks>
        ///     This property may not always return all auto moderation rules if they haven't been cached.
        /// </remarks>
        public IReadOnlyCollection<SocketAutoModRule> AutoModRules => _automodRules.ToReadOnlyCollection();

        #endregion

        #region Onboarding

        /// <inheritdoc cref="IGuild.GetOnboardingAsync"/>
        public async Task<SocketGuildOnboarding> GetOnboardingAsync(RequestOptions options = null)
        {
            var model = await GuildHelper.GetGuildOnboardingAsync(this, Fluxer, options);

            return new SocketGuildOnboarding(Fluxer, model, this);
        }

        /// <inheritdoc cref="IGuild.ModifyOnboardingAsync"/>
        public async Task<SocketGuildOnboarding> ModifyOnboardingAsync(Action<GuildOnboardingProperties> props, RequestOptions options = null)
        {
            var model = await GuildHelper.ModifyGuildOnboardingAsync(this, props, Fluxer, options);

            return new SocketGuildOnboarding(Fluxer, model, this);
        }

        #endregion

        #region  IGuild
        /// <inheritdoc />
        ulong? IGuild.AFKChannelId => AFKChannelId;
        /// <inheritdoc />
        IAudioClient IGuild.AudioClient => AudioClient;
        /// <inheritdoc />
        bool IGuild.Available => true;
        /// <inheritdoc />
        ulong? IGuild.WidgetChannelId => WidgetChannelId;
        /// <inheritdoc />
        ulong? IGuild.SafetyAlertsChannelId => SafetyAlertsChannelId;
        /// <inheritdoc />
        ulong? IGuild.SystemChannelId => SystemChannelId;
        /// <inheritdoc />
        ulong? IGuild.RulesChannelId => RulesChannelId;
        /// <inheritdoc />
        ulong? IGuild.PublicUpdatesChannelId => PublicUpdatesChannelId;
        /// <inheritdoc />
        IRole IGuild.EveryoneRole => EveryoneRole;
        /// <inheritdoc />
        IReadOnlyCollection<IRole> IGuild.Roles => Roles;
        /// <inheritdoc />
        int? IGuild.ApproximateMemberCount => null;
        /// <inheritdoc />
        int? IGuild.ApproximatePresenceCount => null;
        /// <inheritdoc />
        IReadOnlyCollection<ICustomSticker> IGuild.Stickers => Stickers;
        /// <inheritdoc />
        async Task<IGuildScheduledEvent> IGuild.CreateEventAsync(string name, DateTimeOffset startTime, GuildScheduledEventType type, GuildScheduledEventPrivacyLevel privacyLevel, string description, DateTimeOffset? endTime, ulong? channelId, string location, Image? coverImage, RequestOptions options)
            => await CreateEventAsync(name, startTime, type, privacyLevel, description, endTime, channelId, location, coverImage, options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task<IGuildScheduledEvent> IGuild.GetEventAsync(ulong id, RequestOptions options)
            => await GetEventAsync(id, options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task<IReadOnlyCollection<IGuildScheduledEvent>> IGuild.GetEventsAsync(RequestOptions options)
            => await GetEventsAsync(options).ConfigureAwait(false);
        /// <inheritdoc />
        IAsyncEnumerable<IReadOnlyCollection<IBan>> IGuild.GetBansAsync(int limit, RequestOptions options)
            => GetBansAsync(limit, options);
        /// <inheritdoc />
        IAsyncEnumerable<IReadOnlyCollection<IBan>> IGuild.GetBansAsync(ulong fromUserId, Direction dir, int limit, RequestOptions options)
            => GetBansAsync(fromUserId, dir, limit, options);
        /// <inheritdoc />
        IAsyncEnumerable<IReadOnlyCollection<IBan>> IGuild.GetBansAsync(IUser fromUser, Direction dir, int limit, RequestOptions options)
            => GetBansAsync(fromUser, dir, limit, options);
        /// <inheritdoc/>
        async Task<IBan> IGuild.GetBanAsync(IUser user, RequestOptions options)
            => await GetBanAsync(user, options).ConfigureAwait(false);
        /// <inheritdoc/>
        async Task<IBan> IGuild.GetBanAsync(ulong userId, RequestOptions options)
            => await GetBanAsync(userId, options).ConfigureAwait(false);

        /// <inheritdoc />
        Task<IReadOnlyCollection<IGuildChannel>> IGuild.GetChannelsAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IReadOnlyCollection<IGuildChannel>>(Channels);
        /// <inheritdoc />
        Task<IGuildChannel> IGuild.GetChannelAsync(ulong id, CacheMode mode, RequestOptions options)
            => Task.FromResult<IGuildChannel>(GetChannel(id));
        /// <inheritdoc />
        Task<IReadOnlyCollection<ITextChannel>> IGuild.GetTextChannelsAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IReadOnlyCollection<ITextChannel>>(TextChannels);
        /// <inheritdoc />
        Task<ITextChannel> IGuild.GetTextChannelAsync(ulong id, CacheMode mode, RequestOptions options)
            => Task.FromResult<ITextChannel>(GetTextChannel(id));
        /// <inheritdoc />
        Task<IThreadChannel> IGuild.GetThreadChannelAsync(ulong id, CacheMode mode, RequestOptions options)
            => Task.FromResult<IThreadChannel>(GetThreadChannel(id));
        /// <inheritdoc />
        Task<IReadOnlyCollection<IThreadChannel>> IGuild.GetThreadChannelsAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IReadOnlyCollection<IThreadChannel>>(ThreadChannels);
        /// <inheritdoc />
        Task<IReadOnlyCollection<IVoiceChannel>> IGuild.GetVoiceChannelsAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IReadOnlyCollection<IVoiceChannel>>(VoiceChannels);
        /// <inheritdoc />
        Task<IReadOnlyCollection<ICategoryChannel>> IGuild.GetCategoriesAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IReadOnlyCollection<ICategoryChannel>>(CategoryChannels);
        /// <inheritdoc />
        Task<IVoiceChannel> IGuild.GetVoiceChannelAsync(ulong id, CacheMode mode, RequestOptions options)
            => Task.FromResult<IVoiceChannel>(GetVoiceChannel(id));
        /// <inheritdoc />
        Task<IStageChannel> IGuild.GetStageChannelAsync(ulong id, CacheMode mode, RequestOptions options)
            => Task.FromResult<IStageChannel>(GetStageChannel(id));
        /// <inheritdoc />
        Task<IReadOnlyCollection<IStageChannel>> IGuild.GetStageChannelsAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IReadOnlyCollection<IStageChannel>>(StageChannels);
        /// <inheritdoc />
        Task<IVoiceChannel> IGuild.GetAFKChannelAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IVoiceChannel>(AFKChannel);
        /// <inheritdoc />
        Task<ITextChannel> IGuild.GetDefaultChannelAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<ITextChannel>(DefaultChannel);
        /// <inheritdoc />
        Task<IGuildChannel> IGuild.GetWidgetChannelAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IGuildChannel>(WidgetChannel);
        /// <inheritdoc />
        Task<ITextChannel> IGuild.GetSystemChannelAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<ITextChannel>(SystemChannel);
        /// <inheritdoc />
        Task<ITextChannel> IGuild.GetRulesChannelAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<ITextChannel>(RulesChannel);
        /// <inheritdoc />
        Task<ITextChannel> IGuild.GetPublicUpdatesChannelAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<ITextChannel>(PublicUpdatesChannel);

        /// <inheritdoc />
        Task<IForumChannel> IGuild.GetForumChannelAsync(ulong id, CacheMode mode, RequestOptions options)
            => Task.FromResult<IForumChannel>(GetForumChannel(id));
        /// <inheritdoc />
        Task<IReadOnlyCollection<IForumChannel>> IGuild.GetForumChannelsAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IReadOnlyCollection<IForumChannel>>(ForumChannels);

        /// <inheritdoc />
        Task<IMediaChannel> IGuild.GetMediaChannelAsync(ulong id, CacheMode mode, RequestOptions options)
            => Task.FromResult<IMediaChannel>(GetMediaChannel(id));
        /// <inheritdoc />
        Task<IReadOnlyCollection<IMediaChannel>> IGuild.GetMediaChannelsAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IReadOnlyCollection<IMediaChannel>>(MediaChannels);

        /// <inheritdoc />
        async Task<ITextChannel> IGuild.CreateTextChannelAsync(string name, Action<TextChannelProperties> func, RequestOptions options)
            => await CreateTextChannelAsync(name, func, options).ConfigureAwait(false);

        /// <inheritdoc />
        async Task<INewsChannel> IGuild.CreateNewsChannelAsync(string name, Action<TextChannelProperties> func, RequestOptions options)
            => await CreateNewsChannelAsync(name, func, options).ConfigureAwait(false);

        /// <inheritdoc />
        async Task<IVoiceChannel> IGuild.CreateVoiceChannelAsync(string name, Action<VoiceChannelProperties> func, RequestOptions options)
            => await CreateVoiceChannelAsync(name, func, options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task<IStageChannel> IGuild.CreateStageChannelAsync(string name, Action<VoiceChannelProperties> func, RequestOptions options)
            => await CreateStageChannelAsync(name, func, options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task<ICategoryChannel> IGuild.CreateCategoryAsync(string name, Action<GuildChannelProperties> func, RequestOptions options)
            => await CreateCategoryChannelAsync(name, func, options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task<IForumChannel> IGuild.CreateForumChannelAsync(string name, Action<ForumChannelProperties> func, RequestOptions options)
            => await CreateForumChannelAsync(name, func, options).ConfigureAwait(false);

        /// <inheritdoc />
        async Task<IMediaChannel> IGuild.CreateMediaChannelAsync(string name, Action<ForumChannelProperties> func, RequestOptions options)
            => await CreateMediaChannelAsync(name, func, options).ConfigureAwait(false);

        /// <inheritdoc />
        async Task<IReadOnlyCollection<IVoiceRegion>> IGuild.GetVoiceRegionsAsync(RequestOptions options)
            => await GetVoiceRegionsAsync(options).ConfigureAwait(false);

        /// <inheritdoc />
        async Task<IReadOnlyCollection<IIntegration>> IGuild.GetIntegrationsAsync(RequestOptions options)
            => await GetIntegrationsAsync(options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task IGuild.DeleteIntegrationAsync(ulong id, RequestOptions options)
            => await DeleteIntegrationAsync(id, options).ConfigureAwait(false);

        /// <inheritdoc />
        async Task<IReadOnlyCollection<IInviteMetadata>> IGuild.GetInvitesAsync(RequestOptions options)
            => await GetInvitesAsync(options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task<IInviteMetadata> IGuild.GetVanityInviteAsync(RequestOptions options)
            => await GetVanityInviteAsync(options).ConfigureAwait(false);

        /// <inheritdoc />
        IRole IGuild.GetRole(ulong id)
            => GetRole(id);

        /// <inheritdoc cref="IGuild.GetRole" />
        public Task<RestRole> GetRoleAsync(ulong id, RequestOptions options = null)
            => GuildHelper.GetRoleAsync(this, Fluxer, id, options);

        /// <inheritdoc />
        async Task<IRole> IGuild.GetRoleAsync(ulong id, RequestOptions options)
            => await GetRoleAsync(id);

        /// <inheritdoc />
        async Task<IRole> IGuild.CreateRoleAsync(string name, GuildPermissions? permissions, RoleColors? color, bool isHoisted, RequestOptions options)
            => await CreateRoleAsync(name, permissions, color, isHoisted, false, options).ConfigureAwait(false);

        /// <inheritdoc />
        async Task<IRole> IGuild.CreateRoleAsync(string name, GuildPermissions? permissions, RoleColors? color, bool isHoisted, bool isMentionable, RequestOptions options, Image? icon, Emoji emoji)
            => await CreateRoleAsync(name, permissions, color, isHoisted, isMentionable, options, icon, emoji).ConfigureAwait(false);

        /// <inheritdoc />
        async Task<IReadOnlyCollection<IGuildUser>> IGuild.GetUsersAsync(CacheMode mode, RequestOptions options)
        {
            if (mode == CacheMode.AllowDownload && !HasAllMembers)
                return (await GetUsersAsync(options).FlattenAsync().ConfigureAwait(false)).ToImmutableArray();
            else
                return Users;
        }

        /// <inheritdoc />
        async Task<IGuildUser> IGuild.AddGuildUserAsync(ulong userId, string accessToken, Action<AddGuildUserProperties> func, RequestOptions options)
            => await AddGuildUserAsync(userId, accessToken, func, options);
        /// <inheritdoc />
        async Task<IGuildUser> IGuild.GetUserAsync(ulong id, CacheMode mode, RequestOptions options)
        {
            var user = GetUser(id);
            if (user is not null || mode == CacheMode.CacheOnly)
                return user;

            return await GuildHelper.GetUserAsync(this, Fluxer, id, options).ConfigureAwait(false);
        }

        /// <inheritdoc />
        Task<IGuildUser> IGuild.GetCurrentUserAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IGuildUser>(CurrentUser);
        /// <inheritdoc />
        Task<IGuildUser> IGuild.GetOwnerAsync(CacheMode mode, RequestOptions options)
            => Task.FromResult<IGuildUser>(Owner);
        /// <inheritdoc />
        async Task<IReadOnlyCollection<IGuildUser>> IGuild.SearchUsersAsync(string query, int limit, CacheMode mode, RequestOptions options)
        {
            if (mode == CacheMode.AllowDownload)
                return await SearchUsersAsync(query, limit, options).ConfigureAwait(false);
            else
                return ImmutableArray.Create<IGuildUser>();
        }

        /// <inheritdoc />
        async Task<IReadOnlyCollection<IAuditLogEntry>> IGuild.GetAuditLogsAsync(int limit, CacheMode cacheMode, RequestOptions options,
            ulong? beforeId, ulong? userId, ActionType? actionType, ulong? afterId)
        {
            if (cacheMode == CacheMode.AllowDownload)
                return (await GetAuditLogsAsync(limit, options, beforeId: beforeId, userId: userId, actionType: actionType, afterId: afterId).FlattenAsync().ConfigureAwait(false)).ToImmutableArray();
            else
                return ImmutableArray.Create<IAuditLogEntry>();
        }

        /// <inheritdoc />
        async Task<IWebhook> IGuild.GetWebhookAsync(ulong id, RequestOptions options)
            => await GetWebhookAsync(id, options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task<IReadOnlyCollection<IWebhook>> IGuild.GetWebhooksAsync(RequestOptions options)
            => await GetWebhooksAsync(options).ConfigureAwait(false);
        /// <inheritdoc />
        async Task<IReadOnlyCollection<IApplicationCommand>> IGuild.GetApplicationCommandsAsync(bool withLocalizations, string locale, RequestOptions options)
            => await GetApplicationCommandsAsync(withLocalizations, locale, options).ConfigureAwait(false);
        async Task<ICustomSticker> IGuild.CreateStickerAsync(string name, Image image, IEnumerable<string> tags, string description, RequestOptions options)
            => await CreateStickerAsync(name, image, tags, description, options);
        /// <inheritdoc />
        async Task<ICustomSticker> IGuild.CreateStickerAsync(string name, Stream stream, string filename, IEnumerable<string> tags, string description, RequestOptions options)
            => await CreateStickerAsync(name, stream, filename, tags, description, options);
        /// <inheritdoc />
        async Task<ICustomSticker> IGuild.CreateStickerAsync(string name, string path, IEnumerable<string> tags, string description, RequestOptions options)
            => await CreateStickerAsync(name, path, tags, description, options);
        /// <inheritdoc />
        async Task<ICustomSticker> IGuild.GetStickerAsync(ulong id, CacheMode mode, RequestOptions options)
            => await GetStickerAsync(id, mode, options);
        /// <inheritdoc />
        async Task<IReadOnlyCollection<ICustomSticker>> IGuild.GetStickersAsync(CacheMode mode, RequestOptions options)
            => await GetStickersAsync(mode, options);
        /// <inheritdoc />
        async Task IGuild.DeleteStickerAsync(ICustomSticker sticker, RequestOptions options)
        {
            await GuildHelper.DeleteStickerAsync(Fluxer, Id, sticker, options).ConfigureAwait(false);
            RemoveSticker(sticker.Id);
        }
        /// <inheritdoc />
        async Task<IApplicationCommand> IGuild.GetApplicationCommandAsync(ulong id, CacheMode mode, RequestOptions options)
            => await GetApplicationCommandAsync(id, mode, options);
        /// <inheritdoc />
        async Task<IApplicationCommand> IGuild.CreateApplicationCommandAsync(ApplicationCommandProperties properties, RequestOptions options)
            => await CreateApplicationCommandAsync(properties, options);
        /// <inheritdoc />
        async Task<IReadOnlyCollection<IApplicationCommand>> IGuild.BulkOverwriteApplicationCommandsAsync(ApplicationCommandProperties[] properties,
            RequestOptions options)
            => await BulkOverwriteApplicationCommandAsync(properties, options);

        /// <inheritdoc/>
        public Task<WelcomeScreen> GetWelcomeScreenAsync(RequestOptions options = null)
            => GuildHelper.GetWelcomeScreenAsync(this, Fluxer, options);

        /// <inheritdoc/>
        public Task<WelcomeScreen> ModifyWelcomeScreenAsync(bool enabled, WelcomeScreenChannelProperties[] channels, string description = null, RequestOptions options = null)
            => GuildHelper.ModifyWelcomeScreenAsync(enabled, description, channels, this, Fluxer, options);

        void IDisposable.Dispose()
        {
            DisconnectAudioAsync().GetAwaiter().GetResult();
            _audioLock?.Dispose();
            _audioClient?.Dispose();
        }

        /// <inheritdoc/>
        async Task<IAutoModRule> IGuild.GetAutoModRuleAsync(ulong ruleId, RequestOptions options)
            => await GetAutoModRuleAsync(ruleId, options).ConfigureAwait(false);

        /// <inheritdoc/>
        async Task<IAutoModRule[]> IGuild.GetAutoModRulesAsync(RequestOptions options)
            => await GetAutoModRulesAsync(options).ConfigureAwait(false);

        /// <inheritdoc/>
        async Task<IAutoModRule> IGuild.CreateAutoModRuleAsync(Action<AutoModRuleProperties> props, RequestOptions options)
            => await CreateAutoModRuleAsync(props, options).ConfigureAwait(false);

        /// <inheritdoc/>
        async Task<IGuildOnboarding> IGuild.GetOnboardingAsync(RequestOptions options)
            => await GetOnboardingAsync(options);

        /// <inheritdoc/>
        async Task<IGuildOnboarding> IGuild.ModifyOnboardingAsync(Action<GuildOnboardingProperties> props, RequestOptions options)
            => await ModifyOnboardingAsync(props, options);

        /// <inheritdoc/>
        async Task<IVoiceState> IGuild.GetUserVoiceStateAsync(ulong userId, RequestOptions options)
            => await GetUserVoiceStateAsync(userId, options).ConfigureAwait(false);

        /// <inheritdoc/>
        async Task<IVoiceState> IGuild.GetMyVoiceStateAsync(RequestOptions options)
            => await GetMyVoiceStateAsync(options).ConfigureAwait(false);

        #endregion
    }
}
