using System.Reflection;
using D = Discord.Interactions;
using DB = Discord.Interactions.Builders;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Interop;

/// <summary>Explicit application metadata and behavior mappings for interaction modal builders.</summary>
public sealed class FluxerInteractionModalBuilderMapping
{
    /// <summary>Maps a non-null modal or component property type to its target type.</summary>
    public Func<Type, Type>? Type { get; init; }

    /// <summary>Maps the initializer to a target delegate. The original initializer is never invoked or shared.</summary>
    public Func<D.ModalInitializer, F.ModalInitializer>? Initializer { get; init; }

    /// <summary>Maps property metadata to a property declared on the target modal type or its base types.</summary>
    public Func<PropertyInfo, PropertyInfo>? Property { get; init; }

    /// <summary>Maps a non-null source component converter, including any application-specific behavior.</summary>
    public Func<D.ModalComponentTypeConverter, F.ModalComponentTypeConverter>? TypeConverter { get; init; }

    /// <summary>Maps every non-null attribute. Attribute instances are never shared implicitly.</summary>
    public Func<Attribute, Attribute>? Attribute { get; init; }

    /// <summary>Maps non-null default values. Without it only the closed immutable BCL value set is copied.</summary>
    public Func<object, object>? Value { get; init; }

    /// <summary>Maps resource IDs in select defaults while retaining their user, role, or channel kind.</summary>
    public Func<Discord.SelectMenuDefaultValue, FluxerFramework.SelectMenuDefaultValue>? SelectDefault { get; init; }

    /// <summary>Maps unknown or derived component builders into the supplied target parent modal.</summary>
    public Func<DB.IModalComponentBuilder, FB.ModalBuilder, FB.IModalComponentBuilder>? CustomComponent { get; init; }
}
