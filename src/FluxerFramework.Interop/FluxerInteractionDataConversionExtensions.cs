using System.Collections.Immutable;
using DR = Discord.Rest;
using DS = Discord.WebSocket;
using FR = FluxerFramework.Rest;
using FS = FluxerFramework.WebSocket;
using A = FluxerFramework.Interop.FluxerInteractionDataAccessors;

namespace FluxerFramework.Interop;

/// <summary>Creates typed, detached interaction-data snapshots; live references use explicit destination bindings.</summary>
public static class FluxerInteractionDataConversionExtensions
{
    public static FR.RestApplicationCommandChoice ToFluxer(this DR.RestApplicationCommandChoice source, FluxerInteractionDataMapping? mapping = null)
    {
        ConversionGuard.Exact(source);
        mapping ??= new();
        return new FR.RestApplicationCommandChoice(new FluxerFramework.API.ApplicationCommandOptionChoice
        {
            Name = source.Name, Value = mapping.MapValue(source.Value),
            NameLocalizations = source.NameLocalizations is null ? null! : source.NameLocalizations.ToDictionary(x => x.Key, x => x.Value),
            NameLocalized = source.NameLocalized
        });
    }

    public static FR.RestApplicationCommandOption ToFluxer(this DR.RestApplicationCommandOption source, FluxerInteractionDataMapping? mapping = null)
        => RestOption(source, mapping ?? new(), new(ReferenceEqualityComparer.Instance));

    private static FR.RestApplicationCommandOption RestOption(DR.RestApplicationCommandOption source, FluxerInteractionDataMapping mapping, HashSet<object> path)
    {
        ConversionGuard.Exact(source);
        if (!path.Add(source)) throw new FluxerMappingException("The application command option graph contains a cycle.");
        try
        {
            var target = new FR.RestApplicationCommandOption();
            A.SetRestApplicationCommandOptionName(target, source.Name);
            A.SetRestApplicationCommandOptionType(target, source.Type.ToFluxer());
            A.SetRestApplicationCommandOptionDescription(target, source.Description);
            A.SetRestApplicationCommandOptionIsDefault(target, source.IsDefault);
            A.SetRestApplicationCommandOptionIsRequired(target, source.IsRequired);
            A.SetRestApplicationCommandOptionIsAutocomplete(target, source.IsAutocomplete);
            A.SetRestApplicationCommandOptionMinValue(target, source.MinValue);
            A.SetRestApplicationCommandOptionMaxValue(target, source.MaxValue);
            A.SetRestApplicationCommandOptionMinLength(target, source.MinLength);
            A.SetRestApplicationCommandOptionMaxLength(target, source.MaxLength);
            A.SetRestApplicationCommandOptionNameLocalized(target, source.NameLocalized);
            A.SetRestApplicationCommandOptionDescriptionLocalized(target, source.DescriptionLocalized);
            A.SetRestApplicationCommandOptionNameLocalizations(target, Copy(source.NameLocalizations));
            A.SetRestApplicationCommandOptionDescriptionLocalizations(target, Copy(source.DescriptionLocalizations));
            A.SetRestApplicationCommandOptionChoices(target, source.Choices?.Select(x => x is null ? null! : x.ToFluxer(mapping)).ToImmutableArray());
            A.SetRestApplicationCommandOptionOptions(target, source.Options?.Select(x => x is null ? null! : RestOption(x, mapping, path)).ToImmutableArray());
            A.SetRestApplicationCommandOptionChannelTypes(target, source.ChannelTypes?.Select(x => x.ToFluxer()).ToImmutableArray());
            return target;
        }
        finally { path.Remove(source); }
    }

    public static FR.RestSlashCommandDataOption ToFluxer(this DR.RestSlashCommandDataOption source, FluxerInteractionDataMapping? mapping = null)
        => RestDataOption(source, mapping ?? new(), new(ReferenceEqualityComparer.Instance));

    private static FR.RestSlashCommandDataOption RestDataOption(DR.RestSlashCommandDataOption source, FluxerInteractionDataMapping mapping, HashSet<object> path)
    {
        ConversionGuard.Exact(source);
        if (!path.Add(source)) throw new FluxerMappingException("The interaction option graph contains a cycle.");
        try
        {
            var target = new FR.RestSlashCommandDataOption();
            A.SetRestSlashCommandDataOptionName(target, source.Name);
            A.SetRestSlashCommandDataOptionValue(target, mapping.MapValue(source.Value));
            A.SetRestSlashCommandDataOptionType(target, source.Type.ToFluxer());
            A.SetRestSlashCommandDataOptionOptions(target, source.Options?.Select(x => x is null ? null! : RestDataOption(x, mapping, path)).ToImmutableArray());
            return target;
        }
        finally { path.Remove(source); }
    }

    public static FR.RestMessageComponentData ToFluxer(this DR.RestMessageComponentData source, FluxerInteractionDataMapping? mapping = null)
    {
        ConversionGuard.Exact(source);
        mapping ??= new();
        var target = new FR.RestMessageComponentData(new FluxerFramework.API.MessageComponentInteractionData(), null!, null!);
        A.RestMessageComponentDataCustomId(target) = source.CustomId;
        A.RestMessageComponentDataBoolValue(target) = source.BoolValue;
        A.RestMessageComponentDataType(target) = source.Type.ToFluxer();
        A.RestMessageComponentDataValues(target) = source.Values?.Select(x => mapping.MapSelection(source.Type, x)).ToImmutableArray();
        A.RestMessageComponentDataValue(target) = source.Value is null ? null : mapping.MapSelection(source.Type, source.Value);
        A.RestMessageComponentDataChannels(target) = source.Channels?.Select(x => FluxerInteractionDataMapping.NeedType<FR.RestChannel>(mapping.MapChannel(x))).ToImmutableArray();
        A.RestMessageComponentDataUsers(target) = source.Users?.Select(x => FluxerInteractionDataMapping.NeedType<FR.RestUser>(mapping.MapUser(x))).ToImmutableArray();
        A.RestMessageComponentDataRoles(target) = source.Roles?.Select(x => FluxerInteractionDataMapping.NeedType<FR.RestRole>(mapping.MapRole(x))).ToImmutableArray();
        A.RestMessageComponentDataMembers(target) = source.Members?.Select(x => FluxerInteractionDataMapping.NeedType<FR.RestGuildUser>(mapping.MapMember(x))).ToImmutableArray();
        return target;
    }

    public static FR.RestModalData ToFluxer(this DR.RestModalData source, FluxerInteractionDataMapping? mapping = null)
    {
        ConversionGuard.Exact(source);
        mapping ??= new();
        var target = new FR.RestModalData(new FluxerFramework.API.ModalInteractionData { Components = [] }, null!, null!);
        A.RestModalDataCustomId(target) = source.CustomId;
        A.RestModalDataComponents(target) = source.Components?.Select(x => x is null ? null! : x.ToFluxer(mapping)).ToImmutableArray();
        A.RestModalDataChannels(target) = source.Channels?.Select(x => FluxerInteractionDataMapping.NeedType<FR.RestChannel>(mapping.MapChannel(x))).ToImmutableArray();
        A.RestModalDataUsers(target) = source.Users?.Select(x => FluxerInteractionDataMapping.NeedType<FR.RestUser>(mapping.MapUser(x))).ToImmutableArray();
        A.RestModalDataRoles(target) = source.Roles?.Select(x => FluxerInteractionDataMapping.NeedType<FR.RestRole>(mapping.MapRole(x))).ToImmutableArray();
        A.RestModalDataMembers(target) = source.Members?.Select(x => FluxerInteractionDataMapping.NeedType<FR.RestGuildUser>(mapping.MapMember(x))).ToImmutableArray();
        A.RestModalDataAttachments(target) = source.Attachments?.Select(x => FluxerInteractionDataMapping.NeedType<FluxerFramework.IAttachment>(mapping.MapAttachment(x))).ToImmutableArray();
        return target;
    }

    public static FR.RestAutocompleteInteractionData ToFluxer(this DR.RestAutocompleteInteractionData source, FluxerInteractionDataMapping? mapping = null)
    {
        ConversionGuard.Exact(source);
        mapping ??= new();
        var target = new FR.RestAutocompleteInteractionData(new FluxerFramework.API.AutocompleteInteractionData { Options = [] });
        A.RestAutocompleteInteractionDataCommandName(target) = source.CommandName;
        A.RestAutocompleteInteractionDataCommandId(target) = mapping.CommandId?.Invoke(source.CommandId) ?? source.CommandId;
        A.RestAutocompleteInteractionDataType(target) = source.Type.ToFluxer();
        A.RestAutocompleteInteractionDataVersion(target) = source.Version;
        var pairs = source.Options?.Select(x => (Source: x, Target: x is null ? null! : x.ToFluxer(value => mapping.MapValue(value)!))).ToArray();
        A.RestAutocompleteInteractionDataOptions(target) = pairs?.Select(x => x.Target).ToImmutableArray();
        A.RestAutocompleteInteractionDataCurrent(target) = source.Current is null ? null
            : pairs?.FirstOrDefault(x => ReferenceEquals(x.Source, source.Current)).Target ?? source.Current.ToFluxer(value => mapping.MapValue(value)!);
        return target;
    }

    public static FR.RestSlashCommandData ToFluxer(this DR.RestSlashCommandData source, FluxerInteractionDataMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var model = CommandModel(source, mapping);
        var target = new FR.RestSlashCommandData(mapping.RestClient, model);
        A.SetRestCommandBaseDataName(target, source.Name);
        target.Options = source.Options?.Select(x => x is null ? null! : x.ToFluxer(mapping)).ToImmutableArray()!;
        return target;
    }

    public static FR.RestCommandBaseData ToFluxer(this DR.RestCommandBaseData source, FluxerInteractionDataMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source is DR.RestUserCommandData user) return user.ToFluxer(mapping);
        if (source is DR.RestMessageCommandData message) return message.ToFluxer(mapping);
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var model = CommandModel(source, mapping);
        var target = new FR.RestCommandBaseData(mapping.RestClient, model);
        A.SetRestCommandBaseDataName(target, source.Name);
        target.Options = source.Options?.Select(x => x is null ? null! : x.ToFluxer(mapping)).ToImmutableArray()!;
        return target;
    }

    public static FR.RestCommandBaseData<TTarget> ToFluxer<TSource, TTarget>(this DR.RestCommandBaseData<TSource> source,
        FluxerInteractionDataMapping mapping, Func<TSource, TTarget> mapOption)
        where TSource : Discord.IApplicationCommandInteractionDataOption where TTarget : FluxerFramework.IApplicationCommandInteractionDataOption
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        ArgumentNullException.ThrowIfNull(mapOption);
        var model = CommandModel(source, mapping);
        var target = new FR.RestCommandBaseData<TTarget>(mapping.RestClient, model);
        A.SetRestCommandBaseDataName(target, source.Name);
        target.Options = source.Options?.Select(x => x is null ? default! : mapOption(x) ?? throw new FluxerMappingException("The option mapper returned null.")).ToImmutableArray()!;
        return target;
    }

    public static FR.RestUserCommandData ToFluxer(this DR.RestUserCommandData source, FluxerInteractionDataMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var model = CommandModel(source, mapping);
        var target = new FR.RestUserCommandData(mapping.RestClient, model);
        target.ResolvableData = new FR.RestResolvableData<FluxerFramework.API.ApplicationCommandInteractionData>();
        A.SetRestCommandBaseDataName(target, source.Name);
        if (source.Member is not null)
        {
            var mapped = mapping.MapUser(source.Member);
            if (mapped is FR.RestGuildUser member) target.ResolvableData.GuildMembers.Add(member.Id, member);
            else target.ResolvableData.Users.Add(mapped.Id, FluxerInteractionDataMapping.NeedType<FR.RestUser>(mapped));
        }
        return target;
    }

    public static FR.RestMessageCommandData ToFluxer(this DR.RestMessageCommandData source, FluxerInteractionDataMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var model = CommandModel(source, mapping);
        var target = new FR.RestMessageCommandData(mapping.RestClient, model);
        target.ResolvableData = new FR.RestResolvableData<FluxerFramework.API.ApplicationCommandInteractionData>();
        A.SetRestCommandBaseDataName(target, source.Name);
        if (source.Message is not null)
        {
            var mapped = mapping.MapMessage(source.Message);
            target.ResolvableData.Messages.Add(mapped.Id, FluxerInteractionDataMapping.NeedType<FR.RestMessage>(mapped));
        }
        return target;
    }

    public static FS.SocketApplicationCommandChoice ToFluxer(this DS.SocketApplicationCommandChoice source, FluxerInteractionDataMapping? mapping = null)
    {
        ConversionGuard.Exact(source);
        mapping ??= new();
        var target = new FS.SocketApplicationCommandChoice();
        A.SetSocketApplicationCommandChoiceName(target, source.Name);
        A.SetSocketApplicationCommandChoiceValue(target, mapping.MapValue(source.Value));
        A.SetSocketApplicationCommandChoiceNameLocalizations(target, Copy(source.NameLocalizations));
        A.SetSocketApplicationCommandChoiceNameLocalized(target, source.NameLocalized);
        return target;
    }

    public static FS.SocketApplicationCommandOption ToFluxer(this DS.SocketApplicationCommandOption source, FluxerInteractionDataMapping? mapping = null)
        => SocketOption(source, mapping ?? new(), new(ReferenceEqualityComparer.Instance));

    private static FS.SocketApplicationCommandOption SocketOption(DS.SocketApplicationCommandOption source, FluxerInteractionDataMapping mapping, HashSet<object> path)
    {
        ConversionGuard.Exact(source);
        if (!path.Add(source)) throw new FluxerMappingException("The application command option graph contains a cycle.");
        try
        {
            var target = new FS.SocketApplicationCommandOption();
            A.SetSocketApplicationCommandOptionName(target, source.Name);
            A.SetSocketApplicationCommandOptionType(target, source.Type.ToFluxer());
            A.SetSocketApplicationCommandOptionDescription(target, source.Description);
            A.SetSocketApplicationCommandOptionIsDefault(target, source.IsDefault);
            A.SetSocketApplicationCommandOptionIsRequired(target, source.IsRequired);
            A.SetSocketApplicationCommandOptionIsAutocomplete(target, source.IsAutocomplete);
            A.SetSocketApplicationCommandOptionMinValue(target, source.MinValue);
            A.SetSocketApplicationCommandOptionMaxValue(target, source.MaxValue);
            A.SetSocketApplicationCommandOptionMinLength(target, source.MinLength);
            A.SetSocketApplicationCommandOptionMaxLength(target, source.MaxLength);
            A.SetSocketApplicationCommandOptionNameLocalized(target, source.NameLocalized);
            A.SetSocketApplicationCommandOptionDescriptionLocalized(target, source.DescriptionLocalized);
            A.SetSocketApplicationCommandOptionNameLocalizations(target, Copy(source.NameLocalizations));
            A.SetSocketApplicationCommandOptionDescriptionLocalizations(target, Copy(source.DescriptionLocalizations));
            A.SetSocketApplicationCommandOptionChoices(target, source.Choices?.Select(x => x is null ? null! : x.ToFluxer(mapping)).ToImmutableArray());
            A.SetSocketApplicationCommandOptionOptions(target, source.Options?.Select(x => x is null ? null! : SocketOption(x, mapping, path)).ToImmutableArray());
            A.SetSocketApplicationCommandOptionChannelTypes(target, source.ChannelTypes?.Select(x => x.ToFluxer()).ToImmutableArray());
            return target;
        }
        finally { path.Remove(source); }
    }

    public static FS.SocketSlashCommandDataOption ToFluxer(this DS.SocketSlashCommandDataOption source, FluxerInteractionDataMapping? mapping = null)
        => SocketDataOption(source, mapping ?? new(), new(ReferenceEqualityComparer.Instance));

    private static FS.SocketSlashCommandDataOption SocketDataOption(DS.SocketSlashCommandDataOption source, FluxerInteractionDataMapping mapping, HashSet<object> path)
    {
        ConversionGuard.Exact(source);
        if (!path.Add(source)) throw new FluxerMappingException("The interaction option graph contains a cycle.");
        try
        {
            var target = new FS.SocketSlashCommandDataOption();
            A.SetSocketSlashCommandDataOptionName(target, source.Name);
            A.SetSocketSlashCommandDataOptionValue(target, mapping.MapValue(source.Value));
            A.SetSocketSlashCommandDataOptionType(target, source.Type.ToFluxer());
            A.SetSocketSlashCommandDataOptionOptions(target, source.Options?.Select(x => x is null ? null! : SocketDataOption(x, mapping, path)).ToImmutableArray());
            return target;
        }
        finally { path.Remove(source); }
    }

    public static FS.SocketMessageComponentData ToFluxer(this DS.SocketMessageComponentData source, FluxerInteractionDataMapping? mapping = null)
    {
        ConversionGuard.Exact(source);
        mapping ??= new();
        var target = new FS.SocketMessageComponentData(new FluxerFramework.API.MessageComponentInteractionData(), null!, null!, null!, null!);
        A.SocketMessageComponentDataCustomId(target) = source.CustomId;
        A.SocketMessageComponentDataBoolValue(target) = source.BoolValue;
        A.SocketMessageComponentDataType(target) = source.Type.ToFluxer();
        A.SocketMessageComponentDataValues(target) = source.Values?.Select(x => mapping.MapSelection(source.Type, x)).ToImmutableArray();
        A.SocketMessageComponentDataValue(target) = source.Value is null ? null : mapping.MapSelection(source.Type, source.Value);
        A.SocketMessageComponentDataChannels(target) = source.Channels?.Select(x => FluxerInteractionDataMapping.NeedType<FS.SocketChannel>(mapping.MapChannel(x))).ToImmutableArray();
        A.SocketMessageComponentDataUsers(target) = source.Users?.Select(x => FluxerInteractionDataMapping.NeedType<FluxerFramework.IUser>(mapping.MapUser(x))).ToImmutableArray();
        A.SocketMessageComponentDataRoles(target) = source.Roles?.Select(x => FluxerInteractionDataMapping.NeedType<FS.SocketRole>(mapping.MapRole(x))).ToImmutableArray();
        A.SocketMessageComponentDataMembers(target) = source.Members?.Select(x => FluxerInteractionDataMapping.NeedType<FS.SocketGuildUser>(mapping.MapMember(x))).ToImmutableArray();
        return target;
    }

    public static FS.SocketModalData ToFluxer(this DS.SocketModalData source, FluxerInteractionDataMapping? mapping = null)
    {
        ConversionGuard.Exact(source);
        mapping ??= new();
        var target = new FS.SocketModalData(new FluxerFramework.API.ModalInteractionData { Components = [] }, null!, null!, null!, null!);
        A.SocketModalDataCustomId(target) = source.CustomId;
        A.SocketModalDataComponents(target) = source.Components?.Select(x => x is null ? null! : x.ToFluxer(mapping)).ToImmutableArray();
        A.SocketModalDataChannels(target) = source.Channels?.Select(x => FluxerInteractionDataMapping.NeedType<FS.SocketChannel>(mapping.MapChannel(x))).ToImmutableArray();
        A.SocketModalDataUsers(target) = source.Users?.Select(x => FluxerInteractionDataMapping.NeedType<FluxerFramework.IUser>(mapping.MapUser(x))).ToImmutableArray();
        A.SocketModalDataRoles(target) = source.Roles?.Select(x => FluxerInteractionDataMapping.NeedType<FS.SocketRole>(mapping.MapRole(x))).ToImmutableArray();
        A.SocketModalDataMembers(target) = source.Members?.Select(x => FluxerInteractionDataMapping.NeedType<FS.SocketGuildUser>(mapping.MapMember(x))).ToImmutableArray();
        A.SocketModalDataAttachments(target) = source.Attachments?.Select(x => FluxerInteractionDataMapping.NeedType<FluxerFramework.IAttachment>(mapping.MapAttachment(x))).ToImmutableArray();
        return target;
    }

    public static FS.SocketAutocompleteInteractionData ToFluxer(this DS.SocketAutocompleteInteractionData source, FluxerInteractionDataMapping? mapping = null)
    {
        ConversionGuard.Exact(source);
        mapping ??= new();
        var target = new FS.SocketAutocompleteInteractionData(new FluxerFramework.API.AutocompleteInteractionData { Options = [] });
        A.SocketAutocompleteInteractionDataCommandName(target) = source.CommandName;
        A.SocketAutocompleteInteractionDataCommandId(target) = mapping.CommandId?.Invoke(source.CommandId) ?? source.CommandId;
        A.SocketAutocompleteInteractionDataType(target) = source.Type.ToFluxer();
        A.SocketAutocompleteInteractionDataVersion(target) = source.Version;
        var pairs = source.Options?.Select(x => (Source: x, Target: x is null ? null! : x.ToFluxer(value => mapping.MapValue(value)!))).ToArray();
        A.SocketAutocompleteInteractionDataOptions(target) = pairs?.Select(x => x.Target).ToImmutableArray();
        A.SocketAutocompleteInteractionDataCurrent(target) = source.Current is null ? null
            : pairs?.FirstOrDefault(x => ReferenceEquals(x.Source, source.Current)).Target ?? source.Current.ToFluxer(value => mapping.MapValue(value)!);
        return target;
    }

    public static FS.SocketSlashCommandData ToFluxer(this DS.SocketSlashCommandData source, FluxerInteractionDataMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var model = CommandModel(source, mapping);
        var target = new FS.SocketSlashCommandData(mapping.SocketClient, model, mapping.GuildId);
        A.SetSocketCommandBaseDataName(target, source.Name);
        target.Options = source.Options?.Select(x => x is null ? null! : x.ToFluxer(mapping)).ToImmutableArray()!;
        return target;
    }

    public static FS.SocketCommandBaseData ToFluxer(this DS.SocketCommandBaseData source, FluxerInteractionDataMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source is DS.SocketUserCommandData user) return user.ToFluxer(mapping);
        if (source is DS.SocketMessageCommandData message) return message.ToFluxer(mapping);
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var model = CommandModel(source, mapping);
        var target = new FS.SocketCommandBaseData(mapping.SocketClient, model, mapping.GuildId);
        A.SetSocketCommandBaseDataName(target, source.Name);
        target.Options = source.Options?.Select(x => x is null ? null! : x.ToFluxer(mapping)).ToImmutableArray()!;
        return target;
    }

    public static FS.SocketCommandBaseData<TTarget> ToFluxer<TSource, TTarget>(this DS.SocketCommandBaseData<TSource> source,
        FluxerInteractionDataMapping mapping, Func<TSource, TTarget> mapOption)
        where TSource : Discord.IApplicationCommandInteractionDataOption where TTarget : FluxerFramework.IApplicationCommandInteractionDataOption
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        ArgumentNullException.ThrowIfNull(mapOption);
        var model = CommandModel(source, mapping);
        var target = new FS.SocketCommandBaseData<TTarget>(mapping.SocketClient, model, mapping.GuildId);
        A.SetSocketCommandBaseDataName(target, source.Name);
        target.Options = source.Options?.Select(x => x is null ? default! : mapOption(x) ?? throw new FluxerMappingException("The option mapper returned null.")).ToImmutableArray()!;
        return target;
    }

    public static FS.SocketUserCommandData ToFluxer(this DS.SocketUserCommandData source, FluxerInteractionDataMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var model = CommandModel(source, mapping);
        model.Resolved = new FluxerFramework.API.ApplicationCommandInteractionDataResolved();
        var target = new FS.SocketUserCommandData(mapping.SocketClient, model, mapping.GuildId);
        A.SetSocketCommandBaseDataName(target, source.Name);
        if (source.Member is not null)
        {
            var mapped = mapping.MapUser(source.Member);
            if (mapped is FS.SocketGuildUser member) target.ResolvableData.GuildMembers.Add(member.Id, member);
            else target.ResolvableData.Users.Add(mapped.Id, FluxerInteractionDataMapping.NeedType<FS.SocketGlobalUser>(mapped));
        }
        return target;
    }

    public static FS.SocketMessageCommandData ToFluxer(this DS.SocketMessageCommandData source, FluxerInteractionDataMapping mapping)
    {
        ConversionGuard.Exact(source);
        ArgumentNullException.ThrowIfNull(mapping);
        var model = CommandModel(source, mapping);
        model.Resolved = new FluxerFramework.API.ApplicationCommandInteractionDataResolved();
        var target = new FS.SocketMessageCommandData(mapping.SocketClient, model, mapping.GuildId);
        A.SetSocketCommandBaseDataName(target, source.Name);
        if (source.Message is not null)
        {
            var mapped = mapping.MapMessage(source.Message);
            target.ResolvableData.Messages.Add(mapped.Id, FluxerInteractionDataMapping.NeedType<FS.SocketMessage>(mapped));
        }
        return target;
    }

    public static FluxerFramework.IApplicationCommandOptionChoice ToFluxer(this Discord.IApplicationCommandOptionChoice source, FluxerInteractionDataMapping? mapping = null)
        => source switch
        {
            DR.RestApplicationCommandChoice item => item.ToFluxer(mapping),
            DS.SocketApplicationCommandChoice item => item.ToFluxer(mapping),
            null => throw new ArgumentNullException(nameof(source)),
            _ => throw new NotSupportedException("Unknown application command choices require a dedicated application adapter.")
        };

    public static FluxerFramework.IApplicationCommandOption ToFluxer(this Discord.IApplicationCommandOption source, FluxerInteractionDataMapping? mapping = null)
        => source switch
        {
            DR.RestApplicationCommandOption item => item.ToFluxer(mapping),
            DS.SocketApplicationCommandOption item => item.ToFluxer(mapping),
            null => throw new ArgumentNullException(nameof(source)),
            _ => throw new NotSupportedException("Unknown application command options require a dedicated application adapter.")
        };

    public static FluxerFramework.IApplicationCommandInteractionDataOption ToFluxer(this Discord.IApplicationCommandInteractionDataOption source, FluxerInteractionDataMapping? mapping = null)
        => source switch
        {
            DR.RestSlashCommandDataOption item => item.ToFluxer(mapping),
            DS.SocketSlashCommandDataOption item => item.ToFluxer(mapping),
            null => throw new ArgumentNullException(nameof(source)),
            _ => throw new NotSupportedException("Unknown interaction options require a dedicated application adapter.")
        };

    public static FluxerFramework.IDiscordInteractionData ToFluxer(this Discord.IDiscordInteractionData source, FluxerInteractionDataMapping mapping)
        => source switch
        {
            DR.RestSlashCommandData item => item.ToFluxer(mapping),
            DR.RestUserCommandData item => item.ToFluxer(mapping),
            DR.RestMessageCommandData item => item.ToFluxer(mapping),
            DR.RestCommandBaseData item => item.ToFluxer(mapping),
            DR.RestMessageComponentData item => item.ToFluxer(mapping),
            DR.RestModalData item => item.ToFluxer(mapping),
            DR.RestAutocompleteInteractionData item => item.ToFluxer(mapping),
            DS.SocketSlashCommandData item => item.ToFluxer(mapping),
            DS.SocketUserCommandData item => item.ToFluxer(mapping),
            DS.SocketMessageCommandData item => item.ToFluxer(mapping),
            DS.SocketCommandBaseData item => item.ToFluxer(mapping),
            DS.SocketMessageComponentData item => item.ToFluxer(mapping),
            DS.SocketModalData item => item.ToFluxer(mapping),
            DS.SocketAutocompleteInteractionData item => item.ToFluxer(mapping),
            DR.RestCommandBaseData<Discord.Rest.RestSlashCommandDataOption> item => item.ToFluxer<DR.RestSlashCommandDataOption, FR.RestSlashCommandDataOption>(mapping, x => x.ToFluxer(mapping)),
            DR.RestCommandBaseData<Discord.IApplicationCommandInteractionDataOption> item => item.ToFluxer<Discord.IApplicationCommandInteractionDataOption, FluxerFramework.IApplicationCommandInteractionDataOption>(mapping, x => x.ToFluxer(mapping)),
            DS.SocketCommandBaseData<Discord.WebSocket.SocketSlashCommandDataOption> item => item.ToFluxer<DS.SocketSlashCommandDataOption, FS.SocketSlashCommandDataOption>(mapping, x => x.ToFluxer(mapping)),
            DS.SocketCommandBaseData<Discord.IApplicationCommandInteractionDataOption> item => item.ToFluxer<Discord.IApplicationCommandInteractionDataOption, FluxerFramework.IApplicationCommandInteractionDataOption>(mapping, x => x.ToFluxer(mapping)),
            null => throw new ArgumentNullException(nameof(source)),
            _ => throw new NotSupportedException("Unknown incoming interaction data requires a dedicated application adapter.")
        };

    public static FluxerFramework.IApplicationCommandInteractionData ToFluxer(this Discord.IApplicationCommandInteractionData source, FluxerInteractionDataMapping mapping)
        => (FluxerFramework.IApplicationCommandInteractionData)((Discord.IDiscordInteractionData)source).ToFluxer(mapping);
    public static FluxerFramework.IUserCommandInteractionData ToFluxer(this Discord.IUserCommandInteractionData source, FluxerInteractionDataMapping mapping)
        => (FluxerFramework.IUserCommandInteractionData)((Discord.IDiscordInteractionData)source).ToFluxer(mapping);
    public static FluxerFramework.IMessageCommandInteractionData ToFluxer(this Discord.IMessageCommandInteractionData source, FluxerInteractionDataMapping mapping)
        => (FluxerFramework.IMessageCommandInteractionData)((Discord.IDiscordInteractionData)source).ToFluxer(mapping);
    public static FluxerFramework.IComponentInteractionData ToFluxer(this Discord.IComponentInteractionData source, FluxerInteractionDataMapping mapping)
        => (FluxerFramework.IComponentInteractionData)((Discord.IDiscordInteractionData)source).ToFluxer(mapping);
    public static FluxerFramework.IModalInteractionData ToFluxer(this Discord.IModalInteractionData source, FluxerInteractionDataMapping mapping)
        => (FluxerFramework.IModalInteractionData)((Discord.IDiscordInteractionData)source).ToFluxer(mapping);
    public static FluxerFramework.IAutocompleteInteractionData ToFluxer(this Discord.IAutocompleteInteractionData source, FluxerInteractionDataMapping mapping)
        => (FluxerFramework.IAutocompleteInteractionData)((Discord.IDiscordInteractionData)source).ToFluxer(mapping);

    private static FluxerFramework.API.ApplicationCommandInteractionData CommandModel(Discord.IApplicationCommandInteractionData source, FluxerInteractionDataMapping mapping)
        => new() { Id = mapping.CommandId?.Invoke(source.Id) ?? source.Id, Name = source.Name };
    private static IReadOnlyDictionary<string, string>? Copy(IReadOnlyDictionary<string, string>? source)
        => source?.ToImmutableDictionary();
}
