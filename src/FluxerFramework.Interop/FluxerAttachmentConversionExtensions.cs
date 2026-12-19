using System.Runtime.CompilerServices;

namespace FluxerFramework.Interop;

/// <summary>Copies received attachment data. Resource IDs and download URLs remain unchanged.</summary>
public static class FluxerAttachmentConversionExtensions
{
    /// <summary>Copies the standard attachment, with explicit mappings for any clip participants.</summary>
    public static FluxerFramework.Attachment ToFluxer(this Discord.Attachment value,
        Func<Discord.Rest.RestUser, FluxerFramework.Rest.RestUser>? mapClipParticipant = null)
    {
        ConversionGuard.Exact(value);
        FluxerFramework.Rest.RestUser[]? participants = null;
        if (value.ClipParticipants is not null)
        {
            participants = value.ClipParticipants.Select(user => user is null ? null! :
                mapClipParticipant is null
                    ? throw new NotSupportedException("An explicit mapper is required for an attachment clip participant.")
                    : mapClipParticipant(user) ?? throw new FluxerMappingException("The clip participant mapper returned null.")).ToArray();
        }
        var result = new FluxerFramework.Attachment(value.Id, value.Filename, value.Url, value.ProxyUrl,
            value.Size, value.Height, value.Width, value.Ephemeral, value.Description, value.ContentType,
            value.Duration, value.Waveform, value.Flags.ToFluxer(), value.Title, participants!, value.ClipCreatedAt);
        // The public array can be edited after construction, independently of the stored base64 text.
        WaveformBytes(result) = value.WaveformBytes is null ? null! : (byte[])value.WaveformBytes.Clone();
        return result;
    }

    public static FluxerFramework.IAttachment ToFluxer(this Discord.IAttachment value,
        Func<Discord.Rest.RestUser, FluxerFramework.Rest.RestUser>? mapClipParticipant = null,
        Func<Discord.IAttachment, FluxerFramework.IAttachment>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.GetType() == typeof(Discord.Attachment))
            return ((Discord.Attachment)value).ToFluxer(mapClipParticipant);
        return mapCustom is null
            ? throw new NotSupportedException($"An explicit mapper is required for attachment {value.GetType().FullName}.")
            : mapCustom(value) ?? throw new FluxerMappingException("The custom attachment mapper returned null.");
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<WaveformBytes>k__BackingField")]
    private static extern ref byte[] WaveformBytes(FluxerFramework.Attachment value);
}
