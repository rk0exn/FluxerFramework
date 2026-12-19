using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Reflection;
using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

internal sealed class FluxerInteractionParserRegistryCopy
{
    private readonly Dictionary<Type, F.TypeConverter> _slash;
    private readonly Dictionary<Type, F.ComponentTypeConverter> _component;
    private readonly Dictionary<Type, F.TypeReader> _reader;
    private readonly Dictionary<Type, F.ModalComponentTypeConverter> _modal;
    private readonly Dictionary<Type, Type> _slashGeneric, _componentGeneric, _readerGeneric, _modalGeneric;

    internal FluxerInteractionParserRegistryCopy(FluxerInteractionGraph graph)
    {
        var source = graph.SourceService;
        var target = graph.TargetService;
        var mapping = graph.Mapping;
        _slash = Prepare(graph, FluxerInteractionParserSourceAccessors.SlashConcretes(FluxerInteractionParserSourceAccessors.Slash(source)),
            mapping.RegisteredTypeConverter, mapping.TypeConverter, target.GetTypeConverter, static (converter, type) => converter.CanConvertTo(type));
        _component = Prepare(graph, FluxerInteractionParserSourceAccessors.ComponentConcretes(FluxerInteractionParserSourceAccessors.Component(source)),
            mapping.RegisteredComponentTypeConverter, mapping.ComponentTypeConverter, target.GetComponentTypeConverter, static (converter, type) => converter.CanConvertTo(type));
        _reader = Prepare(graph, FluxerInteractionParserSourceAccessors.ReaderConcretes(FluxerInteractionParserSourceAccessors.Reader(source)),
            mapping.RegisteredTypeReader, mapping.TypeReader, target.GetTypeReader, static (converter, type) => converter.CanConvertTo(type));
        _modal = Prepare(graph, FluxerInteractionParserSourceAccessors.ModalConcretes(FluxerInteractionParserSourceAccessors.Modal(source)),
            mapping.RegisteredModalTypeConverter, mapping.ModalMetadata?.TypeConverter, target.GetModalComponentTypeConverter, static (converter, type) => converter.CanConvertTo(type));
        _slashGeneric = PrepareGenerics(graph, FluxerInteractionParserSourceAccessors.SlashGenerics(FluxerInteractionParserSourceAccessors.Slash(source)), mapping.GenericTypeConverter, typeof(F.TypeConverter));
        _componentGeneric = PrepareGenerics(graph, FluxerInteractionParserSourceAccessors.ComponentGenerics(FluxerInteractionParserSourceAccessors.Component(source)), mapping.GenericComponentTypeConverter, typeof(F.ComponentTypeConverter));
        _readerGeneric = PrepareGenerics(graph, FluxerInteractionParserSourceAccessors.ReaderGenerics(FluxerInteractionParserSourceAccessors.Reader(source)), mapping.GenericTypeReader, typeof(F.TypeReader));
        _modalGeneric = PrepareGenerics(graph, FluxerInteractionParserSourceAccessors.ModalGenerics(FluxerInteractionParserSourceAccessors.Modal(source)), mapping.GenericModalTypeConverter, typeof(F.ModalComponentTypeConverter));
    }

    internal void Apply(F.InteractionService target)
    {
        Replace(FluxerInteractionParserTargetAccessors.Concretes(FluxerInteractionParserTargetAccessors.Slash(target)), _slash);
        Replace(FluxerInteractionParserTargetAccessors.Concretes(FluxerInteractionParserTargetAccessors.Component(target)), _component);
        Replace(FluxerInteractionParserTargetAccessors.Concretes(FluxerInteractionParserTargetAccessors.Reader(target)), _reader);
        Replace(FluxerInteractionParserTargetAccessors.Concretes(FluxerInteractionParserTargetAccessors.Modal(target)), _modal);
        Replace(FluxerInteractionParserTargetAccessors.Generics(FluxerInteractionParserTargetAccessors.Slash(target)), _slashGeneric);
        Replace(FluxerInteractionParserTargetAccessors.Generics(FluxerInteractionParserTargetAccessors.Component(target)), _componentGeneric);
        Replace(FluxerInteractionParserTargetAccessors.Generics(FluxerInteractionParserTargetAccessors.Reader(target)), _readerGeneric);
        Replace(FluxerInteractionParserTargetAccessors.Generics(FluxerInteractionParserTargetAccessors.Modal(target)), _modalGeneric);
    }

    private static Dictionary<Type, TTarget> Prepare<TSource, TTarget>(FluxerInteractionGraph graph, IEnumerable<KeyValuePair<Type, TSource>> source,
        Func<Type, TSource, TTarget>? registered, Func<TSource, TTarget>? fallback, Func<Type, IServiceProvider, TTarget> builtin,
        Func<TTarget, Type, bool> canConvert) where TSource : class where TTarget : class
    {
        var copies = new Dictionary<TSource, TTarget>(ReferenceEqualityComparer.Instance);
        var result = new Dictionary<Type, TTarget>();
        foreach (var pair in source)
        {
            var input = MapInput(graph, pair.Key);
            if (!copies.TryGetValue(pair.Value, out var target))
            {
                if (IsBuiltin(pair.Value.GetType())) target = builtin(input, null!);
                else if (registered is not null) target = registered(pair.Key, pair.Value);
                else if (fallback is not null) target = fallback(pair.Value);
                else throw new NotSupportedException($"An individual target binding is required for registered parser {pair.Value.GetType().FullName} and input {pair.Key.FullName}.");
                if (target is null) throw new FluxerMappingException("A registered interaction parser mapper returned null.");
                copies.Add(pair.Value, target);
            }
            if (!canConvert(target, input)) throw new FluxerMappingException("The target parser cannot convert its mapped registered input type.");
            if (!result.TryAdd(input, target)) throw new FluxerMappingException("Distinct interaction parser inputs map to one target input type.");
        }
        return result;
    }

    private static Dictionary<Type, Type> PrepareGenerics(FluxerInteractionGraph graph, IEnumerable<KeyValuePair<Type, Type>> source, Func<Type, Type>? mapper, Type expectedBase)
    {
        var result = new Dictionary<Type, Type>();
        foreach (var pair in source)
        {
            // The pinned baseline accidentally registered the component nullable
            // converter in its modal registry. Select the modal counterpart,
            // matching the corrected target service's default registration.
            var standard = expectedBase == typeof(F.ModalComponentTypeConverter) &&
                pair.Value.Assembly == typeof(D.InteractionService).Assembly &&
                pair.Value.FullName == "Discord.Interactions.NullableComponentConverter`1"
                ? typeof(F.NullableModalComponentConverter<>) : BuiltinGeneric(pair.Value);
            var target = standard ?? mapper?.Invoke(pair.Value);
            if (target is null) throw new NotSupportedException($"An individual target generic parser type binding is required for {pair.Value.FullName}.");
            if (!target.IsGenericTypeDefinition || target.GetGenericArguments().Length != 1)
                throw new FluxerMappingException("A mapped generic interaction parser must be an open type with one type parameter.");
            if (!expectedBase.IsAssignableFrom(target))
                throw new FluxerMappingException("The mapped generic parser belongs to a different target converter or reader family.");
            if (!result.TryAdd(MapInput(graph, pair.Key), target))
                throw new FluxerMappingException("Distinct generic interaction parser inputs map to one target input type.");
        }
        return result;
    }

    internal static Type MapInput(FluxerInteractionGraph graph, Type type)
    {
        if (type == typeof(Discord.IChannel)) return typeof(FluxerFramework.IChannel);
        if (type == typeof(Discord.IRole)) return typeof(FluxerFramework.IRole);
        if (type == typeof(Discord.IUser)) return typeof(FluxerFramework.IUser);
        if (type == typeof(Discord.IMessage)) return typeof(FluxerFramework.IMessage);
        if (type == typeof(Discord.IAttachment)) return typeof(FluxerFramework.IAttachment);
        if (type == typeof(Discord.IMentionable)) return typeof(FluxerFramework.IMentionable);
        if (type == typeof(IConvertible) || type == typeof(Enum) || type == typeof(Array) || type == typeof(Nullable<>)) return type;
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>) && type.GetGenericArguments()[0].Assembly == typeof(int).Assembly) return type;
        return graph.MapType(type)!;
    }

    private static bool IsBuiltin(Type type)
        => type.Assembly == typeof(D.InteractionService).Assembly &&
            (type.FullName == "Discord.Interactions.TimeSpanConverter" || type.IsGenericType && BuiltinGeneric(type.GetGenericTypeDefinition()) is not null ||
                type.FullName is "Discord.Interactions.DateTimeTypeReader" or "Discord.Interactions.TypeReaders.DateTimeTypeReader");

    private static Type? BuiltinGeneric(Type type)
    {
        if (type.Assembly != typeof(D.InteractionService).Assembly) return null;
        return type.FullName switch
        {
            "Discord.Interactions.DefaultChannelConverter`1" => typeof(F.DefaultChannelConverter<>),
            "Discord.Interactions.DefaultRoleConverter`1" => typeof(F.DefaultRoleConverter<>),
            "Discord.Interactions.DefaultAttachmentConverter`1" => typeof(F.DefaultAttachmentConverter<>),
            "Discord.Interactions.DefaultUserConverter`1" => typeof(F.DefaultUserConverter<>),
            "Discord.Interactions.DefaultMentionableConverter`1" => typeof(F.DefaultMentionableConverter<>),
            "Discord.Interactions.DefaultValueConverter`1" => typeof(F.DefaultValueConverter<>),
            "Discord.Interactions.EnumConverter`1" => typeof(F.EnumConverter<>),
            "Discord.Interactions.NullableConverter`1" => typeof(F.NullableConverter<>),
            "Discord.Interactions.DefaultArrayComponentConverter`1" => typeof(F.DefaultArrayComponentConverter<>),
            "Discord.Interactions.DefaultValueComponentConverter`1" => typeof(F.DefaultValueComponentConverter<>),
            "Discord.Interactions.NullableComponentConverter`1" => typeof(F.NullableComponentConverter<>),
            "Discord.Interactions.DefaultChannelReader`1" => typeof(F.DefaultChannelReader<>),
            "Discord.Interactions.DefaultRoleReader`1" => typeof(F.DefaultRoleReader<>),
            "Discord.Interactions.DefaultUserReader`1" => typeof(F.DefaultUserReader<>),
            "Discord.Interactions.DefaultMessageReader`1" => typeof(F.DefaultMessageReader<>),
            "Discord.Interactions.DefaultValueReader`1" => typeof(F.DefaultValueReader<>),
            "Discord.Interactions.EnumReader`1" => typeof(F.EnumReader<>),
            "Discord.Interactions.NullableReader`1" => typeof(F.NullableReader<>),
            "Discord.Interactions.DefaultValueModalComponentConverter`1" => typeof(F.DefaultValueModalComponentConverter<>),
            "Discord.Interactions.EnumModalComponentConverter`1" => typeof(F.EnumModalComponentConverter<>),
            "Discord.Interactions.NullableModalComponentConverter`1" => typeof(F.NullableModalComponentConverter<>),
            "Discord.Interactions.DefaultArrayModalComponentConverter`1" => typeof(F.DefaultArrayModalComponentConverter<>),
            "Discord.Interactions.DefaultChannelModalComponentConverter`1" => typeof(F.DefaultChannelModalComponentConverter<>),
            "Discord.Interactions.DefaultUserModalComponentConverter`1" => typeof(F.DefaultUserModalComponentConverter<>),
            "Discord.Interactions.DefaultRoleModalComponentConverter`1" => typeof(F.DefaultRoleModalComponentConverter<>),
            "Discord.Interactions.DefaultMentionableModalComponentConverter`1" => typeof(F.DefaultMentionableModalComponentConverter<>),
            "Discord.Interactions.DefaultAttachmentModalComponentConverter`1" => typeof(F.DefaultAttachmentModalComponentConverter<>),
            _ => null
        };
    }

    private static void Replace<T>(ConcurrentDictionary<Type, T> target, Dictionary<Type, T> values) where T : notnull
    { target.Clear(); foreach (var pair in values) target[pair.Key] = pair.Value; }
}

internal static class FluxerInteractionParserSourceAccessors
{
    private const string SlashMap = "Discord.Interactions.TypeMap`2[[Discord.Interactions.TypeConverter, Discord.Net.Interactions],[Discord.IApplicationCommandInteractionDataOption, Discord.Net.Core]], Discord.Net.Interactions";
    private const string ComponentMap = "Discord.Interactions.TypeMap`2[[Discord.Interactions.ComponentTypeConverter, Discord.Net.Interactions],[Discord.IComponentInteractionData, Discord.Net.Core]], Discord.Net.Interactions";
    private const string ReaderMap = "Discord.Interactions.TypeMap`2[[Discord.Interactions.TypeReader, Discord.Net.Interactions],[System.String, System.Private.CoreLib]], Discord.Net.Interactions";
    private const string ModalMap = "Discord.Interactions.TypeMap`2[[Discord.Interactions.ModalComponentTypeConverter, Discord.Net.Interactions],[Discord.IComponentInteractionData, Discord.Net.Core]], Discord.Net.Interactions";
    // The inaccessible map classes cannot be used as by-ref returns by
    // UnsafeAccessorType. Only these four pinned fields require reflection.
    private static readonly FieldInfo SlashField = typeof(D.InteractionService).GetField("_typeConverterMap", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ComponentField = typeof(D.InteractionService).GetField("_compTypeConverterMap", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ReaderField = typeof(D.InteractionService).GetField("_typeReaderMap", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ModalField = typeof(D.InteractionService).GetField("_modalInputTypeConverterMap", BindingFlags.Instance | BindingFlags.NonPublic)!;
    internal static object Slash(D.InteractionService value) => SlashField.GetValue(value)!;
    internal static object Component(D.InteractionService value) => ComponentField.GetValue(value)!;
    internal static object Reader(D.InteractionService value) => ReaderField.GetValue(value)!;
    internal static object Modal(D.InteractionService value) => ModalField.GetValue(value)!;
    // A nongeneric UnsafeAccessor carrier cannot satisfy these closed private
    // generic owners' constraints. Resolve only the eight named fields on the
    // four exact pinned constructed types, retaining typed dictionary values.
    private static readonly FieldInfo SlashConcretesField = Type.GetType(SlashMap, throwOnError: true)!.GetField("_concretes", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ComponentConcretesField = Type.GetType(ComponentMap, throwOnError: true)!.GetField("_concretes", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ReaderConcretesField = Type.GetType(ReaderMap, throwOnError: true)!.GetField("_concretes", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ModalConcretesField = Type.GetType(ModalMap, throwOnError: true)!.GetField("_concretes", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo SlashGenericsField = Type.GetType(SlashMap, throwOnError: true)!.GetField("_generics", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ComponentGenericsField = Type.GetType(ComponentMap, throwOnError: true)!.GetField("_generics", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ReaderGenericsField = Type.GetType(ReaderMap, throwOnError: true)!.GetField("_generics", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ModalGenericsField = Type.GetType(ModalMap, throwOnError: true)!.GetField("_generics", BindingFlags.Instance | BindingFlags.NonPublic)!;
    internal static ConcurrentDictionary<Type, D.TypeConverter> SlashConcretes(object value) => (ConcurrentDictionary<Type, D.TypeConverter>)SlashConcretesField.GetValue(value)!;
    internal static ConcurrentDictionary<Type, D.ComponentTypeConverter> ComponentConcretes(object value) => (ConcurrentDictionary<Type, D.ComponentTypeConverter>)ComponentConcretesField.GetValue(value)!;
    internal static ConcurrentDictionary<Type, D.TypeReader> ReaderConcretes(object value) => (ConcurrentDictionary<Type, D.TypeReader>)ReaderConcretesField.GetValue(value)!;
    internal static ConcurrentDictionary<Type, D.ModalComponentTypeConverter> ModalConcretes(object value) => (ConcurrentDictionary<Type, D.ModalComponentTypeConverter>)ModalConcretesField.GetValue(value)!;
    internal static ConcurrentDictionary<Type, Type> SlashGenerics(object value) => (ConcurrentDictionary<Type, Type>)SlashGenericsField.GetValue(value)!;
    internal static ConcurrentDictionary<Type, Type> ComponentGenerics(object value) => (ConcurrentDictionary<Type, Type>)ComponentGenericsField.GetValue(value)!;
    internal static ConcurrentDictionary<Type, Type> ReaderGenerics(object value) => (ConcurrentDictionary<Type, Type>)ReaderGenericsField.GetValue(value)!;
    internal static ConcurrentDictionary<Type, Type> ModalGenerics(object value) => (ConcurrentDictionary<Type, Type>)ModalGenericsField.GetValue(value)!;
}

internal static class FluxerInteractionParserTargetAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_typeConverterMap")]
    internal static extern ref F.TypeMap<F.TypeConverter, FluxerFramework.IApplicationCommandInteractionDataOption> Slash(F.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_compTypeConverterMap")]
    internal static extern ref F.TypeMap<F.ComponentTypeConverter, FluxerFramework.IComponentInteractionData> Component(F.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_typeReaderMap")]
    internal static extern ref F.TypeMap<F.TypeReader, string> Reader(F.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_modalInputTypeConverterMap")]
    internal static extern ref F.TypeMap<F.ModalComponentTypeConverter, FluxerFramework.IComponentInteractionData> Modal(F.InteractionService value);
    internal static ConcurrentDictionary<Type, TConverter> Concretes<TConverter, TData>(F.TypeMap<TConverter, TData> value)
        where TConverter : class, F.ITypeConverter<TData> => FluxerInteractionTypeMapAccessors<TConverter, TData>.Concretes(value);
    internal static ConcurrentDictionary<Type, Type> Generics<TConverter, TData>(F.TypeMap<TConverter, TData> value)
        where TConverter : class, F.ITypeConverter<TData> => FluxerInteractionTypeMapAccessors<TConverter, TData>.Generics(value);
}

internal static class FluxerInteractionTypeMapAccessors<TConverter, TData> where TConverter : class, F.ITypeConverter<TData>
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_concretes")]
    internal static extern ref ConcurrentDictionary<Type, TConverter> Concretes(F.TypeMap<TConverter, TData> value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_generics")]
    internal static extern ref ConcurrentDictionary<Type, Type> Generics(F.TypeMap<TConverter, TData> value);
}
