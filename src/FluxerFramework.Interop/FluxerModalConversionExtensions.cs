namespace FluxerFramework.Interop;

/// <summary>Copies detached modal definitions and builders.</summary>
public static class FluxerModalConversionExtensions
{
    public static FluxerFramework.Modal ToFluxer(this Discord.Modal value)
    {
        ConversionGuard.Exact(value);
        return new(value.Title, value.CustomId, value.Component?.ToFluxer()!);
    }

    public static FluxerFramework.ModalComponent ToFluxer(this Discord.ModalComponent value)
    {
        ConversionGuard.Exact(value);
        return new(value.Components?.Select(static component => component?.ToFluxer()!).ToList()!);
    }

    public static FluxerFramework.ModalBuilder ToFluxer(this Discord.ModalBuilder value)
    {
        ConversionGuard.Exact(value);
        return new() { Title = value.Title, CustomId = value.CustomId, Components = value.Components?.ToFluxer()! };
    }

    public static FluxerFramework.ModalComponentBuilder ToFluxer(this Discord.ModalComponentBuilder value)
    {
        ConversionGuard.Exact(value);
        return new(value.Select(static component => component.ToFluxer()));
    }
}
