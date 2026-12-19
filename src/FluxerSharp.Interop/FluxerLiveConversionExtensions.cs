namespace Fluxer.Interop;

/// <summary>
/// Resolves mapped Discord entities through a Fluxer client. This looks up real Fluxer
/// entities; it does not copy Discord state or infer that IDs on different services match.
/// </summary>
public static class FluxerLiveConversionExtensions
{
    public static async Task<Fluxer.IGuild> ToFluxer(this Discord.IGuild value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        CheckArguments(client, mapping);
        var id = RequireId(await mapping.MapGuildAsync(value.Id, Token(options)).ConfigureAwait(false), "guild", value.Id);
        var result = await client.GetGuildAsync(id, mode, options).ConfigureAwait(false);
        if (result is null || result.Id != id)
            throw new FluxerMappingException($"Mapped Fluxer guild {id} was not found or resolved to a different ID.");
        return result;
    }

    public static async Task<Fluxer.IGuildUser> ToFluxer(this Discord.IGuildUser value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        CheckArguments(client, mapping);
        if (value is Discord.IWebhookUser)
            throw new FluxerMappingException("A webhook user cannot be resolved as a guild member.");
        var userId = RequireId(await mapping.MapUserAsync(value.Id, Token(options)).ConfigureAwait(false), "user", value.Id);
        var guildId = RequireId(await mapping.MapGuildAsync(value.GuildId, Token(options)).ConfigureAwait(false), "guild", value.GuildId);
        var guild = await client.GetGuildAsync(guildId, mode, options).ConfigureAwait(false);
        if (guild is null || guild.Id != guildId)
            throw new FluxerMappingException($"Mapped Fluxer guild {guildId} was not found or resolved to a different ID.");
        var result = await guild.GetUserAsync(userId, mode, options).ConfigureAwait(false);
        if (result is null || result.Id != userId || result.GuildId != guildId)
            throw new FluxerMappingException($"Mapped Fluxer guild member {userId} was not found in guild {guildId}.");
        return result;
    }

    /// <summary>Resolves an explicitly mapped role within its explicitly mapped guild.</summary>
    public static async Task<Fluxer.IRole> ToFluxer(this Discord.IRole value, Fluxer.IDiscordClient client,
        IFluxerRoleIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        CheckArguments(client, mapping);
        if (value.Guild is null)
            throw new FluxerMappingException("The Discord role has no source guild and cannot be mapped safely.");
        var sourceGuildId = value.Guild.Id;
        var guildId = RequireId(await mapping.MapGuildAsync(sourceGuildId, Token(options)).ConfigureAwait(false), "guild", sourceGuildId);
        var roleId = RequireId(await mapping.MapRoleAsync(sourceGuildId, value.Id, Token(options)).ConfigureAwait(false), "role", value.Id);
        var guild = await client.GetGuildAsync(guildId, mode, options).ConfigureAwait(false);
        if (guild is null || guild.Id != guildId)
            throw new FluxerMappingException($"Mapped Fluxer guild {guildId} was not found or resolved to a different ID.");
        var role = guild.GetRole(roleId);
        if (role is null || role.Id != roleId || role.Guild is null || role.Guild.Id != guildId)
            throw new FluxerMappingException($"Mapped Fluxer role {roleId} was not found in guild {guildId}.");
        return role;
    }

    public static async Task<Fluxer.IUser> ToFluxer(this Discord.IUser value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        CheckArguments(client, mapping);
        if (value is Discord.IGuildUser guildUser)
            return await guildUser.ToFluxer(client, mapping, mode, options).ConfigureAwait(false);
        if (value is Discord.ISelfUser || value is Discord.IGroupUser)
            throw new FluxerMappingException("Self and group user contexts cannot be preserved by a generic user lookup.");
        var id = RequireId(await mapping.MapUserAsync(value.Id, Token(options)).ConfigureAwait(false), "user", value.Id);
        var result = await client.GetUserAsync(id, mode, options).ConfigureAwait(false);
        if (result is null || result.Id != id)
            throw new FluxerMappingException($"Mapped Fluxer user {id} was not found or resolved to a different ID.");
        return result;
    }

    public static async Task<Fluxer.IChannel> ToFluxer(this Discord.IChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        CheckArguments(client, mapping);
        var id = RequireId(await mapping.MapChannelAsync(value.Id, Token(options)).ConfigureAwait(false), "channel", value.Id);
        var result = await client.GetChannelAsync(id, mode, options).ConfigureAwait(false);
        if (result is null || result.Id != id)
            throw new FluxerMappingException($"Mapped Fluxer channel {id} was not found or resolved to a different ID.");
        if ((long)result.ChannelType != (long)value.ChannelType ||
            (value is Discord.IMessageChannel && result is not Fluxer.IMessageChannel) ||
            (value is Discord.IPrivateChannel && result is not Fluxer.IPrivateChannel))
            throw new FluxerMappingException($"Mapped Fluxer channel {id} has an incompatible channel type.");
        if (value is Discord.IGuildChannel sourceGuildChannel)
        {
            var guildId = RequireId(await mapping.MapGuildAsync(sourceGuildChannel.GuildId, Token(options)).ConfigureAwait(false), "guild", sourceGuildChannel.GuildId);
            if (result is not Fluxer.IGuildChannel targetGuildChannel || targetGuildChannel.GuildId != guildId)
                throw new FluxerMappingException($"Mapped Fluxer channel {id} does not belong to mapped guild {guildId}.");
        }
        else if (result is Fluxer.IGuildChannel)
            throw new FluxerMappingException($"Mapped Fluxer channel {id} unexpectedly belongs to a guild.");
        return result;
    }

    public static async Task<Fluxer.IMessage> ToFluxer(this Discord.IMessage value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        CheckArguments(client, mapping);
        if (value.Channel is null)
            throw new FluxerMappingException("The Discord message has no source channel; its message mapping cannot be resolved safely.");
        var channel = await ((Discord.IChannel)value.Channel).ToFluxer(client, mapping, mode, options).ConfigureAwait(false);
        if (channel is not Fluxer.IMessageChannel messageChannel)
            throw new FluxerMappingException($"Mapped Fluxer channel {channel.Id} cannot retrieve messages.");
        var id = RequireId(await mapping.MapMessageAsync(value.Channel.Id, value.Id, Token(options)).ConfigureAwait(false), "message", value.Id);
        var result = await messageChannel.GetMessageAsync(id, mode, options).ConfigureAwait(false);
        if (result is null || result.Id != id || result.Channel is null || result.Channel.Id != channel.Id)
            throw new FluxerMappingException($"Mapped Fluxer message {id} was not found in channel {channel.Id}.");
        if ((value is Discord.IUserMessage && result is not Fluxer.IUserMessage) ||
            (value is Discord.ISystemMessage && result is not Fluxer.ISystemMessage))
            throw new FluxerMappingException($"Mapped Fluxer message {id} has an incompatible message type.");
        return result;
    }

    public static async Task<Fluxer.IMessageChannel> ToFluxer(this Discord.IMessageChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = await ((Discord.IChannel)value).ToFluxer(client, mapping, mode, options).ConfigureAwait(false);
        return result as Fluxer.IMessageChannel
            ?? throw new FluxerMappingException($"Mapped Fluxer channel {result.Id} cannot retrieve messages.");
    }

    public static async Task<Fluxer.IGuildChannel> ToFluxer(this Discord.IGuildChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = await ((Discord.IChannel)value).ToFluxer(client, mapping, mode, options).ConfigureAwait(false);
        return result as Fluxer.IGuildChannel
            ?? throw new FluxerMappingException($"Mapped Fluxer channel {result.Id} is not a guild channel.");
    }

    // These overloads preserve the caller's channel interface and resolve the otherwise
    // ambiguous IMessageChannel/IGuildChannel overloads for text-channel descendants.
    public static Task<Fluxer.ITextChannel> ToFluxer(this Discord.ITextChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.ITextChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.IThreadChannel> ToFluxer(this Discord.IThreadChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.IThreadChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.IVoiceChannel> ToFluxer(this Discord.IVoiceChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.IVoiceChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.IStageChannel> ToFluxer(this Discord.IStageChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.IStageChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.INewsChannel> ToFluxer(this Discord.INewsChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.INewsChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.IForumChannel> ToFluxer(this Discord.IForumChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.IForumChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.IMediaChannel> ToFluxer(this Discord.IMediaChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.IMediaChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.ICategoryChannel> ToFluxer(this Discord.ICategoryChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.ICategoryChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.IDMChannel> ToFluxer(this Discord.IDMChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.IDMChannel>(value, client, mapping, mode, options);

    public static Task<Fluxer.IGroupChannel> ToFluxer(this Discord.IGroupChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
        => ResolveChannel<Fluxer.IGroupChannel>(value, client, mapping, mode, options);

    private static async Task<TChannel> ResolveChannel<TChannel>(Discord.IChannel value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode, Fluxer.RequestOptions? options) where TChannel : class, Fluxer.IChannel
    {
        ArgumentNullException.ThrowIfNull(value);
        var channel = await value.ToFluxer(client, mapping, mode, options).ConfigureAwait(false);
        return channel as TChannel
            ?? throw new FluxerMappingException($"Mapped Fluxer channel {channel.Id} does not implement {typeof(TChannel).Name}.");
    }

    public static async Task<Fluxer.IUserMessage> ToFluxer(this Discord.IUserMessage value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = await ((Discord.IMessage)value).ToFluxer(client, mapping, mode, options).ConfigureAwait(false);
        return result as Fluxer.IUserMessage
            ?? throw new FluxerMappingException($"Mapped Fluxer message {result.Id} is not a user message.");
    }

    public static async Task<Fluxer.ISystemMessage> ToFluxer(this Discord.ISystemMessage value, Fluxer.IDiscordClient client,
        IFluxerIdMapping mapping, Fluxer.CacheMode mode = Fluxer.CacheMode.AllowDownload, Fluxer.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = await ((Discord.IMessage)value).ToFluxer(client, mapping, mode, options).ConfigureAwait(false);
        return result as Fluxer.ISystemMessage
            ?? throw new FluxerMappingException($"Mapped Fluxer message {result.Id} is not a system message.");
    }
    private static void CheckArguments(Fluxer.IDiscordClient client, IFluxerIdMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(mapping);
    }

    private static CancellationToken Token(Fluxer.RequestOptions? options) => options?.CancelToken ?? CancellationToken.None;

    private static ulong RequireId(ulong? value, string kind, ulong sourceId)
        => value is > 0 ? value.Value : throw new FluxerMappingException($"No valid Fluxer {kind} mapping exists for Discord ID {sourceId}.");
}
