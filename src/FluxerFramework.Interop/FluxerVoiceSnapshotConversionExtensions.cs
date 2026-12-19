using System.Runtime.CompilerServices;
using DS = Discord.WebSocket;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>An independently obtained target voice grant and its actual owning target guild and client.</summary>
public sealed class FluxerSocketVoiceGrantBinding
{
    public required FS.SocketVoiceServer TargetGrant { get; init; }
    public required FS.SocketGuild TargetGuild { get; init; }
    public required FS.DiscordSocketClient TargetClient { get; init; }
    public required Func<ulong, ulong> GuildId { get; init; }
}

public static class FluxerVoiceSnapshotConversionExtensions
{
    /// <summary>Resolves the actual target REST voice state; its independently established session is retained.</summary>
    public static Task<FluxerFramework.Rest.RestVoiceState> ToFluxer(this Discord.Rest.RestVoiceState value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.Rest.RestVoiceState>(value, context, FluxerEntityTransport.Rest);

    /// <summary>
    /// Copies status as historical metadata. The source session identifier is historical text and does not establish a target voice session.
    /// Supply mapSessionId to select an independently established target session identifier.
    /// </summary>
    public static FluxerFramework.IVoiceState ToFluxer(this Discord.IVoiceState value,
        Func<Discord.IVoiceChannel, FluxerFramework.IVoiceChannel>? mapChannel = null, Func<ulong, ulong>? mapChannelId = null,
        Func<string, string>? mapSessionId = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        var sourceChannel = value.VoiceChannel;
        var channel = sourceChannel is null ? null : mapChannel is null ? throw new NotSupportedException("An explicit target voice channel mapper is required.")
            : mapChannel(sourceChannel) ?? throw new FluxerMappingException("The target voice channel mapper returned null.");
        var id = MapChannelId(value.VoiceChannelId, sourceChannel?.Id, channel?.Id, mapChannelId);
        return new VoiceStateSnapshot(channel, id, MapSession(value.VoiceSessionId, mapSessionId), value.IsSelfMuted, value.IsSelfDeafened,
            value.IsMuted, value.IsDeafened, value.IsSuppressed, value.IsStreaming, value.IsVideoing, value.RequestToSpeakTimestamp);
    }

    /// <summary>Copies historical socket voice status, using only an explicitly mapped target channel and optional independently established session and connection IDs.</summary>
    public static FS.SocketVoiceState ToFluxer(this DS.SocketVoiceState value,
        Func<DS.SocketVoiceChannel, FS.SocketVoiceChannel>? mapChannel = null, Func<ulong, ulong>? mapChannelId = null,
        Func<string, string>? mapSessionId = null, string? targetConnectionId = null)
    {
        var original = value.VoiceChannel;
        var channel = original is null ? null : mapChannel is null ? throw new NotSupportedException("An explicit target socket voice channel mapper is required.")
            : mapChannel(original) ?? throw new FluxerMappingException("The target socket voice channel mapper returned null.");
        var id = MapChannelId(value.VoiceChannelId, original?.Id, channel?.Id, mapChannelId);
        var target = new FS.SocketVoiceState(channel!, value.RequestToSpeakTimestamp, MapSession(value.VoiceSessionId, mapSessionId)!,
            value.IsSelfMuted, value.IsSelfDeafened, value.IsMuted, value.IsDeafened, value.IsSuppressed, value.IsStreaming, value.IsVideoing, targetConnectionId!);
        FluxerVoiceSnapshotAccessors.ChannelId(ref target) = id;
        return target;
    }

    /// <summary>Rebuilds a target grant exclusively from an independently acquired target grant. No source endpoint, token or media key is read.</summary>
    public static FS.SocketVoiceServer ToFluxer(this DS.SocketVoiceServer value, FluxerSocketVoiceGrantBinding binding)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(binding);
        ArgumentNullException.ThrowIfNull(binding.TargetGrant); ArgumentNullException.ThrowIfNull(binding.TargetGuild);
        ArgumentNullException.ThrowIfNull(binding.TargetClient); ArgumentNullException.ThrowIfNull(binding.GuildId);
        var guildId = binding.GuildId(value.Guild.Id);
        var guild = binding.TargetGuild;
        var client = binding.TargetClient;
        var grant = binding.TargetGrant;
        if (guildId == 0 || guild.Id != guildId || grant.Guild.Id != guildId)
            throw new FluxerMappingException("The independently acquired target grant does not match the mapped guild identity.");
        if (!ReferenceEquals(guild.Fluxer, client))
            throw new FluxerMappingException("The selected target guild belongs to a different socket client session.");
        if (grant.Guild.Value is not null && !ReferenceEquals(grant.Guild.Value, guild))
            throw new FluxerMappingException("The target grant cache belongs to a different guild instance or client session.");
        if (grant.Guild.HasValue && grant.Guild.Value is null)
            throw new FluxerMappingException("The target grant claims a cached guild but has no cached guild value.");
        var cache = new FluxerFramework.Cacheable<FluxerFramework.IGuild, ulong>(grant.Guild.Value!, guildId, grant.Guild.HasValue,
            () => ((FluxerFramework.IDiscordClient)client).GetGuildAsync(guildId));
        return new(cache, grant.Endpoint, grant.Token, grant.ChannelId, grant.ConnectionId, grant.E2eeKey)
        {
            Room = grant.Room,
            Shard = grant.Shard
        };
    }

    private static ulong? MapChannelId(ulong? source, ulong? sourceChannel, ulong? targetChannel, Func<ulong, ulong>? map)
    {
        if (sourceChannel.HasValue && source != sourceChannel) throw new FluxerMappingException("The source voice channel and stored channel identity differ.");
        if (!source.HasValue)
        {
            if (targetChannel.HasValue) throw new FluxerMappingException("A target voice channel exists for an absent source channel identity.");
            return null;
        }
        var target = map is null ? targetChannel ?? throw new NotSupportedException("An explicit target voice-channel identity mapper is required.") : map(source.Value);
        if (source.Value != 0 && target == 0 || targetChannel.HasValue && targetChannel != target)
            throw new FluxerMappingException("The mapped voice channel identity does not match the selected target channel.");
        return target;
    }

    private static string? MapSession(string? source, Func<string, string>? map)
        => source is null || map is null ? source : map(source) ?? throw new FluxerMappingException("The target voice session mapper returned null.");

    private sealed record VoiceStateSnapshot(FluxerFramework.IVoiceChannel? VoiceChannel, ulong? VoiceChannelId, string? VoiceSessionId,
        bool IsSelfMuted, bool IsSelfDeafened, bool IsMuted, bool IsDeafened, bool IsSuppressed, bool IsStreaming, bool IsVideoing,
        DateTimeOffset? RequestToSpeakTimestamp) : FluxerFramework.IVoiceState;
}

internal static class FluxerVoiceSnapshotAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<VoiceChannelId>k__BackingField")]
    internal static extern ref ulong? ChannelId(ref FS.SocketVoiceState target);
}
