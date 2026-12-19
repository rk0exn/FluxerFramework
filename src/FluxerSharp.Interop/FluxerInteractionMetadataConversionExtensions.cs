using static Fluxer.Interop.FluxerManagementPropertiesConversionExtensions;

namespace Fluxer.Interop;

/// <summary>Copies interaction metadata with an explicit user mapping.</summary>
public static class FluxerInteractionMetadataConversionExtensions
{
    public static Fluxer.IMessageInteractionMetadata ToFluxer(this Discord.IMessageInteractionMetadata value,
        Func<Discord.IUser, Fluxer.IUser>? mapUser = null) => value switch
    {
        Discord.ApplicationCommandInteractionMetadata command => command.ToFluxer(mapUser),
        Discord.MessageComponentInteractionMetadata component => component.ToFluxer(mapUser),
        Discord.ModalSubmitInteractionMetadata modal => modal.ToFluxer(mapUser),
        null => throw new ArgumentNullException(nameof(value)),
        _ => throw new NotSupportedException($"Unsupported Discord interaction metadata: {value.GetType().FullName}.")
    };

    public static Fluxer.ApplicationCommandInteractionMetadata ToFluxer(this Discord.ApplicationCommandInteractionMetadata value,
        Func<Discord.IUser, Fluxer.IUser>? mapUser = null)
        => new(value.Id, value.Type.ToFluxer(), value.UserId, CopyOwners(value.IntegrationOwners),
            value.OriginalResponseMessageId, value.Name, MapReference(value.User, mapUser));

    public static Fluxer.MessageComponentInteractionMetadata ToFluxer(this Discord.MessageComponentInteractionMetadata value,
        Func<Discord.IUser, Fluxer.IUser>? mapUser = null)
        => new(value.Id, value.Type.ToFluxer(), value.UserId, CopyOwners(value.IntegrationOwners),
            value.OriginalResponseMessageId, value.InteractedMessageId, MapReference(value.User, mapUser));

    public static Fluxer.ModalSubmitInteractionMetadata ToFluxer(this Discord.ModalSubmitInteractionMetadata value,
        Func<Discord.IUser, Fluxer.IUser>? mapUser = null)
        => new(value.Id, value.Type.ToFluxer(), value.UserId, CopyOwners(value.IntegrationOwners),
            value.OriginalResponseMessageId, value.TriggeringInteractionMetadata?.ToFluxer(mapUser)!, MapReference(value.User, mapUser));

    private static IReadOnlyDictionary<Fluxer.ApplicationIntegrationType, ulong> CopyOwners(
        IReadOnlyDictionary<Discord.ApplicationIntegrationType, ulong>? owners)
        => owners?.ToDictionary(static entry => entry.Key.ToFluxer(), static entry => entry.Value)!;
}
