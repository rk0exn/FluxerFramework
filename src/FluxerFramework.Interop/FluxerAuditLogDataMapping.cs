namespace FluxerFramework.Interop;

/// <summary>
/// Resolves original audit-log entity references to caller-owned target entities.
/// Historical IDs remain snapshot values; these mappings replace live references.
/// Null references are preserved without invoking a mapper. Non-null inputs require non-null outputs.
/// </summary>
public sealed class FluxerAuditLogDataMapping
{
    public Func<Discord.IUser, FluxerFramework.IUser>? User { get; init; }
    public Func<Discord.IIntegration, FluxerFramework.IIntegration>? Integration { get; init; }
    public Func<Discord.IThreadChannel, FluxerFramework.IThreadChannel>? Thread { get; init; }
    public Func<Discord.IWebhook, FluxerFramework.IWebhook>? Webhook { get; init; }
    public Func<Discord.IGuildScheduledEvent, FluxerFramework.IGuildScheduledEvent>? ScheduledEvent { get; init; }
    public Func<Discord.IApplicationCommand, FluxerFramework.IApplicationCommand>? ApplicationCommand { get; init; }
    public Func<Discord.IAutoModRule, FluxerFramework.IAutoModRule>? AutoModRule { get; init; }
    public Func<Discord.IEmote, FluxerFramework.IEmote>? Emote { get; init; }
    public Func<Discord.IGuildOnboardingPrompt, FluxerFramework.IGuildOnboardingPrompt>? OnboardingPrompt { get; init; }
    public Func<Discord.IGuildOnboardingPromptOption, FluxerFramework.IGuildOnboardingPromptOption>? OnboardingOption { get; init; }
    public FluxerSocketAuditLogMapping? Socket { get; init; }

    /// <summary>Maps unsupported audit data and subclasses whose additional state cannot be inferred.</summary>
    public Func<Discord.IAuditLogData, FluxerFramework.IAuditLogData>? CustomData { get; init; }
}

