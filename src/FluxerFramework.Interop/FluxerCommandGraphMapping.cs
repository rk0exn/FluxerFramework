using D = Discord.Commands;
using F = FluxerFramework.Commands;

namespace FluxerFramework.Interop;

/// <summary>Maps application behavior while the command graph copier retains its structure and declaration state.</summary>
public sealed class FluxerCommandGraphMapping
{
    public Func<Type, Type>? Type { get; init; }
    public Func<object, object>? Value { get; init; }
    public Func<Attribute, Attribute>? Attribute { get; init; }
    public Func<D.TypeReader, F.TypeReader>? Reader { get; init; }
    /// <summary>Maps each registered parser with its declared input type, including replaced defaults.</summary>
    public Func<Type, D.TypeReader, F.TypeReader>? RegisteredReader { get; init; }
    /// <summary>Explicit target event subscribers. An empty binding deliberately selects no migrated subscribers.</summary>
    public FluxerCommandServiceEventBindings? Events { get; init; }
    /// <summary>Optional additional application setup after standard configuration and registries have been copied.</summary>
    public Action<D.CommandService, F.CommandService>? BindService { get; init; }
    public Func<D.PreconditionAttribute, F.PreconditionAttribute>? CustomPrecondition { get; init; }
    public Func<D.ParameterPreconditionAttribute, F.ParameterPreconditionAttribute>? CustomParameterPrecondition { get; init; }
    public Func<ulong, ulong>? RoleId { get; init; }
    /// <summary>Creates a target callback. The copier never invokes the original callback.</summary>
    public Func<Func<D.ICommandContext, object[], IServiceProvider, D.CommandInfo, Task>,
        Func<F.ICommandContext, object[], IServiceProvider, F.CommandInfo, Task>>? Callback { get; init; }
}
