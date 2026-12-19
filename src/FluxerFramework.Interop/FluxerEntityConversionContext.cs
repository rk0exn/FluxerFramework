using FR = FluxerFramework.Rest;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>Additional resource identities whose namespaces are independent of user, guild, channel and message IDs.</summary>
public enum FluxerEntityKind
{
    Application, ApplicationCommand, AutoModRule, ScheduledEvent, Integration, Entitlement,
    Subscription, Sku, Sticker, OnboardingPrompt, OnboardingOption, Team, Interaction, Webhook,
    Connection, Invite, VoiceRegion
}

/// <summary>A resource identity scoped to a source guild, where applicable.</summary>
public readonly record struct FluxerEntityIdentity(FluxerEntityKind Kind, ulong Id, ulong GuildId = 0);

/// <summary>A string resource identity scoped to a source guild, where applicable.</summary>
public readonly record struct FluxerEntityTextIdentity(FluxerEntityKind Kind, string Id, ulong GuildId = 0);

/// <summary>Explicit mappings for resources beyond the basic live ID map.</summary>
public interface IFluxerEntityIdentityMapping
{
    ValueTask<ulong?> MapEntityAsync(FluxerEntityIdentity identity, CancellationToken cancellationToken = default);
    ValueTask<string?> MapEntityTextAsync(FluxerEntityTextIdentity identity, CancellationToken cancellationToken = default);
}

/// <summary>Immutable copies of explicitly supplied additional resource identities.</summary>
public sealed class FluxerEntityIdentityMap : IFluxerEntityIdentityMapping
{
    private readonly Dictionary<FluxerEntityIdentity, ulong> _ids;
    private readonly Dictionary<FluxerEntityTextIdentity, string> _texts;

    public FluxerEntityIdentityMap(IReadOnlyDictionary<FluxerEntityIdentity, ulong>? ids = null,
        IReadOnlyDictionary<FluxerEntityTextIdentity, string>? texts = null)
    {
        _ids = ids is null ? [] : new(ids);
        _texts = texts is null ? [] : new(texts);
    }

    public ValueTask<ulong?> MapEntityAsync(FluxerEntityIdentity identity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(_ids.TryGetValue(identity, out var id) ? (ulong?)id : null);
    }

    public ValueTask<string?> MapEntityTextAsync(FluxerEntityTextIdentity identity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(_texts.TryGetValue(identity, out var id) ? id : null);
    }
}

/// <summary>
/// Supplies a destination client, explicit identities, and optionally already received destination objects.
/// The latter support resources that cannot be fetched by ID, such as incoming interactions and uncached messages.
/// Collections are copied; the registered Fluxer objects remain the actual destination SDK instances.
/// </summary>
public sealed class FluxerEntityConversionContext
{
    private readonly object[] _known;
    public FluxerFramework.IDiscordClient Client { get; }
    public IFluxerIdMapping Ids { get; }
    public IFluxerEntityIdentityMapping? Identities { get; }
    public FluxerFramework.CacheMode CacheMode { get; }
    public FluxerFramework.RequestOptions? Options { get; }
    /// <summary>Explicit source scope for objects, such as bans or onboarding prompts, that do not publish their guild ID.</summary>
    public ulong? SourceGuildId { get; }
    /// <summary>Explicit source scope for group-user objects that do not publish their channel ID.</summary>
    public ulong? SourceChannelId { get; }
    /// <summary>Explicit source SKU needed to retrieve an individual subscription.</summary>
    public ulong? SourceSkuId { get; }
    public IReadOnlyList<object> KnownEntities => Array.AsReadOnly(_known);
    /// <summary>Explicit adapter for application-defined entity implementations. Its result must be the resolved destination instance.</summary>
    public Func<object, object>? CustomEntity { get; init; }
    internal CancellationToken Token => Options?.CancelToken ?? CancellationToken.None;

    public FluxerEntityConversionContext(FluxerFramework.IDiscordClient client, IFluxerIdMapping ids,
        IFluxerEntityIdentityMapping? identities = null, IEnumerable<object>? knownEntities = null,
        ulong? sourceGuildId = null, ulong? sourceChannelId = null, ulong? sourceSkuId = null,
        FluxerFramework.CacheMode cacheMode = FluxerFramework.CacheMode.AllowDownload, FluxerFramework.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(ids);
        Client = client;
        Ids = ids;
        Identities = identities;
        _known = knownEntities?.ToArray() ?? [];
        if (_known.Any(static value => value is null)) throw new ArgumentException("Registered target objects cannot be null.", nameof(knownEntities));
        SourceGuildId = sourceGuildId;
        SourceChannelId = sourceChannelId;
        SourceSkuId = sourceSkuId;
        CacheMode = cacheMode;
        Options = options;
    }

    internal FluxerFramework.IDiscordClient QueryClient(FluxerEntityTransport transport)
        => transport == FluxerEntityTransport.Rest && Client is FS.BaseSocketClient socket ? socket.Rest : Client;

    internal T? Known<T>(Func<T, bool> predicate) where T : class
    {
        T? result = null;
        foreach (var candidate in _known.OfType<T>())
        {
            if (!predicate(candidate)) continue;
            if (result is not null && !ReferenceEquals(result, candidate))
                throw new FluxerMappingException("Multiple registered Fluxer objects match the requested identity and concrete type.");
            result = candidate;
        }
        return result;
    }

    internal async ValueTask<ulong> Extra(FluxerEntityKind kind, ulong sourceId, ulong guildId = 0)
    {
        if (Identities is null) throw new FluxerMappingException("An explicit additional resource identity map is required.");
        var value = await Identities.MapEntityAsync(new(kind, sourceId, guildId), Token).ConfigureAwait(false);
        Token.ThrowIfCancellationRequested();
        return Require(value);
    }

    internal async ValueTask<string> Text(FluxerEntityKind kind, string sourceId, ulong guildId = 0)
    {
        if (Identities is null) throw new FluxerMappingException("An explicit string resource identity map is required.");
        var value = await Identities.MapEntityTextAsync(new(kind, sourceId, guildId), Token).ConfigureAwait(false);
        Token.ThrowIfCancellationRequested();
        return string.IsNullOrEmpty(value) ? throw new FluxerMappingException("No destination string identity is registered.") : value;
    }

    internal static ulong Require(ulong? value)
        => value is > 0 ? value.Value : throw new FluxerMappingException("No valid explicit destination resource identity is registered.");

    internal void CheckOwner(object? value, FluxerFramework.IDiscordClient queryClient, ulong? guildId = null)
    {
        Token.ThrowIfCancellationRequested();
        if (value is FluxerFramework.IBan ban) CheckOwner(ban.User, queryClient, guildId);
        if (value is FluxerFramework.ITeamMember teamMember) CheckOwner(teamMember.User, queryClient, guildId);
        if (value is FluxerFramework.IIntegrationApplication integrationApplication) CheckOwner(integrationApplication.Bot, queryClient, guildId);
        var socketOwner = value switch
        {
            FS.SocketEntity<ulong> entity => entity.Fluxer,
            FS.SocketEntity<string> entity => entity.Fluxer,
            FS.SocketGuildOnboarding onboarding => onboarding.Fluxer,
            _ => null
        };
        if (socketOwner is null && value is (FS.SocketEntity<ulong> or FS.SocketEntity<string> or FS.SocketGuildOnboarding))
            throw new FluxerMappingException("The destination socket entity has no owning client.");
        if (socketOwner is not null)
        {
            if (Client is FS.DiscordSocketClient single && ReferenceEquals(socketOwner, single)) return;
            if (Client is FS.DiscordShardedClient sharded && sharded.Shards is not null)
            {
                var expected = guildId.HasValue ? sharded.GetShardFor(guildId.Value) : null;
                if (expected is not null ? ReferenceEquals(socketOwner, expected) : sharded.Shards.Any(shard => ReferenceEquals(socketOwner, shard))) return;
            }
            throw new FluxerMappingException("The destination socket entity belongs to another client or shard.");
        }
        FR.BaseDiscordClient? owner = value switch
        {
            FR.RestEntity<ulong> entity => entity.Fluxer,
            FR.RestEntity<string> entity => entity.Fluxer,
            FR.RestConnection connection => connection.Fluxer,
            FR.RestGuildOnboarding onboarding => onboarding.Fluxer,
            _ => null
        };
        if (owner is null && value is (FR.RestEntity<ulong> or FR.RestEntity<string> or FR.RestConnection or FR.RestGuildOnboarding))
            throw new FluxerMappingException("The destination REST entity has no owning client.");
        if (owner is null) return;
        if (ReferenceEquals(owner, queryClient) || ReferenceEquals(owner, Client)) return;
        if (Client is FS.BaseSocketClient baseSocket && ReferenceEquals(owner, baseSocket.Rest)) return;
        if (Client is FS.DiscordShardedClient group && group.Shards is not null &&
            group.Shards.Any(shard => ReferenceEquals(owner, shard) || ReferenceEquals(owner, shard.Rest))) return;
        throw new FluxerMappingException("The destination REST entity belongs to another client.");
    }
}

internal enum FluxerEntityTransport { Automatic, Rest, Socket }
