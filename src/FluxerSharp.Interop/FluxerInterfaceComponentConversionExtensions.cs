namespace Fluxer.Interop;

/// <summary>Dispatches component-container interfaces to converters that preserve their standard concrete type.</summary>
public static class FluxerInterfaceComponentConversionExtensions
{
    public static Fluxer.IInteractableComponent ToFluxer(this Discord.IInteractableComponent value)
        => ((Discord.IMessageComponent)value).ToFluxer() as Fluxer.IInteractableComponent
            ?? throw new NotSupportedException("The converted component is not interactable.");

    public static Fluxer.IInteractableComponentBuilder ToFluxer(this Discord.IInteractableComponentBuilder value)
        => ((Discord.IMessageComponentBuilder)value).ToFluxer() as Fluxer.IInteractableComponentBuilder
            ?? throw new NotSupportedException("The converted component builder is not interactable.");

    public static Fluxer.IComponentContainer ToFluxer(this Discord.IComponentContainer value) => value switch
    {
        Discord.ComponentBuilderV2 item => item.ToFluxer(),
        Discord.ContainerBuilder item => item.ToFluxer(),
        Discord.SectionBuilder item => item.ToFluxer(),
        Discord.ActionRowBuilder item => item.ToFluxer(),
        null => throw new ArgumentNullException(nameof(value)),
        _ => throw new NotSupportedException($"Unsupported Discord component container: {value.GetType().FullName}.")
    };

    public static Fluxer.IStaticComponentContainer ToFluxer(this Discord.IStaticComponentContainer value)
        => ((Discord.IComponentContainer)value).ToFluxer() as Fluxer.IStaticComponentContainer
            ?? throw new NotSupportedException("The converted component container is not static.");

    public static Fluxer.IInteractableComponentContainer ToFluxer(this Discord.IInteractableComponentContainer value)
        => ((Discord.IComponentContainer)value).ToFluxer() as Fluxer.IInteractableComponentContainer
            ?? throw new NotSupportedException("The converted component container is not interactable.");

    public static Fluxer.INestedComponent ToFluxer(this Discord.INestedComponent value) => value switch
    {
        Discord.MessageComponent item => item.ToFluxer(),
        Discord.ActionRowComponent item => item.ToFluxer(),
        Discord.ContainerComponent item => item.ToFluxer(),
        Discord.SectionComponent item => item.ToFluxer(),
        null => throw new ArgumentNullException(nameof(value)),
        _ => throw new NotSupportedException($"Unsupported Discord nested component: {value.GetType().FullName}.")
    };
}
