using System.Runtime.CompilerServices;
using System.Reflection;
using DC = Discord.Commands;
using DI = Discord.Interactions;
using FI = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

// Fixed .NET 10 owner annotations cover typed member operations. Inaccessible
// field values use only the closed reflection reads explicitly listed below.
internal static class FluxerGraphServiceSourceAccessors
{
    private const string LoggerType = "Discord.Logging.LogManager, Discord.Net.Core";
    private const string ComponentMapType = "Discord.Interactions.CommandMap`1[[Discord.Interactions.ComponentCommandInfo, Discord.Net.Interactions]], Discord.Net.Interactions";
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_isDisposed")]
    internal static extern ref bool CommandDisposed(DC.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_caseSensitive")]
    internal static extern ref bool CommandCaseSensitive(DC.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_throwOnError")]
    internal static extern ref bool CommandThrowOnError(DC.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_ignoreExtraArgs")]
    internal static extern ref bool CommandIgnoreExtraArgs(DC.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_separatorChar")]
    internal static extern ref char CommandSeparator(DC.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_defaultRunMode")]
    internal static extern ref DC.RunMode CommandRunMode(DC.CommandService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_quotationMarkAliasMap")]
    internal static extern ref IReadOnlyDictionary<char, char> CommandQuotes(DC.CommandService value);
    // UnsafeAccessorType cannot describe an inaccessible by-ref return. These
    // seven closed field reads use their pinned declaring types and names;
    // subsequent operations keep their fixed typed UnsafeAccessor signatures.
    private static readonly FieldInfo CommandLoggerField = typeof(DC.CommandService).GetField("_logManager", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo InteractionLoggerField = typeof(DI.InteractionService).GetField("_logManager", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly FieldInfo ComponentMapField = typeof(DI.InteractionService).GetField("_componentCommandMap", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly PropertyInfo ComponentSeparatorsProperty = Type.GetType(ComponentMapType, throwOnError: true)!.GetProperty("Seperators", BindingFlags.Instance | BindingFlags.Public)!;
    internal static object CommandLogger(DC.CommandService value) => CommandLoggerField.GetValue(value)!;
    internal static object InteractionLogger(DI.InteractionService value) => InteractionLoggerField.GetValue(value)!;
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Level")]
    internal static extern Discord.LogSeverity LogLevel([UnsafeAccessorType(LoggerType)] object value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_throwOnError")]
    internal static extern ref bool InteractionThrowOnError(DI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_runMode")]
    internal static extern ref DI.RunMode InteractionRunMode(DI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_wildCardExp")]
    internal static extern ref string InteractionWildcard(DI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_useCompiledLambda")]
    internal static extern ref bool InteractionCompiled(DI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_enableAutocompleteHandlers")]
    internal static extern ref bool InteractionAutocomplete(DI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_autoServiceScopes")]
    internal static extern ref bool InteractionScopes(DI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_exitOnMissingModalField")]
    internal static extern ref bool InteractionMissingModal(DI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_restResponseCallback")]
    internal static extern ref DI.RestResponseCallback InteractionResponseCallback(DI.InteractionService value);
    internal static object ComponentMap(DI.InteractionService value) => ComponentMapField.GetValue(value)!;
    internal static IReadOnlyCollection<char> ComponentSeparators(object value) => (IReadOnlyCollection<char>)ComponentSeparatorsProperty.GetValue(value)!;
}

internal static class FluxerInteractionTargetServiceAccessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_componentCommandMap")]
    internal static extern ref FI.CommandMap<FI.ComponentCommandInfo> ComponentMap(FI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_modalCommandMap")]
    internal static extern ref FI.CommandMap<FI.ModalCommandInfo> ModalMap(FI.InteractionService value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_restResponseCallback")]
    internal static extern ref FI.RestResponseCallback ResponseCallback(FI.InteractionService value);
}
