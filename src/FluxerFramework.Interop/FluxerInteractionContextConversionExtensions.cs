using D = Discord.Interactions;
using F = FluxerFramework.Interactions;
using DR = Discord.Rest;
using FR = FluxerFramework.Rest;
using DS = Discord.WebSocket;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>Builds new destination contexts around explicitly paired, already received Fluxer interactions.</summary>
public static partial class FluxerInteractionContextConversionExtensions
{
    public static async Task<F.InteractionContext> ToFluxer(this D.InteractionContext source, FluxerInteractionContextMapping mapping)
    {
        ConversionGuard.Exact(source);
        var interaction = await Resolve<FluxerFramework.IDiscordInteraction>(source, mapping, FluxerEntityTransport.Automatic).ConfigureAwait(false);
        FluxerFramework.IMessageChannel? channel = null;
        if (source.Channel is not null)
            channel = (FluxerFramework.IMessageChannel?)(interaction as FR.RestInteraction)?.Channel ?? (interaction as FS.SocketInteraction)?.Channel;
        if (source.Channel is not null && channel is null)
            channel = await FluxerEntityResolver.Channel(source.Channel, mapping.Entities, mapping.Entities.Client).ConfigureAwait(false) as FluxerFramework.IMessageChannel;
        var target = new F.InteractionContext(mapping.Entities.Client, interaction, channel);
        return await Finish(source, target, mapping).ConfigureAwait(false);
    }

    public static async Task<FR.RestInteractionContext> ToFluxer(this DR.RestInteractionContext source, FluxerInteractionContextMapping mapping)
    {
        ConversionGuard.Exact(source);
        var interaction = await Resolve<FR.RestInteraction>(source, mapping, FluxerEntityTransport.Rest).ConfigureAwait(false);
        var client = RestClient(mapping);
        var target = new FR.RestInteractionContext(client, interaction, Callback(source.InteractionResponseCallback, mapping));
        return await Finish(source, target, mapping).ConfigureAwait(false);
    }

    /// <summary>Explicitly binds the closed source and destination REST interaction argument types without runtime generic construction.</summary>
    public static async Task<FR.RestInteractionContext<TTarget>> ToFluxer<TSource, TTarget>(this DR.RestInteractionContext<TSource> source,
        FluxerInteractionContextMapping mapping) where TSource : DR.RestInteraction where TTarget : FR.RestInteraction
    {
        ConversionGuard.Exact(source);
        var interaction = await Resolve<TTarget>(source, mapping, FluxerEntityTransport.Rest).ConfigureAwait(false);
        var target = new FR.RestInteractionContext<TTarget>(RestClient(mapping), interaction, Callback(source.InteractionResponseCallback, mapping));
        return await Finish(source, target, mapping).ConfigureAwait(false);
    }

    public static async Task<F.SocketInteractionContext> ToFluxer(this D.SocketInteractionContext source, FluxerInteractionContextMapping mapping)
    {
        ConversionGuard.Exact(source);
        var interaction = await Resolve<FS.SocketInteraction>(source, mapping, FluxerEntityTransport.Socket).ConfigureAwait(false);
        var target = new F.SocketInteractionContext(SocketClient(mapping), interaction);
        return await Finish(source, target, mapping).ConfigureAwait(false);
    }

    /// <summary>Explicitly binds the closed source and destination socket interaction argument types.</summary>
    public static async Task<F.SocketInteractionContext<TTarget>> ToFluxer<TSource, TTarget>(this D.SocketInteractionContext<TSource> source,
        FluxerInteractionContextMapping mapping) where TSource : DS.SocketInteraction where TTarget : FS.SocketInteraction
    {
        ConversionGuard.Exact(source);
        var interaction = await Resolve<TTarget>(source, mapping, FluxerEntityTransport.Socket).ConfigureAwait(false);
        var target = new F.SocketInteractionContext<TTarget>(SocketClient(mapping), interaction);
        return await Finish(source, target, mapping).ConfigureAwait(false);
    }

    public static async Task<F.ShardedInteractionContext> ToFluxer(this D.ShardedInteractionContext source, FluxerInteractionContextMapping mapping)
    {
        ConversionGuard.Exact(source);
        var interaction = await Resolve<FS.SocketInteraction>(source, mapping, FluxerEntityTransport.Socket).ConfigureAwait(false);
        var target = new F.ShardedInteractionContext(ShardedClient(mapping), interaction);
        return await Finish(source, target, mapping).ConfigureAwait(false);
    }

    /// <summary>Uses the destination guild's shard rather than copying the source shard index.</summary>
    public static async Task<F.ShardedInteractionContext<TTarget>> ToFluxer<TSource, TTarget>(this D.ShardedInteractionContext<TSource> source,
        FluxerInteractionContextMapping mapping) where TSource : DS.SocketInteraction where TTarget : FS.SocketInteraction
    {
        ConversionGuard.Exact(source);
        var interaction = await Resolve<TTarget>(source, mapping, FluxerEntityTransport.Socket).ConfigureAwait(false);
        var target = new F.ShardedInteractionContext<TTarget>(ShardedClient(mapping), interaction);
        return await Finish(source, target, mapping).ConfigureAwait(false);
    }

    /// <summary>
    /// Explicitly binds an application-provided destination response implementation. The original
    /// delegate is not invoked or introspected. This is a behavior binding, not an automatic behavior copy.
    /// </summary>
    public static F.RestResponseCallback ToFluxer(this D.RestResponseCallback source,
        FluxerEntityConversionContext context, F.RestResponseCallback destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(destination);
        return (target, body) =>
        {
            ArgumentNullException.ThrowIfNull(target);
            context.Token.ThrowIfCancellationRequested();
            if (!OwnsClient(context.Client, target.Client))
                throw new FluxerMappingException("The response callback received a context for another destination client.");
            if (target.Interaction is null || !ReferenceEquals(context.Known<FluxerFramework.IDiscordInteraction>(x => ReferenceEquals(x, target.Interaction)), target.Interaction))
                throw new FluxerMappingException("The response callback requires an explicitly registered destination interaction session.");
            return destination(target, body);
        };
    }

    private static async Task<T> Resolve<T>(Discord.IInteractionContext source, FluxerInteractionContextMapping mapping,
        FluxerEntityTransport transport) where T : class, FluxerFramework.IDiscordInteraction
    {
        ArgumentNullException.ThrowIfNull(mapping);
        if (source.Interaction is null || source.User?.Id != source.Interaction.User?.Id ||
            (source.Channel is not null && source.Interaction.ChannelId.HasValue && source.Channel.Id != source.Interaction.ChannelId.Value))
            throw new FluxerMappingException("The source interaction context has inconsistent user or channel state.");
        if (source.Guild is not null && source.Guild.Id != source.Interaction.GuildId)
            throw new FluxerMappingException("The source interaction context has inconsistent guild state.");
        return await FluxerEntityResolver.Resolve<T>(source.Interaction, mapping.Entities, transport).ConfigureAwait(false);
    }

    private static async Task<T> Finish<T>(Discord.IInteractionContext source, T target, FluxerInteractionContextMapping mapping)
        where T : class, FluxerFramework.IInteractionContext
    {
        if (source.User is null ? target.User is not null : !ReferenceEquals(target.User, target.Interaction.User))
            throw FluxerEntityResolver.Missing();
        ulong? expectedGuild = null;
        if (source.Guild is not null)
            expectedGuild = source.Guild.Id == source.Interaction.GuildId
                ? target.Interaction.GuildId
                : FluxerEntityConversionContext.Require(await mapping.Entities.Ids.MapGuildAsync(source.Guild.Id, mapping.Entities.Token).ConfigureAwait(false));
        if (target.Guild?.Id != expectedGuild) throw FluxerEntityResolver.Missing();
        ulong? expectedChannel = null;
        if (source.Channel is not null)
            expectedChannel = source.Channel.Id == source.Interaction.ChannelId
                ? target.Interaction.ChannelId
                : FluxerEntityConversionContext.Require(await mapping.Entities.Ids.MapChannelAsync(source.Channel.Id, mapping.Entities.Token).ConfigureAwait(false));
        if (target.Channel?.Id != expectedChannel || !OwnsClient(mapping.Entities.Client, target.Client))
            throw FluxerEntityResolver.Missing();
        mapping.Entities.CheckOwner(target.Guild, target.Client, expectedGuild);
        mapping.Entities.CheckOwner(target.Channel, target.Client, expectedGuild);
        mapping.Entities.CheckOwner(target.User, target.Client, expectedGuild);
        if (source is Discord.IRouteMatchContainer routes && target is FluxerFramework.IRouteMatchContainer targetRoutes && routes.SegmentMatches is not null)
            targetRoutes.SetSegmentMatches(routes.SegmentMatches.Select(segment => segment is null ? null! : new SegmentSnapshot(segment.Value)));
        mapping.Entities.Token.ThrowIfCancellationRequested();
        return target;
    }

    private static Func<string, Task>? Callback(Func<string, Task>? source, FluxerInteractionContextMapping mapping)
        => source is null ? null : mapping.ResponseCallback is null
            ? throw new NotSupportedException("A destination HTTP response callback binding is required.")
            : mapping.ResponseCallback(source) ?? throw new FluxerMappingException("The HTTP response callback mapper returned null.");

    private static FR.DiscordRestClient RestClient(FluxerInteractionContextMapping mapping)
        => mapping.Entities.QueryClient(FluxerEntityTransport.Rest) as FR.DiscordRestClient
           ?? throw new FluxerMappingException("A REST interaction context requires a destination REST client.");
    private static FS.DiscordSocketClient SocketClient(FluxerInteractionContextMapping mapping)
        => mapping.Entities.Client as FS.DiscordSocketClient
           ?? throw new FluxerMappingException("A socket interaction context requires a destination socket client.");
    private static FS.DiscordShardedClient ShardedClient(FluxerInteractionContextMapping mapping)
        => mapping.Entities.Client as FS.DiscordShardedClient
           ?? throw new FluxerMappingException("A sharded interaction context requires a destination sharded client.");
    private static bool OwnsClient(FluxerFramework.IDiscordClient root, FluxerFramework.IDiscordClient target)
        => ReferenceEquals(root, target) || root is FS.BaseSocketClient socket && ReferenceEquals(socket.Rest, target) ||
           root is FS.DiscordShardedClient sharded && sharded.Shards is not null && sharded.Shards.Any(shard => ReferenceEquals(shard, target) || ReferenceEquals(shard.Rest, target));
    private sealed record SegmentSnapshot(string Value) : FluxerFramework.IRouteSegmentMatch;
}
