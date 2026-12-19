namespace FluxerFramework.Interop;

/// <summary>Resolves explicitly mapped guild assets through the target Fluxer client.</summary>
public static class FluxerGuildAssetConversionExtensions
{
    /// <summary>
    /// Resolves the mapped guild emote. Discord's GuildEmote does not expose a guild ID,
    /// so the caller must supply the correct source guild ID.
    /// </summary>
    public static async Task<FluxerFramework.GuildEmote> ToFluxer(this Discord.GuildEmote value,
        ulong sourceGuildId, FluxerFramework.IDiscordClient client, IFluxerGuildAssetIdMapping mapping,
        FluxerFramework.CacheMode mode = FluxerFramework.CacheMode.AllowDownload, FluxerFramework.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(mapping);
        if (sourceGuildId == 0) throw new ArgumentOutOfRangeException(nameof(sourceGuildId));
        if (value.Id == 0) throw new FluxerMappingException("The source emote ID is invalid.");
        var token = options?.CancelToken ?? CancellationToken.None;
        var guildId = await mapping.MapGuildAsync(sourceGuildId, token).ConfigureAwait(false);
        var emoteId = await mapping.MapEmoteAsync(sourceGuildId, value.Id, token).ConfigureAwait(false);
        if (guildId is not > 0 || emoteId is not > 0)
            throw new FluxerMappingException("A guild or emote mapping is missing.");
        var guild = await client.GetGuildAsync(guildId.Value, mode, options).ConfigureAwait(false);
        if (guild is null || guild.Id != guildId.Value)
            throw new FluxerMappingException("The mapped Fluxer guild could not be resolved.");
        var result = await guild.GetEmoteAsync(emoteId.Value, options).ConfigureAwait(false);
        if (result is null || result.Id != emoteId.Value)
            throw new FluxerMappingException("The mapped Fluxer emote could not be resolved in that guild.");
        return result;
    }

    /// <summary>Resolves the mapped custom sticker and checks its target guild.</summary>
    public static async Task<FluxerFramework.ICustomSticker> ToFluxer(this Discord.ICustomSticker value,
        FluxerFramework.IDiscordClient client, IFluxerGuildAssetIdMapping mapping,
        FluxerFramework.CacheMode mode = FluxerFramework.CacheMode.AllowDownload, FluxerFramework.RequestOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(mapping);
        if (value.Guild is null) throw new FluxerMappingException("The source sticker has no guild.");
        var sourceGuildId = value.Guild.Id;
        if (sourceGuildId == 0 || value.Id == 0)
            throw new FluxerMappingException("The source guild or sticker ID is invalid.");
        var token = options?.CancelToken ?? CancellationToken.None;
        var guildId = await mapping.MapGuildAsync(sourceGuildId, token).ConfigureAwait(false);
        var stickerId = await mapping.MapStickerAsync(sourceGuildId, value.Id, token).ConfigureAwait(false);
        if (guildId is not > 0 || stickerId is not > 0)
            throw new FluxerMappingException("A guild or sticker mapping is missing.");
        var guild = await client.GetGuildAsync(guildId.Value, mode, options).ConfigureAwait(false);
        if (guild is null || guild.Id != guildId.Value)
            throw new FluxerMappingException("The mapped Fluxer guild could not be resolved.");
        var result = await guild.GetStickerAsync(stickerId.Value, mode, options).ConfigureAwait(false);
        if (result is null || result.Id != stickerId.Value || result.Guild?.Id != guildId.Value)
            throw new FluxerMappingException("The mapped Fluxer sticker could not be resolved in that guild.");
        return result;
    }
}
