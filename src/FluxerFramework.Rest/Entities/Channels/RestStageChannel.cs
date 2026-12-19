using FluxerFramework.API;
using FluxerFramework.API.Rest;
using System;
using System.Threading.Tasks;
using Model = FluxerFramework.API.Channel;

namespace FluxerFramework.Rest
{
    /// <summary>
    ///     Represents a REST-based stage channel in a guild.
    /// </summary>
    public class RestStageChannel : RestVoiceChannel, IStageChannel
    {
        /// <inheritdoc/>
        /// <remarks>
        ///     This field is always true for stage channels.
        /// </remarks>
        ///
        [Obsolete("This property is no longer used because Discord enabled text-in-voice and text-in-stage for all channels.")]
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
        internal RestStageChannel(BaseDiscordClient discord, IGuild guild, ulong id, ulong guildId)
            : base(discord, guild, id, guildId) { }

        internal new static RestStageChannel Create(BaseDiscordClient discord, IGuild guild, Model model)
        {
            var entity = new RestStageChannel(discord, guild, model.Id, guild?.Id ?? model.GuildId.Value);
            entity.Update(model);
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
        public async Task ModifyInstanceAsync(Action<StageInstanceProperties> func, RequestOptions options = null)
        {
            var model = await ChannelHelper.ModifyAsync(this, Fluxer, func, options);

            Update(model, true);
        }

        /// <inheritdoc/>
        public async Task StartStageAsync(string topic, StagePrivacyLevel privacyLevel = StagePrivacyLevel.GuildOnly, RequestOptions options = null)
        {
            var args = new CreateStageInstanceParams
            {
                ChannelId = Id,
                PrivacyLevel = privacyLevel,
                Topic = topic
            };

            var model = await Fluxer.ApiClient.CreateStageInstanceAsync(args, options);

            Update(model, true);
        }

        /// <inheritdoc/>
        public async Task StopStageAsync(RequestOptions options = null)
        {
            await Fluxer.ApiClient.DeleteStageInstanceAsync(Id, options);

            Update(null);
        }

        /// <inheritdoc/>
        public override async Task UpdateAsync(RequestOptions options = null)
        {
            await base.UpdateAsync(options);

            await RefreshInstanceAsync(options).ConfigureAwait(false);
        }

        /// <summary>Fetches the current stage instance without reloading the channel itself.</summary>
        public async Task RefreshInstanceAsync(RequestOptions options = null)
        {
            var model = await Fluxer.ApiClient.GetStageInstanceAsync(Id, options).ConfigureAwait(false);
            Update(model, model != null);
        }

        /// <inheritdoc/>
        public Task RequestToSpeakAsync(RequestOptions options = null)
        {
            var args = new ModifyVoiceStateParams
            {
                ChannelId = Id,
                RequestToSpeakTimestamp = DateTimeOffset.UtcNow
            };
            return Fluxer.ApiClient.ModifyMyVoiceState(GuildId, args, options);
        }

        /// <summary>
        ///     Clears a raised hand. If an invitation to speak is pending, Fluxer
        ///     accepts it instead. Use <see cref="StopSpeakingAsync"/> to decline.
        /// </summary>
        public Task ClearRequestToSpeakAsync(RequestOptions options = null)
        {
            var args = new ModifyVoiceStateParams
            {
                ChannelId = Id,
                RequestToSpeakTimestamp = new Optional<DateTimeOffset?>(null)
            };
            return Fluxer.ApiClient.ModifyMyVoiceState(GuildId, args, options);
        }

        /// <inheritdoc/>
        public Task BecomeSpeakerAsync(RequestOptions options = null)
        {
            var args = new ModifyVoiceStateParams
            {
                ChannelId = Id,
                Suppressed = false
            };
            return Fluxer.ApiClient.ModifyMyVoiceState(GuildId, args, options);
        }

        /// <inheritdoc/>
        public Task StopSpeakingAsync(RequestOptions options = null)
        {
            var args = new ModifyVoiceStateParams
            {
                ChannelId = Id,
                Suppressed = true
            };
            return Fluxer.ApiClient.ModifyMyVoiceState(GuildId, args, options);
        }

        /// <inheritdoc/>
        public Task MoveToSpeakerAsync(IGuildUser user, RequestOptions options = null)
        {
            ArgumentNullException.ThrowIfNull(user);
            if (user.GuildId != GuildId)
                throw new ArgumentException("The member must belong to the stage guild.", nameof(user));
            var args = new ModifyVoiceStateParams
            {
                ChannelId = Id,
                Suppressed = false
            };

            return Fluxer.ApiClient.ModifyUserVoiceState(GuildId, user.Id, args, options);
        }

        /// <inheritdoc/>
        public Task RemoveFromSpeakerAsync(IGuildUser user, RequestOptions options = null)
        {
            ArgumentNullException.ThrowIfNull(user);
            if (user.GuildId != GuildId)
                throw new ArgumentException("The member must belong to the stage guild.", nameof(user));
            var args = new ModifyVoiceStateParams
            {
                ChannelId = Id,
                Suppressed = true
            };

            return Fluxer.ApiClient.ModifyUserVoiceState(GuildId, user.Id, args, options);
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
