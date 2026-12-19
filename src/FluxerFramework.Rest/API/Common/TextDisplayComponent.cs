using Newtonsoft.Json;

namespace FluxerFramework.API;

internal class TextDisplayComponent : IMessageComponent
{
    [JsonProperty("type")]
    public ComponentType Type { get; set; }

    [JsonProperty("id")]
    public Optional<int> Id { get; set; }

    [JsonProperty("content")]
    public string Content { get; set; }

    public TextDisplayComponent() { }

    public TextDisplayComponent(FluxerFramework.TextDisplayComponent component)
    {
        Type = component.Type;
        Id = component.Id ?? Optional<int>.Unspecified;
        Content = component.Content;
    }

    int? IMessageComponent.Id => Id.ToNullable();
    IMessageComponentBuilder IMessageComponent.ToBuilder() => null;
}
