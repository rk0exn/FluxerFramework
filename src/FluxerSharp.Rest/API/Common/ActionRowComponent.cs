using Newtonsoft.Json;
using System.Linq;

namespace Fluxer.API
{
    internal class ActionRowComponent : IMessageComponent
    {
        [JsonProperty("type")]
        public ComponentType Type { get; set; }

        [JsonProperty("id")]
        public Optional<int> Id { get; set; }

        [JsonProperty("components")]
        public IMessageComponent[] Components { get; set; }

        internal ActionRowComponent() { }
        internal ActionRowComponent(Fluxer.ActionRowComponent c)
        {
            Type = c.Type;
            Components = c.Components?.Select<IMessageComponent, IMessageComponent>(x =>
            {
                return x.Type switch
                {
                    ComponentType.Button => new ButtonComponent(x as Fluxer.ButtonComponent),
                    ComponentType.SelectMenu => new SelectMenuComponent(x as Fluxer.SelectMenuComponent),
                    ComponentType.ChannelSelect => new SelectMenuComponent(x as Fluxer.SelectMenuComponent),
                    ComponentType.UserSelect => new SelectMenuComponent(x as Fluxer.SelectMenuComponent),
                    ComponentType.RoleSelect => new SelectMenuComponent(x as Fluxer.SelectMenuComponent),
                    ComponentType.MentionableSelect => new SelectMenuComponent(x as Fluxer.SelectMenuComponent),
                    ComponentType.TextInput => new TextInputComponent(x as Fluxer.TextInputComponent),
                    _ => null
                };
            }).ToArray();
            Id = c.Id ?? Optional<int>.Unspecified;
        }

        [JsonIgnore]
        int? IMessageComponent.Id => Id.ToNullable();
        IMessageComponentBuilder IMessageComponent.ToBuilder() => null;
    }
}
