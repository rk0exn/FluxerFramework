using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

/// <summary>
/// Explicit implementations of target operations. These bindings rebuild application behavior;
/// they do not automatically translate arbitrary source code, captured state, or transports.
/// </summary>
public class FluxerInteractionReadBinding<TData>
{
    public required Func<Type, bool> CanConvertTo { get; init; }
    public required Func<FluxerFramework.IInteractionContext, TData, IServiceProvider, Task<F.TypeConverterResult>> Read { get; init; }
    internal virtual void Validate()
    { ArgumentNullException.ThrowIfNull(CanConvertTo); ArgumentNullException.ThrowIfNull(Read); }
}

public sealed class FluxerSlashTypeConverterBinding : FluxerInteractionReadBinding<FluxerFramework.IApplicationCommandInteractionDataOption>
{
    public required FluxerFramework.ApplicationCommandOptionType OptionType { get; init; }
    public required Action<FluxerFramework.ApplicationCommandOptionProperties, F.IParameterInfo> Write { get; init; }
    internal override void Validate() { base.Validate(); ArgumentNullException.ThrowIfNull(Write); }
}

public sealed class FluxerInteractionTypeReaderBinding : FluxerInteractionReadBinding<string>
{
    public required Func<object, IServiceProvider, Task<string>> Serialize { get; init; }
    internal override void Validate() { base.Validate(); ArgumentNullException.ThrowIfNull(Serialize); }
}

/// <summary>Statically typed target implementations of the generic modal write operation.</summary>
public interface IFluxerModalConverterWriter
{
    Task WriteAsync<TBuilder>(TBuilder builder, FluxerFramework.IDiscordInteraction interaction, F.InputComponentInfo component, object value)
        where TBuilder : class, FluxerFramework.IInteractableComponentBuilder;
}

public sealed class FluxerModalTypeConverterBinding : FluxerInteractionReadBinding<FluxerFramework.IComponentInteractionData>
{
    public required IFluxerModalConverterWriter Writer { get; init; }
    internal override void Validate() { base.Validate(); ArgumentNullException.ThrowIfNull(Writer); }
}

public sealed class FluxerAutocompleteOperationBinding
{
    public required F.InteractionService Service { get; init; }
    public required Func<FluxerFramework.IInteractionContext, FluxerFramework.IAutocompleteInteraction, F.IParameterInfo, IServiceProvider, Task<F.AutocompletionResult>> GenerateSuggestions { get; init; }
    /// <summary>Used for interface implementations whose execution behavior is application-owned.</summary>
    public Func<FluxerFramework.IInteractionContext, FluxerFramework.IAutocompleteInteraction, F.IParameterInfo, IServiceProvider, Task<F.IResult>>? Execute { get; init; }
    /// <summary>Used for standard AutocompleteHandler implementations with the target framework execution pipeline.</summary>
    public Func<FluxerFramework.IInteractionContext, string>? LogString { get; init; }
    internal void Validate()
    { ArgumentNullException.ThrowIfNull(Service); ArgumentNullException.ThrowIfNull(GenerateSuggestions); }
}

/// <summary>Explicit target title behavior for an application-owned modal instance.</summary>
public sealed class FluxerModalOperationBinding
{
    public required Func<string> GetTitle { get; init; }
}

public static class FluxerInteractionGraphOperationConversionExtensions
{
    public static F.IModal ToFluxer(this D.IModal value, FluxerModalOperationBinding binding)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(binding);
        ArgumentNullException.ThrowIfNull(binding.GetTitle);
        return new BoundModal(binding);
    }
    public static F.TypeConverter ToFluxer(this D.TypeConverter value, FluxerSlashTypeConverterBinding binding)
    { Check(value, binding); return new BoundSlashConverter(binding); }
    public static F.TypeConverter<TTarget> ToFluxer<TSource, TTarget>(this D.TypeConverter<TSource> value, FluxerSlashTypeConverterBinding binding)
    { Check(value, binding); return new BoundGenericSlashConverter<TTarget>(binding); }
    public static F.ComponentTypeConverter ToFluxer(this D.ComponentTypeConverter value, FluxerInteractionReadBinding<FluxerFramework.IComponentInteractionData> binding)
    { Check(value, binding); return new BoundComponentConverter(binding); }
    public static F.ComponentTypeConverter<TTarget> ToFluxer<TSource, TTarget>(this D.ComponentTypeConverter<TSource> value,
        FluxerInteractionReadBinding<FluxerFramework.IComponentInteractionData> binding)
    { Check(value, binding); return new BoundGenericComponentConverter<TTarget>(binding); }
    public static F.TypeReader ToFluxer(this D.TypeReader value, FluxerInteractionTypeReaderBinding binding)
    { Check(value, binding); return new BoundReader(binding); }
    public static F.TypeReader<TTarget> ToFluxer<TSource, TTarget>(this D.TypeReader<TSource> value, FluxerInteractionTypeReaderBinding binding)
    { Check(value, binding); return new BoundGenericReader<TTarget>(binding); }
    public static F.ModalComponentTypeConverter ToFluxer(this D.ModalComponentTypeConverter value, FluxerModalTypeConverterBinding binding)
    { Check(value, binding); return new BoundModalConverter(binding); }
    public static F.ModalComponentTypeConverter<TTarget> ToFluxer<TSource, TTarget>(this D.ModalComponentTypeConverter<TSource> value,
        FluxerModalTypeConverterBinding binding)
    { Check(value, binding); return new BoundGenericModalConverter<TTarget>(binding); }
    public static F.IAutocompleteHandler ToFluxer(this D.IAutocompleteHandler value, FluxerAutocompleteOperationBinding binding)
    {
        ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(binding); binding.Validate();
        if (binding.Execute is null) throw new NotSupportedException("An interface autocomplete handler requires explicit target execution behavior.");
        return new BoundInterfaceAutocomplete(binding);
    }
    public static F.AutocompleteHandler ToFluxer(this D.AutocompleteHandler value, FluxerAutocompleteOperationBinding binding)
    {
        ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(binding); binding.Validate();
        if (binding.LogString is null) throw new NotSupportedException("A target autocomplete log-string implementation is required.");
        if (binding.Execute is not null) throw new ArgumentException("The standard AutocompleteHandler uses its own target framework execution pipeline; use the interface overload for custom execution.", nameof(binding));
        return new BoundAutocomplete(binding) { InteractionService = binding.Service };
    }

    /// <summary>Binds a target execution delegate; source code and source captured state are never invoked.</summary>
    public static F.ExecuteCallback ToFluxer(this D.ExecuteCallback value, F.ExecuteCallback target)
    {
        ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(target);
        return (context, args, services, command) => target(context, args, services, command)
            ?? throw new FluxerMappingException("The target execution callback returned a null task.");
    }
    public static F.ComplexParameterInitializer ToFluxer(this D.ComplexParameterInitializer value, F.ComplexParameterInitializer target)
    { ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(target); return args => target(args); }
    public static F.ModalInitializer ToFluxer(this D.ModalInitializer value, F.ModalInitializer target)
    { ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(target); return args => target(args); }

    private static void Check<TData>(object value, FluxerInteractionReadBinding<TData> binding)
    { ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(binding); binding.Validate(); }
    private static Task<F.TypeConverterResult> Read<TData>(FluxerInteractionReadBinding<TData> binding,
        FluxerFramework.IInteractionContext context, TData data, IServiceProvider services)
        => binding.Read(context, data, services) ?? throw new FluxerMappingException("The target converter returned a null task.");

    private sealed class BoundSlashConverter(FluxerSlashTypeConverterBinding binding) : F.TypeConverter
    {
        public override bool CanConvertTo(Type type) => binding.CanConvertTo(type);
        public override FluxerFramework.ApplicationCommandOptionType GetDiscordType() => binding.OptionType;
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IApplicationCommandInteractionDataOption option, IServiceProvider services) => Read(binding, context, option, services);
        public override void Write(FluxerFramework.ApplicationCommandOptionProperties properties, F.IParameterInfo parameter) => binding.Write(properties, parameter);
    }
    private sealed class BoundGenericSlashConverter<T>(FluxerSlashTypeConverterBinding binding) : F.TypeConverter<T>
    {
        public override FluxerFramework.ApplicationCommandOptionType GetDiscordType() => binding.OptionType;
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IApplicationCommandInteractionDataOption option, IServiceProvider services) => Read(binding, context, option, services);
        public override void Write(FluxerFramework.ApplicationCommandOptionProperties properties, F.IParameterInfo parameter) => binding.Write(properties, parameter);
    }
    private sealed class BoundComponentConverter(FluxerInteractionReadBinding<FluxerFramework.IComponentInteractionData> binding) : F.ComponentTypeConverter
    {
        public override bool CanConvertTo(Type type) => binding.CanConvertTo(type);
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services) => Read(binding, context, option, services);
    }
    private sealed class BoundGenericComponentConverter<T>(FluxerInteractionReadBinding<FluxerFramework.IComponentInteractionData> binding) : F.ComponentTypeConverter<T>
    {
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services) => Read(binding, context, option, services);
    }
    private sealed class BoundReader(FluxerInteractionTypeReaderBinding binding) : F.TypeReader
    {
        public override bool CanConvertTo(Type type) => binding.CanConvertTo(type);
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, string option, IServiceProvider services) => Read(binding, context, option, services);
        public override Task<string> SerializeAsync(object value, IServiceProvider services) => binding.Serialize(value, services)
            ?? throw new FluxerMappingException("The target reader serializer returned a null task.");
    }
    private sealed class BoundGenericReader<T>(FluxerInteractionTypeReaderBinding binding) : F.TypeReader<T>
    {
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, string option, IServiceProvider services) => Read(binding, context, option, services);
        public override Task<string> SerializeAsync(object value, IServiceProvider services) => binding.Serialize(value, services)
            ?? throw new FluxerMappingException("The target reader serializer returned a null task.");
    }
    private sealed class BoundModalConverter(FluxerModalTypeConverterBinding binding) : F.ModalComponentTypeConverter
    {
        public override bool CanConvertTo(Type type) => binding.CanConvertTo(type);
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services) => Read(binding, context, option, services);
        public override Task WriteAsync<TBuilder>(TBuilder builder, FluxerFramework.IDiscordInteraction interaction, F.InputComponentInfo component, object value)
            => binding.Writer.WriteAsync(builder, interaction, component, value) ?? throw new FluxerMappingException("The target modal writer returned a null task.");
    }
    private sealed class BoundGenericModalConverter<T>(FluxerModalTypeConverterBinding binding) : F.ModalComponentTypeConverter<T>
    {
        public override Task<F.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services) => Read(binding, context, option, services);
        public override Task WriteAsync<TBuilder>(TBuilder builder, FluxerFramework.IDiscordInteraction interaction, F.InputComponentInfo component, object value)
            => binding.Writer.WriteAsync(builder, interaction, component, value) ?? throw new FluxerMappingException("The target modal writer returned a null task.");
    }
    private sealed class BoundInterfaceAutocomplete(FluxerAutocompleteOperationBinding binding) : F.IAutocompleteHandler
    {
        public F.InteractionService InteractionService => binding.Service;
        public Task<F.AutocompletionResult> GenerateSuggestionsAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IAutocompleteInteraction interaction,
            F.IParameterInfo parameter, IServiceProvider services) => binding.GenerateSuggestions(context, interaction, parameter, services)
                ?? throw new FluxerMappingException("The target autocomplete suggestions returned a null task.");
        public Task<F.IResult> ExecuteAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IAutocompleteInteraction interaction,
            F.IParameterInfo parameter, IServiceProvider services) => binding.Execute!(context, interaction, parameter, services)
                ?? throw new FluxerMappingException("The target autocomplete execution returned a null task.");
    }
    private sealed class BoundAutocomplete(FluxerAutocompleteOperationBinding binding) : F.AutocompleteHandler
    {
        public override Task<F.AutocompletionResult> GenerateSuggestionsAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IAutocompleteInteraction interaction,
            F.IParameterInfo parameter, IServiceProvider services) => binding.GenerateSuggestions(context, interaction, parameter, services)
                ?? throw new FluxerMappingException("The target autocomplete suggestions returned a null task.");
        protected override string GetLogString(FluxerFramework.IInteractionContext context) => binding.LogString!(context);
    }
    private sealed class BoundModal(FluxerModalOperationBinding binding) : F.IModal
    {
        public string Title => binding.GetTitle();
    }
}
