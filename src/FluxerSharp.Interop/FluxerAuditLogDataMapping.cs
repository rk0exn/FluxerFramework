namespace Fluxer.Interop;

/// <summary>
/// Resolves original audit-log entity references to caller-owned target entities.
/// Historical IDs remain snapshot values; these mappings replace live references.
/// Null references are preserved without invoking a mapper. Non-null inputs require non-null outputs.
/// </summary>
public sealed class FluxerAuditLogDataMapping
{
    public Func<Discord.IUser, Fluxer.IUser>? User { get; init; }
    public Func<Discord.IIntegration, Fluxer.IIntegration>? Integration { get; init; }
    public Func<Discord.IThreadChannel, Fluxer.IThreadChannel>? Thread { get; init; }
    public Func<Discord.IWebhook, Fluxer.IWebhook>? Webhook { get; init; }
    public Func<Discord.IGuildScheduledEvent, Fluxer.IGuildScheduledEvent>? ScheduledEvent { get; init; }
    public Func<Discord.IApplicationCommand, Fluxer.IApplicationCommand>? ApplicationCommand { get; init; }
    public Func<Discord.IAutoModRule, Fluxer.IAutoModRule>? AutoModRule { get; init; }
    public Func<Discord.IEmote, Fluxer.IEmote>? Emote { get; init; }
    public Func<Discord.IGuildOnboardingPrompt, Fluxer.IGuildOnboardingPrompt>? OnboardingPrompt { get; init; }
    public Func<Discord.IGuildOnboardingPromptOption, Fluxer.IGuildOnboardingPromptOption>? OnboardingOption { get; init; }
    public FluxerSocketAuditLogMapping? Socket { get; init; }

    /// <summary>Maps unsupported audit data and subclasses whose additional state cannot be inferred.</summary>
    public Func<Discord.IAuditLogData, Fluxer.IAuditLogData>? CustomData { get; init; }
}

