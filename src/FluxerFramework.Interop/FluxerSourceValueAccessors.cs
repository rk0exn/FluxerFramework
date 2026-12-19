using System.Runtime.CompilerServices;

namespace FluxerFramework.Interop;

// These signatures match the pinned Discord.Net.Core 3.20.2 source. The public
// getters collapse distinct states, so exact value conversion needs these fields.
// UnsafeAccessor binds them without reflection or generated dynamic code.
internal static class FluxerSourceValueAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "InternalChannelId")]
    internal static extern ref Discord.Optional<ulong> ChannelId(Discord.MessageReference value);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_ApplicationId")]
    internal static extern ulong? ApplicationId(Discord.GameAsset value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_image")]
    internal static extern ref Discord.EmbedImage? SourceImage(Discord.EmbedBuilder value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_thumbnail")]
    internal static extern ref Discord.EmbedThumbnail? SourceThumbnail(Discord.EmbedBuilder value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_image")]
    internal static extern ref FluxerFramework.EmbedImage? TargetImage(FluxerFramework.EmbedBuilder value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_thumbnail")]
    internal static extern ref FluxerFramework.EmbedThumbnail? TargetThumbnail(FluxerFramework.EmbedBuilder value);
}
