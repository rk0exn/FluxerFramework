namespace FluxerFramework.Interop;

public static partial class FluxerInteractionContextConversionExtensions
{
    public static async Task<FluxerFramework.IInteractionContext> ToFluxer(this Discord.IInteractionContext source, FluxerInteractionContextMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(mapping);
        if (source.GetType() == typeof(Discord.Interactions.InteractionContext))
            return await ((Discord.Interactions.InteractionContext)source).ToFluxer(mapping).ConfigureAwait(false);
        if (source.GetType() == typeof(Discord.Rest.RestInteractionContext))
            return await ((Discord.Rest.RestInteractionContext)source).ToFluxer(mapping).ConfigureAwait(false);
        if (source.GetType() == typeof(Discord.Interactions.ShardedInteractionContext))
            return await ((Discord.Interactions.ShardedInteractionContext)source).ToFluxer(mapping).ConfigureAwait(false);
        if (source.GetType() == typeof(Discord.Interactions.SocketInteractionContext))
            return await ((Discord.Interactions.SocketInteractionContext)source).ToFluxer(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.ShardedInteractionContext<Discord.WebSocket.SocketAutocompleteInteraction> itemShardedInteractionContext0)
            return await itemShardedInteractionContext0.ToFluxer<Discord.WebSocket.SocketAutocompleteInteraction, FluxerFramework.WebSocket.SocketAutocompleteInteraction>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.ShardedInteractionContext<Discord.WebSocket.SocketCommandBase> itemShardedInteractionContext1)
            return await itemShardedInteractionContext1.ToFluxer<Discord.WebSocket.SocketCommandBase, FluxerFramework.WebSocket.SocketCommandBase>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.ShardedInteractionContext<Discord.WebSocket.SocketInteraction> itemShardedInteractionContext2)
            return await itemShardedInteractionContext2.ToFluxer<Discord.WebSocket.SocketInteraction, FluxerFramework.WebSocket.SocketInteraction>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.ShardedInteractionContext<Discord.WebSocket.SocketMessageCommand> itemShardedInteractionContext3)
            return await itemShardedInteractionContext3.ToFluxer<Discord.WebSocket.SocketMessageCommand, FluxerFramework.WebSocket.SocketMessageCommand>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.ShardedInteractionContext<Discord.WebSocket.SocketMessageComponent> itemShardedInteractionContext4)
            return await itemShardedInteractionContext4.ToFluxer<Discord.WebSocket.SocketMessageComponent, FluxerFramework.WebSocket.SocketMessageComponent>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.ShardedInteractionContext<Discord.WebSocket.SocketModal> itemShardedInteractionContext5)
            return await itemShardedInteractionContext5.ToFluxer<Discord.WebSocket.SocketModal, FluxerFramework.WebSocket.SocketModal>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.ShardedInteractionContext<Discord.WebSocket.SocketSlashCommand> itemShardedInteractionContext6)
            return await itemShardedInteractionContext6.ToFluxer<Discord.WebSocket.SocketSlashCommand, FluxerFramework.WebSocket.SocketSlashCommand>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.ShardedInteractionContext<Discord.WebSocket.SocketUserCommand> itemShardedInteractionContext7)
            return await itemShardedInteractionContext7.ToFluxer<Discord.WebSocket.SocketUserCommand, FluxerFramework.WebSocket.SocketUserCommand>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.SocketInteractionContext<Discord.WebSocket.SocketAutocompleteInteraction> itemSocketInteractionContext0)
            return await itemSocketInteractionContext0.ToFluxer<Discord.WebSocket.SocketAutocompleteInteraction, FluxerFramework.WebSocket.SocketAutocompleteInteraction>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.SocketInteractionContext<Discord.WebSocket.SocketCommandBase> itemSocketInteractionContext1)
            return await itemSocketInteractionContext1.ToFluxer<Discord.WebSocket.SocketCommandBase, FluxerFramework.WebSocket.SocketCommandBase>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.SocketInteractionContext<Discord.WebSocket.SocketInteraction> itemSocketInteractionContext2)
            return await itemSocketInteractionContext2.ToFluxer<Discord.WebSocket.SocketInteraction, FluxerFramework.WebSocket.SocketInteraction>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.SocketInteractionContext<Discord.WebSocket.SocketMessageCommand> itemSocketInteractionContext3)
            return await itemSocketInteractionContext3.ToFluxer<Discord.WebSocket.SocketMessageCommand, FluxerFramework.WebSocket.SocketMessageCommand>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.SocketInteractionContext<Discord.WebSocket.SocketMessageComponent> itemSocketInteractionContext4)
            return await itemSocketInteractionContext4.ToFluxer<Discord.WebSocket.SocketMessageComponent, FluxerFramework.WebSocket.SocketMessageComponent>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.SocketInteractionContext<Discord.WebSocket.SocketModal> itemSocketInteractionContext5)
            return await itemSocketInteractionContext5.ToFluxer<Discord.WebSocket.SocketModal, FluxerFramework.WebSocket.SocketModal>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.SocketInteractionContext<Discord.WebSocket.SocketSlashCommand> itemSocketInteractionContext6)
            return await itemSocketInteractionContext6.ToFluxer<Discord.WebSocket.SocketSlashCommand, FluxerFramework.WebSocket.SocketSlashCommand>(mapping).ConfigureAwait(false);
        if (source is Discord.Interactions.SocketInteractionContext<Discord.WebSocket.SocketUserCommand> itemSocketInteractionContext7)
            return await itemSocketInteractionContext7.ToFluxer<Discord.WebSocket.SocketUserCommand, FluxerFramework.WebSocket.SocketUserCommand>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestAutocompleteInteraction> itemRestInteractionContext0)
            return await itemRestInteractionContext0.ToFluxer<Discord.Rest.RestAutocompleteInteraction, FluxerFramework.Rest.RestAutocompleteInteraction>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestCommandBase> itemRestInteractionContext1)
            return await itemRestInteractionContext1.ToFluxer<Discord.Rest.RestCommandBase, FluxerFramework.Rest.RestCommandBase>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestInteraction> itemRestInteractionContext2)
            return await itemRestInteractionContext2.ToFluxer<Discord.Rest.RestInteraction, FluxerFramework.Rest.RestInteraction>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestMessageCommand> itemRestInteractionContext3)
            return await itemRestInteractionContext3.ToFluxer<Discord.Rest.RestMessageCommand, FluxerFramework.Rest.RestMessageCommand>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestMessageComponent> itemRestInteractionContext4)
            return await itemRestInteractionContext4.ToFluxer<Discord.Rest.RestMessageComponent, FluxerFramework.Rest.RestMessageComponent>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestModal> itemRestInteractionContext5)
            return await itemRestInteractionContext5.ToFluxer<Discord.Rest.RestModal, FluxerFramework.Rest.RestModal>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestPingInteraction> itemRestInteractionContext6)
            return await itemRestInteractionContext6.ToFluxer<Discord.Rest.RestPingInteraction, FluxerFramework.Rest.RestPingInteraction>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestSlashCommand> itemRestInteractionContext7)
            return await itemRestInteractionContext7.ToFluxer<Discord.Rest.RestSlashCommand, FluxerFramework.Rest.RestSlashCommand>(mapping).ConfigureAwait(false);
        if (source is Discord.Rest.RestInteractionContext<Discord.Rest.RestUserCommand> itemRestInteractionContext8)
            return await itemRestInteractionContext8.ToFluxer<Discord.Rest.RestUserCommand, FluxerFramework.Rest.RestUserCommand>(mapping).ConfigureAwait(false);
        if (mapping.CustomContext is null)
            throw new NotSupportedException("An explicit custom context adapter is required for this interaction context or generic argument.");
        var interaction = await Resolve<FluxerFramework.IDiscordInteraction>(source, mapping, FluxerEntityTransport.Automatic).ConfigureAwait(false);
        var target = mapping.CustomContext(source) ?? throw new FluxerMappingException("The custom interaction context mapper returned null.");
        if (!ReferenceEquals(target.Interaction, interaction)) throw FluxerEntityResolver.Missing();
        return await Finish(source, target, mapping).ConfigureAwait(false);
    }

    public static async Task<FluxerFramework.IRestInteractionContext> ToFluxer(this Discord.IRestInteractionContext source, FluxerInteractionContextMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(source);
        var target = await ((Discord.IInteractionContext)source).ToFluxer(mapping).ConfigureAwait(false);
        return target as FluxerFramework.IRestInteractionContext ?? throw new FluxerMappingException("The destination context does not preserve the REST response contract.");
    }
}
