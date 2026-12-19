using FR = FluxerFramework.Rest;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

internal static class FluxerEntityResolver
{
    internal static async Task<T> Resolve<T>(object source, FluxerEntityConversionContext context,
        FluxerEntityTransport transport, bool preserveConcrete = true) where T : class
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(context);
        context.Token.ThrowIfCancellationRequested();
        var standard = source.GetType().Assembly == typeof(Discord.Rest.RestGuild).Assembly ||
            source.GetType().Assembly == typeof(Discord.WebSocket.SocketGuild).Assembly;
        if (!standard && context.CustomEntity is null)
            throw new NotSupportedException("Unknown derived Discord entity types require a dedicated application adapter.");
        var custom = standard ? null : context.CustomEntity!(source);
        var client = context.QueryClient(transport);
        var result = await ResolveCore<T>(source, context, client).ConfigureAwait(false);
        context.Token.ThrowIfCancellationRequested();
        if (result is not T target)
            throw new FluxerMappingException("The destination object has an incompatible concrete entity type.");
        if (standard && !SameStandardType(source, target))
            throw new FluxerMappingException("The destination object does not preserve the standard concrete entity type.");
        if (!standard && !ReferenceEquals(custom, target))
            throw new FluxerMappingException("The custom entity adapter did not return the resolved destination instance.");
        context.CheckOwner(target, client, TargetGuildId(target));
        return target;
    }

    private static async Task<object> ResolveCore<T>(object source, FluxerEntityConversionContext c, FluxerFramework.IDiscordClient client) where T : class
    {
        if (source is Discord.IDiscordInteraction interaction)
            return await FluxerInteractionEntityResolver.Resolve<T>(interaction, c, client).ConfigureAwait(false);
        if (source is Discord.IApplicationCommandInteractionData data)
        {
            var id = await c.Extra(FluxerEntityKind.ApplicationCommand, data.Id, c.SourceGuildId ?? 0).ConfigureAwait(false);
            return c.Known<T>(x => x is FluxerFramework.IApplicationCommandInteractionData value && value.Id == id && value.Name == data.Name)
                ?? throw Missing();
        }
        if (source is Discord.IGuild guild)
        {
            var id = FluxerEntityConversionContext.Require(await c.Ids.MapGuildAsync(guild.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.IGuild value && value.Id == id) as FluxerFramework.IGuild
                         ?? await client.GetGuildAsync(id, c.CacheMode, c.Options).ConfigureAwait(false);
            return target is not null && target.Id == id ? target : throw Missing();
        }
        if (source is Discord.IThreadUser threadUser)
        {
            if (threadUser.Thread is null || threadUser.Guild is null) throw Missing();
            if (await Channel(threadUser.Thread, c, client).ConfigureAwait(false) is not FluxerFramework.IThreadChannel channel) throw Missing();
            var userId = source is Discord.IEntity<ulong> entity ? entity.Id : threadUser.GuildUser?.Id ?? 0;
            var mappedUser = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(userId, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.IThreadUser value && ThreadUserId(value) == mappedUser && value.Thread?.Id == channel.Id) as FluxerFramework.IThreadUser
                         ?? await channel.GetUserAsync(mappedUser, c.CacheMode, c.Options).ConfigureAwait(false) as FluxerFramework.IThreadUser;
            if (target?.Thread?.Id != channel.Id || !ReferenceEquals(target.Thread, channel) ||
                target.Guild?.Id != channel.GuildId || !ReferenceEquals(target.Guild, channel.Guild) || ThreadUserId(target) != mappedUser) throw Missing();
            return target;
        }
        if (source is Discord.IGuildUser member)
        {
            var targetGuild = await Guild(member.GuildId, c, client).ConfigureAwait(false);
            var id = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(member.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.IGuildUser value && value.Id == id && value.GuildId == targetGuild.Id) as FluxerFramework.IGuildUser
                         ?? await targetGuild.GetUserAsync(id, c.CacheMode, c.Options).ConfigureAwait(false);
            if (target is null || target.Id != id || target.GuildId != targetGuild.Id || !ReferenceEquals(target.Guild, targetGuild)) throw Missing();
            if (source is Discord.IWebhookUser && target is not FluxerFramework.IWebhookUser) throw Missing();
            return target;
        }
        if (source is Discord.IGroupUser groupUser)
        {
            var sourceChannel = source is Discord.WebSocket.SocketGroupUser socketGroup ? socketGroup.Channel?.Id : c.SourceChannelId;
            if (sourceChannel is null) throw new FluxerMappingException("A source group channel scope is required.");
            var channelId = FluxerEntityConversionContext.Require(await c.Ids.MapChannelAsync(sourceChannel.Value, c.Token).ConfigureAwait(false));
            var userId = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(groupUser.Id, c.Token).ConfigureAwait(false));
            var channel = await client.GetChannelAsync(channelId, c.CacheMode, c.Options).ConfigureAwait(false);
            if (channel is not FluxerFramework.IGroupChannel group || group.Id != channelId) throw Missing();
            var target = c.Known<T>(x => x is FS.SocketGroupUser user && user.Id == userId && ReferenceEquals(user.Channel, group)) as FluxerFramework.IGroupUser
                         ?? await group.GetUserAsync(userId, c.CacheMode, c.Options).ConfigureAwait(false) as FluxerFramework.IGroupUser;
            c.CheckOwner(group, client);
            return target is not null && target.Id == userId && (target is not FS.SocketGroupUser socket || ReferenceEquals(socket.Channel, group)) ? target : throw Missing();
        }
        if (source is Discord.ISelfUser self)
        {
            var id = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(self.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.ISelfUser user && user.Id == id) as FluxerFramework.ISelfUser ?? client.CurrentUser;
            return target is not null && target.Id == id ? target : throw Missing();
        }
        if (source is Discord.IUser user)
        {
            var id = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(user.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.IUser value && value.Id == id && value is not FluxerFramework.IGuildUser && value is not FluxerFramework.IGroupUser) as FluxerFramework.IUser
                         ?? await client.GetUserAsync(id, c.CacheMode, c.Options).ConfigureAwait(false);
            return target is not null && target.Id == id ? target : throw Missing();
        }
        if (source is Discord.IChannel channelSource)
            return await Channel(channelSource, c, client).ConfigureAwait(false);
        if (source is Discord.IMessage message)
        {
            if (message.Channel is null) throw Missing();
            var targetChannel = await Channel(message.Channel, c, client).ConfigureAwait(false);
            if (targetChannel is not FluxerFramework.IMessageChannel messages) throw Missing();
            var id = FluxerEntityConversionContext.Require(await c.Ids.MapMessageAsync(message.Channel.Id, message.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.IMessage value && value.Id == id && value.Channel?.Id == messages.Id) as FluxerFramework.IMessage
                         ?? await messages.GetMessageAsync(id, c.CacheMode, c.Options).ConfigureAwait(false);
            if (target is null || target.Id != id || target.Channel?.Id != messages.Id || !ReferenceEquals(target.Channel, messages)) throw Missing();
            if ((message is Discord.IUserMessage && target is not FluxerFramework.IUserMessage) || (message is Discord.ISystemMessage && target is not FluxerFramework.ISystemMessage)) throw Missing();
            if (message.Author is not null)
            {
                var author = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(message.Author.Id, c.Token).ConfigureAwait(false));
                if (target.Author?.Id != author) throw Missing();
                c.CheckOwner(target.Author, client, TargetGuildId(targetChannel));
            }
            else if (target.Author is not null) throw Missing();
            return target;
        }
        if (source is Discord.IRole role)
        {
            if (role.Guild is null || c.Ids is not IFluxerRoleIdMapping roles) throw Missing();
            var guildTarget = await Guild(role.Guild.Id, c, client).ConfigureAwait(false);
            var id = FluxerEntityConversionContext.Require(await roles.MapRoleAsync(role.Guild.Id, role.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.IRole value && value.Id == id && value.Guild?.Id == guildTarget.Id) as FluxerFramework.IRole ?? guildTarget.GetRole(id);
            return target is not null && target.Id == id && ReferenceEquals(target.Guild, guildTarget) ? target : throw Missing();
        }
        if (source is Discord.ICustomSticker customSticker)
        {
            if (customSticker.Guild is null || c.Ids is not IFluxerGuildAssetIdMapping assets) throw Missing();
            var targetGuild = await Guild(customSticker.Guild.Id, c, client).ConfigureAwait(false);
            var id = FluxerEntityConversionContext.Require(await assets.MapStickerAsync(customSticker.Guild.Id, customSticker.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.ICustomSticker value && value.Id == id && value.Guild?.Id == targetGuild.Id) as FluxerFramework.ICustomSticker
                         ?? await targetGuild.GetStickerAsync(id, c.CacheMode, c.Options).ConfigureAwait(false);
            return target is not null && target.Id == id && ReferenceEquals(target.Guild, targetGuild) ? target : throw Missing();
        }
        if (source is Discord.IStickerItem sticker)
        {
            var id = await c.Extra(FluxerEntityKind.Sticker, sticker.Id).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IStickerItem value && value.Id == id) as FluxerFramework.IStickerItem;
            if (target is null && client is FS.BaseSocketClient socket) target = await socket.GetStickerAsync(id, c.CacheMode, c.Options).ConfigureAwait(false);
            if (target is null && client is FR.DiscordRestClient rest)
            {
                var model = await rest.ApiClient.GetStickerAsync(id, c.Options).ConfigureAwait(false);
                if (model is not null) target = model.GuildId.IsSpecified
                    ? FR.CustomSticker.Create(rest, model, model.GuildId.Value, model.User.GetValueOrDefault()?.Id)
                    : FR.Sticker.Create(rest, model);
            }
            return target is not null && target.Id == id ? target : throw Missing();
        }
        return await Extended<T>(source, c, client).ConfigureAwait(false);
    }

    internal static async Task<FluxerFramework.IGuild> Guild(ulong sourceId, FluxerEntityConversionContext c, FluxerFramework.IDiscordClient client)
    {
        var id = FluxerEntityConversionContext.Require(await c.Ids.MapGuildAsync(sourceId, c.Token).ConfigureAwait(false));
        var target = c.Known<FluxerFramework.IGuild>(g => g.Id == id && QueryShape(g, client))
                     ?? await client.GetGuildAsync(id, c.CacheMode, c.Options).ConfigureAwait(false);
        if (target is null || target.Id != id) throw Missing();
        c.CheckOwner(target, client, id);
        return target;
    }

    internal static async Task<FluxerFramework.IChannel> Channel(Discord.IChannel source, FluxerEntityConversionContext c,
        FluxerFramework.IDiscordClient client, FluxerFramework.IChannel? known = null)
    {
        var id = FluxerEntityConversionContext.Require(await c.Ids.MapChannelAsync(source.Id, c.Token).ConfigureAwait(false));
        var parent = source is Discord.IGuildChannel sourceGuild ? await Guild(sourceGuild.GuildId, c, client).ConfigureAwait(false) : null;
        var target = known is not null && known.Id == id ? known : c.Known<FluxerFramework.IChannel>(x => x.Id == id && QueryShape(x, client))
                     ?? (parent is null ? await client.GetChannelAsync(id, c.CacheMode, c.Options).ConfigureAwait(false)
                         : await parent.GetChannelAsync(id, c.CacheMode, c.Options).ConfigureAwait(false));
        if (target is null || target.Id != id || (long)source.ChannelType != (long)target.ChannelType) throw Missing();
        if (source is Discord.IGuildChannel guildChannel)
        {
            if (target is not FluxerFramework.IGuildChannel targetGuild || targetGuild.GuildId != parent!.Id || !ReferenceEquals(targetGuild.Guild, parent)) throw Missing();
        }
        else if (target is FluxerFramework.IGuildChannel) throw Missing();
        if ((source is Discord.IMessageChannel && target is not FluxerFramework.IMessageChannel) ||
            (source is Discord.IPrivateChannel && target is not FluxerFramework.IPrivateChannel)) throw Missing();
        c.CheckOwner(target, client, TargetGuildId(target));
        return target;
    }

    private static async Task<object> Extended<T>(object source, FluxerEntityConversionContext c, FluxerFramework.IDiscordClient client) where T : class
    {
        if (source is Discord.IApplication application)
        {
            var id = await c.Extra(FluxerEntityKind.Application, application.Id).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IApplication value && value.Id == id) as FluxerFramework.IApplication
                         ?? await client.GetApplicationInfoAsync(c.Options).ConfigureAwait(false);
            return target is not null && target.Id == id ? target : throw Missing();
        }
        if (source is Discord.IAutoModRule rule)
        {
            var guild = await Guild(rule.GuildId, c, client).ConfigureAwait(false);
            var id = await c.Extra(FluxerEntityKind.AutoModRule, rule.Id, rule.GuildId).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IAutoModRule value && value.Id == id && value.GuildId == guild.Id) as FluxerFramework.IAutoModRule
                         ?? await guild.GetAutoModRuleAsync(id, c.Options).ConfigureAwait(false);
            return target is not null && target.Id == id && target.GuildId == guild.Id ? target : throw Missing();
        }
        if (source is Discord.IGuildScheduledEvent scheduled)
        {
            var guild = await Guild(scheduled.GuildId, c, client).ConfigureAwait(false);
            var id = await c.Extra(FluxerEntityKind.ScheduledEvent, scheduled.Id, scheduled.GuildId).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IGuildScheduledEvent value && value.Id == id && value.GuildId == guild.Id) as FluxerFramework.IGuildScheduledEvent
                         ?? await guild.GetEventAsync(id, c.Options).ConfigureAwait(false);
            if (target is null || target.Id != id || target.GuildId != guild.Id || target.Guild?.Id != guild.Id) throw Missing();
            if (scheduled.ChannelId.HasValue)
            {
                var channel = FluxerEntityConversionContext.Require(await c.Ids.MapChannelAsync(scheduled.ChannelId.Value, c.Token).ConfigureAwait(false));
                if (target.ChannelId != channel) throw Missing();
            }
            else if (target.ChannelId.HasValue) throw Missing();
            return target;
        }
        if (source is Discord.IBan ban)
        {
            var guild = await Guild(RequireScope(c.SourceGuildId), c, client).ConfigureAwait(false);
            var user = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(ban.User.Id, c.Token).ConfigureAwait(false));
            // A ban does not carry its guild ID. Resolve through that guild instead of
            // trusting a user-ID-only registered object from another guild's ban list.
            var target = await guild.GetBanAsync(user, c.Options).ConfigureAwait(false);
            return target is not null && target.User?.Id == user ? target : throw Missing();
        }
        if (source is Discord.IGuildOnboarding sourceOnboarding)
        {
            var guild = await Guild(sourceOnboarding.GuildId, c, client).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IGuildOnboarding value && value.GuildId == guild.Id) as FluxerFramework.IGuildOnboarding
                         ?? await guild.GetOnboardingAsync(c.Options).ConfigureAwait(false);
            return target is not null && target.GuildId == guild.Id && target.Guild?.Id == guild.Id ? target : throw Missing();
        }
        if (source is Discord.IGuildOnboardingPrompt prompt)
        {
            var scope = RequireScope(c.SourceGuildId);
            var guild = await Guild(scope, c, client).ConfigureAwait(false);
            var id = await c.Extra(FluxerEntityKind.OnboardingPrompt, prompt.Id, scope).ConfigureAwait(false);
            var onboarding = c.Known<FluxerFramework.IGuildOnboarding>(x => x.GuildId == guild.Id && QueryShape(x, client))
                             ?? await guild.GetOnboardingAsync(c.Options).ConfigureAwait(false);
            var target = onboarding?.Prompts?.SingleOrDefault(x => x.Id == id);
            return target is not null && target.Id == id ? target : throw Missing();
        }
        if (source is Discord.IGuildOnboardingPromptOption option)
        {
            var scope = RequireScope(c.SourceGuildId);
            var guild = await Guild(scope, c, client).ConfigureAwait(false);
            var id = await c.Extra(FluxerEntityKind.OnboardingOption, option.Id, scope).ConfigureAwait(false);
            var onboarding = c.Known<FluxerFramework.IGuildOnboarding>(x => x.GuildId == guild.Id && QueryShape(x, client))
                             ?? await guild.GetOnboardingAsync(c.Options).ConfigureAwait(false);
            var target = onboarding?.Prompts?.SelectMany(x => x.Options).SingleOrDefault(x => x.Id == id);
            return target is not null && target.Id == id ? target : throw Missing();
        }
        if (source is Discord.IIntegration integration)
        {
            var guild = await Guild(integration.GuildId, c, client).ConfigureAwait(false);
            var id = await c.Extra(FluxerEntityKind.Integration, integration.Id, integration.GuildId).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IIntegration value && value.Id == id && value.GuildId == guild.Id) as FluxerFramework.IIntegration
                         ?? (await guild.GetIntegrationsAsync(c.Options).ConfigureAwait(false)).SingleOrDefault(x => x.Id == id);
            return target is not null && target.Id == id && target.GuildId == guild.Id && target.Guild?.Id == guild.Id ? target : throw Missing();
        }
        if (source is Discord.IInvite invite)
        {
            var code = await c.Text(FluxerEntityKind.Invite, invite.Code, invite.GuildId ?? 0).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IInvite value && value.Code == code) as FluxerFramework.IInvite
                         ?? await client.GetInviteAsync(code, c.Options).ConfigureAwait(false);
            if (target is null || target.Code != code || target.ChannelId != FluxerEntityConversionContext.Require(await c.Ids.MapChannelAsync(invite.ChannelId, c.Token).ConfigureAwait(false))) throw Missing();
            var guild = invite.GuildId.HasValue ? FluxerEntityConversionContext.Require(await c.Ids.MapGuildAsync(invite.GuildId.Value, c.Token).ConfigureAwait(false)) : (ulong?)null;
            if (target.GuildId != guild || (long)target.ChannelType != (long)invite.ChannelType || (invite is Discord.IInviteMetadata && target is not FluxerFramework.IInviteMetadata)) throw Missing();
            return target;
        }
        if (source is Discord.IWebhook webhook)
        {
            var id = await c.Extra(FluxerEntityKind.Webhook, webhook.Id, webhook.GuildId ?? 0).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IWebhook value && value.Id == id) as FluxerFramework.IWebhook
                         ?? await client.GetWebhookAsync(id, c.Options).ConfigureAwait(false);
            if (target is null || target.Id != id || (long)target.Type != (long)webhook.Type) throw Missing();
            await CheckNullableScope(webhook.GuildId, target.GuildId, c.Ids.MapGuildAsync, c).ConfigureAwait(false);
            await CheckNullableScope(webhook.ChannelId, target.ChannelId, c.Ids.MapChannelAsync, c).ConfigureAwait(false);
            return target;
        }
        if (source is Discord.IApplicationCommand command)
        {
            var scope = source switch { Discord.Rest.RestGuildCommand guildCommand => guildCommand.GuildId,
                Discord.WebSocket.SocketApplicationCommand socketCommand => socketCommand.Guild?.Id ?? c.SourceGuildId ?? 0, _ => c.SourceGuildId ?? 0 };
            var id = await c.Extra(FluxerEntityKind.ApplicationCommand, command.Id, scope).ConfigureAwait(false);
            var app = await c.Extra(FluxerEntityKind.Application, command.ApplicationId).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IApplicationCommand value && value.Id == id) as FluxerFramework.IApplicationCommand;
            if (target is null) target = scope == 0
                ? await client.GetGlobalApplicationCommandAsync(id, c.Options).ConfigureAwait(false)
                : await (await Guild(scope, c, client).ConfigureAwait(false)).GetApplicationCommandAsync(id, c.CacheMode, options: c.Options).ConfigureAwait(false);
            return target is not null && target.Id == id && target.ApplicationId == app && (long)target.Type == (long)command.Type ? target : throw Missing();
        }
        return await Registered<T>(source, c, client).ConfigureAwait(false);
    }

    private static async Task<object> Registered<T>(object source, FluxerEntityConversionContext c, FluxerFramework.IDiscordClient client) where T : class
    {
        if (source is Discord.IEntitlement entitlement)
        {
            var id = await c.Extra(FluxerEntityKind.Entitlement, entitlement.Id).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IEntitlement value && value.Id == id) as FluxerFramework.IEntitlement;
            if (target is null || target.ApplicationId != await c.Extra(FluxerEntityKind.Application, entitlement.ApplicationId).ConfigureAwait(false) ||
                target.SkuId != await c.Extra(FluxerEntityKind.Sku, entitlement.SkuId).ConfigureAwait(false)) throw Missing();
            await CheckNullableScope(entitlement.GuildId, target.GuildId, c.Ids.MapGuildAsync, c).ConfigureAwait(false);
            await CheckNullableScope(entitlement.UserId, target.UserId, c.Ids.MapUserAsync, c).ConfigureAwait(false);
            return target;
        }
        if (source is Discord.ISubscription subscription)
        {
            var id = await c.Extra(FluxerEntityKind.Subscription, subscription.Id).ConfigureAwait(false);
            var user = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(subscription.UserId, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.ISubscription value && value.Id == id) as FluxerFramework.ISubscription;
            if (target is null && c.SourceSkuId.HasValue)
                target = await client.GetSKUSubscriptionAsync(await c.Extra(FluxerEntityKind.Sku, c.SourceSkuId.Value).ConfigureAwait(false), id, c.Options).ConfigureAwait(false);
            return target is not null && target.UserId == user ? target : throw Missing();
        }
        if (source is Discord.ITeam team)
        {
            var id = await c.Extra(FluxerEntityKind.Team, team.Id).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.ITeam value && value.Id == id) as FluxerFramework.ITeam
                         ?? (await client.GetApplicationInfoAsync(c.Options).ConfigureAwait(false))?.Team;
            if (target?.Id != id || target.OwnerUserId != FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(team.OwnerUserId, c.Token).ConfigureAwait(false))) throw Missing();
            return target;
        }
        if (source is Discord.ITeamMember member)
        {
            var teamId = await c.Extra(FluxerEntityKind.Team, member.TeamId).ConfigureAwait(false);
            var user = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(member.User.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.ITeamMember value && value.TeamId == teamId && value.User?.Id == user) as FluxerFramework.ITeamMember
                         ?? (await client.GetApplicationInfoAsync(c.Options).ConfigureAwait(false))?.Team?.TeamMembers?.SingleOrDefault(x => x.TeamId == teamId && x.User?.Id == user);
            return target is not null ? target : throw Missing();
        }
        if (source is Discord.IConnection connection)
        {
            var id = await c.Text(FluxerEntityKind.Connection, connection.Id).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IConnection value && value.Id == id && value.Type == connection.Type) as FluxerFramework.IConnection
                         ?? (await client.GetConnectionsAsync(c.Options).ConfigureAwait(false)).SingleOrDefault(x => x.Id == id && x.Type == connection.Type);
            return target is not null ? target : throw Missing();
        }
        if (source is Discord.IIntegrationApplication integrationApplication)
        {
            var id = await c.Extra(FluxerEntityKind.Application, integrationApplication.Id).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IIntegrationApplication value && value.Id == id) as FluxerFramework.IIntegrationApplication;
            if (target is null && c.SourceGuildId.HasValue)
            {
                var guild = await Guild(c.SourceGuildId.Value, c, client).ConfigureAwait(false);
                target = (await guild.GetIntegrationsAsync(c.Options).ConfigureAwait(false)).Select(x => x.Application).SingleOrDefault(x => x?.Id == id);
            }
            if (target is null || target.Id != id) throw Missing();
            if (integrationApplication.Bot is not null)
            {
                var user = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(integrationApplication.Bot.Id, c.Token).ConfigureAwait(false));
                if (target.Bot?.Id != user) throw Missing();
                c.CheckOwner(target.Bot, client);
            }
            else if (target.Bot is not null) throw Missing();
            return target;
        }
        if (source is Discord.IUserGuild userGuild)
        {
            var id = FluxerEntityConversionContext.Require(await c.Ids.MapGuildAsync(userGuild.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FluxerFramework.IUserGuild value && value.Id == id) as FluxerFramework.IUserGuild;
            return target is not null ? target : throw Missing();
        }
        if (source is Discord.IVoiceRegion region)
        {
            var id = await c.Text(FluxerEntityKind.VoiceRegion, region.Id).ConfigureAwait(false);
            var target = c.Known<T>(x => x is FluxerFramework.IVoiceRegion value && value.Id == id) as FluxerFramework.IVoiceRegion
                         ?? await client.GetVoiceRegionAsync(id, c.Options).ConfigureAwait(false);
            return target is not null && target.Id == id ? target : throw Missing();
        }
        if (source is Discord.Rest.RestVoiceState voice)
        {
            var guild = await Guild(voice.Guild.Id, c, client).ConfigureAwait(false);
            var user = FluxerEntityConversionContext.Require(await c.Ids.MapUserAsync(voice.Id, c.Token).ConfigureAwait(false));
            var target = c.Known<T>(x => x is FR.RestVoiceState value && value.Id == user && ReferenceEquals(value.Guild, guild)) as FR.RestVoiceState
                ?? await guild.GetUserVoiceStateAsync(user, c.Options).ConfigureAwait(false) as FR.RestVoiceState;
            if (target is null || target.Id != user || !ReferenceEquals(target.Guild, guild)) throw Missing();
            await CheckNullableScope(voice.VoiceChannelId, target.VoiceChannelId, c.Ids.MapChannelAsync, c).ConfigureAwait(false);
            return target;
        }
        throw new NotSupportedException("This resource requires its dedicated value converter or a registered destination entity with explicit identities.");
    }

    internal static ulong? TargetGuildId(object value) => value switch
    {
        FluxerFramework.IGuild guild => guild.Id, FluxerFramework.IGuildChannel channel => channel.GuildId,
        FluxerFramework.IGuildUser member => member.GuildId, FluxerFramework.IRole role => role.Guild?.Id,
        FluxerFramework.IAutoModRule rule => rule.GuildId, FluxerFramework.IGuildScheduledEvent item => item.GuildId,
        FluxerFramework.IGuildOnboarding onboarding => onboarding.GuildId, FluxerFramework.IIntegration integration => integration.GuildId,
        FluxerFramework.IThreadUser thread => thread.Guild?.Id, FluxerFramework.IWebhook webhook => webhook.GuildId,
        FluxerFramework.IInvite invite => invite.GuildId,
        FluxerFramework.IDiscordInteraction interaction => interaction.GuildId, FluxerFramework.IEntitlement entitlement => entitlement.GuildId,
        _ => null
    };
    private static ulong ThreadUserId(FluxerFramework.IThreadUser user)
        => user is FluxerFramework.IEntity<ulong> entity ? entity.Id : user.GuildUser?.Id ?? 0;
    private static bool SameStandardType(object source, object target) => source switch
    {
        Discord.Rest.RestCommandBaseData<Discord.Rest.RestSlashCommandDataOption> when source.GetType() == typeof(Discord.Rest.RestCommandBaseData<Discord.Rest.RestSlashCommandDataOption>)
            => target.GetType() == typeof(FR.RestCommandBaseData<FR.RestSlashCommandDataOption>),
        Discord.Rest.RestCommandBaseData<Discord.IApplicationCommandInteractionDataOption> when source.GetType() == typeof(Discord.Rest.RestCommandBaseData<Discord.IApplicationCommandInteractionDataOption>)
            => target.GetType() == typeof(FR.RestCommandBaseData<FluxerFramework.IApplicationCommandInteractionDataOption>),
        Discord.WebSocket.SocketCommandBaseData<Discord.WebSocket.SocketSlashCommandDataOption> when source.GetType() == typeof(Discord.WebSocket.SocketCommandBaseData<Discord.WebSocket.SocketSlashCommandDataOption>)
            => target.GetType() == typeof(FS.SocketCommandBaseData<FS.SocketSlashCommandDataOption>),
        Discord.WebSocket.SocketCommandBaseData<Discord.IApplicationCommandInteractionDataOption> when source.GetType() == typeof(Discord.WebSocket.SocketCommandBaseData<Discord.IApplicationCommandInteractionDataOption>)
            => target.GetType() == typeof(FS.SocketCommandBaseData<FluxerFramework.IApplicationCommandInteractionDataOption>),
        _ => !source.GetType().IsGenericType && source.GetType().FullName?.Replace("Discord.", "FluxerFramework.", StringComparison.Ordinal) == target.GetType().FullName
    };
    private static bool QueryShape(object value, FluxerFramework.IDiscordClient client)
        => client is FR.DiscordRestClient ? value is not FS.SocketEntity<ulong> : client is FS.BaseSocketClient ? value is not FR.RestEntity<ulong> : true;
    internal static ulong RequireScope(ulong? id) => FluxerEntityConversionContext.Require(id);
    private static async Task CheckNullableScope(ulong? source, ulong? target,
        Func<ulong, CancellationToken, ValueTask<ulong?>> map, FluxerEntityConversionContext c)
    {
        var expected = source.HasValue ? FluxerEntityConversionContext.Require(await map(source.Value, c.Token).ConfigureAwait(false)) : (ulong?)null;
        if (expected != target) throw Missing();
    }
    internal static FluxerMappingException Missing() => new("The destination entity is absent, has a different identity, or belongs to another scope.");
}
