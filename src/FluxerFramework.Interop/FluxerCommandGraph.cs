using System.Collections.Immutable;
using D = Discord.Commands;
using DB = Discord.Commands.Builders;
using F = FluxerFramework.Commands;
using FB = FluxerFramework.Commands.Builders;

namespace FluxerFramework.Interop;

/// <summary>
/// Copies a complete command metadata graph into an explicitly chosen target service.
/// The target service owns configuration, event subscriptions and registrations; no original session is reused.
/// </summary>
public sealed class FluxerCommandGraph
{
    private readonly object _gate = new();
    private readonly Dictionary<D.ModuleInfo, F.ModuleInfo> _modules = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<D.CommandInfo, F.CommandInfo> _commands = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<D.ParameterInfo, F.ParameterInfo> _parameters = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<D.ModuleInfo> _inProgress = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<F.ModuleInfo> _registered = new(ReferenceEqualityComparer.Instance);
    internal readonly SemaphoreSlim ServiceCopyLock = new(1, 1);
    internal bool ServiceCopied;
    public D.CommandService SourceService { get; }
    public F.CommandService TargetService { get; }
    public FluxerCommandGraphMapping Mapping { get; }

    public FluxerCommandGraph(D.CommandService sourceService, F.CommandService targetService, FluxerCommandGraphMapping? mapping = null)
    {
        ConversionGuard.Exact(sourceService);
        ArgumentNullException.ThrowIfNull(targetService);
        SourceService = sourceService;
        TargetService = targetService;
        Mapping = mapping ?? new();
    }

    public F.ModuleInfo Copy(D.ModuleInfo source)
    {
        ConversionGuard.Exact(source);
        lock (_gate)
        {
            if (_modules.TryGetValue(source, out var existing)) return existing;
            var root = source;
            var parents = new HashSet<D.ModuleInfo>(ReferenceEqualityComparer.Instance);
            while (root.Parent is not null)
            {
                if (!parents.Add(root)) throw new FluxerMappingException("A cyclic source module parent graph cannot be copied.");
                root = root.Parent;
            }
            if (!_inProgress.Add(root)) throw new FluxerMappingException("A command graph mapper recursively requested an unfinished graph.");
            try
            {
                var modules = new Dictionary<D.ModuleInfo, F.ModuleInfo>(ReferenceEqualityComparer.Instance);
                var commands = new Dictionary<D.CommandInfo, F.CommandInfo>(ReferenceEqualityComparer.Instance);
                var parameters = new Dictionary<D.ParameterInfo, F.ParameterInfo>(ReferenceEqualityComparer.Instance);
                Clone(root, null, modules, commands, parameters);
                foreach (var pair in modules) _modules.Add(pair.Key, pair.Value);
                foreach (var pair in commands) _commands.Add(pair.Key, pair.Value);
                foreach (var pair in parameters) _parameters.Add(pair.Key, pair.Value);
                return _modules[source];
            }
            finally { _inProgress.Remove(root); }
        }
    }

    public F.CommandInfo Copy(D.CommandInfo source)
    {
        ConversionGuard.Exact(source);
        lock (_gate)
        {
            Copy(source.Module);
            return _commands.TryGetValue(source, out var target) ? target
                : throw new FluxerMappingException("The command is not a member of its declared source module.");
        }
    }

    public F.ParameterInfo Copy(D.ParameterInfo source)
    {
        ConversionGuard.Exact(source);
        lock (_gate)
        {
            Copy(source.Command);
            return _parameters.TryGetValue(source, out var target) ? target
                : throw new FluxerMappingException("The parameter is not a member of its declared source command.");
        }
    }

    /// <summary>Registers copied root graphs under the target service lock, without executing source callbacks or module hooks.</summary>
    public async Task RegisterAsync(D.ModuleInfo source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var target = Copy(source);
        while (target.Parent is not null) target = target.Parent;
        var moduleLock = FluxerCommandGraphAccessors.ModuleLock(TargetService);
        await moduleLock.WaitAsync().ConfigureAwait(false);
        try
        {
            lock (_gate)
            {
                if (_registered.Contains(target)) return;
                if (TargetService._isDisposed) throw new ObjectDisposedException(nameof(TargetService));
                FluxerCommandGraphAccessors.LoadModule(TargetService, target);
                _registered.Add(target);
            }
        }
        finally { moduleLock.Release(); }
    }

    private F.ModuleInfo Clone(D.ModuleInfo source, F.ModuleInfo? parent,
        Dictionary<D.ModuleInfo, F.ModuleInfo> modules, Dictionary<D.CommandInfo, F.CommandInfo> commands,
        Dictionary<D.ParameterInfo, F.ParameterInfo> parameters)
    {
        ConversionGuard.Exact(source);
        if (!ReferenceEquals(source.Service, SourceService)) throw new FluxerMappingException("The source module belongs to another command service.");
        if (modules.ContainsKey(source)) throw new FluxerMappingException("A source module occurs repeatedly or cyclically in the graph.");
        var shell = new FB.ModuleBuilder(TargetService, null)
        { Name = source.Name, Summary = source.Summary, Remarks = source.Remarks, Group = source.Group };
        // Metadata already contains inherited aliases/attributes/preconditions. Do not run a second inheritance pass.
        var target = new F.ModuleInfo(shell, TargetService, null, parent!);
        modules.Add(source, target);
        FluxerCommandGraphAccessors.ModuleAliases(target) = source.Aliases.ToImmutableArray();
        FluxerCommandGraphAccessors.ModuleAttributes(target) = source.Attributes.Select(MapAttribute).ToImmutableArray();
        FluxerCommandGraphAccessors.ModulePreconditions(target) = source.Preconditions.Select(MapPrecondition).ToImmutableArray();
        var copiedCommands = new List<F.CommandInfo>();
        foreach (var command in source.Commands)
        {
            ConversionGuard.Exact(command);
            if (!ReferenceEquals(command.Module, source)) throw new FluxerMappingException("A command belongs to another source module.");
            var builder = new FB.CommandBuilder(shell)
            {
                Name = command.Name, Summary = command.Summary, Remarks = command.Remarks,
                Priority = command.Priority, RunMode = command.RunMode.ToFluxer(), IgnoreExtraArgs = command.IgnoreExtraArgs,
                Callback = MapCallback(FluxerCommandGraphAccessors.CommandCallback(command))!
            };
            foreach (var attribute in command.Attributes) builder.AddAttributes(MapAttribute(attribute));
            foreach (var condition in command.Preconditions) builder.AddPrecondition(MapPrecondition(condition));
            foreach (var parameter in command.Parameters)
            {
                ConversionGuard.Exact(parameter);
                if (!ReferenceEquals(parameter.Command, command)) throw new FluxerMappingException("A parameter belongs to another source command.");
                var copy = new FB.ParameterBuilder(builder)
                {
                    Name = parameter.Name, ParameterType = MapType(parameter.Type)!, Summary = parameter.Summary,
                    IsOptional = parameter.IsOptional, IsRemainder = parameter.IsRemainder, IsMultiple = parameter.IsMultiple,
                    DefaultValue = FluxerResultValueMapping.Map(parameter.DefaultValue, Mapping.Value)!,
                    TypeReader = MapReader(FluxerCommandGraphAccessors.ParameterReader(parameter))!
                };
                foreach (var attribute in parameter.Attributes) copy.AddAttributes(MapAttribute(attribute));
                foreach (var condition in parameter.Preconditions) copy.AddPrecondition(MapParameterPrecondition(condition));
                ((List<FB.ParameterBuilder>)builder.Parameters).Add(copy);
            }
            // Direct typed constructors preserve stored metadata and avoid dynamic reader discovery.
            var copied = new F.CommandInfo(builder, target, TargetService);
            FluxerCommandGraphAccessors.CommandAliases(copied) = command.Aliases.ToImmutableArray();
            if (copied.HasVarArgs != command.HasVarArgs) throw new FluxerMappingException("The source variadic flag is inconsistent with its parameter graph.");
            if (!commands.TryAdd(command, copied)) throw new FluxerMappingException("A command occurs repeatedly in the source graph.");
            for (var index = 0; index < command.Parameters.Count; index++)
                if (!parameters.TryAdd(command.Parameters[index], copied.Parameters[index])) throw new FluxerMappingException("A parameter occurs repeatedly in the source graph.");
            copiedCommands.Add(copied);
        }
        FluxerCommandGraphAccessors.ModuleCommands(target) = copiedCommands.ToImmutableArray();
        var children = new List<F.ModuleInfo>();
        foreach (var child in source.Submodules)
        {
            if (!ReferenceEquals(child.Parent, source)) throw new FluxerMappingException("A submodule belongs to another source parent.");
            children.Add(Clone(child, target, modules, commands, parameters));
        }
        FluxerCommandGraphAccessors.Submodules(target) = children.ToImmutableArray();
        return target;
    }

    internal Type? MapType(Type? value)
    {
        if (value is null) return null;
        if (Mapping.Type is not null) return Mapping.Type(value) ?? throw new FluxerMappingException("The command graph type mapper returned null.");
        if (value.IsGenericType && value.GetGenericTypeDefinition() == typeof(Nullable<>) && value.GetGenericArguments()[0].Assembly == typeof(int).Assembly) return value;
        if (value == typeof(string) || value == typeof(bool) || value == typeof(byte) || value == typeof(sbyte) ||
            value == typeof(short) || value == typeof(ushort) || value == typeof(int) || value == typeof(uint) ||
            value == typeof(long) || value == typeof(ulong) || value == typeof(float) || value == typeof(double) ||
            value == typeof(decimal) || value == typeof(char) || value == typeof(DateTime) || value == typeof(DateTimeOffset) ||
            value == typeof(TimeSpan) || value == typeof(Guid)) return value;
        throw new NotSupportedException($"An explicit mapper is required for command graph type {value.FullName}.");
    }

    internal F.TypeReader? MapReader(D.TypeReader? value)
    {
        if (value is null) return null;
        return Mapping.Reader is null ? throw new NotSupportedException("An explicit target reader is required for command graph parsing behavior.")
            : Mapping.Reader(value) ?? throw new FluxerMappingException("The command graph reader mapper returned null.");
    }

    internal Func<F.ICommandContext, object[], IServiceProvider, F.CommandInfo, Task>? MapCallback(
        Func<D.ICommandContext, object[], IServiceProvider, D.CommandInfo, Task>? value)
    {
        if (value is null) return null;
        return Mapping.Callback is null ? throw new NotSupportedException("An explicit target callback is required for command graph execution behavior.")
            : Mapping.Callback(value) ?? throw new FluxerMappingException("The command graph callback mapper returned null.");
    }

    internal Attribute MapAttribute(Attribute value)
        => value is null ? null! : Mapping.Attribute is null ? throw new NotSupportedException("An explicit attribute mapper is required for command graph declaration attributes.")
            : Mapping.Attribute(value) ?? throw new FluxerMappingException("The command graph attribute mapper returned null.");

    internal F.PreconditionAttribute MapPrecondition(D.PreconditionAttribute value)
        => value is null ? null! : value.ToFluxer(Mapping.RoleId, Mapping.CustomPrecondition);
    internal F.ParameterPreconditionAttribute MapParameterPrecondition(D.ParameterPreconditionAttribute value)
        => value is null ? null! : value.ToFluxer(Mapping.CustomParameterPrecondition);
}
