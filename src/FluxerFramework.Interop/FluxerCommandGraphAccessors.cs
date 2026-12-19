using System.Reflection;
using System.Runtime.CompilerServices;
using System.Collections.Concurrent;
using D = Discord.Commands;
using DB = Discord.Commands.Builders;
using F = FluxerFramework.Commands;

namespace FluxerFramework.Interop;

internal static class FluxerCommandGraphAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_action")]
    internal static extern ref Func<D.ICommandContext, object[], IServiceProvider, D.CommandInfo, Task> CommandCallback(D.CommandInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Callback")]
    internal static extern Func<D.ICommandContext, object[], IServiceProvider, D.CommandInfo, Task> BuilderCallback(DB.CommandBuilder value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_TypeInfo")]
    internal static extern TypeInfo? BuilderType(DB.ModuleBuilder value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_reader")]
    internal static extern ref D.TypeReader ParameterReader(D.ParameterInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Aliases>k__BackingField")]
    internal static extern ref IReadOnlyList<string> ModuleAliases(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Attributes>k__BackingField")]
    internal static extern ref IReadOnlyList<Attribute> ModuleAttributes(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Preconditions>k__BackingField")]
    internal static extern ref IReadOnlyList<F.PreconditionAttribute> ModulePreconditions(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Commands>k__BackingField")]
    internal static extern ref IReadOnlyList<F.CommandInfo> ModuleCommands(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Submodules>k__BackingField")]
    internal static extern ref IReadOnlyList<F.ModuleInfo> Submodules(F.ModuleInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Aliases>k__BackingField")]
    internal static extern ref IReadOnlyList<string> CommandAliases(F.CommandInfo value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_moduleLock")]
    internal static extern ref SemaphoreSlim ModuleLock(F.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "LoadModuleInternal")]
    internal static extern F.ModuleInfo LoadModule(F.CommandService value, F.ModuleInfo module);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_defaultTypeReaders")]
    internal static extern ref ConcurrentDictionary<Type, D.TypeReader> SourceDefaults(D.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_typeReaders")]
    internal static extern ref ConcurrentDictionary<Type, ConcurrentDictionary<Type, D.TypeReader>> SourceReaders(D.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_typedModuleDefs")]
    internal static extern ref ConcurrentDictionary<Type, D.ModuleInfo> SourceTypedModules(D.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_defaultTypeReaders")]
    internal static extern ref ConcurrentDictionary<Type, F.TypeReader> TargetDefaults(F.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_typeReaders")]
    internal static extern ref ConcurrentDictionary<Type, ConcurrentDictionary<Type, F.TypeReader>> TargetReaders(F.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_typedModuleDefs")]
    internal static extern ref ConcurrentDictionary<Type, F.ModuleInfo> TargetTypedModules(F.CommandService value);
}
