using System.Collections.Immutable;
using D = Discord.Interactions;
using DB = Discord.Interactions.Builders;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Interop;

/// <summary>Copies standard interaction declaration graphs and resolves the actual target metadata identities.</summary>
public sealed partial class FluxerInteractionGraph
{
    private readonly object _gate = new();
    private readonly Dictionary<D.ModuleInfo, F.ModuleInfo> _modules = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<D.ICommandInfo, F.ICommandInfo> _commands = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<D.IParameterInfo, F.IParameterInfo> _parameters = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<D.ModuleInfo> _inProgress = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<F.ModuleInfo> _registered = new(ReferenceEqualityComparer.Instance);
    internal readonly SemaphoreSlim ServiceCopyLock = new(1, 1);
    internal bool ServiceCopied;
    internal F.InteractionServiceConfig? ServiceConfiguration;
    public D.InteractionService SourceService { get; }
    public F.InteractionService TargetService { get; }
    public FluxerInteractionGraphMapping Mapping { get; }
    public FluxerInteractionModalGraph Modals { get; }

    public FluxerInteractionGraph(D.InteractionService sourceService, F.InteractionService targetService,
        FluxerInteractionGraphMapping? mapping = null)
    {
        ConversionGuard.Exact(sourceService);
        ArgumentNullException.ThrowIfNull(targetService);
        SourceService = sourceService; TargetService = targetService; Mapping = mapping ?? new();
        Modals = new(sourceService, targetService, Mapping.ModalMetadata ?? new()
        { Type = Mapping.Type, Value = Mapping.Value, Attribute = Mapping.Attribute });
    }

    public F.ModuleInfo Copy(D.ModuleInfo source)
    {
        ConversionGuard.Exact(source);
        lock (_gate)
        {
            if (_modules.TryGetValue(source, out var cached)) return cached;
            var root = source;
            var parents = new HashSet<D.ModuleInfo>(ReferenceEqualityComparer.Instance);
            while (root.Parent is not null)
            {
                if (!parents.Add(root)) throw new FluxerMappingException("A cyclic source interaction module graph cannot be copied.");
                root = root.Parent;
            }
            if (!_inProgress.Add(root)) throw new FluxerMappingException("An interaction mapper requested an unfinished graph recursively.");
            try
            {
                var modules = new Dictionary<D.ModuleInfo, F.ModuleInfo>(ReferenceEqualityComparer.Instance);
                var commands = new Dictionary<D.ICommandInfo, F.ICommandInfo>(ReferenceEqualityComparer.Instance);
                var parameters = new Dictionary<D.IParameterInfo, F.IParameterInfo>(ReferenceEqualityComparer.Instance);
                Clone(root, null, modules, commands, parameters);
                foreach (var pair in modules) _modules.Add(pair.Key, pair.Value);
                foreach (var pair in commands) _commands.Add(pair.Key, pair.Value);
                foreach (var pair in parameters) _parameters.Add(pair.Key, pair.Value);
                return _modules[source];
            }
            finally { _inProgress.Remove(root); }
        }
    }

    public F.ICommandInfo Copy(D.ICommandInfo source)
    {
        ArgumentNullException.ThrowIfNull(source);
        lock (_gate)
        {
            Copy(source.Module);
            return _commands.TryGetValue(source, out var target) ? target
                : throw new FluxerMappingException("The interaction command is not in its declared source module.");
        }
    }

    public F.IParameterInfo Copy(D.IParameterInfo source)
    {
        ArgumentNullException.ThrowIfNull(source);
        lock (_gate)
        {
            Copy(source.Command);
            return _parameters.TryGetValue(source, out var target) ? target
                : throw new FluxerMappingException("The interaction parameter is not in its declared source command.");
        }
    }

    public async Task RegisterAsync(D.ModuleInfo source)
    {
        var target = Copy(source);
        while (target.Parent is not null) target = target.Parent;
        var serviceLock = FluxerInteractionGraphAccessors.ServiceLock(TargetService);
        await serviceLock.WaitAsync().ConfigureAwait(false);
        try
        {
            lock (_gate)
            {
                if (_registered.Contains(target)) return;
                FluxerInteractionGraphAccessors.LoadModule(TargetService, target);
                _registered.Add(target);
            }
        }
        finally { serviceLock.Release(); }
    }

    private F.ModuleInfo Clone(D.ModuleInfo source, F.ModuleInfo? parent,
        Dictionary<D.ModuleInfo, F.ModuleInfo> modules, Dictionary<D.ICommandInfo, F.ICommandInfo> commands,
        Dictionary<D.IParameterInfo, F.IParameterInfo> parameters)
    {
        ConversionGuard.Exact(source);
        if (!ReferenceEquals(source.CommandService, SourceService)) throw new FluxerMappingException("The module belongs to another source interaction service.");
        if (modules.ContainsKey(source)) throw new FluxerMappingException("A source module occurs cyclically or repeatedly.");
        // Metadata already includes inheritance. An independent builder shell avoids replaying hooks or inherited attributes.
        var shell = new FB.ModuleBuilder(TargetService, source.Name)
        {
            SlashGroupName = source.SlashGroupName, Description = source.Description, IsNsfw = source.IsNsfw,
            DefaultMemberPermissions = source.DefaultMemberPermissions?.ToFluxer(), DontAutoRegister = source.DontAutoRegister,
            ContextTypes = source.ContextTypes?.Select(static value => value.ToFluxer()).ToHashSet(),
            IntegrationTypes = source.IntegrationTypes?.Select(static value => value.ToFluxer()).ToHashSet()
        };
#pragma warning disable CS0618
        shell.DefaultPermission = source.DefaultPermission;
        shell.IsEnabledInDm = source.IsEnabledInDm;
#pragma warning restore CS0618
        shell.AddAttributes(source.Attributes.Select(MapAttribute).ToArray());
        shell.AddPreconditions(source.Preconditions.Select(MapPrecondition).ToArray());
        var target = new F.ModuleInfo(shell, TargetService, null, parent!);
        modules.Add(source, target);
        FluxerInteractionGraphAccessors.ModuleContexts(target) = source.ContextTypes?.Select(static value => value.ToFluxer()).ToImmutableArray()!;
        FluxerInteractionGraphAccessors.ModuleIntegrations(target) = source.IntegrationTypes?.Select(static value => value.ToFluxer()).ToImmutableArray()!;

        F.ICommandInfo ConvertCommand(D.ICommandInfo command)
        {
            if (!ReferenceEquals(command.Module, source)) throw new FluxerMappingException("A command belongs to another source module.");
            var copied = CloneCommand(command, shell, target);
            if (!commands.TryAdd(command, copied)) throw new FluxerMappingException("A source command occurs repeatedly.");
            RelateParameters(command.Parameters, copied.Parameters, parameters);
            return copied;
        }
        FluxerInteractionGraphAccessors.ModuleSlash(target) = source.SlashCommands.Select(command => (F.SlashCommandInfo)ConvertCommand(command)).ToImmutableArray();
        FluxerInteractionGraphAccessors.ModuleContext(target) = source.ContextCommands.Select(command => (F.ContextCommandInfo)ConvertCommand(command)).ToImmutableArray();
        FluxerInteractionGraphAccessors.ModuleComponent(target) = source.ComponentCommands.Select(command => (F.ComponentCommandInfo)ConvertCommand(command)).ToImmutableArray();
        FluxerInteractionGraphAccessors.ModuleAutocomplete(target) = source.AutocompleteCommands.Select(command => (F.AutocompleteCommandInfo)ConvertCommand(command)).ToImmutableArray();
        FluxerInteractionGraphAccessors.ModuleModal(target) = source.ModalCommands.Select(command => (F.ModalCommandInfo)ConvertCommand(command)).ToImmutableArray();
        var children = new List<F.ModuleInfo>();
        foreach (var child in source.SubModules)
        {
            if (!ReferenceEquals(child.Parent, source)) throw new FluxerMappingException("A source submodule has an inconsistent parent.");
            children.Add(Clone(child, target, modules, commands, parameters));
        }
        FluxerInteractionGraphAccessors.SubModules(target) = children.ToImmutableArray();
        return target;
    }

    private F.ICommandInfo CloneCommand(D.ICommandInfo value, FB.ModuleBuilder shell, F.ModuleInfo module)
    {
        var callback = MapReference(SourceCallback(value), Mapping.Callback, "execution callback");
        FB.ICommandBuilder target = value switch
        {
            D.SlashCommandInfo item when item.GetType() == typeof(D.SlashCommandInfo) => new FB.SlashCommandBuilder(shell, item.Name, callback!)
            {
                Description = item.Description, IsEnabledInDm = item.IsEnabledInDm, IsNsfw = item.IsNsfw,
                DefaultMemberPermissions = item.DefaultMemberPermissions?.ToFluxer(),
                ContextTypes = item.ContextTypes?.Select(static type => type.ToFluxer()).ToHashSet(),
                IntegrationTypes = item.IntegrationTypes?.Select(static type => type.ToFluxer()).ToHashSet()
            },
            D.UserCommandInfo item when item.GetType() == typeof(D.UserCommandInfo) => ContextInfoBuilder(item, shell, callback!),
            D.MessageCommandInfo item when item.GetType() == typeof(D.MessageCommandInfo) => ContextInfoBuilder(item, shell, callback!),
            D.ComponentCommandInfo item when item.GetType() == typeof(D.ComponentCommandInfo) => new FB.ComponentCommandBuilder(shell, item.Name, callback!),
            D.AutocompleteCommandInfo item when item.GetType() == typeof(D.AutocompleteCommandInfo) => new FB.AutocompleteCommandBuilder(shell, item.Name, callback!)
                { ParameterName = item.ParameterName, CommandName = item.CommandName },
            D.ModalCommandInfo item when item.GetType() == typeof(D.ModalCommandInfo) => new FB.ModalCommandBuilder(shell, item.Name, callback!),
            _ => throw new NotSupportedException($"Unsupported interaction metadata kind {value.GetType().FullName}.")
        };
        if (target is FB.SlashCommandBuilder slash && value is D.SlashCommandInfo originalSlash)
        {
#pragma warning disable CS0618
            slash.DefaultPermission = originalSlash.DefaultPermission;
#pragma warning restore CS0618
        }
        ApplyCommand(CommandSnapshot.From(value), target);
        foreach (var parameter in value.Parameters)
        {
            if (!ReferenceEquals(parameter.Command, value)) throw new FluxerMappingException("A parameter belongs to another source command.");
            target.AddParameters(InfoParameterBuilder(parameter, target, new HashSet<D.IParameterInfo>(ReferenceEqualityComparer.Instance)));
        }
        var copied = target switch
        {
            FB.SlashCommandBuilder item => (F.ICommandInfo)new F.SlashCommandInfo(item, module, TargetService),
            FB.ContextCommandBuilder item => F.ContextCommandInfo.Create(item, module, TargetService),
            FB.ComponentCommandBuilder item => new F.ComponentCommandInfo(item, module, TargetService),
            FB.AutocompleteCommandBuilder item => new F.AutocompleteCommandInfo(item, module, TargetService),
            FB.ModalCommandBuilder item => new F.ModalCommandInfo(item, module, TargetService),
            _ => throw new NotSupportedException()
        };
        if (copied is F.SlashCommandInfo copiedSlash && value is D.SlashCommandInfo oldSlash)
        {
            FluxerInteractionGraphAccessors.SlashContexts(copiedSlash) = oldSlash.ContextTypes?.Select(static type => type.ToFluxer()).ToImmutableArray()!;
            FluxerInteractionGraphAccessors.SlashIntegrations(copiedSlash) = oldSlash.IntegrationTypes?.Select(static type => type.ToFluxer()).ToImmutableArray()!;
        }
        if (copied is F.ContextCommandInfo copiedContext && value is D.ContextCommandInfo oldContext)
        {
            FluxerInteractionGraphAccessors.ContextContexts(copiedContext) = oldContext.ContextTypes?.Select(static type => type.ToFluxer()).ToImmutableArray()!;
            FluxerInteractionGraphAccessors.ContextIntegrations(copiedContext) = oldContext.IntegrationTypes?.Select(static type => type.ToFluxer()).ToImmutableArray()!;
        }
        return copied;
    }

    private FB.ContextCommandBuilder ContextInfoBuilder(D.ContextCommandInfo value, FB.ModuleBuilder shell, F.ExecuteCallback callback)
    {
        var target = new FB.ContextCommandBuilder(shell, value.Name, callback)
        {
            CommandType = value.CommandType.ToFluxer(), IsEnabledInDm = value.IsEnabledInDm, IsNsfw = value.IsNsfw,
            DefaultMemberPermissions = value.DefaultMemberPermissions?.ToFluxer(),
            ContextTypes = value.ContextTypes?.Select(static type => type.ToFluxer()).ToHashSet(),
            IntegrationTypes = value.IntegrationTypes?.Select(static type => type.ToFluxer()).ToHashSet()
        };
#pragma warning disable CS0618
        target.DefaultPermission = value.DefaultPermission;
#pragma warning restore CS0618
        return target;
    }

    private FB.IParameterBuilder InfoParameterBuilder(D.IParameterInfo value, FB.ICommandBuilder command, HashSet<D.IParameterInfo> path)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!path.Add(value)) throw new FluxerMappingException("A cyclic complex parameter metadata graph cannot be copied.");
        try
        {
            if (value.GetType() == typeof(D.CommandParameterInfo)) return ApplyParameter(ParameterSnapshot.From(value), new FB.CommandParameterBuilder(command));
            if (value.GetType() == typeof(D.SlashCommandParameterInfo))
            {
                var original = (D.SlashCommandParameterInfo)value;
                var target = ApplyParameter(ParameterSnapshot.From(original), new FB.SlashCommandParameterBuilder(command));
                target.Description = original.Description; target.MinValue = original.MinValue; target.MaxValue = original.MaxValue;
                target.MinLength = original.MinLength; target.MaxLength = original.MaxLength; target.Autocomplete = original.IsAutocomplete;
                target.IsComplexParameter = original.IsComplexParameter;
                target.ComplexParameterInitializer = MapReference(FluxerInteractionGraphAccessors.ComplexInitializer(original), Mapping.ComplexInitializer, "complex parameter initializer")!;
                target.AutocompleteHandler = MapReference(original.AutocompleteHandler, Mapping.AutocompleteHandler, "autocomplete handler")!;
                FluxerInteractionGraphAccessors.SetSlashConverter(target, MapReference(original.TypeConverter, Mapping.TypeConverter, "slash converter")!);
                target.WithChoices(original.Choices.Select(choice => choice is null ? null! : choice.ToFluxer(Mapping.Value)).ToArray());
                target.WithChannelTypes(original.ChannelTypes.Select(static type => type.ToFluxer()).ToArray());
                foreach (var field in original.ComplexParameterFields)
                {
                    if (!ReferenceEquals(field.Command, original.Command)) throw new FluxerMappingException("A complex parameter field belongs to another command.");
                    ((List<FB.SlashCommandParameterBuilder>)target.ComplexParameterFields).Add((FB.SlashCommandParameterBuilder)InfoParameterBuilder(field, command, path));
                }
                return target;
            }
            if (value.GetType() == typeof(D.ComponentCommandParameterInfo))
            {
                var original = (D.ComponentCommandParameterInfo)value;
                var target = ApplyParameter(ParameterSnapshot.From(original), new FB.ComponentCommandParameterBuilder(command));
                target.SetIsRouteSegment(original.IsRouteSegmentParameter);
                FluxerInteractionGraphAccessors.SetComponentConverter(target, MapReference(original.TypeConverter, Mapping.ComponentTypeConverter, "component converter")!);
                FluxerInteractionGraphAccessors.SetComponentReader(target, MapReference(original.TypeReader, Mapping.TypeReader, "component reader")!);
                return target;
            }
            if (value.GetType() == typeof(D.ModalCommandParameterInfo))
            {
                var original = (D.ModalCommandParameterInfo)value;
                var target = ApplyParameter(ParameterSnapshot.From(original), new FB.ModalCommandParameterBuilder(command));
                FluxerInteractionGraphAccessors.SetModal(target, original.Modal is null ? null! : Modals.Copy(original.Modal));
                FluxerInteractionGraphAccessors.SetModalReader(target, MapReference(original.TypeReader, Mapping.TypeReader, "modal reader")!);
                return target;
            }
            throw new NotSupportedException($"Unsupported interaction parameter metadata {value.GetType().FullName}.");
        }
        finally { path.Remove(value); }
    }

    private static void RelateParameters(IReadOnlyCollection<D.IParameterInfo> source, IReadOnlyCollection<F.IParameterInfo> target,
        Dictionary<D.IParameterInfo, F.IParameterInfo> pairs)
    {
        if (source.Count != target.Count) throw new FluxerMappingException("The target parameter graph has a different shape.");
        var originalParameters = source.ToArray();
        var copiedParameters = target.ToArray();
        for (var index = 0; index < originalParameters.Length; index++)
        {
            if (!pairs.TryAdd(originalParameters[index], copiedParameters[index])) throw new FluxerMappingException("A source parameter occurs repeatedly in the graph.");
            if (originalParameters[index] is D.SlashCommandParameterInfo original && copiedParameters[index] is F.SlashCommandParameterInfo copied)
                RelateParameters(original.ComplexParameterFields.Cast<D.IParameterInfo>().ToArray(), copied.ComplexParameterFields.Cast<F.IParameterInfo>().ToArray(), pairs);
        }
    }

    private static D.ExecuteCallback? SourceCallback(D.ICommandInfo source) => source switch
    {
        D.SlashCommandInfo value when value.GetType() == typeof(D.SlashCommandInfo) => FluxerInteractionSourceCommandAccessors<D.SlashCommandParameterInfo>.Callback(value),
        D.ContextCommandInfo value when value.GetType() == typeof(D.UserCommandInfo) || value.GetType() == typeof(D.MessageCommandInfo) => FluxerInteractionSourceCommandAccessors<D.CommandParameterInfo>.Callback(value),
        D.AutocompleteCommandInfo value when value.GetType() == typeof(D.AutocompleteCommandInfo) => FluxerInteractionSourceCommandAccessors<D.CommandParameterInfo>.Callback(value),
        D.ComponentCommandInfo value when value.GetType() == typeof(D.ComponentCommandInfo) => FluxerInteractionSourceCommandAccessors<D.ComponentCommandParameterInfo>.Callback(value),
        D.ModalCommandInfo value when value.GetType() == typeof(D.ModalCommandInfo) => FluxerInteractionSourceCommandAccessors<D.ModalCommandParameterInfo>.Callback(value),
        _ => throw new NotSupportedException($"Unsupported interaction command metadata {source.GetType().FullName}.")
    };
}
