using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

// Compare C# call sites after mapping namespaces. Parameter names matter for named arguments.
// Keep the original member names, including aliases exposed for source compatibility.
internal static class MemberAudit
{
    private const BindingFlags Declared = BindingFlags.DeclaredOnly | BindingFlags.Static |
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    internal static int Write(string output, IEnumerable<Type> sources, Dictionary<string, Type[]> targets)
    {
        var expected = new SortedSet<string>(StringComparer.Ordinal);
        var actual = new HashSet<string>(StringComparer.Ordinal);
        var optionalTails = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var source in sources)
        {
            expected.UnionWith(Declarations(source));
            if (targets.TryGetValue(Name(source.IsGenericType ? source.GetGenericTypeDefinition() : source), out var candidates))
                foreach (var target in candidates)
                    actual.UnionWith(Declarations(target, optionalTails));
        }

        // WS4Net was distributed as source. Program verifies the pinned files and the provider's visibility.
        const string provider = "FluxerFramework.Net.Providers.WS4Net.WS4NetProvider";
        expected.Add(provider + " | public static readonly field FluxerFramework.Net.WebSockets.WebSocketProvider Instance");
        if (targets.TryGetValue(provider, out var providers))
            foreach (var target in providers)
                actual.UnionWith(Declarations(target, optionalTails));

        var unmatched = expected.Where(signature => !actual.Contains(signature)).ToArray();
        var missing = unmatched.Where(signature => !optionalTails.ContainsKey(signature)).ToArray();
        var extended = unmatched.Where(optionalTails.ContainsKey).Select(signature => signature + " -> " + optionalTails[signature]).ToArray();
        Directory.CreateDirectory(output);
        File.WriteAllLines(Path.Combine(output, "members.txt"), expected, new UTF8Encoding(false));
        File.WriteAllLines(Path.Combine(output, "missing-members.txt"), missing, new UTF8Encoding(false));
        File.WriteAllLines(Path.Combine(output, "extended-members.txt"), extended, new UTF8Encoding(false));
        Console.WriteLine($"Compared {expected.Count} public/protected declarations after namespace mapping. Exact shapes: {expected.Count - unmatched.Length}. Optional trailing parameters: {extended.Length}. Missing: {missing.Length}.");
        return unmatched.Length;
    }

    private static IEnumerable<string> Declarations(Type type, Dictionary<string, string>? optionalTails = null)
    {
        var prefix = Name(type) + " | ";
        // Include accessors separately to detect the loss of a setter, event subscription or indexer.
        foreach (var method in type.GetMethods(Declared).Cast<MethodBase>().Concat(type.GetConstructors(Declared)))
        {
            if (!method.IsPublic && !method.IsFamily && !method.IsFamilyOrAssembly)
                continue;
            var visibility = method.IsPublic ? "public " : "protected ";
            var modifiers = (method.IsStatic ? "static " : "") +
                (method.IsDefined(typeof(ExtensionAttribute), false) ? "extension " : "") +
                (method.IsAbstract ? "abstract " : method.IsVirtual && !method.IsFinal ? "virtual " : "");
            var result = method is MethodInfo info ? TypeRef(info.ReturnType) + " " : "";
            var generic = method.IsGenericMethod ? "<" + string.Join(",", method.GetGenericArguments().Select(Generic)) + ">" : "";
            var head = prefix + visibility + modifiers + result + method.Name + generic + "(";
            var parameters = method.GetParameters();
            var formatted = parameters.Select(Parameter).ToArray();
            var full = head + string.Join(", ", formatted) + ")";
            yield return full;

            // Direct calls can omit a trailing optional parameter. Method groups and reflection may
            // require the exact arity, so keep these differences in their own report.
            if (optionalTails != null && (method.IsConstructor || (!method.IsVirtual && !method.IsSpecialName)))
            {
                for (var n = parameters.Length - 1; n >= 0 && parameters[n].IsOptional; n--)
                    optionalTails.TryAdd(head + string.Join(", ", formatted, 0, n) + ")", full);
            }
        }

        foreach (var field in type.GetFields(Declared))
        {
            if (field.IsSpecialName || (!field.IsPublic && !field.IsFamily && !field.IsFamilyOrAssembly))
                continue;
            yield return prefix + (field.IsPublic ? "public " : "protected ") + (field.IsStatic ? "static " : "") +
                (field.IsLiteral ? "const " : field.IsInitOnly ? "readonly " : "") + "field " + TypeRef(field.FieldType) + " " + field.Name;
        }
    }

    private static string Parameter(ParameterInfo p)
    {
        var modifier = p.IsOut ? "out " : p.IsIn ? "in " : p.ParameterType.IsByRef ? "ref " :
            p.IsDefined(typeof(ParamArrayAttribute), false) || p.IsDefined(typeof(ParamCollectionAttribute), false) ? "params " : "";
        return modifier + TypeRef(p.ParameterType) + " " + p.Name + (p.IsOptional ? " = optional" : "");
    }

    private static string Generic(Type type) => TypeRef(type) + ":" + (int)type.GenericParameterAttributes +
        string.Concat(type.GetGenericParameterConstraints().Select(TypeRef).Order(StringComparer.Ordinal).Select(x => ":" + x));

    private static string Name(Type type)
    {
        var name = type.FullName ?? type.Name;
        return name.StartsWith("Discord.", StringComparison.Ordinal) ? "FluxerFramework." + name[8..] : name;
    }

    private static string TypeRef(Type type)
    {
        if (type.IsGenericParameter)
            return (type.DeclaringMethod == null ? "!" : "!!") + type.GenericParameterPosition;
        if (type.IsByRef) return TypeRef(type.GetElementType()!) + "&";
        if (type.IsPointer) return TypeRef(type.GetElementType()!) + "*";
        if (type.IsArray) return TypeRef(type.GetElementType()!) + "[" + new string(',', type.GetArrayRank() - 1) + "]";
        if (!type.IsGenericType) return Name(type);
        return Name(type.GetGenericTypeDefinition()) + "<" + string.Join(",", type.GetGenericArguments().Select(TypeRef)) + ">";
    }
}
