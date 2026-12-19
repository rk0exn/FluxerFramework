namespace FluxerFramework.Interop;

/// <summary>Copies message edits and upload values, preserving optional fields.</summary>
public static class FluxerMessagePropertiesConversionExtensions
{
    public static FluxerFramework.MessageProperties ToFluxer(this Discord.MessageProperties value)
        => value.ToFluxer(static attachment => attachment.ToFluxer());

    /// <summary>Copies the message edit. The attachment mapper transfers ownership of each returned upload to the result.</summary>
    public static FluxerFramework.MessageProperties ToFluxer(this Discord.MessageProperties value,
        Func<Discord.FileAttachment, FluxerFramework.FileAttachment> convertAttachment)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(convertAttachment);
        return new()
        {
            Content = value.Content.ToFluxer(static content => content),
            Embed = value.Embed.ToFluxer(static embed => embed?.ToFluxer()!),
            Embeds = value.Embeds.ToFluxer(static embeds => embeds?.Select(static embed => embed?.ToFluxer()!).ToArray()!),
            Components = value.Components.ToFluxer(static components => components?.ToFluxer()!),
            Flags = value.Flags.ToFluxer(static flags => flags?.ToFluxer()),
            AllowedMentions = value.AllowedMentions.ToFluxer(static mentions => mentions?.ToFluxer()!),
            Attachments = value.Attachments.ToFluxer(attachments => CopyAttachments(attachments, convertAttachment)!)
        };
    }

    /// <summary>Copies the entire seekable image stream and restores the original position.</summary>
    public static FluxerFramework.Image ToFluxer(this Discord.Image value)
        => value.ToFluxer(CopySeekableStream);

    /// <summary>Creates a Fluxer image with an independent stream owned by the returned image.</summary>
    public static FluxerFramework.Image ToFluxer(this Discord.Image value, Func<Stream, Stream> createStream)
        => new(CreateOwnedStream(value.Stream, createStream)!);

    /// <summary>Copies the entire seekable attachment stream and restores the original position.</summary>
    public static FluxerFramework.FileAttachment ToFluxer(this Discord.FileAttachment value)
        => value.ToFluxer(CopySeekableStream);

    /// <summary>Creates a Fluxer attachment with an independent stream owned by the returned attachment.</summary>
    public static FluxerFramework.FileAttachment ToFluxer(this Discord.FileAttachment value, Func<Stream, Stream> createStream)
    {
        var waveform = value.Waveform?.ToArray();
        return new(CreateOwnedStream(value.Stream, createStream)!, value.FileName, value.Description,
            value.IsSpoiler, value.IsThumbnail, value.DurationSeconds, waveform!);
    }

    private static IEnumerable<FluxerFramework.FileAttachment>? CopyAttachments(IEnumerable<Discord.FileAttachment>? attachments,
        Func<Discord.FileAttachment, FluxerFramework.FileAttachment> convertAttachment)
    {
        if (attachments is null)
            return null;

        var result = new List<FluxerFramework.FileAttachment>();
        try
        {
            foreach (var attachment in attachments)
                result.Add(convertAttachment(attachment));
            return result;
        }
        catch
        {
            foreach (var attachment in result)
                attachment.Dispose();
            throw;
        }
    }

    internal static Stream? CreateOwnedStream(Stream? source, Func<Stream, Stream> createStream)
    {
        ArgumentNullException.ThrowIfNull(createStream);
        if (source is null)
            return null;

        var target = createStream(source) ?? throw new InvalidOperationException("The stream factory returned null.");
        if (ReferenceEquals(source, target))
            throw new ArgumentException("The Fluxer upload must own a different stream.", nameof(createStream));
        if (!target.CanRead)
        {
            target.Dispose();
            throw new InvalidOperationException("The stream factory must return a readable stream.");
        }
        return target;
    }

    internal static Stream CopySeekableStream(Stream source)
    {
        if (!source.CanRead || !source.CanSeek)
            throw new NotSupportedException("Supply a stream factory to convert a non-seekable upload.");

        long position = source.Position;
        var target = new MemoryStream();
        try
        {
            try
            {
                source.Position = 0;
                source.CopyTo(target);
            }
            finally
            {
                source.Position = position;
            }

            target.Position = 0;
            return target;
        }
        catch
        {
            target.Dispose();
            throw;
        }
    }
}
