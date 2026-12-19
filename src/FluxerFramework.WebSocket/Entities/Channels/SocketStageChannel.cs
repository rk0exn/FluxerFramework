using FluxerFramework.Rest;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Model = FluxerFramework.API.Channel;
using StageInstance = FluxerFramework.API.StageInstance;

namespace FluxerFramework.WebSocket
{
    /// <summary>
    ///     Represents a stage channel received over the gateway.
    /// </summary>
    public class SocketStageChannel : SocketVoiceChannel, IStageChannel
    {
        /// <inheritdoc/>
        /// <remarks>
        ///     This field is always true for stage channels.
        /// </remarks>
        [Obsolete("This property is no longer used because Discord enabled text-in-stage for all channels.")]
        public override bool IsTextInVoice
            => true;

        /// <inheritdoc/>
        public StagePrivacyLevel? PrivacyLevel { get; private set; }

        /// <inheritdoc/>
        public bool? IsDiscoverableDisabled { get; private set; }

        /// <inheritdoc/>
        public bool IsLive { get; private set; }

        /// <summary>The live stage instance ID, or null when the stage is offline.</summary>
        public ulong? InstanceId { get; private set; }

        /// <summary>The live stage topic, independent of the channel description.</summary>
        public string StageTopic { get; private set; }

        /// <summary>
        ///     Returns <see langword="true"/> if the current user is a speaker within the stage, otherwise <see langword="false"/>.
        /// </summary>
        public bool IsSpeaker
            => Guild.CurrentUser is { IsSuppressed: false, RequestToSpeakTimestamp: null } self &&
                self.VoiceChannel?.Id == Id;

        /// <summary>
        ///     Gets a collection of users who are speakers within the stage.
        /// </summary>
        public IReadOnlyCollection<SocketGuildUser> Speakers
            => ConnectedUsers.Where(x => !x.IsSuppressed && x.RequestToSpeakTimestamp == null).ToImmutableArray();

        /// <summary>
        ///     True when the current user is a speaker and the built-in audio client
        ///     has permission to publish a microphone track in the active room.
        ///     This can lag <see cref="IsSpeaker"/> while a new grant connects.
        /// </summary>
        public bool CanPublishAudio
            => IsSpeaker && Guild.AudioClient is Audio.FluxerLiveKitAudioClient client &&
                client.ChannelId == Id && client.CanPublishMicrophone;

        /// <summary>Latest counts published for this channel, if supplied by the Gateway.</summary>
        public SocketStageCounts? Counts { get; internal set; }

        /// <inheritdoc/>
        /// <remarks>
        ///     This property is not supported in stage channels and will always return <see cref="string.Empty"/>.
        /// </remarks>
        public override string Status => string.Empty;

        internal new SocketStageChannel Clone() => MemberwiseClone() as SocketStageChannel;

        internal SocketStageChannel(DiscordSocketClient discord, ulong id, SocketGuild guild)
            : base(discord, id, guild) { }

        internal new static SocketStageChannel Create(SocketGuild guild, ClientState state, Model model)
        {
            var entity = new SocketStageChannel(guild?.Fluxer, model.Id, guild);
            entity.Update(state, model);
            return entity;
        }
        internal void Update(StageInstance model, bool isLive = false)
        {
            IsLive = isLive;
            InstanceId = isLive ? model.Id : null;
            StageTopic = isLive ? model.Topic : null;
            if (isLive)
            {
                PrivacyLevel = model.PrivacyLevel;
                IsDiscoverableDisabled = model.DiscoverableDisabled;
            }
            else
            {
                PrivacyLevel = null;
                IsDiscoverableDisabled = null;
            }
        }

        /// <inheritdoc/>
        public async Task StartStageAsync(string topic, StagePrivacyLevel privacyLevel = StagePrivacyLevel.GuildOnly, RequestOptions options = null)
        {
            var args = new API.Rest.CreateStageInstanceParams
            {
                ChannelId = Id,
                Topic = topic,
                PrivacyLevel = privacyLevel
            };

            var model = await Fluxer.ApiClient.CreateStageInstanceAsync(args, options).ConfigureAwait(false);

            Update(model, true);
        }

        /// <inheritdoc/>
        public async Task ModifyInstanceAsync(Action<StageInstanceProperties> func, RequestOptions options = null)
        {
            var model = await ChannelHelper.ModifyAsync(this, Fluxer, func, options);

            Update(model, true);
        }

        /// <inheritdoc/>
        public async Task StopStageAsync(RequestOptions options = null)
        {
            await Fluxer.ApiClient.DeleteStageInstanceAsync(Id, options);

            Update(null);
        }

        /// <inheritdoc/>
        public Task RequestToSpeakAsync(RequestOptions options = null)
        {
            var args = new API.Rest.ModifyVoiceStateParams
            {
                ChannelId = Id,
                RequestToSpeakTimestamp = DateTimeOffset.UtcNow
            };
            return Fluxer.ApiClient.ModifyMyVoiceState(Guild.Id, args, options);
        }

        /// <summary>
        ///     Clears a raised hand. If an invitation to speak is pending, Fluxer
        ///     accepts it instead. Use <see cref="StopSpeakingAsync"/> to decline.
        /// </summary>
        public Task ClearRequestToSpeakAsync(RequestOptions options = null)
        {
            var args = new API.Rest.ModifyVoiceStateParams
            {
                ChannelId = Id,
                RequestToSpeakTimestamp = new Optional<DateTimeOffset?>(null)
            };
            return Fluxer.ApiClient.ModifyMyVoiceState(Guild.Id, args, options);
        }

        /// <inheritdoc/>
        public Task BecomeSpeakerAsync(RequestOptions options = null)
        {
            var args = new API.Rest.ModifyVoiceStateParams
            {
                ChannelId = Id,
                Suppressed = false
            };
            return Fluxer.ApiClient.ModifyMyVoiceState(Guild.Id, args, options);
        }

        /// <inheritdoc/>
        public Task StopSpeakingAsync(RequestOptions options = null)
        {
            var args = new API.Rest.ModifyVoiceStateParams
            {
                ChannelId = Id,
                Suppressed = true
            };
            return Fluxer.ApiClient.ModifyMyVoiceState(Guild.Id, args, options);
        }

        /// <inheritdoc/>
        public Task MoveToSpeakerAsync(IGuildUser user, RequestOptions options = null)
        {
            ArgumentNullException.ThrowIfNull(user);
            if (user.GuildId != Guild.Id)
                throw new ArgumentException("The member must belong to the stage guild.", nameof(user));
            var args = new API.Rest.ModifyVoiceStateParams
            {
                ChannelId = Id,
                Suppressed = false
            };

            return Fluxer.ApiClient.ModifyUserVoiceState(Guild.Id, user.Id, args, options);
        }

        /// <inheritdoc/>
        public Task RemoveFromSpeakerAsync(IGuildUser user, RequestOptions options = null)
        {
            ArgumentNullException.ThrowIfNull(user);
            if (user.GuildId != Guild.Id)
                throw new ArgumentException("The member must belong to the stage guild.", nameof(user));
            var args = new API.Rest.ModifyVoiceStateParams
            {
                ChannelId = Id,
                Suppressed = true
            };

            return Fluxer.ApiClient.ModifyUserVoiceState(Guild.Id, user.Id, args, options);
        }

        /// <inheritdoc />
        /// <remarks>
        ///     Setting voice channel status is not supported in stage channels.
        /// </remarks>
        /// <exception cref="NotSupportedException">Setting voice channel status is not supported in stage channels.</exception>
        public override Task SetStatusAsync(string status, RequestOptions options = null)
            => throw new NotSupportedException("Setting voice channel status is not supported in stage channels.");
    }
}
