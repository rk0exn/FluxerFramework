using D = Discord.Commands;
using F = FluxerFramework.Commands;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>
/// Resolves command contexts against explicitly mapped Fluxer messages. Source connections,
/// cached users and guilds are not copied to the target client.
/// </summary>
public static class FluxerCommandContextConversionExtensions
{
    public static async Task<F.CommandContext> ToFluxer(this D.CommandContext value, FluxerFramework.IDiscordClient client,
        IFluxerIdMapping mapping, FluxerFramework.CacheMode mode = FluxerFramework.CacheMode.AllowDownload, FluxerFramework.RequestOptions? options = null,
        FluxerFramework.IUserMessage? mappedMessage = null)
    {
        ConversionGuard.Exact(value);
        var message = await ResolveMessage(value, client, mapping, mode, options, mappedMessage).ConfigureAwait(false);
        return new(client, message);
    }

    /// <summary>
    /// Resolves a socket message. A known received instance can be supplied when the channel
    /// does not cache messages. A REST message cannot supply the socket context, even when its IDs match.
    /// </summary>
    public static async Task<F.SocketCommandContext> ToFluxer(this D.SocketCommandContext value, FS.DiscordSocketClient client,
        IFluxerIdMapping mapping, FluxerFramework.CacheMode mode = FluxerFramework.CacheMode.AllowDownload, FluxerFramework.RequestOptions? options = null,
        FluxerFramework.IUserMessage? mappedMessage = null)
    {
        ConversionGuard.Exact(value);
        var message = await ResolveMessage(value, client, mapping, mode, options, mappedMessage).ConfigureAwait(false);
        return new(client, RequireSocketMessage(message));
    }

    /// <summary>
    /// Resolves through the target sharded client and checks the owner selected from the
    /// mapped guild. Source and target shard IDs need not be the same.
    /// </summary>
    public static async Task<F.ShardedCommandContext> ToFluxer(this D.ShardedCommandContext value, FS.DiscordShardedClient client,
        IFluxerIdMapping mapping, FluxerFramework.CacheMode mode = FluxerFramework.CacheMode.AllowDownload, FluxerFramework.RequestOptions? options = null,
        FluxerFramework.IUserMessage? mappedMessage = null)
    {
        ConversionGuard.Exact(value);
        var message = await ResolveMessage(value, client, mapping, mode, options, mappedMessage).ConfigureAwait(false);
        return new(client, RequireSocketMessage(message));
    }

    /// <summary>
    /// Preserves each standard concrete context kind. Custom implementations require an
    /// explicit mapper, and its result must refer to the same resolved target message and client.
    /// </summary>
    public static async Task<F.ICommandContext> ToFluxer(this D.ICommandContext value, FluxerFramework.IDiscordClient client,
        IFluxerIdMapping mapping, FluxerFramework.CacheMode mode = FluxerFramework.CacheMode.AllowDownload, FluxerFramework.RequestOptions? options = null,
        Func<D.ICommandContext, F.ICommandContext>? mapCustom = null, FluxerFramework.IUserMessage? mappedMessage = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(mapping);
        if (value.GetType() == typeof(D.CommandContext))
            return await ((D.CommandContext)value).ToFluxer(client, mapping, mode, options, mappedMessage).ConfigureAwait(false);
        if (value.GetType() == typeof(D.ShardedCommandContext))
        {
            if (client is not FS.DiscordShardedClient sharded)
                throw new FluxerMappingException("A sharded command context requires a Fluxer sharded client.");
            return await ((D.ShardedCommandContext)value).ToFluxer(sharded, mapping, mode, options, mappedMessage).ConfigureAwait(false);
        }
        if (value.GetType() == typeof(D.SocketCommandContext))
        {
            if (client is not FS.DiscordSocketClient socket)
                throw new FluxerMappingException("A socket command context requires a Fluxer socket client.");
            return await ((D.SocketCommandContext)value).ToFluxer(socket, mapping, mode, options, mappedMessage).ConfigureAwait(false);
        }
        if (mapCustom is null)
            throw new NotSupportedException($"An explicit mapper is required for command context {value.GetType().FullName}.");

        var message = await ResolveMessage(value, client, mapping, mode, options, mappedMessage).ConfigureAwait(false);
        var target = mapCustom(value) ?? throw new FluxerMappingException("The command context mapper returned null.");
        (options?.CancelToken ?? CancellationToken.None).ThrowIfCancellationRequested();
        if (!ReferenceEquals(target.Client, client) || !ReferenceEquals(target.Message, message) ||
            !ReferenceEquals(target.Channel, message.Channel) || !ReferenceEquals(target.User, message.Author) ||
            !ReferenceEquals(target.Guild, (message.Channel as FluxerFramework.IGuildChannel)?.Guild))
            throw new FluxerMappingException("The custom command context does not refer to the resolved Fluxer message, entities and client.");
        return target;
    }

    private static async Task<FluxerFramework.IUserMessage> ResolveMessage(D.ICommandContext source, FluxerFramework.IDiscordClient client,
        IFluxerIdMapping mapping, FluxerFramework.CacheMode mode, FluxerFramework.RequestOptions? options, FluxerFramework.IUserMessage? mappedMessage)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(mapping);
        var token = options?.CancelToken ?? CancellationToken.None;
        token.ThrowIfCancellationRequested();
        if (client is FS.DiscordShardedClient sharded && (sharded.Shards is null || sharded.Shards.Count == 0))
            throw new FluxerMappingException("The Fluxer sharded client has no initialized shards.");
        CheckSource(source);

        var message = await ResolveTargetMessage(source, client, mapping, mappedMessage, mode, options).ConfigureAwait(false);
        var userId = await mapping.MapUserAsync(source.User.Id, token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        if (userId is null or 0 || message.Author is null || message.Author.Id != userId.Value)
            throw new FluxerMappingException("The resolved Fluxer command message does not have the mapped author.");

        var targetGuildChannel = message.Channel as FluxerFramework.IGuildChannel;
        if (source.Guild is not null)
        {
            if (targetGuildChannel?.Guild is null || targetGuildChannel.Guild.Id != targetGuildChannel.GuildId)
                throw new FluxerMappingException("The resolved Fluxer command channel has no matching guild context.");
        }
        else if (targetGuildChannel is not null)
            throw new FluxerMappingException("A private command context cannot become a guild context.");

        if (source.User is Discord.IGuildUser sourceMember)
        {
            // A user supplied through IUserMessage may still carry guild-member metadata in
            // a private channel. Map that guild independently instead of inventing a context guild.
            var memberGuildId = source.Guild is not null
                ? targetGuildChannel?.GuildId
                : await mapping.MapGuildAsync(sourceMember.GuildId, token).ConfigureAwait(false);
            if (sourceMember.Guild is null || sourceMember.Guild.Id != sourceMember.GuildId ||
                (source.Guild is not null && sourceMember.GuildId != source.Guild.Id) ||
                memberGuildId is null or 0 || message.Author is not FluxerFramework.IGuildUser targetMember ||
                targetMember.GuildId != memberGuildId.Value || targetMember.Guild is null || targetMember.Guild.Id != memberGuildId.Value)
                throw new FluxerMappingException("The command author does not preserve the mapped guild-member context.");
        }
        if ((source.User is Discord.IWebhookUser && message.Author is not FluxerFramework.IWebhookUser) ||
            (source.User is Discord.IGroupUser && message.Author is not FluxerFramework.IGroupUser) ||
            (source.User is Discord.ISelfUser && message.Author is not FluxerFramework.ISelfUser))
            throw new FluxerMappingException("The command author has an incompatible self, webhook or group-user context.");

        token.ThrowIfCancellationRequested();
        CheckSocketOwnership(client, message, targetGuildChannel?.Guild);
        return message;
    }

    // Incoming socket messages from private channels need not be cached. Supplying that
    // known target object avoids a message lookup, while retaining all ID/scope/owner checks.
    private static async Task<FluxerFramework.IUserMessage> ResolveTargetMessage(D.ICommandContext source, FluxerFramework.IDiscordClient client,
        IFluxerIdMapping mapping, FluxerFramework.IUserMessage? suppliedMessage, FluxerFramework.CacheMode mode, FluxerFramework.RequestOptions? options)
    {
        // Reuse the live channel resolver's type and guild checks. Bind the message to that
        // exact channel instance: an equal numeric ID must not hide another guild or owner.
        var token = options?.CancelToken ?? CancellationToken.None;
        var channel = await ((Discord.IChannel)source.Channel).ToFluxer(client, mapping, mode, options).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        if (channel is not FluxerFramework.IMessageChannel messageChannel)
            throw new FluxerMappingException("The mapped command channel cannot retrieve messages.");
        var messageId = await mapping.MapMessageAsync(source.Channel.Id, source.Message.Id, token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        if (messageId is null or 0)
            throw new FluxerMappingException("No valid Fluxer command message mapping exists in the source channel scope.");
        var message = suppliedMessage ?? await messageChannel.GetMessageAsync(messageId.Value, mode, options).ConfigureAwait(false);
        if (message is not FluxerFramework.IUserMessage userMessage || message.Id != messageId.Value || !ReferenceEquals(message.Channel, channel))
            throw new FluxerMappingException("The Fluxer command message does not match its mapped ID and resolved channel instance.");
        return userMessage;
    }

    private static void CheckSource(D.ICommandContext source)
    {
        if (source.Message is null || source.Channel is null || source.User is null ||
            source.Message.Channel is null || source.Message.Author is null ||
            source.Channel.Id != source.Message.Channel.Id || source.User.Id != source.Message.Author.Id ||
            (long)source.Channel.ChannelType != (long)source.Message.Channel.ChannelType)
            throw new FluxerMappingException("The Discord command context has no consistent message, channel and author.");
        if (source.Channel is Discord.IGuildChannel channel)
        {
            if (source.Guild is null || source.Guild.Id != channel.GuildId ||
                source.Message.Channel is not Discord.IGuildChannel messageChannel || messageChannel.GuildId != channel.GuildId)
                throw new FluxerMappingException("The Discord command context has an inconsistent guild.");
        }
        else if (source.Guild is not null)
            throw new FluxerMappingException("The Discord private command context unexpectedly has a guild.");
    }

    private static FS.SocketUserMessage RequireSocketMessage(FluxerFramework.IUserMessage message)
        => message as FS.SocketUserMessage
           ?? throw new FluxerMappingException("The mapped command message is not a Fluxer socket user message.");

    private static void CheckSocketOwnership(FluxerFramework.IDiscordClient client, FluxerFramework.IUserMessage message, FluxerFramework.IGuild? guild)
    {
        FS.DiscordSocketClient? expected = client as FS.DiscordSocketClient;
        if (client is FS.DiscordShardedClient sharded)
        {
            expected = guild is null ? sharded.GetShard(0) : sharded.GetShardFor(guild);
            if (expected is null)
                throw new FluxerMappingException("The mapped command guild has no owning Fluxer shard.");
        }
        CheckOwner(message, expected);
        CheckOwner(message.Channel, expected);
        CheckOwner(message.Author, expected);
        CheckOwner(guild, expected);
    }

    private static void CheckOwner(object? entity, FS.DiscordSocketClient? expected)
    {
        if (entity is FS.SocketEntity<ulong> socket && (expected is null || !ReferenceEquals(socket.Fluxer, expected)))
            throw new FluxerMappingException("A resolved command entity belongs to a different Fluxer socket client or shard.");
    }
}
