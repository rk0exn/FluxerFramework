using FluxerFramework.Interop;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Diagnostics.CodeAnalysis;

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static unsafe void CheckNativeValueCopy()
{
    var pointer = (byte*)System.Runtime.InteropServices.NativeMemory.Alloc(3);
    try
    {
        pointer[0] = 1; pointer[1] = 2; pointer[2] = 255;
        var source = new Discord.LibDave.DaveAllocatedSpan<byte>(pointer, 3);
        var copied = source.ToFluxer();
        try
        {
            pointer[0] = 9;
            Check(copied.ToArray().SequenceEqual(new byte[] { 1, 2, 255 }), "independently allocated native values");
            var alias = copied;
            copied.Dispose();
            Check(alias.IsNull, "value copies share one release owner");
            alias.Dispose();
            using var widened = source.ToFluxer<byte, ushort>(static value => (ushort)(value + 1000));
            Check(widened.ToArray().SequenceEqual(new ushort[] { 1009, 1002, 1255 }), "closed unmanaged element mapping");
        }
        finally { copied.Dispose(); }
    }
    finally { System.Runtime.InteropServices.NativeMemory.Free(pointer); }
}
CheckNativeValueCopy();

var original = new Discord.EmbedBuilder
{
    Title = "title", Description = "description", Url = "https://example.com/",
    Color = new Discord.Color(0x123456), Timestamp = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
    Author = new() { Name = "author", Url = "https://example.com/author", IconUrl = "https://example.com/icon" },
    Footer = new() { Text = "footer", IconUrl = "https://example.com/footer" },
    ImageUrl = "https://example.com/image", ThumbnailUrl = "https://example.com/thumbnail"
};
original.AddField("field", "value", true);
var converted = original.ToFluxer();
Check(converted.Title == original.Title && converted.Description == original.Description && converted.Url == original.Url, "embed text");
Check(converted.Color?.RawValue == 0x123456 && converted.Timestamp == original.Timestamp, "embed metadata");
Check(converted.Author?.Name == "author" && converted.Footer?.Text == "footer", "author and footer");
Check(converted.ImageUrl == original.ImageUrl && converted.ThumbnailUrl == original.ThumbnailUrl, "image URLs");
Check(converted.Fields.Count == 1 && converted.Fields[0].Name == "field" && (string)converted.Fields[0].Value == "value" && converted.Fields[0].IsInline, "embed fields");
original.Fields[0].Name = "changed";
Check(converted.Fields[0].Name == "field", "independent copies");
var mentions = new Discord.AllowedMentions { AllowedTypes = Discord.AllowedMentionTypes.Users, UserIds = [12], RoleIds = [34], MentionRepliedUser = true };
var mapped = mentions.ToFluxer();
mentions.UserIds.Add(56);
Check(mapped.AllowedTypes == FluxerFramework.AllowedMentionTypes.Users && mapped.UserIds.SequenceEqual([12UL]) && mapped.RoleIds.SequenceEqual([34UL]) && mapped.MentionRepliedUser == true, "allowed mentions");
Check(new Discord.Emoji("😀").ToFluxer().Name == "😀", "emoji");
var emote = new Discord.Emote(42, "wave", true).ToFluxer();
Check(emote.Id == 42 && emote.Name == "wave" && emote.Animated, "emote");
Check(new Discord.EmbedFieldBuilder().ToFluxer().Name is null, "incomplete builder");
Check(Discord.TokenType.Bot.ToFluxer() == FluxerFramework.TokenType.Bot, "enum conversion");

var unspecified = default(Discord.Optional<string?>).ToFluxer(static value => value);
var specifiedNull = new Discord.Optional<string?>(null).ToFluxer(static value => value);
Check(!unspecified.IsSpecified && specifiedNull.IsSpecified && specifiedNull.Value is null, "optional null distinction");
var permission = new Discord.GuildPermissions(123456UL).ToFluxer();
Check(permission.RawValue == 123456UL, "permission bits");
Check(Discord.GuildPermissions.All.ToFluxer().RawValue == FluxerFramework.GuildPermissions.All.RawValue, "Fluxer all-permissions mask");
var reference = new Discord.MessageReference(42, channelId: 0).ToFluxer();
Check(reference.MessageId.Value == 42 && reference.ChannelId == 0, "pinned-version reference accessor");
var originalError = new Discord.Net.HttpException(System.Net.HttpStatusCode.Forbidden, null!, Discord.DiscordErrorCode.InsufficientPermissions, "denied");
var convertedError = originalError.ToFluxer();
Check(ReferenceEquals(convertedError.InnerException, originalError) && convertedError.DiscordCode == FluxerFramework.DiscordErrorCode.InsufficientPermissions, "exception original and status");
var sourceUsers = new Dictionary<ulong, ulong> { [1] = 11 };
var idMap = new FluxerIdMap(sourceUsers, new Dictionary<ulong, ulong> { [2] = 22 },
    new Dictionary<ulong, ulong> { [3] = 33 }, new Dictionary<(ulong, ulong), ulong> { [(3, 4)] = 44 },
    new Dictionary<(ulong, ulong), ulong> { [(2, 5)] = 55 });
sourceUsers[1] = 99;
Check(await idMap.MapUserAsync(1) == 11 && await idMap.MapGuildAsync(2) == 22, "mapping snapshot");
Check(await idMap.MapMessageAsync(3, 4) == 44 && await idMap.MapMessageAsync(30, 4) is null, "message scope");
Check(await idMap.MapRoleAsync(2, 5) == 55 && await idMap.MapRoleAsync(20, 5) is null, "role scope");
var socketConfig = new Discord.WebSocket.DiscordSocketConfig { MessageCacheSize = 27, HandlerTimeout = null };
var mappedSocketConfig = socketConfig.ToFluxer(new FluxerClientConfigMapping { InstanceOrigin = "https://config.example" });
Check(mappedSocketConfig.MessageCacheSize == 27 && mappedSocketConfig.HandlerTimeout is null && mappedSocketConfig.GatewayHost is null &&
    mappedSocketConfig.InstanceOrigin == "https://config.example" &&
    ReferenceEquals(mappedSocketConfig.WebSocketProvider, FluxerFramework.Net.WebSockets.DefaultWebSocketProvider.Instance), "detached socket config and built-in provider");
var commandConfig = new Discord.Commands.CommandServiceConfig { QuotationMarkAliasMap = new() { ['<'] = '>' } };
var mappedCommands = commandConfig.ToFluxer();
commandConfig.QuotationMarkAliasMap.Clear();
Check(mappedCommands.QuotationMarkAliasMap['<'] == '>', "independent command config dictionary");
var resultException = new InvalidOperationException("stored execution failure");
var execution = Discord.Commands.ExecuteResult.FromError(resultException).ToFluxer();
Check(ReferenceEquals(execution.Exception, resultException) && execution.ErrorReason == "stored execution failure" &&
    execution.Error == FluxerFramework.Commands.CommandError.Exception, "typed result constructor and original exception");
var reader = Discord.Commands.TypeReaderResult.FromSuccess(new Discord.Commands.TypeReaderValue('x', 0.75f)).ToFluxer();
Check(reader.IsSuccess && reader.Values.Single().Score == 0.75f && Equals(reader.BestMatch, 'x'), "reader value and score");
Discord.Commands.IResult grouped = Discord.Commands.PreconditionGroupResult.FromError("group failure",
    new List<Discord.Commands.PreconditionResult> { Discord.Commands.PreconditionResult.FromError("child failure") });
var convertedGroup = grouped.ToFluxer() as FluxerFramework.Commands.PreconditionGroupResult;
Check(convertedGroup?.ErrorReason == "group failure" && convertedGroup.PreconditionResults.Single().ErrorReason == "child failure",
    "polymorphic grouped result and protected constructors");
var genericSearch = Discord.Interactions.SearchResult<Discord.Interactions.SlashCommandInfo>
    .FromError("searched text", Discord.Interactions.InteractionCommandError.UnknownCommand, "not registered").ToFluxer();
Check(genericSearch.Text == "searched text" && genericSearch.ErrorReason == "not registered" && genericSearch.Command is null,
    "generic declaring-type constructor accessor");
var interactionArgs = Discord.Interactions.ParseResult.FromSuccess(new object[] { "text", 42, null! }).ToFluxer();
Check(interactionArgs.IsSuccess && Equals(interactionArgs.Args[1], 42) && interactionArgs.Args[2] is null,
    "interaction parser result and nullable argument");
Check(((Discord.LibDave.Binding.Codec)12345).ToFluxer() == (FluxerFramework.LibDave.Binding.Codec)12345,
    "DAVE enum conversion preserves unknown values without moving a native handle");
ulong[] encryptionWords = [0, 1, ulong.MaxValue, 0x8000000000000000, 17, 29, 43];
var encryptionStatistics = System.Runtime.InteropServices.MemoryMarshal.Read<Discord.LibDave.Binding.EncryptorStats>(
    System.Runtime.InteropServices.MemoryMarshal.AsBytes(encryptionWords.AsSpan())).ToFluxer();
Check(encryptionStatistics.EncryptFailureCount == ulong.MaxValue && encryptionStatistics.EncryptDuration == 0x8000000000000000 &&
    encryptionStatistics.EncryptMissingKeyCount == 43, "DAVE statistics copy preserves native unsigned counters");
var autocompleteAttribute = new Discord.Interactions.AutocompleteAttribute<SourceAutocompleteHandler>()
    .ToFluxer<SourceAutocompleteHandler, TargetAutocompleteHandler>();
Check(autocompleteAttribute.AutocompleteHandlerType == typeof(TargetAutocompleteHandler),
    "closed generic autocomplete handler mapping");
var untypedAutocomplete = new Discord.Interactions.AutocompleteAttribute(typeof(SourceAutocompleteHandler))
    .ToFluxer(static type => type == typeof(SourceAutocompleteHandler) ? typeof(TargetAutocompleteHandler) : throw new InvalidOperationException());
Check(untypedAutocomplete.AutocompleteHandlerType == typeof(TargetAutocompleteHandler), "explicit autocomplete type mapping");
var modalAttribute = new Discord.Interactions.ModalTextInputAttribute("field")
{
    Id = 23, MinLength = -1, MaxLength = 17, Placeholder = "", InitialValue = null!
};
var convertedModal = ((Discord.Interactions.ModalInputAttribute)modalAttribute).ToFluxer();
Check(convertedModal is FluxerFramework.Interactions.ModalTextInputAttribute { Id: 23, MinLength: -1, MaxLength: 17, Placeholder: "", InitialValue: null },
    "modal attribute base dispatch preserves current property values");
var originalTeamRoles = new[] { "developer", "" };
var convertedTeam = new Discord.Interactions.RequireTeamAttribute(originalTeamRoles) { Group = "team" }.ToFluxer();
originalTeamRoles[0] = "changed";
Check(convertedTeam.TeamRoles[0] == "developer" && convertedTeam.Group == "team", "interaction precondition array snapshot");
var attachment = NativeSourceValues.Attachment(19, "clip.bin", "https://source.test/clip", "", 3,
    null, 0, true, "", null!, 0.5, "AQID", Discord.AttachmentFlags.None, null!, [], null);
attachment.WaveformBytes[1] = 99;
var convertedAttachment = attachment.ToFluxer();
attachment.WaveformBytes[0] = 42;
Check(convertedAttachment.Waveform == "AQID" && convertedAttachment.WaveformBytes.SequenceEqual(new byte[] { 1, 99, 3 }) &&
    convertedAttachment.Height is null && convertedAttachment.Width == 0, "attachment constructor and independent edited waveform");
var capturedInteractionError = new Discord.Interactions.InteractionException(null!, null!, new InvalidOperationException("cause"));
var mappedInteractionError = capturedInteractionError.ToFluxer();
Check(mappedInteractionError.Message == capturedInteractionError.Message && ReferenceEquals(mappedInteractionError.InnerException, capturedInteractionError),
    "captured interaction exception message and original error chain");
Check(Equals(new Discord.Interactions.ParameterChoice("choice", ulong.MaxValue).ToFluxer().Value, ulong.MaxValue), "parameter choice value");
Discord.IStaticComponentContainer sourceContainer = new Discord.ContainerBuilder
{
    Id = 20, IsSpoiler = true, Components = [new Discord.TextDisplayBuilder { Content = "snapshot" }]
};
Check(sourceContainer.ToFluxer() is FluxerFramework.ContainerBuilder { Id: 20, IsSpoiler: true }, "static component interface dispatch");
var pruning = NativeSourceValues.Prune(-1, int.MaxValue).ToFluxer();
Check(pruning.PruneDays == -1 && pruning.MembersRemoved == int.MaxValue, "audit-data private constructor");
var inviteSnapshot = default(Discord.Rest.InviteInfo);
NativeSourceValues.InviteMaxAge(ref inviteSnapshot) = -1;
NativeSourceValues.InviteMaxUses(ref inviteSnapshot) = 0;
var mappedInviteSnapshot = inviteSnapshot.ToFluxer();
Check(mappedInviteSnapshot.MaxAge == -1 && mappedInviteSnapshot.MaxUses == 0 && mappedInviteSnapshot.ChannelId is null,
    "audit info preserves nullable values through a typed target API model");
using var modalService = new FluxerFramework.Interactions.InteractionService(new OfflineRestProvider());
var sourceModal = new Discord.Interactions.Builders.ModalBuilder(typeof(SourceModal), _ => new SourceModal(), null!) { Title = "value-only modal" };
sourceModal.AddTextInputComponent(component =>
{
    component.CustomId = "text";
    NativeSourceModalMetadata<Discord.Interactions.TextInputComponentInfo, Discord.Interactions.Builders.TextInputComponentBuilder>
        .SetType(component, typeof(string));
    NativeSourceModalMetadata<Discord.Interactions.TextInputComponentInfo, Discord.Interactions.Builders.TextInputComponentBuilder>
        .SetProperty(component, typeof(SourceModal).GetProperty(nameof(SourceModal.Value))!);
    component.WithAttributes(new Discord.Interactions.RequiredInputAttribute(false));
});
sourceModal.AddSelectMenuInputComponent(component => component.AddOption(new Discord.SelectMenuOptionBuilder("label", "value")));
sourceModal.AddUserSelectInputComponent(component => component.AddDefaulValue(17));
sourceModal.AddRoleSelectInputComponent(component => component.AddDefaulValue(18));
sourceModal.AddMentionableSelectInputComponent(component => component.AddDefaultValue(19, Discord.SelectDefaultValueType.User));
sourceModal.AddChannelSelectInputComponent(component => component.AddDefaulValue(20));
sourceModal.AddFileUploadInputComponent(component => component.AddFileType(".txt"));
sourceModal.AddTextDisplayComponent(component => component.Content = "body");
sourceModal.AddCheckboxComponent(component => component.DefaultState = true);
sourceModal.AddCheckboxGroupComponent(component => component.AddOption(new Discord.CheckboxGroupOptionProperties("value", "label")));
sourceModal.AddRadioGroupComponent(component => component.AddOption(new Discord.RadioGroupOptionProperties("value", "label")));
var mappedModal = sourceModal.ToFluxer(modalService, new FluxerInteractionModalBuilderMapping
{
    Type = static type => type == typeof(SourceModal) ? typeof(TargetModal) : type,
    Initializer = static _ => static _ => new TargetModal(),
    Property = static _ => typeof(TargetModal).GetProperty(nameof(TargetModal.Value))!,
    Attribute = static attribute => ((Discord.Interactions.RequiredInputAttribute)attribute).ToFluxer(),
    SelectDefault = static value => new FluxerFramework.SelectMenuDefaultValue(value.Id + 100, value.Type.ToFluxer())
});
Check(mappedModal.Components.Count == 11 && mappedModal.Components.All(component => ReferenceEquals(component.Modal, mappedModal)) &&
    mappedModal.ModalInitializer([]) is TargetModal, "all eleven modal builder kinds and target initializer");
Check(mappedModal.Components.First().PropertyInfo?.DeclaringType == typeof(TargetModal) &&
    mappedModal.Components.OfType<FluxerFramework.Interactions.Builders.UserSelectComponentBuilder>().Single().DefaultValues.Single().Id == 117,
    "closed generic modal setters and all select-default accessors");
using var sourceCommandService = NativeSourceServiceRoots.CreateCommands();
var commandServiceSnapshot = sourceCommandService.ToFluxerConfiguration();
Check(commandServiceSnapshot.LogLevel == FluxerFramework.LogSeverity.Debug && commandServiceSnapshot.SeparatorChar == '|' &&
    commandServiceSnapshot.QuotationMarkAliasMap['「'] == '」', "closed original command configuration field reads");
using var copiedCommandService = await sourceCommandService.ToFluxer(new FluxerCommandGraphMapping { Events = new() });
var copiedIntegerReader = NativeSourceServiceRoots.TargetDefaultReader(copiedCommandService, typeof(int));
var copiedIntegerResult = await copiedIntegerReader.ReadAsync(null!, "42", null!);
Check(copiedIntegerResult.IsSuccess && Equals(copiedIntegerResult.BestMatch, 42) &&
    NativeSourceServiceRoots.TargetDefaultReader(copiedCommandService, typeof(int?)) is not null,
    "command service built-in registry migration and closed target reader execution");
using var sourceInteractionService = new Discord.Interactions.InteractionService(new OfflineSourceRestProvider(), new()
{
    LogLevel = Discord.LogSeverity.Verbose, UseCompiledLambda = false, AutoServiceScopes = false,
    InteractionCustomIdDelimiters = ['|'], WildCardExpression = "?"
});
sourceInteractionService.AddTypeConverter<string>(new SourceSmokeSlashConverter());
sourceInteractionService.AddComponentTypeConverter<string>(new SourceSmokeComponentConverter());
sourceInteractionService.AddTypeReader<string>(new SourceSmokeReader());
sourceInteractionService.AddModalComponentTypeConverter<string>(new SourceSmokeModalConverter());
var targetSmokeSlash = new TargetSmokeSlashConverter();
var targetSmokeComponent = new TargetSmokeComponentConverter();
var targetSmokeReader = new TargetSmokeReader();
var targetSmokeModal = new TargetSmokeModalConverter();
var serviceMapping = new FluxerInteractionGraphMapping
{
    Events = new(),
    RegisteredTypeConverter = (_, source) => source is SourceSmokeSlashConverter ? targetSmokeSlash : throw new InvalidOperationException(),
    RegisteredComponentTypeConverter = (_, source) => source is SourceSmokeComponentConverter ? targetSmokeComponent : throw new InvalidOperationException(),
    RegisteredTypeReader = (_, source) => source is SourceSmokeReader ? targetSmokeReader : throw new InvalidOperationException(),
    RegisteredModalTypeConverter = (_, source) => source is SourceSmokeModalConverter ? targetSmokeModal : throw new InvalidOperationException()
};
var interactionServiceSnapshot = sourceInteractionService.ToFluxerConfiguration(serviceMapping);
Check(interactionServiceSnapshot.LogLevel == FluxerFramework.LogSeverity.Verbose && !interactionServiceSnapshot.UseCompiledLambda &&
    interactionServiceSnapshot.InteractionCustomIdDelimiters.SequenceEqual(new[] { '|' }) && interactionServiceSnapshot.WildCardExpression == "?",
    "closed original interaction configuration and component-map field reads");
using var copiedInteractionService = new FluxerFramework.Interactions.InteractionService(new OfflineRestProvider(), interactionServiceSnapshot);
await sourceInteractionService.ToFluxer(new FluxerInteractionGraph(sourceInteractionService, copiedInteractionService, serviceMapping));
Check(copiedInteractionService.GetTypeConverter(typeof(TimeSpan)).CanConvertTo(typeof(TimeSpan)) &&
    ReferenceEquals(copiedInteractionService.GetTypeConverter(typeof(string)), targetSmokeSlash) &&
    ReferenceEquals(copiedInteractionService.GetComponentTypeConverter(typeof(string)), targetSmokeComponent) &&
    ReferenceEquals(copiedInteractionService.GetTypeReader(typeof(string)), targetSmokeReader) &&
    ReferenceEquals(copiedInteractionService.GetModalComponentTypeConverter(typeof(string)), targetSmokeModal) &&
    copiedInteractionService.TryRemoveGenericTypeReader(typeof(IConvertible), out var copiedReader) && copiedReader.FullName == "FluxerFramework.Interactions.DefaultValueReader`1" &&
    copiedInteractionService.TryRemoveGenericModalComponentTypeConverter(typeof(Nullable<>), out var copiedModalConverter) && copiedModalConverter.FullName == "FluxerFramework.Interactions.NullableModalComponentConverter`1",
    "all four original parser-map field reads and target registry migration");
Console.WriteLine("Discord.Net interop smoke checks passed.");

sealed class SourceAutocompleteHandler : Discord.Interactions.AutocompleteHandler
{
    public override Task<Discord.Interactions.AutocompletionResult> GenerateSuggestionsAsync(Discord.IInteractionContext context,
        Discord.IAutocompleteInteraction autocompleteInteraction, Discord.Interactions.IParameterInfo parameter, IServiceProvider services)
        => Task.FromResult(Discord.Interactions.AutocompletionResult.FromSuccess(Array.Empty<Discord.AutocompleteResult>()));
}

sealed class TargetAutocompleteHandler : FluxerFramework.Interactions.AutocompleteHandler
{
    public override Task<FluxerFramework.Interactions.AutocompletionResult> GenerateSuggestionsAsync(FluxerFramework.IInteractionContext context,
        FluxerFramework.IAutocompleteInteraction autocompleteInteraction, FluxerFramework.Interactions.IParameterInfo parameter, IServiceProvider services)
        => Task.FromResult(FluxerFramework.Interactions.AutocompletionResult.FromSuccess(Array.Empty<FluxerFramework.AutocompleteResult>()));
}

sealed class SourceModal : Discord.Interactions.IModal
{
    public string Title => "source";
    public string Value { get; set; } = "";
}

sealed class TargetModal : FluxerFramework.Interactions.IModal
{
    public string Title => "target";
    public string Value { get; set; } = "";
}

sealed class OfflineRestProvider : FluxerFramework.Rest.IRestClientProvider
{
    public FluxerFramework.Rest.DiscordRestClient RestClient => throw new InvalidOperationException("The value-only modal smoke must not request a REST client.");
}

sealed class OfflineSourceRestProvider : Discord.Rest.IRestClientProvider
{
    public Discord.Rest.DiscordRestClient RestClient => throw new InvalidOperationException("Service metadata migration must not request an original REST client.");
}

sealed class SourceSmokeSlashConverter : Discord.Interactions.TypeConverter<string>
{
    public override Discord.ApplicationCommandOptionType GetDiscordType() => Discord.ApplicationCommandOptionType.String;
    public override Task<Discord.Interactions.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IApplicationCommandInteractionDataOption option, IServiceProvider services)
        => throw new InvalidOperationException("The original parser must not run.");
}

sealed class SourceSmokeComponentConverter : Discord.Interactions.ComponentTypeConverter<string>
{
    public override Task<Discord.Interactions.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IComponentInteractionData option, IServiceProvider services)
        => throw new InvalidOperationException("The original parser must not run.");
}

sealed class SourceSmokeReader : Discord.Interactions.TypeReader<string>
{
    public override Task<Discord.Interactions.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, string option, IServiceProvider services)
        => throw new InvalidOperationException("The original parser must not run.");
}

sealed class SourceSmokeModalConverter : Discord.Interactions.ModalComponentTypeConverter<string>
{
    public override Task<Discord.Interactions.TypeConverterResult> ReadAsync(Discord.IInteractionContext context, Discord.IComponentInteractionData option, IServiceProvider services)
        => throw new InvalidOperationException("The original parser must not run.");
}

sealed class TargetSmokeSlashConverter : FluxerFramework.Interactions.TypeConverter<string>
{
    public override FluxerFramework.ApplicationCommandOptionType GetDiscordType() => FluxerFramework.ApplicationCommandOptionType.String;
    public override Task<FluxerFramework.Interactions.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IApplicationCommandInteractionDataOption option, IServiceProvider services)
        => Task.FromResult(FluxerFramework.Interactions.TypeConverterResult.FromSuccess("target"));
}

sealed class TargetSmokeComponentConverter : FluxerFramework.Interactions.ComponentTypeConverter<string>
{
    public override Task<FluxerFramework.Interactions.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services)
        => Task.FromResult(FluxerFramework.Interactions.TypeConverterResult.FromSuccess("target"));
}

sealed class TargetSmokeReader : FluxerFramework.Interactions.TypeReader<string>
{
    public override Task<FluxerFramework.Interactions.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, string option, IServiceProvider services)
        => Task.FromResult(FluxerFramework.Interactions.TypeConverterResult.FromSuccess(option));
}

sealed class TargetSmokeModalConverter : FluxerFramework.Interactions.ModalComponentTypeConverter<string>
{
    public override Task<FluxerFramework.Interactions.TypeConverterResult> ReadAsync(FluxerFramework.IInteractionContext context, FluxerFramework.IComponentInteractionData option, IServiceProvider services)
        => Task.FromResult(FluxerFramework.Interactions.TypeConverterResult.FromSuccess("target"));
}

static class NativeSourceServiceRoots
{
    // Construct the finite original reader set through direct closed accessor
    // calls so NativeAOT generates code, not only reflection metadata. The actual
    // original service constructor still runs and builds its own registries.
    // Direct calls root native instantiations; these finite dependencies also retain constructor invokers for the original Activator calls.
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Boolean, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.SByte, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Byte, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Int16, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.UInt16, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Int32, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.UInt32, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Int64, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.UInt64, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Single, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Double, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Decimal, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.DateTime, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.DateTimeOffset, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.PrimitiveTypeReader`1[[System.Char, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Boolean, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.SByte, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Byte, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Int16, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.UInt16, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Int32, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.UInt32, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Int64, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.UInt64, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Single, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Double, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Decimal, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.DateTime, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.DateTimeOffset, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.Char, System.Private.CoreLib]]", "Discord.Net.Commands")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, "Discord.Commands.NullableTypeReader`1[[System.TimeSpan, System.Private.CoreLib]]", "Discord.Net.Commands")]
    internal static Discord.Commands.CommandService CreateCommands()
    {
        RootReader<bool>(); RootReader<sbyte>(); RootReader<byte>();
        RootReader<short>(); RootReader<ushort>(); RootReader<int>();
        RootReader<uint>(); RootReader<long>(); RootReader<ulong>();
        RootReader<float>(); RootReader<double>(); RootReader<decimal>();
        RootReader<DateTime>(); RootReader<DateTimeOffset>(); RootReader<char>();
        _ = NativeOriginalNullableReader<TimeSpan>.New(RootReader<int>());
        return new(new()
        {
            LogLevel = Discord.LogSeverity.Debug, SeparatorChar = '|', QuotationMarkAliasMap = new() { ['「'] = '」' }
        });
    }

    private static Discord.Commands.TypeReader RootReader<T>() where T : struct
    {
        var primitive = (Discord.Commands.TypeReader)NativeOriginalPrimitiveReader<T>.New();
        _ = NativeOriginalNullableReader<T>.New(primitive);
        return primitive;
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "GetDefaultTypeReader")]
    internal static extern FluxerFramework.Commands.TypeReader TargetDefaultReader(FluxerFramework.Commands.CommandService value, Type type);
}

static class NativeSourceValues
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern Discord.Attachment Attachment(ulong id, string filename, string url, string proxyUrl,
        int size, int? height, int? width, bool? ephemeral, string description, string contentType, double? duration,
        string waveform, Discord.AttachmentFlags flags, string title,
        IReadOnlyCollection<Discord.Rest.RestUser> participants, DateTimeOffset? createdAt);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern Discord.Rest.PruneAuditLogData Prune(int days, int count);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxAge>k__BackingField")]
    internal static extern ref int? InviteMaxAge(ref Discord.Rest.InviteInfo value);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<MaxUses>k__BackingField")]
    internal static extern ref int? InviteMaxUses(ref Discord.Rest.InviteInfo value);
}

static class NativeSourceModalMetadata<TInfo, TBuilder>
    where TInfo : Discord.Interactions.ModalComponentInfo
    where TBuilder : Discord.Interactions.Builders.ModalComponentBuilder<TInfo, TBuilder>
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    internal static extern void SetType(Discord.Interactions.Builders.ModalComponentBuilder<TInfo, TBuilder> component, Type type);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_PropertyInfo")]
    internal static extern void SetProperty(Discord.Interactions.Builders.ModalComponentBuilder<TInfo, TBuilder> component, PropertyInfo property);
}

// Generic container arity and constraints match the pinned private owners.
// !0 refers to the container's closed type parameter, as specified by .NET 10.
static class NativeOriginalPrimitiveReader<T>
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.Commands.PrimitiveTypeReader`1[!0], Discord.Net.Commands")]
    internal static extern object New();
}

static class NativeOriginalNullableReader<T> where T : struct
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.Commands.NullableTypeReader`1[!0], Discord.Net.Commands")]
    internal static extern object New(Discord.Commands.TypeReader reader);
}
