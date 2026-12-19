namespace FluxerFramework.Interop;

/// <summary>Copies an interaction choice without implicitly sharing mutable application values.</summary>
public static class FluxerInteractionChoiceConversionExtensions
{
    public static FluxerFramework.Interactions.ParameterChoice ToFluxer(this Discord.Interactions.ParameterChoice value,
        Func<object, object>? mapValue = null)
    {
        ConversionGuard.Exact(value);
        return new(value.Name, FluxerResultValueMapping.Map(value.Value, mapValue)!);
    }
}
