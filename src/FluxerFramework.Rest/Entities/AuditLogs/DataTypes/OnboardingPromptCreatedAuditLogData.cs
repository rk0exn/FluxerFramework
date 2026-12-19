using FluxerFramework.API.AuditLogs;

using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest;

/// <summary>
///     Contains a piece of audit log data related to an onboarding prompt creation.
/// </summary>
public class OnboardingPromptCreatedAuditLogData : IAuditLogData
{
    internal OnboardingPromptCreatedAuditLogData(OnboardingPromptInfo data)
    {
        Data = data;
    }

    internal static OnboardingPromptCreatedAuditLogData Create(BaseDiscordClient discord, EntryModel entry, Model log = null)
    {
        var changes = entry.Changes;

        var (_, data) = AuditLogHelper.CreateAuditLogEntityInfo<OnboardingPromptAuditLogModel>(changes, discord);

        return new OnboardingPromptCreatedAuditLogData(new(data, discord));
    }

    /// <summary>
    ///     Gets the onboarding prompt information after the changes.
    /// </summary>
    OnboardingPromptInfo Data { get; set; }
}
