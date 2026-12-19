using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;
using DR = Discord.Rest;
using FR = FluxerFramework.Rest;

namespace FluxerFramework.Tests;

public class InteropEntityAndIncomingInteractionTests
{
    [Fact]
    public async Task RealRestUserIsResolvedAsTheRegisteredTargetInstanceThroughItsGenericBase()
    {
        using var client = new FR.DiscordRestClient();
        var source = NewUser(null, 1);
        var target = new FR.RestUser(client, 101);
        var entities = new FluxerEntityConversionContext(client, Ids(), knownEntities: new[] { target }, cacheMode: FluxerFramework.CacheMode.CacheOnly);
        Assert.Same(target, await source.ToFluxer(entities));
        Assert.Same(target, await ((DR.RestEntity<ulong>)source).ToFluxer(entities));
        Assert.Same(target, await ((Discord.IUser)source).ToFluxer(entities));
    }

    [Fact]
    public async Task RealRestUserCannotBeReboundToAnotherClientOrAUserWithTheWrongIdentity()
    {
        using var client = new FR.DiscordRestClient();
        using var other = new FR.DiscordRestClient();
        var source = NewUser(null, 1);
        var wrongOwner = new FR.RestUser(other, 101);
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(new(client, Ids(), knownEntities: new[] { wrongOwner }, cacheMode: FluxerFramework.CacheMode.CacheOnly)));
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(new(client, Ids(), knownEntities: new[] { new FR.RestUser(client, 999) }, cacheMode: FluxerFramework.CacheMode.CacheOnly)));
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(new(client, Ids(), knownEntities: new[] { new FR.RestUser(null, 101) }, cacheMode: FluxerFramework.CacheMode.CacheOnly)));
    }

    [Fact]
    public async Task GenericEntityEntryPointPreservesKnownClosedCommandDataWithoutComparingAssemblyNames()
    {
        using var client = new FR.DiscordRestClient();
        var model = NewCommandModel();
        CommandModelId(model, 7);
        var source = SourceCommandData<DR.RestSlashCommandDataOption>.Create(null, model);
        var target = new FR.RestCommandBaseData<FR.RestSlashCommandDataOption>(client, new FluxerFramework.API.ApplicationCommandInteractionData { Id = 107 });
        var identities = new FluxerEntityIdentityMap(new Dictionary<FluxerEntityIdentity, ulong>
        {
            [new(FluxerEntityKind.ApplicationCommand, 7)] = 107
        });
        var context = new FluxerEntityConversionContext(client, Ids(), identities, new[] { target });
        Assert.Same(target, await ((DR.RestEntity<ulong>)source).ToFluxer(context));
    }

    [Fact]
    public void GenericCommandDataSnapshotUsesClosedTypedSettersAndIndependentOptions()
    {
        using var client = new FR.DiscordRestClient();
        var model = NewCommandModel(); CommandModelId(model, 7);
        var source = SourceCommandData<DR.RestSlashCommandDataOption>.Create(null, model);
        SourceCommandData<DR.RestSlashCommandDataOption>.SetName(source, "raw-name");
        SourceCommandData<DR.RestSlashCommandDataOption>.SetOptions(source, new DR.RestSlashCommandDataOption[] { null });
        var target = source.ToFluxer<DR.RestSlashCommandDataOption, FR.RestSlashCommandDataOption>(
            new FluxerInteractionDataMapping(client) { CommandId = id => id + 100 }, static item => item.ToFluxer());
        Assert.Equal(107UL, target.Id); Assert.Equal("raw-name", target.Name);
        Assert.Null(Assert.Single(target.Options));
        SourceCommandData<DR.RestSlashCommandDataOption>.SetName(source, "changed");
        Assert.Equal("raw-name", target.Name);
    }

    [Fact]
    public void GenericSocketCommandDataSnapshotUsesClosedTypedSetters()
    {
        using var client = new FluxerFramework.WebSocket.DiscordSocketClient(new() { DisplayInitialLog = false });
        var model = NewCommandModel(); CommandModelId(model, 7);
        var source = SourceCommandData<Discord.WebSocket.SocketSlashCommandDataOption>.CreateSocket(null, model, null);
        SourceCommandData<Discord.WebSocket.SocketSlashCommandDataOption>.SetSocketName(source, "socket-name");
        SourceCommandData<Discord.WebSocket.SocketSlashCommandDataOption>.SetSocketOptions(source, new Discord.WebSocket.SocketSlashCommandDataOption[] { null });
        var target = source.ToFluxer<Discord.WebSocket.SocketSlashCommandDataOption, FluxerFramework.WebSocket.SocketSlashCommandDataOption>(
            new FluxerInteractionDataMapping(client) { CommandId = id => id + 100 }, static item => item.ToFluxer());
        Assert.Equal(107UL, target.Id); Assert.Equal("socket-name", target.Name);
        Assert.Null(Assert.Single(target.Options));
    }

    [Fact]
    public async Task AnInterfaceEntryPointPreservesTheSourceRuntimeConcreteType()
    {
        using var client = new FR.DiscordRestClient();
        var source = NewUser(null, 1);
        var guild = new FR.RestGuild(client, 111);
        var target = new FR.RestGuildUser(client, guild, 101);
        var entities = new FluxerEntityConversionContext(client, Ids(), knownEntities: new object[] { target }, cacheMode: FluxerFramework.CacheMode.CacheOnly);
        await Assert.ThrowsAsync<FluxerMappingException>(() => ((Discord.IUser)source).ToFluxer(entities));
    }

    [Fact]
    public async Task CustomEntitiesRequireAnExplicitAdapterAndTheAdapterMustReturnTheResolvedInstance()
    {
        var source = Substitute.For<Discord.IUser>();
        source.Id.Returns(1UL);
        var target = Substitute.For<FluxerFramework.IUser>();
        target.Id.Returns(101UL);
        var client = Substitute.For<FluxerFramework.IDiscordClient>();
        var plain = new FluxerEntityConversionContext(client, Ids(), knownEntities: new object[] { target });
        await Assert.ThrowsAsync<NotSupportedException>(() => source.ToFluxer(plain));
        var adapterCalls = 0;
        var mapped = new FluxerEntityConversionContext(client, Ids(), knownEntities: new object[] { target }) { CustomEntity = value => { adapterCalls++; Assert.Same(source, value); return target; } };
        Assert.Same(target, await source.ToFluxer(mapped));
        Assert.Equal(1, adapterCalls);
        var wrong = new FluxerEntityConversionContext(client, Ids(), knownEntities: new object[] { target }) { CustomEntity = _ => new object() };
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(wrong));
    }

    [Fact]
    public async Task RegisteredCollectionsAndIdMapsAreSnapshotsAndCancellationPrecedesResolution()
    {
        using var client = new FR.DiscordRestClient();
        var source = NewUser(null, 1);
        var target = new FR.RestUser(client, 101);
        var known = new List<object> { target };
        var users = new Dictionary<ulong, ulong> { [1] = 101 };
        var ids = new FluxerIdMap(users, new Dictionary<ulong, ulong>(), new Dictionary<ulong, ulong>(), new Dictionary<(ulong, ulong), ulong>());
        var entities = new FluxerEntityConversionContext(client, ids, knownEntities: known);
        known.Clear();
        users.Clear();
        Assert.Same(target, await source.ToFluxer(entities));
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => source.ToFluxer(new(client, ids, knownEntities: new[] { target }, options: new FluxerFramework.RequestOptions { CancelToken = cancellation.Token })));
    }

    [Fact]
    public async Task RegisteredIncomingSessionKeepsItsOwnTokenAndContextResponseBinding()
    {
        using var sourceClient = new DR.DiscordRestClient();
        using var targetClient = new FR.DiscordRestClient();
        var source = NewPing(sourceClient, 1);
        var target = new FR.RestPingInteraction(targetClient, 101);
        SourceApplication(source, 2);
        TargetApplication(target, 102);
        SourceInteractionType(source, Discord.InteractionType.Ping);
        TargetInteractionType(target, FluxerFramework.InteractionType.Ping);
        SourceToken(source, "source-token");
        TargetToken(target, "destination-token");
        var identities = new FluxerEntityIdentityMap(new Dictionary<FluxerEntityIdentity, ulong>
        {
            [new(FluxerEntityKind.Interaction, 1)] = 101,
            [new(FluxerEntityKind.Application, 2)] = 102
        });
        var entities = new FluxerEntityConversionContext(targetClient, Ids(), identities, new[] { target });
        Assert.Same(target, await source.ToFluxer(entities));
        Assert.Equal("destination-token", target.Token);
        var calls = 0;
        var sourceContext = new DR.RestInteractionContext(sourceClient, source, _ => throw new Exception("The source callback must not run."));
        sourceContext.SetSegmentMatches(new[] { new SourceSegment("segment") });
        var mapping = new FluxerInteractionContextMapping(entities) { ResponseCallback = _ => body => { Assert.Equal("body", body); calls++; return Task.CompletedTask; } };
        var context = await sourceContext.ToFluxer(mapping);
        Assert.Same(target, context.Interaction);
        Assert.Same(targetClient, context.Client);
        Assert.Null(context.User);
        Assert.Equal("segment", context.SegmentMatches.Single().Value);
        await context.InteractionResponseCallback("body");
        Assert.Equal(1, calls);
        await Assert.ThrowsAsync<NotSupportedException>(() => sourceContext.ToFluxer(new FluxerInteractionContextMapping(entities)));
        await Assert.ThrowsAsync<FluxerMappingException>(() => source.ToFluxer(new FluxerEntityConversionContext(targetClient, Ids(), identities)));
    }

    [Fact]
    public void SlashOptionsAreTypedIndependentSnapshotsAndRejectMutableValuesWithoutMapping()
    {
        var source = NewOption();
        SourceOptionName(source, "name");
        SourceOptionType(source, Discord.ApplicationCommandOptionType.Integer);
        SourceOptionValue(source, long.MaxValue);
        SourceOptionOptions(source, Array.Empty<DR.RestSlashCommandDataOption>());
        var target = Assert.IsType<FR.RestSlashCommandDataOption>(((Discord.IApplicationCommandInteractionDataOption)source).ToFluxer());
        Assert.Equal("name", target.Name);
        Assert.Equal(long.MaxValue, target.Value);
        Assert.Equal(FluxerFramework.ApplicationCommandOptionType.Integer, target.Type);
        Assert.Empty(target.Options);
        var mutable = new[] { "original" };
        SourceOptionValue(source, mutable);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var copied = source.ToFluxer(new FluxerInteractionDataMapping { Value = value => ((string[])value).ToArray() });
        mutable[0] = "changed";
        Assert.Equal("original", Assert.IsType<string[]>(copied.Value)[0]);
        SourceOptionOptions(source, new[] { source });
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerInteractionDataMapping { Value = value => ((string[])value).ToArray() }));
    }

    [Fact]
    public void ComponentSelectorIdsRequireMappingAndNestedReferencesKeepTheDestinationObjects()
    {
        var source = NewComponent(NewComponentModel(), null, null);
        ComponentCustomId(source) = "selector";
        ComponentType(source) = Discord.ComponentType.UserSelect;
        var values = new List<string> { "1" };
        ComponentValues(source) = values;
        var user = NewUser(null, 1);
        ComponentUsers(source) = new[] { user };
        using var client = new FR.DiscordRestClient();
        var targetUser = new FR.RestUser(client, 101);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        var target = source.ToFluxer(new FluxerInteractionDataMapping(client)
        {
            SelectionValue = (kind, value) => { Assert.Equal(Discord.ComponentType.UserSelect, kind); Assert.Equal("1", value); return "101"; },
            User = value => { Assert.Same(user, value); return targetUser; }
        });
        Assert.Equal("selector", target.CustomId);
        Assert.Equal("101", target.Values.Single());
        Assert.Same(targetUser, target.Users.Single());
        values.Clear();
        Assert.Single(target.Values);
        using var other = new FR.DiscordRestClient();
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(new FluxerInteractionDataMapping(client)
        {
            SelectionValue = (_, value) => value,
            User = _ => new FR.RestUser(other, 101)
        }));
    }

    [Fact]
    public void UnknownInteractionDataImplementationsAreNotTruncated()
    {
        Assert.Throws<NotSupportedException>(() => Substitute.For<Discord.IDiscordInteractionData>().ToFluxer(new FluxerInteractionDataMapping()));
        Assert.Throws<NotSupportedException>(() => Substitute.For<Discord.IApplicationCommandOption>().ToFluxer());
        Assert.Throws<NotSupportedException>(() => Substitute.For<Discord.IApplicationCommandOptionChoice>().ToFluxer());
    }

    [Fact]
    public void DetachedOptionAndResolvedReferenceCollectionsKeepNullElements()
    {
        var option = NewOption();
        SourceOptionOptions(option, new DR.RestSlashCommandDataOption[] { null });
        var copiedOption = option.ToFluxer();
        Assert.Single(copiedOption.Options);
        Assert.Null(copiedOption.Options.Single());
        var component = NewComponent(NewComponentModel(), null, null);
        ComponentUsers(component) = new DR.RestUser[] { null };
        var copiedComponent = component.ToFluxer(new FluxerInteractionDataMapping { User = _ => throw new Exception("Null references must not invoke user mappings.") });
        Assert.Single(copiedComponent.Users);
        Assert.Null(copiedComponent.Users.Single());
    }

    private static FluxerIdMap Ids() => new(new Dictionary<ulong, ulong> { [1] = 101 },
        new Dictionary<ulong, ulong>(), new Dictionary<ulong, ulong>(), new Dictionary<(ulong, ulong), ulong>());
    private sealed record SourceSegment(string Value) : Discord.IRouteSegmentMatch;

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DR.RestUser NewUser(DR.BaseDiscordClient client, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DR.RestPingInteraction NewPing(DR.BaseDiscordClient client, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ApplicationId")]
    private static extern void SourceApplication(DR.RestInteraction value, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ApplicationId")]
    private static extern void TargetApplication(FR.RestInteraction value, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    private static extern void SourceInteractionType(DR.RestInteraction value, Discord.InteractionType type);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    private static extern void TargetInteractionType(FR.RestInteraction value, FluxerFramework.InteractionType type);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Token")]
    private static extern void SourceToken(DR.RestInteraction value, string token);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Token")]
    private static extern void TargetToken(FR.RestInteraction value, string token);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DR.RestSlashCommandDataOption NewOption();
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    private static extern void SourceOptionName(DR.RestSlashCommandDataOption value, string field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Value")]
    private static extern void SourceOptionValue(DR.RestSlashCommandDataOption value, object field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Type")]
    private static extern void SourceOptionType(DR.RestSlashCommandDataOption value, Discord.ApplicationCommandOptionType field);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    private static extern void SourceOptionOptions(DR.RestSlashCommandDataOption value, IReadOnlyCollection<DR.RestSlashCommandDataOption> field);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.ApplicationCommandInteractionData, Discord.Net.Rest")]
    private static extern object NewCommandModel();
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Id")]
    private static extern void CommandModelId([UnsafeAccessorType("Discord.API.ApplicationCommandInteractionData, Discord.Net.Rest")] object model, ulong id);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Discord.API.MessageComponentInteractionData, Discord.Net.Rest")]
    private static extern object NewComponentModel();
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern DR.RestMessageComponentData NewComponent([UnsafeAccessorType("Discord.API.MessageComponentInteractionData, Discord.Net.Rest")] object model, DR.BaseDiscordClient client, Discord.IGuild guild);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<CustomId>k__BackingField")]
    private static extern ref string ComponentCustomId(DR.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Type>k__BackingField")]
    private static extern ref Discord.ComponentType ComponentType(DR.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Values>k__BackingField")]
    private static extern ref IReadOnlyCollection<string> ComponentValues(DR.RestMessageComponentData value);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Users>k__BackingField")]
    private static extern ref IReadOnlyCollection<DR.RestUser> ComponentUsers(DR.RestMessageComponentData value);
}

internal static class SourceCommandData<TOption> where TOption : Discord.IApplicationCommandInteractionDataOption
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern DR.RestCommandBaseData<TOption> Create(DR.BaseDiscordClient client,
        [UnsafeAccessorType("Discord.API.ApplicationCommandInteractionData, Discord.Net.Rest")] object model);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetName(DR.RestCommandBaseData<TOption> value, string name);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetOptions(DR.RestCommandBaseData<TOption> value, IReadOnlyCollection<TOption> options);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    internal static extern Discord.WebSocket.SocketCommandBaseData<TOption> CreateSocket(Discord.WebSocket.DiscordSocketClient client,
        [UnsafeAccessorType("Discord.API.ApplicationCommandInteractionData, Discord.Net.Rest")] object model, ulong? guildId);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Name")]
    internal static extern void SetSocketName(Discord.WebSocket.SocketCommandBaseData<TOption> value, string name);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Options")]
    internal static extern void SetSocketOptions(Discord.WebSocket.SocketCommandBaseData<TOption> value, IReadOnlyCollection<TOption> options);
}
