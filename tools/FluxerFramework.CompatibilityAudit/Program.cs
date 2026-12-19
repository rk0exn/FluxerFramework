using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

// This developer tool deliberately uses reflection over pinned assemblies. It
// inspects declarations and does not invoke converters, providers or clients.
return CompatibilityAudit.Run(args);

internal static class CompatibilityAudit
{
    private const string Baseline = "3.20.2";
    private const string SourceCommit = "be2c8de62d27e38c4e886c209eb1fd9fe4fca1f4";
    private const string SourceResourcePrefix = "FluxerFramework.CompatibilityAudit.Baseline.";

    private static readonly PinnedSourceFile ProviderSource = new("WS4NetProvider.cs.txt",
        "src/Discord.Net.Providers.WS4Net/WS4NetProvider.cs",
        "17b99fd2753f72ea5e1c4e696c09f1189ad95c07ba605c8ff4d432a088547338");
    private static readonly PinnedSourceFile ClientSource = new("WS4NetClient.cs.txt",
        "src/Discord.Net.Providers.WS4Net/WS4NetClient.cs",
        "f92f11ed5effc61431f827a8ad15e8e7462f6f410761c8377e85d45430a9e533");

    private static readonly string[] Components = ["Core", "Rest", "WebSocket", "Commands", "Interactions", "Webhook", "Dave"];

    internal static int Run(string[] arguments)
    {
        bool requireTargets = false;
        bool requireEnums = false;
        bool requireAttributes = false;
        bool requireConverters = false;
        bool requireMembers = false;
        BaselineSourceMode baselineSourceMode = BaselineSourceMode.Auto;
        string repository = FindRepository();
        string output = Path.Combine(repository, "artifacts", "compatibility");
        for (int index = 0; index < arguments.Length; index++)
        {
            if (arguments[index] == "--output" && index + 1 < arguments.Length)
                output = Path.GetFullPath(arguments[++index], repository);
            else if (arguments[index] == "--require-members") requireMembers = true;
            else if (arguments[index] == "--require-targets") requireTargets = true;
            else if (arguments[index] == "--require-enums") requireEnums = true;
            else if (arguments[index] == "--require-attributes") requireAttributes = true;
            else if (arguments[index] == "--require-converters") requireConverters = true;
            else if (arguments[index] == "--baseline-source" && index + 1 < arguments.Length)
                baselineSourceMode = ParseSourceMode(arguments[++index]);
            else if (arguments[index].StartsWith("--baseline-source=", StringComparison.Ordinal))
                baselineSourceMode = ParseSourceMode(arguments[index]["--baseline-source=".Length..]);
            else if (arguments[index] == "--help")
            {
                Console.WriteLine("Usage: dotnet run --project tools/FluxerFramework.CompatibilityAudit -- [--output directory] [--require-targets] [--require-members] [--require-enums] [--require-attributes] [--require-converters] [--baseline-source=auto|embedded|repository]");
                Console.WriteLine("--require-members checks declared public and protected call shapes, including parameter names. Changes to arity fail the check, including optional trailing additions listed in extended-members.txt. Default values, overload resolution and behavior are outside this check.");
                Console.WriteLine("--require-converters requires an exact or generic-definition receiver and the expected target return for each non-static public type. Counterpart/behavior bindings and application contracts are identified separately; this is not a state-copy or behavioral-completion gate.");
                Console.WriteLine("Baseline source: auto tries pinned Git, embedded snapshots, then repository snapshots. Other modes force only the selected source. Every source must match its normalized-LF SHA-256.");
                return 0;
            }
            else
                throw new ArgumentException($"Unknown or incomplete argument: {arguments[index]}");
        }

        var healthErrors = new List<string>();
        var sources = new List<(string Component, Assembly Assembly)>();
        var targets = new List<Assembly>();
        var assemblies = new List<AssemblyEntry>();
        foreach (string component in Components)
        {
            var source = LoadAssembly("Discord.Net." + component, healthErrors);
            var target = LoadAssembly("FluxerFramework." + component, healthErrors);
            if (source != null) sources.Add((component, source));
            if (target != null) targets.Add(target);
            assemblies.Add(new("Discord.Net." + component, "FluxerFramework." + component,
                "pinned_nuget_assembly", Baseline, source?.GetName().Version?.ToString(),
                source?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
                source != null, target != null));
        }
        var providerTarget = LoadAssembly("FluxerFramework.Providers.WS4Net", healthErrors);
        if (providerTarget != null) targets.Add(providerTarget);
        var targetTypes = targets.SelectMany(assembly => PublicTypes(assembly, healthErrors))
            .GroupBy(type => type.FullName!, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.Ordinal);

        var interop = typeof(FluxerFramework.Interop.DiscordConversionExtensions).Assembly;
        var converters = PublicTypes(interop, healthErrors)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.Name == "ToFluxer" && method.IsDefined(typeof(ExtensionAttribute), false)
                && method.GetParameters().Length != 0)
            .OrderBy(Signature, StringComparer.Ordinal).ToArray();
        var baselineTypes = sources.SelectMany(source => PublicTypes(source.Assembly, healthErrors)
            .Select(type => (source.Component, Type: type))).ToArray();
        var types = baselineTypes.Select(entry => Inspect(entry.Type, entry.Component, targetTypes, converters))
            .ToList();
        var baselineSources = new List<BaselineSourceEntry>();
        AddSourceOnlyProvider(repository, baselineSourceMode, targetTypes, assemblies, types, baselineSources, healthErrors);
        types = types.OrderBy(type => type.SourceAssembly, StringComparer.Ordinal)
            .ThenBy(type => type.SourceType, StringComparer.Ordinal).ToList();

        var document = new AuditDocument(2, DateTimeOffset.UtcNow, Baseline, SourceCommit,
            ["Shipping SDK components only; metapackage has no assembly. Interop is a new target component.",
             "DebugTools, executable examples and experiment projects are outside the packaged SDK scope.",
             "A matching declaration is signature evidence, not behavioral validation or server capability support.",
             "Compiler-emitted extension-container metadata types with non-C# identifiers are excluded from the source-level type inventory.",
             "Inherited input matches are candidates only: guards may reject a concrete subtype or require a more specific context.",
             "Required mapper/context parameters are reported explicitly. A generic source-to-arbitrary-target mapper does not count as a typed conversion.",
             "The --require-converters gate requires an exact or generic-definition source receiver and the expected target return for every non-static public type. Inherited candidates and arbitrary generic receiver/return mappers do not satisfy it.",
             "Counterpart bindings select independently configured clients, voice grants, pipelines or native handles; they do not automatically copy sessions, queued frames, cipher state, credentials or native ownership. Behavior bindings supply target-side operations instead of rewriting external code.",
             "A required whole-source mapper is an application conversion contract, not an implemented automatic copy. Empty public marker contracts such as IAuditLogInfoModel are reported this way. A successful declaration gate includes such explicitly classified contracts and is not a claim that all states can be cloned.",
             "NativeAOT compatibility and safe ownership are not inferred from reflection coverage.",
             "Providers.WS4Net has no published 3.20.2 package as observed on 2026-11-07; its public static surface is read from pinned source with normalized-LF SHA-256 verification. Git history is optional because verified source snapshots are embedded in this tool.",
             "Baseline source evidence records each accepted source origin and expected/actual SHA-256. --baseline-source=embedded or repository forces that source without consulting Git."],
            assemblies, types, healthErrors, converters.Length, baselineSources);
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "types.json"),
            JsonSerializer.Serialize(document, CompatibilityAuditJsonContext.Default.AuditDocument), new UTF8Encoding(false));
        string report = Report(document);
        File.WriteAllText(Path.Combine(output, "report.md"), report, new UTF8Encoding(false));
        Console.WriteLine($"Audited {types.Count} public baseline types in {assemblies.Count} components; found {converters.Length} ToFluxer declarations.");
        foreach (var group in types.GroupBy(type => type.Coverage).OrderBy(group => group.Key, StringComparer.Ordinal))
            Console.WriteLine($"  {group.Key}: {group.Count()}");
        Console.WriteLine($"Output: {Path.GetFullPath(output)}");
        if (healthErrors.Count != 0)
            Console.Error.WriteLine($"Audit incomplete: {healthErrors.Count} assembly/source inspection error(s); see types.json.");
        if (healthErrors.Count != 0) return 2;
        var missingMembers = MemberAudit.Write(output, baselineTypes.Select(entry => entry.Type), targetTypes);
        if (requireMembers && missingMembers != 0)
        {
            Console.Error.WriteLine("Baseline member shapes differ. See extended-members.txt and missing-members.txt.");
            return 4;
        }
        int missingTargets = types.Count(type => !type.TargetExists);
        int missingEnums = types.Count(type => type.Kind == "enum" &&
            !type.ConverterMatches.Any(match => match.SourceMatch == "exact" && match.ReturnsExpectedTarget));
        int missingAttributes = types.Count(type => type.Kind == "attribute" &&
            !type.ConverterMatches.Any(match => match.SourceMatch is "exact" or "generic_definition" && match.ReturnsExpectedTarget));
        int missingConverters = types.Count(type => type.Kind != "static_class" &&
            !type.ConverterMatches.Any(ExpectedDeclaration));
        if ((requireTargets && missingTargets != 0) || (requireEnums && missingEnums != 0) ||
            (requireAttributes && missingAttributes != 0) || (requireConverters && missingConverters != 0))
        {
            Console.Error.WriteLine($"Required declaration coverage failed: {missingTargets} missing target types; {missingEnums} enum converters missing; {missingAttributes} attribute converters missing; {missingConverters} non-static types lack an exact/generic-definition converter with the expected target return.");
            return 3;
        }
        return 0;
    }

    private static TypeEntry Inspect(Type source, string component, Dictionary<string, Type[]> targets, MethodInfo[] converters)
    {
        string sourceName = source.FullName!;
        string expected = MapName(sourceName);
        targets.TryGetValue(expected, out var matches);
        Type? target = matches?.FirstOrDefault(type => type.Assembly.GetName().Name == "FluxerFramework." + component)
            ?? matches?.FirstOrDefault();
        var methods = converters.Select(method => Evidence(source, target, method)).Where(match => match != null)
            .Select(match => match!).ToArray();
        var declared = methods.Where(match => match.SourceMatch is "exact" or "generic_definition").ToArray();
        var expectedDeclarations = declared.Where(match => match.ReturnsExpectedTarget).ToArray();
        string coverage;
        if (source.IsAbstract && source.IsSealed) coverage = target == null ? "missing_target_static_api" : "static_api_no_instance";
        else if (target == null) coverage = "missing_target_type";
        else if (expectedDeclarations.Length != 0 && expectedDeclarations.All(match => match.RequiresCounterpartBinding)) coverage = "declared_counterpart_binding";
        else if (expectedDeclarations.Length != 0 && expectedDeclarations.All(match => match.RequiresTargetBehavior)) coverage = "declared_target_behavior_binding";
        else if (expectedDeclarations.Length != 0 && expectedDeclarations.All(match => match.RequiresApplicationConversion)) coverage = "declared_application_conversion_contract";
        else if (expectedDeclarations.Any(match => match.RequiresLiveContext)) coverage = "declared_live_context_conversion";
        else if (expectedDeclarations.Any(match => match.RequiresOriginalTransport)) coverage = "declared_original_transport_adapter";
        else if (expectedDeclarations.Any(match => match.HasMapperParameter)) coverage = "declared_mapper_conversion";
        else if (expectedDeclarations.Length != 0) coverage = "declared_typed_conversion";
        else if (declared.Length != 0) coverage = "declared_other_return_type";
        else if (methods.Any(match => SpecificReceiver(match.SourceMatch) && match.RequiresLiveContext)) coverage = "inherited_live_context_candidate";
        else if (methods.Any(match => SpecificReceiver(match.SourceMatch))) coverage = "inherited_signature_candidate";
        else if (methods.Any(match => match.HasMapperParameter)) coverage = "application_mapper_only";
        else if (methods.Length != 0) coverage = "unbound_receiver_only";
        else coverage = "missing_converter";

        return new(source.Assembly.GetName().Name!, sourceName, Kind(source), "assembly_reflection", expected,
            target?.Assembly.GetName().Name, target?.FullName, target != null, coverage,
            source.BaseType?.FullName,
            source.GetInterfaces().Select(type => type.FullName).Where(name => name?.StartsWith("Discord.", StringComparison.Ordinal) == true)
                .Select(name => name!).Order(StringComparer.Ordinal).ToArray(),
            DetachedCandidate(source), methods);
    }

    private static MethodEvidence? Evidence(Type source, Type? target, MethodInfo method)
    {
        var parameters = method.GetParameters();
        Type receiver = parameters[0].ParameterType;
        string? sourceMatch = MatchSource(receiver, source);
        if (sourceMatch == null) return null;
        var inputs = parameters.Skip(1).Select(parameter => new ParameterEntry(parameter.Name ?? "?", Format(parameter.ParameterType),
            parameter.IsOptional, MapperParameter(parameter), LiveParameter(parameter), CounterpartParameter(parameter),
            BehaviorParameter(parameter, source, target), WholeSourceMapper(parameter, source, target))).ToArray();
        bool counterpart = inputs.Any(parameter => !parameter.Optional && parameter.CounterpartBinding);
        bool behavior = inputs.Any(parameter => !parameter.Optional && parameter.TargetBehavior);
        bool application = inputs.Any(parameter => !parameter.Optional && parameter.WholeSourceMapper);
        bool live = inputs.Any(parameter => parameter.LiveContext);
        bool mapper = inputs.Any(parameter => parameter.Mapper);
        bool originalTransport = inputs.Any(parameter => parameter.Name == "useOriginalTransport");
        string contract = counterpart ? "counterpart_binding" : behavior ? "target_behavior_binding" :
            originalTransport ? "original_transport_adapter" : application ? "application_conversion_contract" :
            live ? "destination_context_conversion" : mapper ? "component_mapping_conversion" : "typed_value_or_behavior_conversion";
        return new(Signature(method), sourceMatch, Format(receiver), Format(method.ReturnType),
            ReturnMatches(method.ReturnType, target), inputs, live, mapper, originalTransport,
            parameters.Skip(1).Where(parameter => !parameter.IsOptional).Select(parameter => parameter.Name ?? "?").ToArray(),
            method.IsGenericMethodDefinition ? method.GetGenericArguments().Select(argument => argument.Name).ToArray() : [],
            counterpart, behavior, application, contract);
    }

    private static bool ExpectedDeclaration(MethodEvidence match)
        => match.SourceMatch is "exact" or "generic_definition" && match.ReturnsExpectedTarget;

    private static string? MatchSource(Type receiver, Type source)
    {
        if (receiver == source) return "exact";
        if (receiver.IsGenericParameter) return "unbound_generic_parameter";
        if (receiver == typeof(object) || receiver == typeof(Delegate) || receiver == typeof(ValueType) || receiver == typeof(Enum))
            return "general_bcl_receiver";
        if (SameGenericDefinition(receiver, source))
            return receiver.ContainsGenericParameters ? "generic_definition" : "closed_generic_specialization";
        if (receiver.IsAssignableFrom(source)) return receiver.IsInterface ? "interface" : "base_class";
        foreach (Type related in Hierarchy(source))
            if (SameGenericDefinition(receiver, related) && receiver.ContainsGenericParameters)
                return receiver.IsInterface ? "generic_interface" : "generic_base_class";
        return null;
    }

    private static bool SpecificReceiver(string match) => match is not "unbound_generic_parameter" and not "general_bcl_receiver";

    private static IEnumerable<Type> Hierarchy(Type source)
    {
        foreach (Type contract in source.GetInterfaces()) yield return contract;
        for (Type? parent = source.BaseType; parent != null; parent = parent.BaseType) yield return parent;
    }

    private static bool SameGenericDefinition(Type first, Type second)
        => first.IsGenericType && second.IsGenericType && first.GetGenericTypeDefinition() == second.GetGenericTypeDefinition();

    private static bool ReturnMatches(Type returned, Type? expected)
    {
        if (expected == null) return false;
        if (returned.IsGenericType && returned.GetGenericTypeDefinition() is var wrapper &&
            (wrapper == typeof(Task<>) || wrapper == typeof(ValueTask<>)))
            returned = returned.GetGenericArguments()[0];
        return returned == expected || SameGenericDefinition(returned, expected) || expected.IsAssignableFrom(returned);
    }

    private static bool MapperParameter(ParameterInfo parameter)
        => typeof(Delegate).IsAssignableFrom(parameter.ParameterType)
            || parameter.ParameterType.Namespace == "FluxerFramework.Interop" &&
                (parameter.ParameterType.Name.EndsWith("Mapping", StringComparison.Ordinal) ||
                 parameter.ParameterType.Name is "FluxerAutoModActionSnapshotBinding");

    private static bool LiveParameter(ParameterInfo parameter)
        => typeof(FluxerFramework.IDiscordClient).IsAssignableFrom(parameter.ParameterType) ||
            parameter.ParameterType.FullName is "FluxerFramework.Interop.IFluxerIdMapping"
            or "FluxerFramework.Interop.IFluxerRoleIdMapping" or "FluxerFramework.Interop.IFluxerGuildAssetIdMapping"
            or "FluxerFramework.Interop.IFluxerEntityIdentityMapping" or "FluxerFramework.Interop.FluxerEntityConversionContext"
            or "FluxerFramework.Interop.FluxerInteractionContextMapping" or "FluxerFramework.Interop.FluxerCommandGraph"
            or "FluxerFramework.Interop.FluxerInteractionGraph" or "FluxerFramework.Interop.FluxerInteractionModalGraph";

    private static bool CounterpartParameter(ParameterInfo parameter)
        => parameter.ParameterType.FullName is "FluxerFramework.Interop.FluxerClientBinding"
            or "FluxerFramework.Interop.FluxerWebhookClientBinding" or "FluxerFramework.Interop.FluxerSocketVoiceGrantBinding"
            or "FluxerFramework.Interop.FluxerAudioPipelineBinding" or "FluxerFramework.Interop.FluxerDaveBindings";

    private static bool BehaviorParameter(ParameterInfo parameter, Type source, Type? target)
    {
        var type = parameter.ParameterType;
        if (typeof(Delegate).IsAssignableFrom(source) && target == type) return true;
        if (type.Namespace != "FluxerFramework.Interop") return false;
        string name = type.IsGenericType ? type.GetGenericTypeDefinition().Name.Split('`')[0] : type.Name;
        return name is "FluxerCommandModuleBinding" or "FluxerInteractionModuleBinding" or "FluxerModalOperationBinding"
            or "FluxerSlashTypeConverterBinding" or "FluxerInteractionTypeReaderBinding" or "FluxerModalTypeConverterBinding"
            or "FluxerInteractionReadBinding" or "FluxerAutocompleteOperationBinding";
    }

    private static bool WholeSourceMapper(ParameterInfo parameter, Type source, Type? target)
    {
        var type = parameter.ParameterType;
        if (!typeof(Delegate).IsAssignableFrom(type)) return false;
        var invoke = type.GetMethod("Invoke");
        if (invoke is null || !ReturnMatches(invoke.ReturnType, target)) return false;
        var arguments = invoke.GetParameters();
        return arguments.Length == 1 &&
            (arguments[0].ParameterType == source || SameGenericDefinition(arguments[0].ParameterType, source));
    }

    private static bool DetachedCandidate(Type source)
        => source.IsEnum || source.IsValueType || typeof(Attribute).IsAssignableFrom(source)
            || !typeof(Delegate).IsAssignableFrom(source) && !source.IsInterface && !source.IsAbstract &&
               !Hierarchy(source).Any(type => type.FullName?.StartsWith("Discord.IEntity`", StringComparison.Ordinal) == true)
               && new[] { "Properties", "Config", "Result", "Value", "Builder", "Info" }.Any(suffix => source.Name.EndsWith(suffix, StringComparison.Ordinal));

    private static string Kind(Type type) => type.IsEnum ? "enum" : type.IsInterface ? "interface" :
        type.IsAbstract && type.IsSealed ? "static_class" : typeof(Delegate).IsAssignableFrom(type) ? "delegate" :
        typeof(Attribute).IsAssignableFrom(type) ? "attribute" : type.IsValueType ? (type.IsByRefLike ? "ref_struct" : "struct") :
        type.IsAbstract ? "abstract_class" : "class";

    private static string MapName(string name) => name.StartsWith("Discord.", StringComparison.Ordinal)
        ? "FluxerFramework." + name[8..] : name;

    private static string Signature(MethodInfo method)
        => $"{method.DeclaringType!.FullName}.{method.Name}{(method.IsGenericMethodDefinition ? "<" + string.Join(",", method.GetGenericArguments().Select(argument => argument.Name)) + ">" : "")}({string.Join(", ", method.GetParameters().Select(parameter => Format(parameter.ParameterType) + " " + parameter.Name + (parameter.IsOptional ? " = optional" : "")))}) -> {Format(method.ReturnType)}";

    private static string Format(Type type)
    {
        if (type.IsGenericParameter) return type.Name;
        if (type.IsByRef) return Format(type.GetElementType()!) + "&";
        if (type.IsPointer) return Format(type.GetElementType()!) + "*";
        if (type.IsArray) return Format(type.GetElementType()!) + "[" + new string(',', type.GetArrayRank() - 1) + "]";
        if (!type.IsGenericType) return type.FullName ?? type.Name;
        return (type.GetGenericTypeDefinition().FullName ?? type.Name).Split('`')[0] + "<" +
            string.Join(",", type.GetGenericArguments().Select(Format)) + ">";
    }

    private static Assembly? LoadAssembly(string name, List<string> errors)
    {
        try { return Assembly.Load(new AssemblyName(name)); }
        catch (Exception exception) { errors.Add($"Cannot load {name}: {exception.GetType().Name}: {exception.Message}"); return null; }
    }

    private static Type[] PublicTypes(Assembly assembly, List<string> errors)
    {
        try { return assembly.GetExportedTypes().Where(SourceLevelType).ToArray(); }
        catch (ReflectionTypeLoadException exception)
        {
            errors.Add($"Cannot inspect every public type in {assembly.GetName().Name}: " + string.Join("; ", exception.LoaderExceptions.Select(error => error?.Message)));
            return exception.Types.OfType<Type>().Where(type => type.IsVisible && SourceLevelType(type)).ToArray();
        }
    }

    private static bool SourceLevelType(Type type) => !type.Name.Contains('<');

    private static void AddSourceOnlyProvider(string repository, BaselineSourceMode sourceMode, Dictionary<string, Type[]> targets,
        List<AssemblyEntry> assemblies, List<TypeEntry> types, List<BaselineSourceEntry> evidence, List<string> errors)
    {
        const string sourceName = "Discord.Net.Providers.WS4Net.WS4NetProvider";
        string? source = ReadPinnedSource(repository, ProviderSource, sourceMode, evidence, errors);
        string? client = ReadPinnedSource(repository, ClientSource, sourceMode, evidence, errors);
        bool verified = source is not null && source.Contains("public static class WS4NetProvider", StringComparison.Ordinal)
            && source.Contains("namespace Discord.Net.Providers.WS4Net", StringComparison.Ordinal)
            && source.Contains("public static readonly WebSocketProvider Instance", StringComparison.Ordinal)
            && client is not null && client.Contains("internal class WS4NetClient", StringComparison.Ordinal);
        if (!verified) errors.Add("The baseline WS4Net public/static and internal/client declarations could not be verified.");
        string expected = MapName(sourceName);
        targets.TryGetValue(expected, out var target);
        assemblies.Add(new("Discord.Net.Providers.WS4Net", "FluxerFramework.Providers.WS4Net", "baseline_pinned_source", null,
            null, null, verified, target != null));
        types.Add(new("Discord.Net.Providers.WS4Net", sourceName, "static_class", "baseline_pinned_source", expected,
            target?.FirstOrDefault()?.Assembly.GetName().Name, target?.FirstOrDefault()?.FullName, target != null,
            target == null ? "missing_target_static_api" : "static_api_no_instance", "System.Object", [], false, []));
    }

    private static BaselineSourceMode ParseSourceMode(string mode) => mode switch
    {
        "auto" => BaselineSourceMode.Auto,
        "embedded" => BaselineSourceMode.Embedded,
        "repository" => BaselineSourceMode.Repository,
        _ => throw new ArgumentException($"Unknown baseline source mode: {mode}. Expected auto, embedded or repository.")
    };

    private static string? ReadPinnedSource(string repository, PinnedSourceFile file, BaselineSourceMode mode,
        List<BaselineSourceEntry> evidence, List<string> errors)
    {
        string[] origins = mode switch
        {
            BaselineSourceMode.Embedded => ["embedded"],
            BaselineSourceMode.Repository => ["repository"],
            _ => ["git", "embedded", "repository"]
        };
        var failures = new List<string>();
        foreach (string origin in origins)
        {
            try
            {
                string? source;
                if (origin == "git")
                {
                    source = GitSource(repository, file.GitPath, out string? gitError);
                    if (source is null)
                    {
                        failures.Add("git: " + gitError);
                        continue;
                    }
                }
                else if (origin == "embedded")
                {
                    using var stream = typeof(CompatibilityAudit).Assembly.GetManifestResourceStream(SourceResourcePrefix + file.FileName);
                    if (stream is null)
                    {
                        failures.Add("embedded: snapshot resource not found");
                        continue;
                    }
                    using var reader = new StreamReader(stream, new UTF8Encoding(false, true));
                    source = reader.ReadToEnd();
                }
                else
                    source = File.ReadAllText(Path.Combine(repository, "tools", "FluxerFramework.CompatibilityAudit", "baseline", file.FileName),
                        new UTF8Encoding(false, true));

                string normalized = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
                string sha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized))).ToLowerInvariant();
                if (!string.Equals(sha256, file.NormalizedLfSha256, StringComparison.Ordinal))
                {
                    failures.Add($"{origin}: normalized-LF SHA-256 mismatch (expected {file.NormalizedLfSha256}, got {sha256})");
                    continue;
                }
                evidence.Add(new(file.GitPath, SourceCommit, origin, file.NormalizedLfSha256, sha256));
                return normalized;
            }
            catch (Exception exception)
            {
                failures.Add($"{origin}: {exception.GetType().Name}: {exception.Message}");
            }
        }
        errors.Add($"Cannot read verified baseline {file.GitPath}: " + string.Join("; ", failures));
        return null;
    }

    private static string? GitSource(string repository, string path, out string? failure)
    {
        var start = new ProcessStartInfo("git")
        {
            WorkingDirectory = repository, RedirectStandardOutput = true, RedirectStandardError = true,
            UseShellExecute = false, CreateNoWindow = true, StandardOutputEncoding = new UTF8Encoding(false, true)
        };
        start.ArgumentList.Add("show");
        start.ArgumentList.Add(SourceCommit + ":" + path);
        try
        {
            using var process = Process.Start(start)!;
            string source = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();
            if (process.ExitCode == 0)
            {
                failure = null;
                return source;
            }
            failure = error.Trim();
        }
        catch (Exception exception) { failure = exception.GetType().Name + ": " + exception.Message; }
        return null;
    }

    private static string FindRepository()
    {
        for (var directory = new DirectoryInfo(Environment.CurrentDirectory); directory != null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "FluxerFramework.slnx"))) return directory.FullName;
        throw new DirectoryNotFoundException("Run the audit within the FluxerFramework checkout.");
    }

    private static string Report(AuditDocument document)
    {
        var text = new StringBuilder("# Public type compatibility audit\n\n");
        text.AppendLine($"Baseline: Discord.NET {Baseline}. Public types: {document.Types.Count}. ToFluxer declarations: {document.ConverterDeclarations}.\n");
        text.AppendLine("This is a declaration inventory. It does not certify converter behavior, complete state preservation, supported server operations, or NativeAOT. Inherited signatures and explicit application mappings are not automatic typed conversions.\n");
        int missingDeclarations = document.Types.Count(type => type.Kind != "static_class" && !type.ConverterMatches.Any(ExpectedDeclaration));
        text.AppendLine($"Non-static types without an exact/generic-definition converter returning their expected target: {missingDeclarations}. A zero count includes the separately identified counterpart bindings, target behavior bindings and application contracts; it does not mean those states are automatically copied.\n");
        text.AppendLine("| Classification | Count |\n| --- | ---: |");
        foreach (var group in document.Types.GroupBy(type => type.Coverage).OrderBy(group => group.Key, StringComparer.Ordinal))
            text.AppendLine($"| {group.Key} | {group.Count()} |");
        text.AppendLine("\n## Pinned provider source evidence\n");
        text.AppendLine("Each accepted snapshot must match its checked-in normalized-LF SHA-256 before declaration inspection.\n");
        text.AppendLine("| Source | Origin | Verified SHA-256 |\n| --- | --- | --- |");
        foreach (var source in document.BaselineSources)
            text.AppendLine($"| `{source.Path}` | {source.Origin} | `{source.ActualNormalizedLfSha256}` |");
        text.AppendLine("\n## Non-static types without the required converter declaration\n");
        foreach (var item in document.Types.Where(type => type.Kind != "static_class" && !type.ConverterMatches.Any(ExpectedDeclaration)))
            text.AppendLine($"- `{item.SourceAssembly}` / `{item.SourceType}` ({item.Coverage})");
        text.AppendLine("\n## Bindings and application contracts\n");
        text.AppendLine("These require caller-supplied independently initialized target state or target operations. They are not automatic state-copy implementations. Per-overload evidence includes contractKind, required parameters and whole-source mapper flags.\n");
        foreach (var item in document.Types.Where(type => type.Coverage is "declared_counterpart_binding" or "declared_target_behavior_binding" or "declared_application_conversion_contract"))
            text.AppendLine($"- `{item.SourceType}`: {item.Coverage}");
        text.AppendLine("\n## Concrete detached candidates without a converter\n");
        foreach (var item in document.Types.Where(type => type.DetachedCandidate && type.Coverage == "missing_converter")
                     .OrderByDescending(type => type.Kind == "enum").ThenBy(type => type.SourceAssembly, StringComparer.Ordinal)
                     .ThenBy(type => type.SourceType, StringComparer.Ordinal).Take(40))
            text.AppendLine($"- `{item.SourceAssembly}` / `{item.SourceType}` ({item.Kind})");
        text.AppendLine("\nThe complete per-type map and every matching overload, required mapper, context, and return type are in `types.json`.\n");
        text.AppendLine("## Scope and caveats\n");
        foreach (string note in document.ScopeNotes) text.AppendLine("- " + note);
        if (document.HealthErrors.Count != 0)
        {
            text.AppendLine("\n## Inspection errors\n");
            foreach (string error in document.HealthErrors) text.AppendLine("- " + error);
        }
        return text.ToString();
    }

    private enum BaselineSourceMode { Auto, Embedded, Repository }
}

internal sealed record PinnedSourceFile(string FileName, string GitPath, string NormalizedLfSha256);
internal sealed record BaselineSourceEntry(string Path, string SourceCommit, string Origin,
    string ExpectedNormalizedLfSha256, string ActualNormalizedLfSha256);

internal sealed record AuditDocument(int SchemaVersion, DateTimeOffset GeneratedAtUtc, string BaselineVersion,
    string BaselineSourceCommit, string[] ScopeNotes, List<AssemblyEntry> Assemblies, List<TypeEntry> Types,
    List<string> HealthErrors, int ConverterDeclarations, List<BaselineSourceEntry> BaselineSources);
internal sealed record AssemblyEntry(string SourceAssembly, string TargetAssembly, string SourceProvenance,
    string? PackageVersion, string? AssemblyVersion, string? InformationalVersion, bool SourceAvailable, bool TargetAvailable);
internal sealed record TypeEntry(string SourceAssembly, string SourceType, string Kind, string SourceProvenance,
    string ExpectedTargetType, string? TargetAssembly, string? TargetType, bool TargetExists, string Coverage,
    string? SourceBaseType, string[] SourceInterfaces, bool DetachedCandidate, MethodEvidence[] ConverterMatches);
internal sealed record MethodEvidence(string Signature, string SourceMatch, string ReceiverType, string ReturnType,
    bool ReturnsExpectedTarget, ParameterEntry[] Parameters, bool RequiresLiveContext, bool HasMapperParameter,
    bool RequiresOriginalTransport, string[] RequiredParameters, string[] GenericParameters,
    bool RequiresCounterpartBinding, bool RequiresTargetBehavior, bool RequiresApplicationConversion, string ContractKind);
internal sealed record ParameterEntry(string Name, string Type, bool Optional, bool Mapper, bool LiveContext,
    bool CounterpartBinding, bool TargetBehavior, bool WholeSourceMapper);

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(AuditDocument))]
internal partial class CompatibilityAuditJsonContext : JsonSerializerContext { }
