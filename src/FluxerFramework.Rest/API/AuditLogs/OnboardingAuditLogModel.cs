using FluxerFramework.Rest;

namespace FluxerFramework.API.AuditLogs;

internal class OnboardingAuditLogModel : IAuditLogInfoModel
{
    [JsonField("default_channel_ids")]
    public ulong[] DefaultChannelIds { get; set; }

    [JsonField("prompts")]
    public GuildOnboardingPrompt[] Prompts { get; set; }

    [JsonField("enabled")]
    public bool? Enabled { get; set; }
}
