namespace FluxerFramework.Interop;

/// <summary>Copies the remaining detached public wire DTOs and stateless converter values.</summary>
public static class FluxerSmallDtoConversionExtensions
{
    public static FluxerFramework.API.GuildScheduledEventRecurrenceRule ToFluxer(this Discord.API.GuildScheduledEventRecurrenceRule value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            StartAt = value.StartAt, EndAt = value.EndAt, Frequency = value.Frequency.ToFluxer(), Interval = value.Interval,
            ByWeekday = value.ByWeekday?.Select(static day => day.ToFluxer()).ToArray()!,
            ByNWeekday = value.ByNWeekday?.Select(static day => day?.ToFluxer()!).ToArray()!,
            ByMonth = value.ByMonth?.Select(static month => month.ToFluxer()).ToArray()!,
            ByMonthDay = value.ByMonthDay?.ToArray()!, ByYearDay = value.ByYearDay?.ToArray()!, Count = value.Count
        };
    }

    public static FluxerFramework.API.GuildScheduledEventRecurrenceRuleByNWeekday ToFluxer(this Discord.API.GuildScheduledEventRecurrenceRuleByNWeekday value)
    {
        ConversionGuard.Exact(value);
        return new() { WeekNumber = value.WeekNumber, Day = value.Day.ToFluxer() };
    }

    /// <summary>Copies voice resume parameters as data. This does not authorize or resume a destination connection.</summary>
    public static FluxerFramework.API.Voice.ResumeParams ToFluxer(this Discord.API.Voice.ResumeParams value)
    {
        ConversionGuard.Exact(value);
        return new() { ServerId = value.ServerId, SessionId = value.SessionId, Token = value.Token };
    }

    public static FluxerFramework.Net.Converters.UnixTimestampConverter ToFluxer(this Discord.Net.Converters.UnixTimestampConverter value)
    {
        ConversionGuard.Exact(value);
        return new();
    }

    public static FluxerFramework.WebSocket.GatewayReconnectException ToFluxer(this Discord.WebSocket.GatewayReconnectException value)
    {
        ConversionGuard.Exact(value);
        return FluxerExceptionConversionExtensions.CopyDetails(value, new FluxerFramework.WebSocket.GatewayReconnectException(value.Message, value));
    }

    public static FluxerFramework.Rest.BadSignatureException ToFluxer(this Discord.Rest.BadSignatureException value)
    {
        ConversionGuard.Exact(value);
        return FluxerExceptionConversionExtensions.CopyDetails(value, new FluxerFramework.Rest.BadSignatureException(value));
    }

    public static FluxerFramework.Webhook.WebhookMessageProperties ToFluxer(this Discord.Webhook.WebhookMessageProperties value)
        => value.ToFluxer(static attachment => attachment.ToFluxer());

    /// <summary>Copies webhook edits. Returned uploads own the independent streams supplied by the attachment mapper.</summary>
    public static FluxerFramework.Webhook.WebhookMessageProperties ToFluxer(this Discord.Webhook.WebhookMessageProperties value,
        Func<Discord.FileAttachment, FluxerFramework.FileAttachment> convertAttachment)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(convertAttachment);
        return new()
        {
            Content = value.Content.ToFluxer(static content => content),
            Embeds = value.Embeds.ToFluxer(static embeds => (IEnumerable<FluxerFramework.Embed>)embeds?.Select(static embed => embed?.ToFluxer()!).ToArray()!),
            AllowedMentions = value.AllowedMentions.ToFluxer(static mentions => mentions?.ToFluxer()!),
            Components = value.Components.ToFluxer(static components => components?.ToFluxer()!),
            Attachments = value.Attachments.ToFluxer(attachments => CopyAttachments(attachments, convertAttachment)!)
        };
    }

    private static IEnumerable<FluxerFramework.FileAttachment>? CopyAttachments(IEnumerable<Discord.FileAttachment>? source,
        Func<Discord.FileAttachment, FluxerFramework.FileAttachment> mapper)
    {
        if (source is null) return null;
        var result = new List<FluxerFramework.FileAttachment>();
        try
        {
            foreach (var attachment in source) result.Add(mapper(attachment));
            return result.ToArray();
        }
        catch
        {
            foreach (var attachment in result) attachment.Dispose();
            throw;
        }
    }
}
