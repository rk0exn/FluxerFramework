using static Fluxer.Interop.FluxerManagementPropertiesConversionExtensions;

namespace Fluxer.Interop;

/// <summary>Copies detached resource data and containers with explicit entity mapping.</summary>
public static class FluxerDataContainerConversionExtensions
{
    public static Fluxer.SKU ToFluxer(this Discord.SKU value)
        => new(value.Id, value.Type.ToFluxer(), value.ApplicationId, value.Name, value.Slug, value.Flags.ToFluxer());

    public static Fluxer.PrimaryGuild ToFluxer(this Discord.PrimaryGuild value)
        => new(value.GuildId, value.IdentityEnabled, value.Tag, value.BadgeHash);

    public static Fluxer.BotGateway ToFluxer(this Discord.BotGateway value)
    {
        ConversionGuard.Exact(value);
        return new() { Url = value.Url, Shards = value.Shards, SessionStartLimit = value.SessionStartLimit?.ToFluxer()! };
    }

    public static Fluxer.SessionStartLimit ToFluxer(this Discord.SessionStartLimit value)
    {
        ConversionGuard.Exact(value);
        return new() { Total = value.Total, Remaining = value.Remaining, ResetAfter = value.ResetAfter, MaxConcurrency = value.MaxConcurrency };
    }

    public static Fluxer.TargetUsersJobStatus ToFluxer(this Discord.TargetUsersJobStatus value)
        => new(value.Status.ToFluxer(), value.TotalUsers, value.ProcessedUsers, value.CreatedAt, value.CompletedAt, value.ErrorMessage);

    public static Fluxer.GuildProductPurchase ToFluxer(this Discord.GuildProductPurchase value)
        => new(value.ListingId, value.ProductName);

    public static Fluxer.PurchaseNotification ToFluxer(this Discord.PurchaseNotification value)
        => new(value.Type.ToFluxer(), value.ProductPurchase?.ToFluxer());

    public static Fluxer.ApplicationCommandPermission ToFluxer(this Discord.ApplicationCommandPermission value)
    {
        ConversionGuard.Exact(value);
        return new(value.TargetId, value.TargetType.ToFluxer(), value.Permission);
    }

    public static Fluxer.GuildApplicationCommandPermission ToFluxer(this Discord.GuildApplicationCommandPermission value)
    {
        ConversionGuard.Exact(value);
        return new(value.CommandId, value.ApplicationId, value.GuildId,
            value.Permissions.Select(static permission => permission?.ToFluxer()!).ToArray());
    }

    public static Fluxer.MessageSnapshot ToFluxer(this Discord.MessageSnapshot value, Func<Discord.IMessage, Fluxer.IMessage> mapMessage)
    {
        ArgumentNullException.ThrowIfNull(mapMessage);
        return new(MapReference(value.Message, mapMessage));
    }

    public static Fluxer.MessageResolvedData ToFluxer(this Discord.MessageResolvedData value,
        Func<Discord.IUser, Fluxer.IUser> mapUser, Func<Discord.IGuildUser, Fluxer.IGuildUser> mapMember,
        Func<Discord.IRole, Fluxer.IRole> mapRole, Func<Discord.IChannel, Fluxer.IChannel> mapChannel)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapUser);
        ArgumentNullException.ThrowIfNull(mapMember);
        ArgumentNullException.ThrowIfNull(mapRole);
        ArgumentNullException.ThrowIfNull(mapChannel);
        return new(value.Users?.Select(user => MapReference(user, mapUser)).ToArray()!,
            value.Members?.Select(member => MapReference(member, mapMember)).ToArray()!,
            value.Roles?.Select(role => MapReference(role, mapRole)).ToArray()!,
            value.Channels?.Select(channel => MapReference(channel, mapChannel)).ToArray()!);
    }

    public static Fluxer.Tag<TTarget> ToFluxer<TSource, TTarget>(this Discord.Tag<TSource> value, Func<TSource, TTarget> mapValue)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapValue);
        return new(value.Type.ToFluxer(), value.Index, value.Length, value.Key, mapValue(value.Value));
    }

    public static Fluxer.MessageInteraction<TTarget> ToFluxer<TSource, TTarget>(this Discord.MessageInteraction<TSource> value,
        Func<TSource, TTarget> mapUser) where TSource : Discord.IUser where TTarget : Fluxer.IUser
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapUser);
        var user = value.User is null ? default! : mapUser(value.User);
        if (value.User is not null && user is null)
            throw new FluxerMappingException("The user mapper returned null for a specified interaction user.");
        return new(value.Id, value.Type.ToFluxer(), value.Name, user);
    }

    public static Fluxer.StickerPack<TTarget> ToFluxer<TSource, TTarget>(this Discord.StickerPack<TSource> value,
        Func<TSource, TTarget> mapSticker) where TSource : Discord.ISticker where TTarget : Fluxer.ISticker
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapSticker);
        return new(value.Name, value.Id, value.SkuId, value.CoverStickerId, value.Description, value.BannerAssetId,
            value.Stickers.Select(sticker => MapSticker(sticker, mapSticker)).ToArray());
    }

    private static TTarget MapSticker<TSource, TTarget>(TSource value, Func<TSource, TTarget> mapSticker)
        where TSource : Discord.ISticker where TTarget : Fluxer.ISticker
    {
        if (value is null)
            return default!;
        var result = mapSticker(value);
        return result is null ? throw new FluxerMappingException("The sticker mapper returned null for a specified sticker.") : result;
    }
}
