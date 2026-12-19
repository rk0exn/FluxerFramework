using System.Reflection;
using D = Discord.Interactions;
using DB = Discord.Interactions.Builders;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Interop;

public sealed partial class FluxerInteractionGraph
{
    private readonly Dictionary<HashSet<Discord.InteractionContextType>, HashSet<FluxerFramework.InteractionContextType>> _contextSets = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<HashSet<Discord.ApplicationIntegrationType>, HashSet<FluxerFramework.ApplicationIntegrationType>> _integrationSets = new(ReferenceEqualityComparer.Instance);

    public FB.ModuleBuilder Copy(DB.ModuleBuilder value, FB.ModuleBuilder? parent = null)
    {
        ConversionGuard.Exact(value);
        lock (_gate) return CloneBuilder(value, parent, new HashSet<DB.ModuleBuilder>(ReferenceEqualityComparer.Instance));
    }

    private FB.ModuleBuilder CloneBuilder(DB.ModuleBuilder value, FB.ModuleBuilder? parent, HashSet<DB.ModuleBuilder> path)
    {
        ConversionGuard.Exact(value);
        if (!ReferenceEquals(value.InteractionService, SourceService)) throw new FluxerMappingException("The source builder belongs to another interaction service.");
        if (parent is not null && !ReferenceEquals(parent.InteractionService, TargetService)) throw new FluxerMappingException("The target module parent belongs to another service.");
        if (value.Parent is not null && parent is null) throw new FluxerMappingException("A source submodule builder requires a target parent.");
        if (!path.Add(value)) throw new FluxerMappingException("A cyclic interaction module builder graph cannot be copied.");
        try
        {
            var target = new FB.ModuleBuilder(TargetService, value.Name, parent!)
            {
                SlashGroupName = value.SlashGroupName, Description = value.Description, IsNsfw = value.IsNsfw,
                DefaultMemberPermissions = value.DefaultMemberPermissions?.ToFluxer(), DontAutoRegister = value.DontAutoRegister,
                ContextTypes = MapContextSet(value.ContextTypes), IntegrationTypes = MapIntegrationSet(value.IntegrationTypes)
            };
#pragma warning disable CS0618 // Preserve public migration metadata.
            target.DefaultPermission = value.DefaultPermission;
            target.IsEnabledInDm = value.IsEnabledInDm;
#pragma warning restore CS0618
            var type = FluxerInteractionGraphAccessors.BuilderType(value);
            target.TypeInfo = type is null ? null : MapType(type.AsType())!.GetTypeInfo();
            target.AddAttributes(value.Attributes.Select(MapAttribute).ToArray());
            target.AddPreconditions(value.Preconditions.Select(MapPrecondition).ToArray());
            foreach (var childCommand in value.SlashCommands.Cast<DB.ICommandBuilder>().Concat(value.ContextCommands)
                .Concat(value.ComponentCommands).Concat(value.AutocompleteCommands).Concat(value.ModalCommands))
                if (!ReferenceEquals(childCommand.Module, value)) throw new FluxerMappingException("A source command builder belongs to another module.");
            foreach (var command in value.SlashCommands) ((List<FB.SlashCommandBuilder>)target.SlashCommands).Add((FB.SlashCommandBuilder)Copy(command, target));
            foreach (var command in value.ContextCommands) ((List<FB.ContextCommandBuilder>)target.ContextCommands).Add((FB.ContextCommandBuilder)Copy(command, target));
            foreach (var command in value.ComponentCommands) ((List<FB.ComponentCommandBuilder>)target.ComponentCommands).Add((FB.ComponentCommandBuilder)Copy(command, target));
            foreach (var command in value.AutocompleteCommands) ((List<FB.AutocompleteCommandBuilder>)target.AutocompleteCommands).Add((FB.AutocompleteCommandBuilder)Copy(command, target));
            foreach (var command in value.ModalCommands) ((List<FB.ModalCommandBuilder>)target.ModalCommands).Add((FB.ModalCommandBuilder)Copy(command, target));
            foreach (var child in value.SubModules)
            {
                if (!ReferenceEquals(child.Parent, value)) throw new FluxerMappingException("The source submodule builder has an inconsistent parent.");
                ((List<FB.ModuleBuilder>)target.SubModules).Add(CloneBuilder(child, target, path));
            }
            return target;
        }
        finally { path.Remove(value); }
    }

    public FB.ICommandBuilder Copy(DB.ICommandBuilder value, FB.ModuleBuilder module)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(module);
        if (value.GetType() != typeof(DB.SlashCommandBuilder) && value.GetType() != typeof(DB.ContextCommandBuilder) &&
            value.GetType() != typeof(DB.ComponentCommandBuilder) && value.GetType() != typeof(DB.AutocompleteCommandBuilder) &&
            value.GetType() != typeof(DB.ModalCommandBuilder))
            throw new NotSupportedException($"Unsupported interaction command builder {value.GetType().FullName}.");
        if (!ReferenceEquals(value.Module.InteractionService, SourceService) || !ReferenceEquals(module.InteractionService, TargetService))
            throw new FluxerMappingException("The command builder service does not match the graph context.");
        var snapshot = CommandSnapshot.From(value);
        FB.ICommandBuilder target = value switch
        {
            DB.SlashCommandBuilder item when item.GetType() == typeof(DB.SlashCommandBuilder) => CopySlash(item, module),
            DB.ContextCommandBuilder item when item.GetType() == typeof(DB.ContextCommandBuilder) => CopyContext(item, module),
            DB.ComponentCommandBuilder item when item.GetType() == typeof(DB.ComponentCommandBuilder) => new FB.ComponentCommandBuilder(module, item.Name, MapReference(item.Callback, Mapping.Callback, "execution callback")!),
            DB.AutocompleteCommandBuilder item when item.GetType() == typeof(DB.AutocompleteCommandBuilder) => new FB.AutocompleteCommandBuilder(module, item.Name, MapReference(item.Callback, Mapping.Callback, "execution callback")!)
                { ParameterName = item.ParameterName, CommandName = item.CommandName },
            DB.ModalCommandBuilder item when item.GetType() == typeof(DB.ModalCommandBuilder) => new FB.ModalCommandBuilder(module, item.Name, MapReference(item.Callback, Mapping.Callback, "execution callback")!),
            _ => throw new NotSupportedException($"Unsupported interaction command builder {value.GetType().FullName}.")
        };
        ApplyCommand(snapshot, target);
        foreach (var parameter in value.Parameters)
        {
            if (!ReferenceEquals(parameter.Command, value)) throw new FluxerMappingException("The source parameter builder has an inconsistent parent.");
            target.AddParameters(Copy(parameter, target));
        }
        return target;
    }

    private FB.SlashCommandBuilder CopySlash(DB.SlashCommandBuilder value, FB.ModuleBuilder module)
    {
        var target = new FB.SlashCommandBuilder(module, value.Name, MapReference(value.Callback, Mapping.Callback, "execution callback")!)
        {
            Description = value.Description, IsEnabledInDm = value.IsEnabledInDm, IsNsfw = value.IsNsfw,
            DefaultMemberPermissions = value.DefaultMemberPermissions?.ToFluxer(), ContextTypes = MapContextSet(value.ContextTypes),
            IntegrationTypes = MapIntegrationSet(value.IntegrationTypes)
        };
#pragma warning disable CS0618
        target.DefaultPermission = value.DefaultPermission;
#pragma warning restore CS0618
        return target;
    }

    private FB.ContextCommandBuilder CopyContext(DB.ContextCommandBuilder value, FB.ModuleBuilder module)
    {
        var target = new FB.ContextCommandBuilder(module, value.Name, MapReference(value.Callback, Mapping.Callback, "execution callback")!)
        {
            CommandType = value.CommandType.ToFluxer(), IsEnabledInDm = value.IsEnabledInDm, IsNsfw = value.IsNsfw,
            DefaultMemberPermissions = value.DefaultMemberPermissions?.ToFluxer(), ContextTypes = MapContextSet(value.ContextTypes),
            IntegrationTypes = MapIntegrationSet(value.IntegrationTypes)
        };
#pragma warning disable CS0618
        target.DefaultPermission = value.DefaultPermission;
#pragma warning restore CS0618
        return target;
    }

    public FB.IParameterBuilder Copy(DB.IParameterBuilder value, FB.ICommandBuilder command)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(command);
        if (value.GetType() != typeof(DB.SlashCommandParameterBuilder) && value.GetType() != typeof(DB.CommandParameterBuilder) &&
            value.GetType() != typeof(DB.ComponentCommandParameterBuilder) && value.GetType() != typeof(DB.ModalCommandParameterBuilder))
            throw new NotSupportedException($"Unsupported interaction parameter builder {value.GetType().FullName}.");
        if (!ReferenceEquals(value.Command.Module.InteractionService, SourceService) || !ReferenceEquals(command.Module.InteractionService, TargetService))
            throw new FluxerMappingException("The parameter builder service does not match the graph context.");
        var common = ParameterSnapshot.From(value);
        return value switch
        {
            DB.SlashCommandParameterBuilder item when item.GetType() == typeof(DB.SlashCommandParameterBuilder) => CopySlashParameter(item, command, new HashSet<DB.SlashCommandParameterBuilder>(ReferenceEqualityComparer.Instance)),
            DB.CommandParameterBuilder item when item.GetType() == typeof(DB.CommandParameterBuilder) => ApplyParameter(common, new FB.CommandParameterBuilder(command)),
            DB.ComponentCommandParameterBuilder item when item.GetType() == typeof(DB.ComponentCommandParameterBuilder) => CopyComponentParameter(item, command),
            DB.ModalCommandParameterBuilder item when item.GetType() == typeof(DB.ModalCommandParameterBuilder) => CopyModalParameter(item, command),
            _ => throw new NotSupportedException($"Unsupported interaction parameter builder {value.GetType().FullName}.")
        };
    }

    private FB.SlashCommandParameterBuilder CopySlashParameter(DB.SlashCommandParameterBuilder value, FB.ICommandBuilder command,
        HashSet<DB.SlashCommandParameterBuilder> path)
    {
        ConversionGuard.Exact(value);
        if (!path.Add(value)) throw new FluxerMappingException("A cyclic complex parameter builder graph cannot be copied.");
        try
        {
            var target = ApplyParameter(ParameterSnapshot.From(value), new FB.SlashCommandParameterBuilder(command));
            target.Description = value.Description; target.MinValue = value.MinValue; target.MaxValue = value.MaxValue;
            target.MinLength = value.MinLength; target.MaxLength = value.MaxLength; target.Autocomplete = value.Autocomplete;
            target.IsComplexParameter = value.IsComplexParameter;
            target.ComplexParameterInitializer = MapReference(value.ComplexParameterInitializer, Mapping.ComplexInitializer, "complex parameter initializer")!;
            target.AutocompleteHandler = MapReference(value.AutocompleteHandler, Mapping.AutocompleteHandler, "autocomplete handler")!;
            FluxerInteractionGraphAccessors.SetSlashConverter(target, MapReference(value.TypeConverter, Mapping.TypeConverter, "slash type converter")!);
            target.WithChoices(value.Choices.Select(choice => choice is null ? null! : choice.ToFluxer(Mapping.Value)).ToArray());
            target.WithChannelTypes(value.ChannelTypes.Select(static type => type.ToFluxer()).ToArray());
            foreach (var field in value.ComplexParameterFields)
            {
                if (!ReferenceEquals(field.Command, value.Command)) throw new FluxerMappingException("A complex parameter field belongs to another command.");
                ((List<FB.SlashCommandParameterBuilder>)target.ComplexParameterFields).Add(CopySlashParameter(field, command, path));
            }
            return target;
        }
        finally { path.Remove(value); }
    }

    private FB.ComponentCommandParameterBuilder CopyComponentParameter(DB.ComponentCommandParameterBuilder value, FB.ICommandBuilder command)
    {
        var target = ApplyParameter(ParameterSnapshot.From(value), new FB.ComponentCommandParameterBuilder(command));
        target.SetIsRouteSegment(value.IsRouteSegmentParameter);
        FluxerInteractionGraphAccessors.SetComponentConverter(target, MapReference(value.TypeConverter, Mapping.ComponentTypeConverter, "component type converter")!);
        FluxerInteractionGraphAccessors.SetComponentReader(target, MapReference(value.TypeReader, Mapping.TypeReader, "component route reader")!);
        return target;
    }

    private FB.ModalCommandParameterBuilder CopyModalParameter(DB.ModalCommandParameterBuilder value, FB.ICommandBuilder command)
    {
        var target = ApplyParameter(ParameterSnapshot.From(value), new FB.ModalCommandParameterBuilder(command));
        FluxerInteractionGraphAccessors.SetModal(target, value.Modal is null ? null! : Modals.Copy(value.Modal));
        FluxerInteractionGraphAccessors.SetModalReader(target, MapReference(value.TypeReader, Mapping.TypeReader, "modal route reader")!);
        return target;
    }

    private void ApplyCommand(CommandSnapshot source, FB.ICommandBuilder target)
    {
        target.WithName(source.Name); target.MethodName = source.MethodName; target.IgnoreGroupNames = source.IgnoreGroupNames;
        target.TreatNameAsRegex = source.TreatNameAsRegex; target.RunMode = source.RunMode.ToFluxer();
        target.WithAttributes(source.Attributes.Select(MapAttribute).ToArray());
        target.WithPreconditions(source.Preconditions.Select(MapPrecondition).ToArray());
    }

    private TBuilder ApplyParameter<TInfo, TBuilder>(ParameterSnapshot source, FB.ParameterBuilder<TInfo, TBuilder> target)
        where TInfo : class, F.IParameterInfo where TBuilder : FB.ParameterBuilder<TInfo, TBuilder>
    {
        target.Name = source.Name; target.IsRequired = source.IsRequired; target.IsParameterArray = source.IsParameterArray;
        FluxerInteractionParameterAccessors<TInfo, TBuilder>.SetType(target, MapType(source.Type)!);
        target.DefaultValue = FluxerResultValueMapping.Map(source.DefaultValue, Mapping.Value)!;
        target.AddAttributes(source.Attributes.Select(MapAttribute).ToArray());
        target.AddPreconditions(source.Preconditions.Select(MapParameterPrecondition).ToArray());
        return (TBuilder)target;
    }

    internal Type? MapType(Type? value)
    {
        if (value is null) return null;
        if (Mapping.Type is not null) return Mapping.Type(value) ?? throw new FluxerMappingException("The interaction graph type mapper returned null.");
        if (value == typeof(string) || value == typeof(bool) || value == typeof(byte) || value == typeof(sbyte) || value == typeof(short) ||
            value == typeof(ushort) || value == typeof(int) || value == typeof(uint) || value == typeof(long) || value == typeof(ulong) ||
            value == typeof(float) || value == typeof(double) || value == typeof(decimal) || value == typeof(char) || value == typeof(DateTime) ||
            value == typeof(DateTimeOffset) || value == typeof(TimeSpan) || value == typeof(Guid)) return value;
        throw new NotSupportedException($"An explicit mapper is required for interaction graph type {value.FullName}.");
    }
    internal Attribute MapAttribute(Attribute value) => value is null ? null! : MapReference(value, Mapping.Attribute, "declaration attribute")!;
    internal F.PreconditionAttribute MapPrecondition(D.PreconditionAttribute value) => value is null ? null! : value.ToFluxer(Mapping.RoleId, Mapping.CustomPrecondition);
    internal F.ParameterPreconditionAttribute MapParameterPrecondition(D.ParameterPreconditionAttribute value) => value is null ? null! : value.ToFluxer(Mapping.CustomParameterPrecondition);
    private static TTarget? MapReference<TSource, TTarget>(TSource? source, Func<TSource, TTarget>? mapper, string label)
        where TSource : class where TTarget : class
    {
        if (source is null) return null;
        if (mapper is null) throw new NotSupportedException($"An explicit mapper is required for interaction {label}.");
        return mapper(source) ?? throw new FluxerMappingException($"The interaction {label} mapper returned null.");
    }

    private HashSet<FluxerFramework.InteractionContextType>? MapContextSet(HashSet<Discord.InteractionContextType>? source)
    {
        if (source is null) return null;
        if (_contextSets.TryGetValue(source, out var cached)) return cached;
        var comparer = ReferenceEquals(source.Comparer, EqualityComparer<Discord.InteractionContextType>.Default)
            ? EqualityComparer<FluxerFramework.InteractionContextType>.Default
            : Mapping.ContextComparer is null ? throw new NotSupportedException("A custom context-type comparer requires an explicit target comparer.")
                : Mapping.ContextComparer(source.Comparer) ?? throw new FluxerMappingException("The context comparer mapper returned null.");
        var target = new HashSet<FluxerFramework.InteractionContextType>(source.Select(static type => type.ToFluxer()), comparer);
        if (target.Count != source.Count) throw new FluxerMappingException("The target context comparer collapses distinct source entries.");
        _contextSets.Add(source, target); return target;
    }
    private HashSet<FluxerFramework.ApplicationIntegrationType>? MapIntegrationSet(HashSet<Discord.ApplicationIntegrationType>? source)
    {
        if (source is null) return null;
        if (_integrationSets.TryGetValue(source, out var cached)) return cached;
        var comparer = ReferenceEquals(source.Comparer, EqualityComparer<Discord.ApplicationIntegrationType>.Default)
            ? EqualityComparer<FluxerFramework.ApplicationIntegrationType>.Default
            : Mapping.IntegrationComparer is null ? throw new NotSupportedException("A custom integration-type comparer requires an explicit target comparer.")
                : Mapping.IntegrationComparer(source.Comparer) ?? throw new FluxerMappingException("The integration comparer mapper returned null.");
        var target = new HashSet<FluxerFramework.ApplicationIntegrationType>(source.Select(static type => type.ToFluxer()), comparer);
        if (target.Count != source.Count) throw new FluxerMappingException("The target integration comparer collapses distinct source entries.");
        _integrationSets.Add(source, target); return target;
    }

    private readonly record struct CommandSnapshot(string Name, string MethodName, bool IgnoreGroupNames, bool TreatNameAsRegex,
        D.RunMode RunMode, IReadOnlyCollection<Attribute> Attributes, IReadOnlyCollection<D.PreconditionAttribute> Preconditions)
    {
        internal static CommandSnapshot From(DB.ICommandBuilder value) => new(value.Name, value.MethodName, value.IgnoreGroupNames, value.TreatNameAsRegex, value.RunMode, value.Attributes, value.Preconditions);
        internal static CommandSnapshot From(D.ICommandInfo value) => new(value.Name, value.MethodName, value.IgnoreGroupNames, value.TreatNameAsRegex, value.RunMode, value.Attributes, value.Preconditions);
    }
    private readonly record struct ParameterSnapshot(string Name, Type Type, bool IsRequired, bool IsParameterArray, object DefaultValue,
        IReadOnlyCollection<Attribute> Attributes, IReadOnlyCollection<D.ParameterPreconditionAttribute> Preconditions)
    {
        internal static ParameterSnapshot From(DB.IParameterBuilder value) => new(value.Name, value.ParameterType, value.IsRequired, value.IsParameterArray, value.DefaultValue, value.Attributes, value.Preconditions);
        internal static ParameterSnapshot From(D.IParameterInfo value) => new(value.Name, value.ParameterType, value.IsRequired, value.IsParameterArray, value.DefaultValue, value.Attributes, value.Preconditions);
    }
}
