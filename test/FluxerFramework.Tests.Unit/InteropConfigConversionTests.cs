using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluxerFramework.Interop;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class InteropConfigConversionTests
{
    [Fact]
    public void SocketConfigRetainsSettingsAndUsesFluxerBuiltInProviders()
    {
        var original = new Discord.WebSocket.DiscordSocketConfig
        {
            ConnectionTimeout = 9000,
            ShardId = 1,
            TotalShards = 3,
            MessageCacheSize = 41,
            AuditLogCacheSize = 11,
            AlwaysDownloadUsers = true,
            HandlerTimeout = null,
            IdentifyMaxConcurrency = 2,
            MaxWaitBetweenGuildAvailablesBeforeReady = 17,
            GatewayIntents = Discord.GatewayIntents.All,
            EnableVoiceDaveEncryption = true,
            DefaultRetryMode = Discord.RetryMode.RetryTimeouts,
            APIOnRestInteractionCreation = false,
            UseSystemClock = false
        };
        var result = original.ToFluxer(new FluxerClientConfigMapping { InstanceOrigin = "https://instance.example" });
        Assert.Equal("https://instance.example", result.InstanceOrigin);
        Assert.Null(result.GatewayHost);
        Assert.Equal(9000, result.ConnectionTimeout);
        Assert.Equal(1, result.ShardId);
        Assert.Equal(3, result.TotalShards);
        Assert.Equal(41, result.MessageCacheSize);
        Assert.Equal(11, result.AuditLogCacheSize);
        Assert.True(result.AlwaysDownloadUsers);
        Assert.Null(result.HandlerTimeout);
        Assert.Equal(2, result.IdentifyMaxConcurrency);
        Assert.Equal(17, result.MaxWaitBetweenGuildAvailablesBeforeReady);
        Assert.Equal(GatewayIntents.All, result.GatewayIntents);
        Assert.True(result.EnableVoiceDaveEncryption);
        Assert.Equal(RetryMode.RetryTimeouts, result.DefaultRetryMode);
        Assert.False(result.APIOnRestInteractionCreation);
        Assert.False(result.UseSystemClock);
        Assert.Same(Net.Rest.DefaultRestClientProvider.Instance, result.RestClientProvider);
        Assert.Same(Net.WebSockets.DefaultWebSocketProvider.Instance, result.WebSocketProvider);
        Assert.Same(Net.Udp.DefaultUdpSocketProvider.Instance, result.UdpSocketProvider);
        // A caller holding the baseline type must not lose the socket-specific configuration.
        Assert.IsType<WebSocket.DiscordSocketConfig>(((Discord.DiscordConfig)original).ToFluxer());
        Assert.IsType<WebSocket.DiscordSocketConfig>(((Discord.Rest.DiscordRestConfig)original).ToFluxer());
    }

    [Fact]
    public void GatewayOverrideRequiresExplicitTargetEndpointOrDiscovery()
    {
        var original = new Discord.WebSocket.DiscordSocketConfig { GatewayHost = "wss://gateway.discord.example" };
        Assert.Throws<NotSupportedException>(() => original.ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((Discord.DiscordConfig)original).ToFluxer());
        var discovery = original.ToFluxer(new FluxerClientConfigMapping { GatewayHost = new Optional<string>(null) });
        Assert.Null(discovery.GatewayHost);
        var target = original.ToFluxer(new FluxerClientConfigMapping { GatewayHost = "wss://gateway.fluxer.example" });
        Assert.Equal("wss://gateway.fluxer.example", target.GatewayHost);
    }

    [Fact]
    public void CustomProvidersAreMappedWithoutInvokingEitherFactory()
    {
        int invoked = 0;
        Discord.Net.Rest.RestClientProvider sourceRest = _ => { invoked++; throw new InvalidOperationException(); };
        Discord.Net.WebSockets.WebSocketProvider sourceSocket = () => { invoked++; throw new InvalidOperationException(); };
        Discord.Net.Udp.UdpSocketProvider sourceUdp = () => { invoked++; throw new InvalidOperationException(); };
        Net.Rest.RestClientProvider targetRest = _ => { invoked++; throw new InvalidOperationException(); };
        Net.WebSockets.WebSocketProvider targetSocket = () => { invoked++; throw new InvalidOperationException(); };
        Net.Udp.UdpSocketProvider targetUdp = () => { invoked++; throw new InvalidOperationException(); };
        var original = new Discord.WebSocket.DiscordSocketConfig
        {
            RestClientProvider = sourceRest, WebSocketProvider = sourceSocket, UdpSocketProvider = sourceUdp
        };
        Assert.Throws<NotSupportedException>(() => original.ToFluxer());
        var result = original.ToFluxer(new FluxerClientConfigMapping
        {
            RestClientProvider = source => { Assert.Same(sourceRest, source); return targetRest; },
            WebSocketProvider = source => { Assert.Same(sourceSocket, source); return targetSocket; },
            UdpSocketProvider = source => { Assert.Same(sourceUdp, source); return targetUdp; }
        });
        Assert.Same(targetRest, result.RestClientProvider);
        Assert.Same(targetSocket, result.WebSocketProvider);
        Assert.Same(targetUdp, result.UdpSocketProvider);
        Assert.Equal(0, invoked);
        Assert.Throws<InvalidOperationException>(() => original.ToFluxer(new FluxerClientConfigMapping { WebSocketProvider = _ => null }));
    }

    [Fact]
    public void NullProvidersRemainNullAndUnknownSubclassesAreRejected()
    {
        var original = new Discord.WebSocket.DiscordSocketConfig
        {
            RestClientProvider = null, WebSocketProvider = null, UdpSocketProvider = null
        };
        var result = original.ToFluxer();
        Assert.Null(result.RestClientProvider);
        Assert.Null(result.WebSocketProvider);
        Assert.Null(result.UdpSocketProvider);
        Assert.Throws<NotSupportedException>(() => new CustomSocketConfig().ToFluxer());
        Assert.Throws<NotSupportedException>(() => new CustomRestConfig().ToFluxer());
        Assert.Throws<NotSupportedException>(() => new CustomCommandConfig().ToFluxer());
        Assert.Throws<NotSupportedException>(() => new CustomInteractionConfig().ToFluxer());
    }

    [Fact]
    public async Task RestConfigurationBridgesRateLimitCallbackThroughCoreSettings()
    {
        Discord.IRateLimitInfo observed = null;
        var original = new Discord.Rest.DiscordRestConfig
        {
            LogLevel = Discord.LogSeverity.Debug,
            ResponseInternalTimeCheck = false,
            UseInteractionSnowflakeDate = false,
            FormatUsersInBidirectionalUnicode = false,
            DefaultRatelimitCallback = info => { observed = info; return Task.CompletedTask; }
        };
        var result = original.ToFluxer();
        Assert.Equal(LogSeverity.Debug, result.LogLevel);
        Assert.False(result.ResponseInternalTimeCheck);
        Assert.False(result.UseInteractionSnowflakeDate);
        Assert.False(result.FormatUsersInBidirectionalUnicode);
        await result.DefaultRatelimitCallback(null);
        Assert.Null(observed);
    }

    [Fact]
    public void CommandParserCopiesItsMutableQuotationMap()
    {
        var original = new Discord.Commands.CommandServiceConfig
        {
            QuotationMarkAliasMap = new Dictionary<char, char> { ['「'] = '」' },
            DefaultRunMode = Discord.Commands.RunMode.Async,
            CaseSensitiveCommands = true,
            SeparatorChar = '|',
            IgnoreExtraArgs = true,
            ThrowOnError = false
        };
        var result = original.ToFluxer();
        original.QuotationMarkAliasMap['「'] = 'x';
        Assert.Equal('」', result.QuotationMarkAliasMap['「']);
        Assert.Equal(Commands.RunMode.Async, result.DefaultRunMode);
        Assert.Equal('|', result.SeparatorChar);
        Assert.True(result.CaseSensitiveCommands);
        Assert.True(result.IgnoreExtraArgs);
        Assert.False(result.ThrowOnError);
        original.QuotationMarkAliasMap = null;
        Assert.Null(original.ToFluxer().QuotationMarkAliasMap);
    }

    [Fact]
    public async Task InteractionSettingsCopyCollectionsAndRequireContextCallbackMapping()
    {
        var original = new Discord.Interactions.InteractionServiceConfig
        {
            InteractionCustomIdDelimiters = ['|', ':'],
            WildCardExpression = "**",
            UseCompiledLambda = true,
            AutoServiceScopes = false,
            ExitOnMissingModalField = true
        };
        var result = original.ToFluxer();
        original.InteractionCustomIdDelimiters[0] = '!';
        Assert.Equal(new[] { '|', ':' }, result.InteractionCustomIdDelimiters);
        Assert.Equal("**", result.WildCardExpression);
        Assert.True(result.UseCompiledLambda);
        Assert.False(result.AutoServiceScopes);
        Assert.True(result.ExitOnMissingModalField);
        await result.RestResponseCallback(null, "default no-op");

        int originalCalls = 0;
        string observed = null;
        original.RestResponseCallback = (_, _) => { originalCalls++; return Task.CompletedTask; };
        Assert.Throws<NotSupportedException>(() => original.ToFluxer());
        var mapped = original.ToFluxer(callback =>
        {
            Assert.Same(original.RestResponseCallback, callback);
            return (_, body) => { observed = body; return Task.CompletedTask; };
        });
        await mapped.RestResponseCallback(null, "mapped response");
        Assert.Equal("mapped response", observed);
        Assert.Equal(0, originalCalls);
        original.RestResponseCallback = null;
        Assert.Null(original.ToFluxer().RestResponseCallback);
    }

    [Fact]
    public void LocalizationAdapterMapsTargetsAndPreservesProviderCollectionSemantics()
    {
        var source = new LocalizationProvider();
        var original = new Discord.Interactions.InteractionServiceConfig { LocalizationManager = source };
        var target = original.ToFluxer().LocalizationManager;
        var keys = new List<string> { "command" };
        var names = target.GetAllNames(keys, (Interactions.LocalizationTarget)123);
        Assert.Equal((Discord.Interactions.LocalizationTarget)123, source.Target);
        Assert.Equal(new[] { "command", "provider mutation" }, keys);
        Assert.Same(source.Values, names);
        names["JA"] = "changed";
        Assert.Equal("changed", source.Values["ja"]);
        Assert.Equal("description", target.GetAllDescriptions(keys, (Interactions.LocalizationTarget)4)["ja"]);
    }

    private sealed class CustomSocketConfig : Discord.WebSocket.DiscordSocketConfig { }
    private sealed class CustomRestConfig : Discord.Rest.DiscordRestConfig { }
    private sealed class CustomCommandConfig : Discord.Commands.CommandServiceConfig { }
    private sealed class CustomInteractionConfig : Discord.Interactions.InteractionServiceConfig { }

    private sealed class LocalizationProvider : Discord.Interactions.ILocalizationManager
    {
        internal Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase) { ["ja"] = "original" };
        internal Discord.Interactions.LocalizationTarget Target { get; private set; }
        public IDictionary<string, string> GetAllNames(IList<string> key, Discord.Interactions.LocalizationTarget destinationType)
        {
            key.Add("provider mutation");
            Target = destinationType;
            return Values;
        }
        public IDictionary<string, string> GetAllDescriptions(IList<string> key, Discord.Interactions.LocalizationTarget destinationType)
            => new Dictionary<string, string> { ["ja"] = "description" };
    }
}
