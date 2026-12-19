using D = Discord.Interactions;
using F = FluxerFramework.Interactions;
using FB = FluxerFramework.Interactions.Builders;

namespace FluxerFramework.Interop;

/// <summary>
/// Explicit target lifecycle implementations. Arbitrary source module code or additional application state
/// is not automatically migrated; the caller supplies target behavior for every lifecycle operation.
/// </summary>
public sealed class FluxerInteractionModuleBinding<TContext> where TContext : class, FluxerFramework.IInteractionContext
{
    public required Action<TContext?, F.ICommandInfo> BeforeExecute { get; init; }
    public required Func<TContext?, F.ICommandInfo, Task> BeforeExecuteAsync { get; init; }
    public required Action<TContext?, F.ICommandInfo> AfterExecute { get; init; }
    public required Func<TContext?, F.ICommandInfo, Task> AfterExecuteAsync { get; init; }
    public required Action<TContext?, F.InteractionService, F.ModuleInfo> OnModuleBuilding { get; init; }
    public required Action<TContext?, FB.ModuleBuilder, F.InteractionService> Construct { get; init; }
    /// <summary>Used for interface values that do not expose their current context.</summary>
    public TContext? InitialContext { get; init; }
    internal void Validate()
    {
        ArgumentNullException.ThrowIfNull(BeforeExecute); ArgumentNullException.ThrowIfNull(BeforeExecuteAsync);
        ArgumentNullException.ThrowIfNull(AfterExecute); ArgumentNullException.ThrowIfNull(AfterExecuteAsync);
        ArgumentNullException.ThrowIfNull(OnModuleBuilding); ArgumentNullException.ThrowIfNull(Construct);
    }
}

public static class FluxerInteractionGraphModuleConversionExtensions
{
    public static F.IInteractionModuleBase ToFluxer<TContext>(this D.IInteractionModuleBase value, FluxerInteractionModuleBinding<TContext> binding)
        where TContext : class, FluxerFramework.IInteractionContext
    {
        ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(binding); binding.Validate();
        var target = new BoundGenericModule<TContext>(binding);
        if (binding.InitialContext is not null) ((F.IInteractionModuleBase)target).SetContext(binding.InitialContext);
        return target;
    }
    public static F.InteractionModuleBase ToFluxer(this D.InteractionModuleBase value,
        FluxerInteractionModuleBinding<FluxerFramework.IInteractionContext> binding, Func<Discord.IInteractionContext, FluxerFramework.IInteractionContext>? mapContext = null)
    {
        ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(binding); binding.Validate();
        var target = new BoundModule(binding);
        SetCurrentContext(value.Context, target, mapContext);
        return target;
    }
    public static F.InteractionModuleBase<TTargetContext> ToFluxer<TSourceContext, TTargetContext>(this D.InteractionModuleBase<TSourceContext> value,
        FluxerInteractionModuleBinding<TTargetContext> binding, Func<TSourceContext, TTargetContext>? mapContext = null)
        where TSourceContext : class, Discord.IInteractionContext where TTargetContext : class, FluxerFramework.IInteractionContext
    {
        ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(binding); binding.Validate();
        var target = new BoundGenericModule<TTargetContext>(binding);
        SetCurrentContext(value.Context, target, mapContext);
        return target;
    }
    public static F.RestInteractionModuleBase<TTargetContext> ToFluxer<TSourceContext, TTargetContext>(this D.RestInteractionModuleBase<TSourceContext> value,
        FluxerInteractionModuleBinding<TTargetContext> binding, F.InteractionService? targetService = null,
        Func<TSourceContext, TTargetContext>? mapContext = null)
        where TSourceContext : class, Discord.IInteractionContext where TTargetContext : class, FluxerFramework.IInteractionContext
    {
        ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(binding); binding.Validate();
        if (value.InteractionService is not null && targetService is null)
            throw new NotSupportedException("An explicitly selected target service is required for a REST interaction module.");
        var target = new BoundRestModule<TTargetContext>(binding) { InteractionService = targetService! };
        SetCurrentContext(value.Context, target, mapContext);
        return target;
    }
    private static void SetCurrentContext<TSourceContext, TTargetContext>(TSourceContext? source, F.InteractionModuleBase<TTargetContext> target,
        Func<TSourceContext, TTargetContext>? map)
        where TSourceContext : class, Discord.IInteractionContext where TTargetContext : class, FluxerFramework.IInteractionContext
    {
        if (source is null) return;
        if (map is null) throw new NotSupportedException("The current source module context requires explicit target mapping.");
        ((F.IInteractionModuleBase)target).SetContext(map(source) ?? throw new FluxerMappingException("The target module context mapper returned null."));
    }
    private sealed class BoundModule(FluxerInteractionModuleBinding<FluxerFramework.IInteractionContext> binding) : F.InteractionModuleBase
    {
        public override void BeforeExecute(F.ICommandInfo command) => binding.BeforeExecute(Context, command);
        public override Task BeforeExecuteAsync(F.ICommandInfo command) => binding.BeforeExecuteAsync(Context, command);
        public override void AfterExecute(F.ICommandInfo command) => binding.AfterExecute(Context, command);
        public override Task AfterExecuteAsync(F.ICommandInfo command) => binding.AfterExecuteAsync(Context, command);
        public override void OnModuleBuilding(F.InteractionService service, F.ModuleInfo module) => binding.OnModuleBuilding(Context, service, module);
        public override void Construct(FB.ModuleBuilder builder, F.InteractionService service) => binding.Construct(Context, builder, service);
    }
    private sealed class BoundGenericModule<TContext>(FluxerInteractionModuleBinding<TContext> binding) : F.InteractionModuleBase<TContext>
        where TContext : class, FluxerFramework.IInteractionContext
    {
        public override void BeforeExecute(F.ICommandInfo command) => binding.BeforeExecute(Context, command);
        public override Task BeforeExecuteAsync(F.ICommandInfo command) => binding.BeforeExecuteAsync(Context, command);
        public override void AfterExecute(F.ICommandInfo command) => binding.AfterExecute(Context, command);
        public override Task AfterExecuteAsync(F.ICommandInfo command) => binding.AfterExecuteAsync(Context, command);
        public override void OnModuleBuilding(F.InteractionService service, F.ModuleInfo module) => binding.OnModuleBuilding(Context, service, module);
        public override void Construct(FB.ModuleBuilder builder, F.InteractionService service) => binding.Construct(Context, builder, service);
    }
    private sealed class BoundRestModule<TContext>(FluxerInteractionModuleBinding<TContext> binding) : F.RestInteractionModuleBase<TContext>
        where TContext : class, FluxerFramework.IInteractionContext
    {
        public override void BeforeExecute(F.ICommandInfo command) => binding.BeforeExecute(Context, command);
        public override Task BeforeExecuteAsync(F.ICommandInfo command) => binding.BeforeExecuteAsync(Context, command);
        public override void AfterExecute(F.ICommandInfo command) => binding.AfterExecute(Context, command);
        public override Task AfterExecuteAsync(F.ICommandInfo command) => binding.AfterExecuteAsync(Context, command);
        public override void OnModuleBuilding(F.InteractionService service, F.ModuleInfo module) => binding.OnModuleBuilding(Context, service, module);
        public override void Construct(FB.ModuleBuilder builder, F.InteractionService service) => binding.Construct(Context, builder, service);
    }
}
