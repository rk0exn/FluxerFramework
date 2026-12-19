using System.Runtime.CompilerServices;
using DR = Discord.Rest;
using FR = FluxerFramework.Rest;

namespace FluxerFramework.Interop;

/// <summary>Typed snapshots of auxiliary account and REST metadata.</summary>
public static class FluxerAuxiliarySnapshotConversionExtensions
{
    public static FR.RestIntegrationAccount ToFluxer(this DR.RestIntegrationAccount value, Func<string, string>? mapAccountId = null)
    {
        ConversionGuard.Exact(value);
        return (FR.RestIntegrationAccount)((Discord.IIntegrationAccount)value).ToFluxer(mapAccountId);
    }

    /// <summary>Copies the integration account's external account identifier and name as historical value data.</summary>
    public static FluxerFramework.IIntegrationAccount ToFluxer(this Discord.IIntegrationAccount value, Func<string, string>? mapAccountId = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        var target = new FR.RestIntegrationAccount();
        var id = value.Id;
        if (id is not null && mapAccountId is not null)
            id = mapAccountId(id) ?? throw new FluxerMappingException("The external account identifier mapper returned null.");
        FluxerAuxiliarySnapshotAccessors.AccountId(target, id!);
        FluxerAuxiliarySnapshotAccessors.AccountName(target, value.Name);
        return target;
    }

    /// <summary>Resolves the actual target channel that supplies thread operations through the selected target client.</summary>
    public static Task<FluxerFramework.IThreadContainerChannel> ToFluxer(this Discord.IThreadContainerChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IThreadContainerChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static FR.RestGuildWidget ToFluxer(this DR.RestGuildWidget value, Func<ulong, ulong>? mapChannelId = null)
        => new(value.IsEnabled, Map(value.ChannelId, mapChannelId, "widget channel"));

    public static FR.InteractionProperties ToFluxer(this DR.InteractionProperties value,
        Func<ulong, ulong>? mapGuildId = null, Func<ulong, ulong>? mapChannelId = null)
    {
        var target = default(FR.InteractionProperties);
        FluxerAuxiliarySnapshotAccessors.InteractionType(ref target) = value.Type.ToFluxer();
        FluxerAuxiliarySnapshotAccessors.CommandType(ref target) = value.CommandType?.ToFluxer();
        FluxerAuxiliarySnapshotAccessors.Name(ref target) = value.Name;
        FluxerAuxiliarySnapshotAccessors.CustomId(ref target) = value.CustomId;
        FluxerAuxiliarySnapshotAccessors.GuildId(ref target) = Map(value.GuildId, mapGuildId, "interaction guild");
        FluxerAuxiliarySnapshotAccessors.ChannelId(ref target) = Map(value.ChannelId, mapChannelId, "interaction channel");
        return target;
    }

    internal static ulong? Map(ulong? source, Func<ulong, ulong>? mapper, string label)
    {
        if (!source.HasValue) return null;
        if (mapper is null) throw new NotSupportedException($"An explicit target {label} identity mapping is required.");
        var target = mapper(source.Value);
        if (source.Value != 0 && target == 0) throw new FluxerMappingException($"The target {label} identity is invalid.");
        return target;
    }
}

internal static class FluxerAuxiliarySnapshotAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Id")]
    internal static extern void AccountId(FR.RestIntegrationAccount target, string value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void AccountName(FR.RestIntegrationAccount target, string value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    internal static extern ref FluxerFramework.InteractionType InteractionType(ref FR.InteractionProperties target);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CommandType>k__BackingField")]
    internal static extern ref FluxerFramework.ApplicationCommandType? CommandType(ref FR.InteractionProperties target);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Name>k__BackingField")]
    internal static extern ref string Name(ref FR.InteractionProperties target);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    internal static extern ref string CustomId(ref FR.InteractionProperties target);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<GuildId>k__BackingField")]
    internal static extern ref ulong? GuildId(ref FR.InteractionProperties target);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<ChannelId>k__BackingField")]
    internal static extern ref ulong? ChannelId(ref FR.InteractionProperties target);
}
