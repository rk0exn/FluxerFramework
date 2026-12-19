using DS = Discord.WebSocket;
using FS = FluxerFramework.WebSocket;

namespace FluxerFramework.Interop;

/// <summary>Separate target cache-value, identity and download operations. The source downloader is never used.</summary>
public sealed class FluxerTargetCacheBinding<TSource, TTarget>
    where TSource : class, Discord.IEntity<ulong> where TTarget : class, FluxerFramework.IEntity<ulong>
{
    public required Func<TSource, TTarget> CachedValue { get; init; }
    public required Func<ulong, ulong> Id { get; init; }
    public required Func<ulong, Task<TTarget>> Download { get; init; }
    internal FluxerFramework.Cacheable<TTarget, ulong> Copy(Discord.Cacheable<TSource, ulong> source)
    {
        ArgumentNullException.ThrowIfNull(CachedValue); ArgumentNullException.ThrowIfNull(Id); ArgumentNullException.ThrowIfNull(Download);
        var id = Id(source.Id);
        if (source.Id != 0 && id == 0) throw new FluxerMappingException("The target cached-resource identity is invalid.");
        var original = source.Value;
        var value = original is null ? null : CachedValue(original) ?? throw new FluxerMappingException("The target cache-value mapper returned null.");
        if (value is not null && value.Id != id) throw new FluxerMappingException("The target cache value has a different identity from its cache wrapper.");
        var downloader = Download;
        return new(value!, id, source.HasValue, async () =>
        {
            var task = downloader(id) ?? throw new FluxerMappingException("The target cache downloader returned a null task.");
            var downloaded = await task.ConfigureAwait(false);
            if (downloaded is null || downloaded.Id != id) throw new FluxerMappingException("The target downloader returned no resource or another resource identity.");
            return downloaded;
        });
    }
}

public sealed class FluxerAutoModActionSnapshotBinding
{
    public required FluxerTargetCacheBinding<Discord.IAutoModRule, FluxerFramework.IAutoModRule> Rule { get; init; }
    public required FluxerTargetCacheBinding<DS.SocketGuildUser, FS.SocketGuildUser> User { get; init; }
    public required FluxerTargetCacheBinding<DS.ISocketMessageChannel, FS.ISocketMessageChannel> Channel { get; init; }
    public required FluxerTargetCacheBinding<Discord.IUserMessage, FluxerFramework.IUserMessage> Message { get; init; }
    public required Func<ulong, ulong> AlertMessageId { get; init; }
}

public static class FluxerAutoModActionSnapshotConversionExtensions
{
    public static FS.AutoModActionExecutedData ToFluxer(this DS.AutoModActionExecutedData value, FluxerAutoModActionSnapshotBinding binding)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(binding);
        ArgumentNullException.ThrowIfNull(binding.Rule); ArgumentNullException.ThrowIfNull(binding.User);
        ArgumentNullException.ThrowIfNull(binding.Channel); ArgumentNullException.ThrowIfNull(binding.Message);
        ArgumentNullException.ThrowIfNull(binding.AlertMessageId);
        var alert = value.AlertMessageId == 0 ? 0 : binding.AlertMessageId(value.AlertMessageId);
        if (value.AlertMessageId != 0 && alert == 0) throw new FluxerMappingException("The target alert-message identity is invalid.");
        return new(binding.Rule.Copy(value.Rule), value.TriggerType.ToFluxer(), binding.User.Copy(value.User), binding.Channel.Copy(value.Channel),
            value.Message.HasValue ? binding.Message.Copy(value.Message.Value) : null, alert, value.Content, value.MatchedContent, value.MatchedKeyword);
    }
}
