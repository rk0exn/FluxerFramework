using System;
using System.Globalization;
using System.Text.Json;
using FluxerFramework.Net.Rest;
using FluxerFramework.Rest;
using FluxerFramework.WebSocket;
using Xunit;
using API = FluxerFramework.API;

namespace FluxerFramework.Tests;

public sealed class GuildEntityDefaultsTests
{
    [Fact]
    public void RestGuildAcceptsFluxerSnapshotWithoutDiscordOnlyFields()
    {
        using var document = JsonDocument.Parse("""{"id":"10","name":"Fluxer guild","owner_id":"20"}""");
        Assert.True(FluxerGuildJson.TryDeserialize(document.RootElement, out var model));
        var guild = RestGuild.Create(null, model);
        Assert.Equal("Fluxer guild", guild.Name);
        AssertDefaults(guild);
        Assert.Empty(guild.Roles);
        Assert.Empty(guild.Emotes);
        Assert.Empty(guild.Stickers);
    }

    [Fact]
    public void RestGuildPreservesPreviouslySpecifiedLocaleAndFeatures()
    {
        var guild = RestGuild.Create(null, SpecifiedGuild());
        guild.Update(new API.Guild { Id = 10, Name = "Updated" });
        Assert.Equal("ja-JP", guild.PreferredLocale);
        Assert.Equal("ja-JP", guild.PreferredCulture.Name);
        Assert.True(guild.Features.IsVerified);
        Assert.Equal(3, guild.PremiumSubscriptionCount);
    }

    [Fact]
    public void RestGuildKeepsUnknownLocaleAndUsesInvariantCulture()
    {
        var guild = RestGuild.Create(null, new API.Guild { Id = 10, PreferredLocale = "!invalid!" });
        Assert.Equal("!invalid!", guild.PreferredLocale);
        Assert.Same(CultureInfo.InvariantCulture, guild.PreferredCulture);
    }

    [Fact]
    public void SocketGuildAcceptsModelWithoutDiscordOnlyFields()
    {
        using var client = new DiscordSocketClient();
        var guild = new SocketGuild(client, 10);
        guild.Update(new ClientState(1, 0), new API.Guild { Id = 10, Name = "Fluxer guild" });
        AssertDefaults(guild);
        Assert.Empty(guild.Roles);
        Assert.Empty(guild.Emotes);
        Assert.Empty(guild.Stickers);
    }

    [Fact]
    public void SocketGuildPreservesPreviouslySpecifiedLocaleAndFeatures()
    {
        using var client = new DiscordSocketClient();
        var guild = new SocketGuild(client, 10);
        var state = new ClientState(1, 0);
        guild.Update(state, SpecifiedGuild());
        guild.Update(state, new API.Guild { Id = 10, Name = "Updated" });
        Assert.Equal("ja-JP", guild.PreferredLocale);
        Assert.Equal("ja-JP", guild.PreferredCulture.Name);
        Assert.True(guild.Features.IsVerified);
        Assert.Equal(3, guild.PremiumSubscriptionCount);
    }

    [Fact]
    public void SocketGuildKeepsUnknownLocaleAndUsesInvariantCulture()
    {
        using var client = new DiscordSocketClient();
        var guild = new SocketGuild(client, 10);
        guild.Update(new ClientState(1, 0), new API.Guild { Id = 10, PreferredLocale = "!invalid!" });
        Assert.Equal("!invalid!", guild.PreferredLocale);
        Assert.Same(CultureInfo.InvariantCulture, guild.PreferredCulture);
    }

    private static API.Guild SpecifiedGuild() => new()
    {
        Id = 10,
        PreferredLocale = "ja-JP",
        Features = new GuildFeatures(GuildFeature.Verified, Array.Empty<string>()),
        PremiumSubscriptionCount = 3
    };

    private static void AssertDefaults(IGuild guild)
    {
        Assert.Equal(string.Empty, guild.PreferredLocale);
        Assert.Same(CultureInfo.InvariantCulture, guild.PreferredCulture);
        Assert.Equal(GuildFeature.None, guild.Features.Value);
        Assert.Empty(guild.Features.Experimental);
        Assert.NotNull(guild.IncidentsData);
    }
}
