namespace FluxerFramework.Interop;

/// <summary>
/// Converts detached values. Snowflake IDs, permission bits, and URLs are copied,
/// not mapped to a different Fluxer instance.
/// </summary>
public static class FluxerValueConversionExtensions
{
    public static FluxerFramework.RoleColors ToFluxer(this Discord.RoleColors value)
        => new(value.PrimaryColor.ToFluxer(), value.SecondaryColor?.ToFluxer(), value.TertiaryColor?.ToFluxer());

    public static FluxerFramework.TimestampTag ToFluxer(this Discord.TimestampTag value)
        => new(value.Time, value.Style?.ToFluxer());

    public static FluxerFramework.Overwrite ToFluxer(this Discord.Overwrite value)
        => new(value.TargetId, value.TargetType.ToFluxer(), value.Permissions.ToFluxer());

    public static FluxerFramework.LogMessage ToFluxer(this Discord.LogMessage value)
        => new(value.Severity.ToFluxer(), value.Source, value.Message, value.Exception);

    public static FluxerFramework.Audio.RTPFrame ToFluxer(this Discord.Audio.RTPFrame value)
        => new(value.Sequence, value.Timestamp, value.Payload is null ? null! : (byte[])value.Payload.Clone(), value.Missed);

    public static FluxerFramework.CheckboxGroupOptionProperties ToFluxer(this Discord.CheckboxGroupOptionProperties value)
        => new(value.Value, value.Label, value.Description, value.DefaultState);

    public static FluxerFramework.RadioGroupOptionProperties ToFluxer(this Discord.RadioGroupOptionProperties value)
        => new(value.Value, value.Label, value.Description, value.IsDefault);

    public static FluxerFramework.UnfurledMediaItemProperties ToFluxer(this Discord.UnfurledMediaItemProperties value)
        => new(value.Url);

    public static FluxerFramework.MediaGalleryItemProperties ToFluxer(this Discord.MediaGalleryItemProperties value)
        => new(value.Media.ToFluxer(), value.Description, value.IsSpoiler);

    public static FluxerFramework.ForumTagBuilder ToFluxer(this Discord.ForumTagBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { Id = value.Id, Name = value.Name, Emoji = value.Emoji?.ToFluxer(), IsModerated = value.IsModerated };
    }

    public static FluxerFramework.ForumTagProperties ToFluxer(this Discord.ForumTagProperties value)
    {
        ConversionGuard.Exact(value);
        return new FluxerFramework.ForumTagProperties(value.Id, value.Name, value.Emoji?.ToFluxer(), value.IsModerated);
    }

    public static FluxerFramework.IForumTag ToFluxer(this Discord.IForumTag value) => value switch
    {
        Discord.ForumTagProperties properties => properties.ToFluxer(),
        Discord.ForumTag tag => tag.ToFluxer(),
        null => throw new ArgumentNullException(nameof(value)),
        _ => throw new NotSupportedException($"Unsupported Discord forum tag: {value.GetType().FullName}.")
    };

    public static FluxerFramework.ForumTag ToFluxer(this Discord.ForumTag value)
    {
        ulong? emojiId = null;
        string? emojiName = null;
        switch (value.Emoji)
        {
            case null: break;
            case Discord.Emoji emoji:
                ConversionGuard.Exact(emoji);
                if (emoji.Name is null)
                    throw new NotSupportedException("A forum tag emoji with a null name cannot be preserved.");
                emojiName = emoji.Name;
                break;
            case Discord.Emote emote:
                ConversionGuard.Exact(emote);
                if (emote.Id == 0 || emote.Name is not null || emote.Animated || emote.User is not null)
                    throw new NotSupportedException("The forum tag contains emote state that cannot be preserved.");
                emojiId = emote.Id;
                break;
            default:
                throw new NotSupportedException("The forum tag contains an unsupported emote type.");
        }
        return new FluxerFramework.ForumTag(value.Id, value.Name, emojiId, emojiName, value.IsModerated);
    }

    public static FluxerFramework.ReorderChannelProperties ToFluxer(this Discord.ReorderChannelProperties value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.Position);
    }

    public static FluxerFramework.ReorderRoleProperties ToFluxer(this Discord.ReorderRoleProperties value)
    {
        ConversionGuard.Exact(value);
        return new(value.Id, value.Position);
    }

    public static FluxerFramework.RecurrenceRuleByNWeekdayProperties ToFluxer(this Discord.RecurrenceRuleByNWeekdayProperties value)
    {
        ConversionGuard.Exact(value);
        return new(value.Week, value.Day.ToFluxer());
    }

    public static FluxerFramework.PollMediaProperties ToFluxer(this Discord.PollMediaProperties value)
    {
        ConversionGuard.Exact(value);
        return new() { Text = value.Text, Emoji = value.Emoji?.ToFluxer()! };
    }

    public static FluxerFramework.PollProperties ToFluxer(this Discord.PollProperties value)
    {
        ConversionGuard.Exact(value);
        return new()
        {
            Question = value.Question?.ToFluxer()!,
            Answers = value.Answers?.Select(static answer => answer?.ToFluxer()!).ToList()!,
            Duration = value.Duration,
            AllowMultiselect = value.AllowMultiselect,
            LayoutType = value.LayoutType.ToFluxer()
        };
    }
}
