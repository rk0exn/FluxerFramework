namespace FluxerFramework.Interop;

/// <summary>
/// Supplies explicit mappings between IDs on different services. A null result means that no
/// mapping exists. Message IDs are scoped by the source channel to avoid cross-channel lookup.
/// </summary>
public interface IFluxerIdMapping
{
    ValueTask<ulong?> MapUserAsync(ulong discordUserId, CancellationToken cancellationToken = default);
    ValueTask<ulong?> MapGuildAsync(ulong discordGuildId, CancellationToken cancellationToken = default);
    ValueTask<ulong?> MapChannelAsync(ulong discordChannelId, CancellationToken cancellationToken = default);
    ValueTask<ulong?> MapMessageAsync(ulong discordChannelId, ulong discordMessageId, CancellationToken cancellationToken = default);
}

/// <summary>Optional mapping capability for roles scoped to their source guild.</summary>
public interface IFluxerRoleIdMapping : IFluxerIdMapping
{
    ValueTask<ulong?> MapRoleAsync(ulong discordGuildId, ulong discordRoleId, CancellationToken cancellationToken = default);
}

/// <summary>Optional mappings for custom emoji and stickers scoped to their source guild.</summary>
public interface IFluxerGuildAssetIdMapping : IFluxerIdMapping
{
    ValueTask<ulong?> MapEmoteAsync(ulong discordGuildId, ulong discordEmoteId, CancellationToken cancellationToken = default);
    ValueTask<ulong?> MapStickerAsync(ulong discordGuildId, ulong discordStickerId, CancellationToken cancellationToken = default);
}

/// <summary>An immutable snapshot of explicitly supplied ID mappings.</summary>
public sealed class FluxerIdMap : IFluxerRoleIdMapping, IFluxerGuildAssetIdMapping
{
    private readonly Dictionary<ulong, ulong> _users;
    private readonly Dictionary<ulong, ulong> _guilds;
    private readonly Dictionary<ulong, ulong> _channels;
    private readonly Dictionary<(ulong ChannelId, ulong MessageId), ulong> _messages;
    private readonly Dictionary<(ulong GuildId, ulong RoleId), ulong> _roles;
    private readonly Dictionary<(ulong GuildId, ulong EmoteId), ulong> _emotes;
    private readonly Dictionary<(ulong GuildId, ulong StickerId), ulong> _stickers;

    public FluxerIdMap(
        IReadOnlyDictionary<ulong, ulong> users,
        IReadOnlyDictionary<ulong, ulong> guilds,
        IReadOnlyDictionary<ulong, ulong> channels,
        IReadOnlyDictionary<(ulong ChannelId, ulong MessageId), ulong> messages,
        IReadOnlyDictionary<(ulong GuildId, ulong RoleId), ulong>? roles = null,
        IReadOnlyDictionary<(ulong GuildId, ulong EmoteId), ulong>? emotes = null,
        IReadOnlyDictionary<(ulong GuildId, ulong StickerId), ulong>? stickers = null)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(guilds);
        ArgumentNullException.ThrowIfNull(channels);
        ArgumentNullException.ThrowIfNull(messages);
        _users = new(users);
        _guilds = new(guilds);
        _channels = new(channels);
        _messages = new(messages);
        _roles = roles is null ? [] : new(roles);
        _emotes = emotes is null ? [] : new(emotes);
        _stickers = stickers is null ? [] : new(stickers);
    }

    public ValueTask<ulong?> MapUserAsync(ulong id, CancellationToken cancellationToken = default)
        => Lookup(_users, id, cancellationToken);
    public ValueTask<ulong?> MapGuildAsync(ulong id, CancellationToken cancellationToken = default)
        => Lookup(_guilds, id, cancellationToken);
    public ValueTask<ulong?> MapChannelAsync(ulong id, CancellationToken cancellationToken = default)
        => Lookup(_channels, id, cancellationToken);
    public ValueTask<ulong?> MapMessageAsync(ulong channelId, ulong messageId, CancellationToken cancellationToken = default)
        => Lookup(_messages, (channelId, messageId), cancellationToken);

    public ValueTask<ulong?> MapRoleAsync(ulong guildId, ulong roleId, CancellationToken cancellationToken = default)
        => Lookup(_roles, (guildId, roleId), cancellationToken);

    public ValueTask<ulong?> MapEmoteAsync(ulong guildId, ulong emoteId, CancellationToken cancellationToken = default)
        => Lookup(_emotes, (guildId, emoteId), cancellationToken);

    public ValueTask<ulong?> MapStickerAsync(ulong guildId, ulong stickerId, CancellationToken cancellationToken = default)
        => Lookup(_stickers, (guildId, stickerId), cancellationToken);

    private static ValueTask<ulong?> Lookup<TKey>(Dictionary<TKey, ulong> map, TKey key, CancellationToken token) where TKey : notnull
    {
        token.ThrowIfCancellationRequested();
        return ValueTask.FromResult(map.TryGetValue(key, out var value) ? (ulong?)value : null);
    }
}

/// <summary>Mapping is absent, points at a missing entity, or resolves to an incompatible entity.</summary>
public sealed class FluxerMappingException : InvalidOperationException
{
    public FluxerMappingException(string message) : base(message) { }
}
