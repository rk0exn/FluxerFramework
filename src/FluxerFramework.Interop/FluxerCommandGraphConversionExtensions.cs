using System.Reflection;
using D = Discord.Commands;
using DB = Discord.Commands.Builders;
using F = FluxerFramework.Commands;
using FB = FluxerFramework.Commands.Builders;

namespace FluxerFramework.Interop;

public static class FluxerCommandGraphConversionExtensions
{
    public static F.ModuleInfo ToFluxer(this D.ModuleInfo value, FluxerCommandGraph graph)
    { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value); }
    public static F.CommandInfo ToFluxer(this D.CommandInfo value, FluxerCommandGraph graph)
    { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value); }
    public static F.ParameterInfo ToFluxer(this D.ParameterInfo value, FluxerCommandGraph graph)
    { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value); }

    /// <summary>Copies and registers all root declaration graphs into the explicitly configured target service.</summary>
    public static async Task<F.CommandService> ToFluxer(this D.CommandService value, FluxerCommandGraph graph)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(graph);
        if (!ReferenceEquals(value, graph.SourceService)) throw new FluxerMappingException("The service is not the graph's declared source service.");
        await graph.ServiceCopyLock.WaitAsync().ConfigureAwait(false);
        try
        {
        if (graph.ServiceCopied) return graph.TargetService;
        if (graph.TargetService._isDisposed) throw new ObjectDisposedException(nameof(graph.TargetService));
        if (graph.Mapping.Events is null)
            throw new NotSupportedException("Service conversion requires an explicit target event binding, including an empty binding when no migrated subscribers are selected.");
        graph.Mapping.Events.Validate();
        FluxerGraphServiceConversionExtensions.ValidateConfiguration(graph);
        var roots = value.Modules.Where(static module => module.Parent is null).ToArray();
        foreach (var root in roots) graph.Copy(root);
        var defaults = new Dictionary<Type, F.TypeReader>();
        var custom = new Dictionary<Type, System.Collections.Concurrent.ConcurrentDictionary<Type, F.TypeReader>>();
        F.TypeReader MapRegistered(Type type, D.TypeReader reader)
        {
            if (graph.Mapping.RegisteredReader is not null)
                return graph.Mapping.RegisteredReader(type, reader) ?? throw new FluxerMappingException("The registered command reader mapper returned null.");
            if (graph.Mapping.Reader is not null) return graph.MapReader(reader)!;
            var readerType = reader.GetType();
            var definition = readerType.IsGenericType ? readerType.GetGenericTypeDefinition().FullName : readerType.FullName;
            if (readerType.Assembly == typeof(D.CommandService).Assembly && definition is "Discord.Commands.PrimitiveTypeReader`1" or "Discord.Commands.NullableTypeReader`1" or "Discord.Commands.TimeSpanTypeReader")
                return graph.TargetService.GetDefaultTypeReader(graph.MapType(type)!)
                    ?? throw new FluxerMappingException("The target service has no counterpart for a built-in registered reader.");
            throw new NotSupportedException($"An individual target reader binding is required for registered reader {readerType.FullName}.");
        }
        foreach (var pair in FluxerCommandGraphAccessors.SourceDefaults(value))
            if (!defaults.TryAdd(graph.MapType(pair.Key)!, MapRegistered(pair.Key, pair.Value)))
                throw new FluxerMappingException("Distinct source reader types map to the same target input type.");
        foreach (var pair in FluxerCommandGraphAccessors.SourceReaders(value))
        {
            var readers = new System.Collections.Concurrent.ConcurrentDictionary<Type, F.TypeReader>();
            foreach (var reader in pair.Value.Values)
            {
                var copy = MapRegistered(pair.Key, reader);
                if (!readers.TryAdd(copy.GetType(), copy)) throw new FluxerMappingException("Distinct registered readers map to the same target reader type.");
            }
            if (!custom.TryAdd(graph.MapType(pair.Key)!, readers)) throw new FluxerMappingException("Distinct custom reader input types map to one target input type.");
        }
        var typed = FluxerCommandGraphAccessors.SourceTypedModules(value).Select(pair =>
            new KeyValuePair<Type, F.ModuleInfo>(graph.MapType(pair.Key)!, graph.Copy(pair.Value))).ToArray();
        if (typed.Select(static pair => pair.Key).Distinct().Count() != typed.Length)
            throw new FluxerMappingException("Distinct source module types map to one target module type.");
        graph.Mapping.BindService?.Invoke(value, graph.TargetService);
        foreach (var root in roots) await graph.RegisterAsync(root).ConfigureAwait(false);
        FluxerCommandGraphAccessors.TargetDefaults(graph.TargetService).Clear();
        FluxerCommandGraphAccessors.TargetReaders(graph.TargetService).Clear();
        foreach (var pair in defaults) FluxerCommandGraphAccessors.TargetDefaults(graph.TargetService)[pair.Key] = pair.Value;
        foreach (var pair in custom) FluxerCommandGraphAccessors.TargetReaders(graph.TargetService)[pair.Key] = pair.Value;
        foreach (var pair in typed) FluxerCommandGraphAccessors.TargetTypedModules(graph.TargetService)[pair.Key] = pair.Value;
        graph.Mapping.Events.Apply(graph.TargetService);
        graph.ServiceCopied = true;
        return graph.TargetService;
        }
        finally { graph.ServiceCopyLock.Release(); }
    }

    public static FB.ModuleBuilder ToFluxer(this DB.ModuleBuilder value, FluxerCommandGraph graph, FB.ModuleBuilder? parent = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        return CopyBuilder(value, graph, parent, new HashSet<DB.ModuleBuilder>(ReferenceEqualityComparer.Instance));
    }

    private static FB.ModuleBuilder CopyBuilder(DB.ModuleBuilder value, FluxerCommandGraph graph, FB.ModuleBuilder? parent,
        HashSet<DB.ModuleBuilder> path)
    {
        ConversionGuard.Exact(value);
        if (!ReferenceEquals(value.Service, graph.SourceService)) throw new FluxerMappingException("The builder belongs to another source service.");
        if (parent is not null && !ReferenceEquals(parent.Service, graph.TargetService)) throw new FluxerMappingException("The target parent belongs to another service.");
        if (value.Parent is not null && parent is null) throw new FluxerMappingException("A source submodule builder requires an explicit target parent.");
        if (!path.Add(value)) throw new FluxerMappingException("A cyclic source module builder graph cannot be copied.");
        try
        {
            var target = new FB.ModuleBuilder(graph.TargetService, parent!)
            { Name = value.Name, Summary = value.Summary, Remarks = value.Remarks, Group = value.Group };
            var type = FluxerCommandGraphAccessors.BuilderType(value);
            target.TypeInfo = type is null ? null : graph.MapType(type.AsType())!.GetTypeInfo();
            ((List<string>)target.Aliases).Clear();
            ((List<string>)target.Aliases).AddRange(value.Aliases);
            foreach (var attribute in value.Attributes) target.AddAttributes(graph.MapAttribute(attribute));
            foreach (var condition in value.Preconditions) target.AddPrecondition(graph.MapPrecondition(condition));
            foreach (var command in value.Commands)
            {
                if (!ReferenceEquals(command.Module, value)) throw new FluxerMappingException("A command builder belongs to another module.");
                ((List<FB.CommandBuilder>)target.Commands).Add(command.ToFluxer(graph, target));
            }
            foreach (var child in value.Modules)
            {
                if (!ReferenceEquals(child.Parent, value)) throw new FluxerMappingException("A module builder belongs to another parent.");
                ((List<FB.ModuleBuilder>)target.Modules).Add(CopyBuilder(child, graph, target, path));
            }
            return target;
        }
        finally { path.Remove(value); }
    }

    public static FB.CommandBuilder ToFluxer(this DB.CommandBuilder value, FluxerCommandGraph graph, FB.ModuleBuilder module)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(module);
        if (!ReferenceEquals(module.Service, graph.TargetService) || !ReferenceEquals(value.Module.Service, graph.SourceService))
            throw new FluxerMappingException("The command builder service does not match the graph context.");
        var target = new FB.CommandBuilder(module)
        {
            Name = value.Name, Summary = value.Summary, Remarks = value.Remarks, PrimaryAlias = value.PrimaryAlias,
            RunMode = value.RunMode.ToFluxer(), Priority = value.Priority, IgnoreExtraArgs = value.IgnoreExtraArgs,
            Callback = graph.MapCallback(FluxerCommandGraphAccessors.BuilderCallback(value))!
        };
        ((List<string>)target.Aliases).AddRange(value.Aliases);
        foreach (var attribute in value.Attributes) target.AddAttributes(graph.MapAttribute(attribute));
        foreach (var condition in value.Preconditions) target.AddPrecondition(graph.MapPrecondition(condition));
        foreach (var parameter in value.Parameters)
        {
            if (!ReferenceEquals(parameter.Command, value)) throw new FluxerMappingException("A parameter builder belongs to another command.");
            ((List<FB.ParameterBuilder>)target.Parameters).Add(parameter.ToFluxer(graph, target));
        }
        return target;
    }

    public static FB.ParameterBuilder ToFluxer(this DB.ParameterBuilder value, FluxerCommandGraph graph, FB.CommandBuilder command)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(command);
        if (!ReferenceEquals(command.Module.Service, graph.TargetService) || !ReferenceEquals(value.Command.Module.Service, graph.SourceService))
            throw new FluxerMappingException("The parameter builder service does not match the graph context.");
        var target = new FB.ParameterBuilder(command)
        {
            Name = value.Name, ParameterType = graph.MapType(value.ParameterType)!, TypeReader = graph.MapReader(value.TypeReader)!,
            IsOptional = value.IsOptional, IsRemainder = value.IsRemainder, IsMultiple = value.IsMultiple,
            DefaultValue = FluxerResultValueMapping.Map(value.DefaultValue, graph.Mapping.Value)!, Summary = value.Summary
        };
        foreach (var attribute in value.Attributes) target.AddAttributes(graph.MapAttribute(attribute));
        foreach (var condition in value.Preconditions) target.AddPrecondition(graph.MapParameterPrecondition(condition));
        return target;
    }

    /// <summary>Binds an explicit target parser without invoking the original reader or retaining its transport.</summary>
    public static F.TypeReader ToFluxer(this D.TypeReader value,
        Func<F.ICommandContext, string, IServiceProvider, Task<F.TypeReaderResult>> read)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(read);
        return new BoundReader(read);
    }

    public static F.ChannelTypeReader<TTarget> ToFluxer<TSource, TTarget>(this D.ChannelTypeReader<TSource> value)
        where TSource : class, Discord.IChannel where TTarget : class, FluxerFramework.IChannel
    { ConversionGuard.Exact(value); return new(); }
    public static F.MessageTypeReader<TTarget> ToFluxer<TSource, TTarget>(this D.MessageTypeReader<TSource> value)
        where TSource : class, Discord.IMessage where TTarget : class, FluxerFramework.IMessage
    { ConversionGuard.Exact(value); return new(); }
    public static F.RoleTypeReader<TTarget> ToFluxer<TSource, TTarget>(this D.RoleTypeReader<TSource> value)
        where TSource : class, Discord.IRole where TTarget : class, FluxerFramework.IRole
    { ConversionGuard.Exact(value); return new(); }
    public static F.UserTypeReader<TTarget> ToFluxer<TSource, TTarget>(this D.UserTypeReader<TSource> value)
        where TSource : class, Discord.IUser where TTarget : class, FluxerFramework.IUser
    { ConversionGuard.Exact(value); return new(); }

    private sealed class BoundReader(Func<F.ICommandContext, string, IServiceProvider, Task<F.TypeReaderResult>> read) : F.TypeReader
    {
        public override Task<F.TypeReaderResult> ReadAsync(F.ICommandContext context, string input, IServiceProvider services)
            => read(context, input, services) ?? throw new FluxerMappingException("The target reader callback returned a null task.");
    }
}
