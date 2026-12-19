using D = Discord.Commands;
using F = FluxerFramework.Commands;
using FB = FluxerFramework.Commands.Builders;

namespace FluxerFramework.Interop;

/// <summary>Explicit target lifecycle implementations for an application-owned command module.</summary>
public sealed class FluxerCommandModuleBinding<TContext> where TContext : class, F.ICommandContext
{
    public required Action<TContext?, F.CommandInfo> BeforeExecute { get; init; }
    public required Func<TContext?, F.CommandInfo, Task> BeforeExecuteAsync { get; init; }
    public required Action<TContext?, F.CommandInfo> AfterExecute { get; init; }
    public required Func<TContext?, F.CommandInfo, Task> AfterExecuteAsync { get; init; }
    public required Action<TContext?, F.CommandService, FB.ModuleBuilder> OnModuleBuilding { get; init; }
    /// <summary>Used only for interface-typed modules that do not expose their current context.</summary>
    public TContext? InitialContext { get; init; }

    internal void Validate()
    {
        ArgumentNullException.ThrowIfNull(BeforeExecute);
        ArgumentNullException.ThrowIfNull(BeforeExecuteAsync);
        ArgumentNullException.ThrowIfNull(AfterExecute);
        ArgumentNullException.ThrowIfNull(AfterExecuteAsync);
        ArgumentNullException.ThrowIfNull(OnModuleBuilding);
    }
}

public static class FluxerCommandGraphModuleConversionExtensions
{
    /// <summary>Rebuilds the framework lifecycle around explicit target behavior, without invoking the source module.</summary>
    public static F.IModuleBase ToFluxer<TContext>(this D.IModuleBase value, FluxerCommandModuleBinding<TContext> binding)
        where TContext : class, F.ICommandContext
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(binding);
        binding.Validate();
        var target = new BoundGenericModule<TContext>(binding);
        if (binding.InitialContext is not null) ((F.IModuleBase)target).SetContext(binding.InitialContext);
        return target;
    }

    public static F.ModuleBase ToFluxer(this D.ModuleBase value, FluxerCommandModuleBinding<F.ICommandContext> binding,
        Func<D.ICommandContext, F.ICommandContext>? mapContext = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(binding);
        binding.Validate();
        var target = new BoundModule(binding);
        if (value.Context is not null)
        {
            if (mapContext is null) throw new NotSupportedException("The current source module context requires an explicit target context mapper.");
            ((F.IModuleBase)target).SetContext(mapContext(value.Context) ?? throw new FluxerMappingException("The module context mapper returned null."));
        }
        return target;
    }

    public static F.ModuleBase<TTargetContext> ToFluxer<TSourceContext, TTargetContext>(this D.ModuleBase<TSourceContext> value,
        FluxerCommandModuleBinding<TTargetContext> binding, Func<TSourceContext, TTargetContext>? mapContext = null)
        where TSourceContext : class, D.ICommandContext where TTargetContext : class, F.ICommandContext
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(binding);
        binding.Validate();
        var target = new BoundGenericModule<TTargetContext>(binding);
        if (value.Context is not null)
        {
            if (mapContext is null) throw new NotSupportedException("The current source module context requires an explicit target context mapper.");
            ((F.IModuleBase)target).SetContext(mapContext(value.Context) ?? throw new FluxerMappingException("The module context mapper returned null."));
        }
        return target;
    }

    private sealed class BoundModule(FluxerCommandModuleBinding<F.ICommandContext> binding) : F.ModuleBase
    {
        protected override void BeforeExecute(F.CommandInfo command) => binding.BeforeExecute(Context, command);
        protected override Task BeforeExecuteAsync(F.CommandInfo command) => binding.BeforeExecuteAsync(Context, command);
        protected override void AfterExecute(F.CommandInfo command) => binding.AfterExecute(Context, command);
        protected override Task AfterExecuteAsync(F.CommandInfo command) => binding.AfterExecuteAsync(Context, command);
        protected override void OnModuleBuilding(F.CommandService service, FB.ModuleBuilder builder) => binding.OnModuleBuilding(Context, service, builder);
    }

    private sealed class BoundGenericModule<TContext>(FluxerCommandModuleBinding<TContext> binding) : F.ModuleBase<TContext>
        where TContext : class, F.ICommandContext
    {
        protected override void BeforeExecute(F.CommandInfo command) => binding.BeforeExecute(Context, command);
        protected override Task BeforeExecuteAsync(F.CommandInfo command) => binding.BeforeExecuteAsync(Context, command);
        protected override void AfterExecute(F.CommandInfo command) => binding.AfterExecute(Context, command);
        protected override Task AfterExecuteAsync(F.CommandInfo command) => binding.AfterExecuteAsync(Context, command);
        protected override void OnModuleBuilding(F.CommandService service, FB.ModuleBuilder builder) => binding.OnModuleBuilding(Context, service, builder);
    }
}
