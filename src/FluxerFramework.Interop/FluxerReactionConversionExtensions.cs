using DS = Discord.WebSocket;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>Copies reaction event values with explicit mappings for their entity references and identities.</summary>
public static class FluxerReactionConversionExtensions
{
    public static FluxerFramework.Rest.RestReaction ToFluxer(this Discord.Rest.RestReaction value)
        => value.ToFluxer(static emote => emote.ToFluxer());

    public static FluxerFramework.Rest.RestReaction ToFluxer(this Discord.Rest.RestReaction value,
        Func<Discord.IEmote, FluxerFramework.IEmote> mapEmote)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapEmote);
        return new(MapEmote(value.Emote, mapEmote), value.Count, value.Me, value.BurstCount, value.NormalCount,
            value.BurstColors?.Select(static color => color.ToFluxer()).ToArray()!, value.MeBurst);
    }

    public static FluxerFramework.IReaction ToFluxer(this Discord.IReaction value,
        Func<DS.SocketReaction, FS.SocketReaction>? mapSocket = null, Func<Discord.IReaction, FluxerFramework.IReaction>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.GetType() == typeof(Discord.Rest.RestReaction)) return ((Discord.Rest.RestReaction)value).ToFluxer();
        if (value.GetType() == typeof(DS.SocketReaction) && mapSocket is not null)
            return mapSocket((DS.SocketReaction)value) ?? throw new FluxerMappingException("The socket reaction mapper returned null.");
        return mapCustom is not null ? mapCustom(value) ?? throw new FluxerMappingException("The reaction mapper returned null.")
            : throw new NotSupportedException("Socket reactions require entity mappings; custom reaction implementations require an explicit mapper.");
    }

    /// <summary>Copies all event state using explicit destination identity and entity mappings.</summary>
    public static FS.SocketReaction ToFluxer(this DS.SocketReaction value,
        Func<DS.ISocketMessageChannel, FS.ISocketMessageChannel> mapChannel,
        Func<ulong, ulong> mapMessageId, Func<ulong, ulong> mapUserId,
        Func<DS.SocketUserMessage, FS.SocketUserMessage> mapMessage,
        Func<Discord.IUser, FluxerFramework.IUser> mapUser, Func<Discord.IEmote, FluxerFramework.IEmote>? mapEmote = null)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapChannel);
        ArgumentNullException.ThrowIfNull(mapMessageId);
        ArgumentNullException.ThrowIfNull(mapUserId);
        ArgumentNullException.ThrowIfNull(mapMessage);
        ArgumentNullException.ThrowIfNull(mapUser);
        var channel = value.Channel is null ? null! : mapChannel(value.Channel)
            ?? throw new FluxerMappingException("The reaction channel mapper returned null.");
        var messageId = mapMessageId(value.MessageId);
        var userId = mapUserId(value.UserId);
        var message = value.Message.ToFluxer(source => source is null ? null! : mapMessage(source)
            ?? throw new FluxerMappingException("The reaction message mapper returned null."));
        var user = value.User.ToFluxer(source => source is null ? null! : mapUser(source)
            ?? throw new FluxerMappingException("The reaction user mapper returned null."));
        if (message.IsSpecified && message.Value is not null &&
            (message.Value.Id != messageId || !ReferenceEquals(message.Value.Channel, channel)))
            throw new FluxerMappingException("The mapped reaction message has a different identity or channel.");
        if (user.IsSpecified && user.Value is not null && user.Value.Id != userId)
            throw new FluxerMappingException("The mapped reaction user has a different identity.");
        return new(channel, messageId, message, userId, user, MapEmote(value.Emote, mapEmote ?? (static emote => emote.ToFluxer())),
            value.IsBurst, value.BurstColors?.Select(static color => color.ToFluxer()).ToArray()!, value.ReactionType.ToFluxer());
    }

    public static async Task<FluxerFramework.IReaction> ToFluxer(this Discord.IReaction value, FluxerEntityConversionContext context)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(context);
        context.Token.ThrowIfCancellationRequested();
        if (value.GetType() == typeof(DS.SocketReaction)) return await ((DS.SocketReaction)value).ToFluxer(context).ConfigureAwait(false);
        if (value.GetType() == typeof(Discord.Rest.RestReaction))
        {
            var emote = await ResolveEmote(value.Emote, context, context.SourceGuildId).ConfigureAwait(false);
            return ((Discord.Rest.RestReaction)value).ToFluxer(_ => emote);
        }
        throw new NotSupportedException("A custom reaction requires an explicit mapper.");
    }

    public static async Task<FS.SocketReaction> ToFluxer(this DS.SocketReaction value, FluxerEntityConversionContext context)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(context);
        context.Token.ThrowIfCancellationRequested();
        if (value.Channel is null) throw new FluxerMappingException("A socket reaction needs its source channel to resolve destination identities.");
        if (value.Message.IsSpecified && value.Message.Value is not null &&
            (value.Message.Value.Id != value.MessageId || value.Message.Value.Channel?.Id != value.Channel.Id))
            throw new FluxerMappingException("The source reaction message has a different identity or channel.");
        if (value.User.IsSpecified && value.User.Value is not null && value.User.Value.Id != value.UserId)
            throw new FluxerMappingException("The source reaction user has a different identity.");
        var channel = await value.Channel.ToFluxer(context).ConfigureAwait(false);
        var messageId = FluxerEntityConversionContext.Require(await context.Ids.MapMessageAsync(value.Channel.Id, value.MessageId, context.Token).ConfigureAwait(false));
        var userId = FluxerEntityConversionContext.Require(await context.Ids.MapUserAsync(value.UserId, context.Token).ConfigureAwait(false));
        FS.SocketUserMessage? message = value.Message.IsSpecified && value.Message.Value is not null
            ? await value.Message.Value.ToFluxer(context).ConfigureAwait(false) : null;
        FluxerFramework.IUser? user = value.User.IsSpecified && value.User.Value is not null
            ? await value.User.Value.ToFluxer(context).ConfigureAwait(false) : null;
        var emote = await ResolveEmote(value.Emote, context,
            (value.Channel as Discord.IGuildChannel)?.GuildId ?? context.SourceGuildId).ConfigureAwait(false);
        context.Token.ThrowIfCancellationRequested();
        return value.ToFluxer(_ => channel, _ => messageId, _ => userId, _ => message!, _ => user!, _ => emote);
    }

    private static FluxerFramework.IEmote MapEmote(Discord.IEmote? value, Func<Discord.IEmote, FluxerFramework.IEmote> map)
        => value is null ? null! : map(value) ?? throw new FluxerMappingException("The reaction emote mapper returned null.");

    private static async Task<FluxerFramework.IEmote> ResolveEmote(Discord.IEmote? source, FluxerEntityConversionContext context, ulong? sourceGuildId)
    {
        if (source is null) return null!;
        if (source.GetType() == typeof(Discord.Emoji)) return ((Discord.Emoji)source).ToFluxer();
        if (source is not Discord.Emote emote || (source.GetType() != typeof(Discord.Emote) && source.GetType() != typeof(Discord.GuildEmote)))
            throw new NotSupportedException("A custom reaction emote requires an explicit mapper.");
        if (sourceGuildId is not > 0 || context.Ids is not IFluxerGuildAssetIdMapping assets)
            throw new FluxerMappingException("Custom reaction emotes require a source guild scope and an explicit guild asset identity map.");
        var guild = await FluxerEntityResolver.Guild(sourceGuildId.Value, context, context.Client).ConfigureAwait(false);
        var id = FluxerEntityConversionContext.Require(await assets.MapEmoteAsync(sourceGuildId.Value, emote.Id, context.Token).ConfigureAwait(false));
        var target = await guild.GetEmoteAsync(id, context.Options).ConfigureAwait(false);
        context.Token.ThrowIfCancellationRequested();
        return target is not null && target.Id == id ? target : throw FluxerEntityResolver.Missing();
    }
}
