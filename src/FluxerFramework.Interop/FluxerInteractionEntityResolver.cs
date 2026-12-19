namespace FluxerFramework.Interop;

internal static class FluxerInteractionEntityResolver
{
    internal static async Task<FluxerFramework.IDiscordInteraction> Resolve<T>(Discord.IDiscordInteraction source,
        FluxerEntityConversionContext context, FluxerFramework.IDiscordClient client) where T : class
    {
        var id = await context.Extra(FluxerEntityKind.Interaction, source.Id, source.GuildId ?? 0).ConfigureAwait(false);
        var application = await context.Extra(FluxerEntityKind.Application, source.ApplicationId).ConfigureAwait(false);
        var target = context.Known<T>(candidate => candidate is FluxerFramework.IDiscordInteraction interaction && interaction.Id == id)
                     as FluxerFramework.IDiscordInteraction
                     ?? throw new FluxerMappingException("An already received destination interaction must be registered explicitly; incoming response sessions cannot be manufactured from Discord state.");
        if (target.Id != id || target.ApplicationId != application || (long)target.Type != (long)source.Type ||
            target.Version != source.Version || target.IsDMInteraction != source.IsDMInteraction)
            throw FluxerEntityResolver.Missing();
        var guild = source.GuildId.HasValue
            ? FluxerEntityConversionContext.Require(await context.Ids.MapGuildAsync(source.GuildId.Value, context.Token).ConfigureAwait(false)) : (ulong?)null;
        var channel = source.ChannelId.HasValue
            ? FluxerEntityConversionContext.Require(await context.Ids.MapChannelAsync(source.ChannelId.Value, context.Token).ConfigureAwait(false)) : (ulong?)null;
        if (target.GuildId != guild || target.ChannelId != channel) throw FluxerEntityResolver.Missing();
        FluxerFramework.IMessageChannel? targetChannel = target switch
        {
            FluxerFramework.Rest.RestInteraction rest => rest.Channel,
            FluxerFramework.WebSocket.SocketInteraction socket => socket.Channel,
            _ => null
        };
        if (targetChannel is not null)
        {
            if (targetChannel.Id != channel || (targetChannel is FluxerFramework.IGuildChannel scoped && scoped.GuildId != guild))
                throw FluxerEntityResolver.Missing();
            context.CheckOwner(targetChannel, client, guild);
        }
        if (target is FluxerFramework.Rest.RestInteraction restTarget && restTarget.Guild is not null)
        {
            if (restTarget.Guild.Id != guild) throw FluxerEntityResolver.Missing();
            context.CheckOwner(restTarget.Guild, client, guild);
        }
        if (source.User is null)
        {
            if (target.User is not null) throw FluxerEntityResolver.Missing();
        }
        else
        {
            var user = FluxerEntityConversionContext.Require(await context.Ids.MapUserAsync(source.User.Id, context.Token).ConfigureAwait(false));
            if (target.User?.Id != user || (source.User is Discord.IGuildUser &&
                (target.User is not FluxerFramework.IGuildUser member || member.GuildId != guild))) throw FluxerEntityResolver.Missing();
            context.CheckOwner(target.User, client, guild);
        }
        if (source.Data is Discord.IApplicationCommandInteractionData sourceCommand)
        {
            var command = await context.Extra(FluxerEntityKind.ApplicationCommand, sourceCommand.Id, source.GuildId ?? 0).ConfigureAwait(false);
            if (target.Data is not FluxerFramework.IApplicationCommandInteractionData targetCommand || targetCommand.Id != command)
                throw FluxerEntityResolver.Missing();
        }
        else if (source.Data is Discord.IComponentInteractionData sourceComponent)
        {
            if (target.Data is not FluxerFramework.IComponentInteractionData component || component.CustomId != sourceComponent.CustomId ||
                (long)component.Type != (long)sourceComponent.Type) throw FluxerEntityResolver.Missing();
        }
        else if (source.Data is Discord.IModalInteractionData sourceModal)
        {
            if (target.Data is not FluxerFramework.IModalInteractionData modal || modal.CustomId != sourceModal.CustomId)
                throw FluxerEntityResolver.Missing();
        }
        else if (source.Data is Discord.IAutocompleteInteractionData sourceAutocomplete)
        {
            var command = await context.Extra(FluxerEntityKind.ApplicationCommand, sourceAutocomplete.CommandId, source.GuildId ?? 0).ConfigureAwait(false);
            if (target.Data is not FluxerFramework.IAutocompleteInteractionData autocomplete || autocomplete.CommandId != command ||
                (long)autocomplete.Type != (long)sourceAutocomplete.Type) throw FluxerEntityResolver.Missing();
        }
        else if (source.Data is null ? target.Data is not null : target.Data is null)
            throw FluxerEntityResolver.Missing();
        if (source.Data is Discord.IUserCommandInteractionData sourceUserData)
        {
            if (target.Data is not FluxerFramework.IUserCommandInteractionData targetUserData) throw FluxerEntityResolver.Missing();
            if (sourceUserData.User is null ? targetUserData.User is not null : targetUserData.User?.Id !=
                FluxerEntityConversionContext.Require(await context.Ids.MapUserAsync(sourceUserData.User.Id, context.Token).ConfigureAwait(false)))
                throw FluxerEntityResolver.Missing();
            context.CheckOwner(targetUserData.User, client, guild);
        }
        if (source.Data is Discord.IMessageCommandInteractionData sourceMessageData)
        {
            if (target.Data is not FluxerFramework.IMessageCommandInteractionData targetMessageData ||
                sourceMessageData.Message?.Channel is null || targetMessageData.Message?.Channel is null) throw FluxerEntityResolver.Missing();
            var message = FluxerEntityConversionContext.Require(await context.Ids.MapMessageAsync(sourceMessageData.Message.Channel.Id,
                sourceMessageData.Message.Id, context.Token).ConfigureAwait(false));
            var messageChannel = FluxerEntityConversionContext.Require(await context.Ids.MapChannelAsync(sourceMessageData.Message.Channel.Id, context.Token).ConfigureAwait(false));
            if (targetMessageData.Message.Id != message || targetMessageData.Message.Channel.Id != messageChannel)
                throw FluxerEntityResolver.Missing();
            context.CheckOwner(targetMessageData.Message, client, guild);
            context.CheckOwner(targetMessageData.Message.Channel, client, guild);
        }
        context.CheckOwner(target, client, guild);
        return target;
    }
}
