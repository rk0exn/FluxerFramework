namespace FluxerFramework.Interop;

/// <summary>Resolves capability interfaces to complete destination entities rather than identity snapshots.</summary>
public static class FluxerSmallCapabilityConversionExtensions
{
    public static Task<FluxerFramework.IMentionable> ToFluxer(this Discord.IMentionable value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IMentionable>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IDeletable> ToFluxer(this Discord.IDeletable value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IDeletable>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IUpdateable> ToFluxer(this Discord.IUpdateable value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IUpdateable>(value, context, FluxerEntityTransport.Automatic);

    /// <summary>Uses the dedicated value converter for detached values and the destination context for live entities.</summary>
    public static async Task<FluxerFramework.ISnowflakeEntity> ToFluxer(this Discord.ISnowflakeEntity value,
        FluxerEntityConversionContext context, Func<Discord.ISnowflakeEntity, FluxerFramework.ISnowflakeEntity>? mapDetached = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(context);
        context.Token.ThrowIfCancellationRequested();
        var detached = Detached(value);
        if (detached is FluxerFramework.ISnowflakeEntity target) return target;
        if (IsLive(value))
            return await FluxerEntityResolver.Resolve<FluxerFramework.ISnowflakeEntity>(value, context, FluxerEntityTransport.Automatic).ConfigureAwait(false);
        return mapDetached is not null ? mapDetached(value) ?? throw new FluxerMappingException("The detached entity mapper returned null.")
            : throw new NotSupportedException("This detached or custom entity requires its dedicated converter or an explicit mapper.");
    }

    /// <summary>Preserves full standard entities. Detached values follow their dedicated value converter's ID-copy semantics.</summary>
    public static async Task<FluxerFramework.IEntity<TId>> ToFluxer<TId>(this Discord.IEntity<TId> value,
        FluxerEntityConversionContext context, Func<Discord.IEntity<TId>, FluxerFramework.IEntity<TId>>? mapDetached = null)
        where TId : IEquatable<TId>
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(context);
        context.Token.ThrowIfCancellationRequested();
        var detached = Detached(value);
        if (detached is FluxerFramework.IEntity<TId> target) return target;
        if (IsLive(value))
            return await FluxerEntityResolver.Resolve<FluxerFramework.IEntity<TId>>(value, context, FluxerEntityTransport.Automatic).ConfigureAwait(false);
        return mapDetached is not null ? mapDetached(value) ?? throw new FluxerMappingException("The detached entity mapper returned null.")
            : throw new NotSupportedException("This detached or custom entity requires its dedicated converter or an explicit mapper.");
    }

    private static bool IsLive(object value)
        => value is not Discord.IAuditLogEntry &&
            (value.GetType().Assembly == typeof(Discord.Rest.RestGuild).Assembly ||
             value.GetType().Assembly == typeof(Discord.WebSocket.SocketGuild).Assembly) &&
            value is (Discord.Rest.RestEntity<ulong> or Discord.Rest.RestEntity<string>
                or Discord.WebSocket.SocketEntity<ulong> or Discord.WebSocket.SocketEntity<string>);

    private static object? Detached(object value) => value switch
    {
        Discord.Emote emote => emote.ToFluxer(),
        Discord.SKU sku => sku.ToFluxer(),
        Discord.ForumTag tag => tag.ToFluxer(),
        Discord.PartialGuild guild => guild.ToFluxer(),
        Discord.WelcomeScreenChannel channel => channel.ToFluxer(),
        Discord.WelcomeScreenChannelProperties channel => channel.ToFluxer(),
        _ => null
    };
}
