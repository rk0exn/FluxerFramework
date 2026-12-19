using FR = FluxerFramework.Rest;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>
/// Mappings for detached interaction data. Primitive IDs remain detached values unless an explicit
/// field mapping is supplied. Live references and mutable application values require explicit mappings.
/// </summary>
public sealed class FluxerInteractionDataMapping
{
    public FR.BaseDiscordClient? Client { get; }
    public Func<object, object>? Value { get; init; }
    public Func<Discord.IUser, FluxerFramework.IUser>? User { get; init; }
    public Func<Discord.IGuildUser, FluxerFramework.IGuildUser>? Member { get; init; }
    public Func<Discord.IChannel, FluxerFramework.IChannel>? Channel { get; init; }
    public Func<Discord.IRole, FluxerFramework.IRole>? Role { get; init; }
    public Func<Discord.IMessage, FluxerFramework.IMessage>? Message { get; init; }
    public Func<Discord.IAttachment, FluxerFramework.IAttachment>? Attachment { get; init; }
    public Func<ulong, ulong>? CommandId { get; init; }
    /// <summary>Explicit mapping for resource selector IDs and attachment IDs stored as strings.</summary>
    public Func<Discord.ComponentType, string, string>? SelectionValue { get; init; }
    public ulong? GuildId { get; init; }

    public FluxerInteractionDataMapping(FR.BaseDiscordClient? client = null) => Client = client;

    internal FR.DiscordRestClient RestClient => Client as FR.DiscordRestClient ?? (Client as FS.BaseSocketClient)?.Rest
        ?? throw new FluxerMappingException("A destination REST client is required to construct REST interaction data.");
    internal FS.DiscordSocketClient SocketClient => Client as FS.DiscordSocketClient
        ?? throw new FluxerMappingException("A destination single socket client is required to construct socket interaction data.");

    internal object? MapValue(object? source) => source switch
    {
        null => null,
        Discord.IGuildUser member => MapMember(member),
        Discord.IUser user => MapUser(user),
        Discord.IChannel channel => MapChannel(channel),
        Discord.IRole role => MapRole(role),
        Discord.IMessage message => MapMessage(message),
        Discord.IAttachment attachment => MapAttachment(attachment),
        _ => FluxerResultValueMapping.Map(source, Value)
    };
    internal FluxerFramework.IUser MapUser(Discord.IUser source)
    {
        if (source is null) return null!;
        var target = source is Discord.IGuildUser member && Member is not null
            ? Need(member, Member, "member") : Need(source, User, "user");
        if (source is Discord.IGuildUser && target is not FluxerFramework.IGuildUser)
            throw new FluxerMappingException("The user mapper did not preserve the guild member type.");
        return Check(target);
    }
    internal FluxerFramework.IGuildUser MapMember(Discord.IGuildUser source)
        => Member is not null ? Check(Need(source, Member, "member")) : MapUser(source) as FluxerFramework.IGuildUser
           ?? throw new FluxerMappingException("The mapped user does not preserve the guild member type.");
    internal FluxerFramework.IChannel MapChannel(Discord.IChannel source) => Check(Need(source, Channel, "channel"));
    internal FluxerFramework.IRole MapRole(Discord.IRole source) => Check(Need(source, Role, "role"));
    internal FluxerFramework.IMessage MapMessage(Discord.IMessage source) => Check(Need(source, Message, "message"));
    internal FluxerFramework.IAttachment MapAttachment(Discord.IAttachment source) => Need(source, Attachment, "attachment");

    private T Check<T>(T target) where T : class
    {
        if (target is null) return null!;
        var guild = FluxerEntityResolver.TargetGuildId(target);
        if (GuildId.HasValue && guild.HasValue && GuildId != guild)
            throw new FluxerMappingException("The nested interaction data reference belongs to another guild.");
        if (Client is not null)
            new FluxerEntityConversionContext(Client, new FluxerIdMap(new Dictionary<ulong, ulong>(), new Dictionary<ulong, ulong>(),
                new Dictionary<ulong, ulong>(), new Dictionary<(ulong, ulong), ulong>())).CheckOwner(target, Client, GuildId ?? guild);
        return target;
    }

    internal string MapSelection(Discord.ComponentType type, string source)
    {
        if (source is null) return null!;
        if (SelectionValue is not null)
            return SelectionValue(type, source) ?? throw new FluxerMappingException("The selection value mapper returned null.");
        if (type is Discord.ComponentType.UserSelect or Discord.ComponentType.RoleSelect or Discord.ComponentType.ChannelSelect or
            Discord.ComponentType.MentionableSelect or Discord.ComponentType.FileUpload)
            throw new NotSupportedException("Resource selector values require an explicit destination ID mapping.");
        return source;
    }

    internal static TTarget Need<TSource, TTarget>(TSource source, Func<TSource, TTarget>? mapper, string kind)
        where TSource : class where TTarget : class
    {
        if (source is null) return null!;
        if (mapper is null) throw new NotSupportedException($"An explicit {kind} mapper is required for a live interaction data reference.");
        return mapper(source) ?? throw new FluxerMappingException($"The {kind} mapper returned null.");
    }
    internal static T NeedType<T>(object? value) where T : class
        => value is null ? null! : value as T ?? throw new FluxerMappingException("The nested mapper returned an incompatible concrete REST/socket object.");
}
