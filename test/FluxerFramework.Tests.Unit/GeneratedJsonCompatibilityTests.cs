using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using FluxerFramework.API;
using FluxerFramework.API.Gateway;
using FluxerFramework.API.Rest;
using FluxerFramework.Net.Converters;
using FluxerFramework.Net.Rest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class GeneratedJsonCompatibilityTests
{
    private static readonly JsonSerializerSettings Legacy = new() { ContractResolver = new DiscordContractResolver() };

    [Fact]
    public void PlainMessageMatchesLegacySerializerAndPreservesSpecifiedNull()
    {
        var message = new CreateMessageParams
        {
            Content = (string)null,
            IsTTS = false,
            MessageReference = (API.MessageReference)null,
            AllowedMentions = new API.AllowedMentions
            {
                Parse = new[] { "users" },
                Roles = new ulong[] { 123, 456 },
                RepliedUser = false
            },
            Flags = MessageFlags.None
        };
        Assert.True(FluxerMessageJson.TrySerialize(message, out var generated));
        Assert.True(JToken.DeepEquals(JToken.Parse(JsonConvert.SerializeObject(message, Legacy)), JToken.Parse(generated)));
        var json = JObject.Parse(generated);
        Assert.Equal(JTokenType.Null, json["content"]!.Type);
        Assert.Equal(JTokenType.Null, json["message_reference"]!.Type);
        Assert.Null(json["nonce"]);
        Assert.Equal("123", (string)json["allowed_mentions"]!["roles"]![0]!);
    }

    [Fact]
    public void ComplexMessageAndComponentPayloadUseFallback()
    {
        var message = new CreateMessageParams { Content = "hello", Embeds = Array.Empty<API.Embed>() };
        Assert.False(FluxerMessageJson.TrySerialize(message, out _));
        using var document = JsonDocument.Parse("""{"id":"1","channel_id":"2","attachments":[{"id":"3"}]}""");
        Assert.False(FluxerIncomingMessageJson.TryDeserialize(document.RootElement, out _));
    }

    [Fact]
    public void OutgoingGatewayPacketsMatchLegacySerializer()
    {
        var identify = new IdentifyParams
        {
            Token = "example-token",
            Properties = new Dictionary<string, object> { ["os"] = "test", ["browser"] = "test", ["device"] = "test" },
            ShardingParams = new[] { 0, 2 },
            Presence = new PresenceUpdateParams { Status = UserStatus.Online, IsAFK = false, CustomStatus = (CustomStatusParams)null }
        };
        AssertGatewayEquivalent(GatewayOpCode.Identify, identify);
        AssertGatewayEquivalent(GatewayOpCode.Resume, new ResumeParams { Token = "example-token", SessionId = "session", Sequence = 42 });
        AssertGatewayEquivalent(GatewayOpCode.Heartbeat, null);
        AssertGatewayEquivalent(GatewayOpCode.Heartbeat, 42);
        AssertGatewayEquivalent(GatewayOpCode.RequestGuildMembers, new RequestMembersParams { GuildId = 123, Query = "", Limit = 0 });
    }

    [Fact]
    public void GatewayEnvelopeAndHelloUseTypedPayloadAndKeepDispatchFallback()
    {
        var hello = FluxerGatewayJson.DeserializeFrame("""{"op":10,"d":{"heartbeat_interval":30000}}""");
        Assert.Equal(30000, Assert.IsType<HelloEvent>(hello.Payload).HeartbeatInterval);
        var other = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":5,"t":"MESSAGE_CREATE","d":{"id":"1","channel_id":"2","attachments":[{"id":"3"}]}}""");
        Assert.IsType<JObject>(other.Payload);
        Assert.Equal(5, other.Sequence);
    }

    [Fact]
    public void GatewayRoleEventsUseTypedShapeAndRejectComplexRoles()
    {
        var create = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":1,"t":"GUILD_ROLE_CREATE","d":{"guild_id":"10","role":{"id":"11","name":"member","permissions":"8"}}}""");
        var created = Assert.IsType<GuildRoleCreateEvent>(create.Payload);
        Assert.Equal(10UL, created.GuildId);
        Assert.Equal(11UL, created.Role.Id);
        Assert.Equal("8", created.Role.Permissions);

        var delete = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":2,"t":"GUILD_ROLE_DELETE","d":{"guild_id":"10","role_id":"11"}}""");
        Assert.Equal(11UL, Assert.IsType<GuildRoleDeleteEvent>(delete.Payload).RoleId);
        var complex = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":3,"t":"GUILD_ROLE_UPDATE","d":{"guild_id":"10","role":{"id":"11","tags":{"bot_id":"12"}}}}""");
        Assert.IsType<JObject>(complex.Payload);
    }

    [Fact]
    public void GatewaySimpleUserGuildAndChannelsUseTypedPayloads()
    {
        var user = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":1,"t":"USER_UPDATE","d":{"id":"1","username":"bot"}}""");
        Assert.Equal(1UL, Assert.IsType<API.User>(user.Payload).Id);
        var guild = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":2,"t":"GUILD_UPDATE","d":{"id":"2","roles":[],"features":[]}}""");
        Assert.Equal(2UL, Assert.IsType<API.Guild>(guild.Payload).Id);
        var channel = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":3,"t":"CHANNEL_CREATE","d":{"id":"3","type":0,"name":"general"}}""");
        Assert.Equal(3UL, Assert.IsType<API.Channel>(channel.Payload).Id);
        var complex = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":4,"t":"CHANNEL_UPDATE","d":{"id":"3","permission_overwrites":[{"id":"4"}]}}""");
        Assert.IsType<JObject>(complex.Payload);
        var deleted = FluxerGatewayJson.DeserializeFrame("""{"op":0,"s":5,"t":"MESSAGE_DELETE","d":{"id":"7","channel_id":"3"}}""");
        Assert.Equal(7UL, Assert.IsType<API.Message>(deleted.Payload).Id);
    }

    [Fact]
    public void ScalarUserMatchesLegacyAndComplexProfileUsesFallback()
    {
        const string json = """{"id":"123","username":"name","avatar":null,"bot":true,"accent_color":null,"flags":2}""";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        Assert.True(FluxerUserJson.TryDeserialize(stream, out var generated));
        var legacy = JsonConvert.DeserializeObject<API.User>(json, Legacy)!;
        Assert.Equal(legacy.Id, generated.Id);
        Assert.Equal(legacy.Username.Value, generated.Username.Value);
        Assert.Equal(legacy.Avatar.IsSpecified, generated.Avatar.IsSpecified);
        Assert.Null(generated.Avatar.Value);
        Assert.Equal(legacy.AccentColor.IsSpecified, generated.AccentColor.IsSpecified);
        Assert.Null(generated.AccentColor.Value);
        Assert.Equal(legacy.Flags.Value, generated.Flags.Value);
        using var complex = JsonDocument.Parse("""{"id":"1","primary_guild":{"identity_guild_id":"2"}}""");
        Assert.False(FluxerUserJson.TryDeserialize(complex.RootElement, out _));
    }

    [Fact]
    public void FluxerErrorBodyMatchesLegacyAndNestedErrorsUseFallback()
    {
        const string json = """{"code":"INVALID_FORM_BODY","message":"invalid","errors":[{"path":"name","code":"REQUIRED","message":"missing"}]}""";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        Assert.True(FluxerErrorJson.TryDeserialize(stream, out var generated));
        var legacy = JsonConvert.DeserializeObject<API.DiscordError>(json, Legacy)!;
        Assert.Equal(legacy.FluxerCode, generated.FluxerCode);
        Assert.Equal(legacy.Message, generated.Message);
        Assert.Equal(legacy.Errors.Value[0].Name.Value, generated.Errors.Value[0].Name.Value);
        Assert.Equal(legacy.Errors.Value[0].Errors[0].Code, generated.Errors.Value[0].Errors[0].Code);

        using var nested = new MemoryStream(Encoding.UTF8.GetBytes("""{"code":50035,"errors":{"name":{"_errors":[{"code":"INVALID","message":"invalid"}]}}}"""));
        Assert.False(FluxerErrorJson.TryDeserialize(nested, out _));
    }

    [Fact]
    public void SimpleMessageChannelAndGuildMatchLegacyAndRejectRichData()
    {
        const string messageJson = """{"id":"1","channel_id":"2","content":"hello","edited_timestamp":null,"attachments":[],"embeds":[],"mentions":[],"mention_roles":["3"]}""";
        using var messageDoc = JsonDocument.Parse(messageJson);
        Assert.True(FluxerIncomingMessageJson.TryDeserialize(messageDoc.RootElement, out var message));
        var legacyMessage = JsonConvert.DeserializeObject<API.Message>(messageJson, Legacy)!;
        Assert.Equal(legacyMessage.ChannelId, message.ChannelId);
        Assert.Equal(legacyMessage.Content.Value, message.Content.Value);
        Assert.Equal(legacyMessage.EditedTimestamp.IsSpecified, message.EditedTimestamp.IsSpecified);
        Assert.Null(message.EditedTimestamp.Value);
        Assert.Equal(legacyMessage.RoleMentions.Value, message.RoleMentions.Value);

        const string channelJson = """{"id":"2","type":0,"name":"general","parent_id":null,"permission_overwrites":[]}""";
        using var channelDoc = JsonDocument.Parse(channelJson);
        Assert.True(FluxerChannelJson.TryDeserialize(channelDoc.RootElement, out var channel));
        var legacyChannel = JsonConvert.DeserializeObject<API.Channel>(channelJson, Legacy)!;
        Assert.Equal(legacyChannel.Id, channel.Id);
        Assert.Equal(legacyChannel.Name.Value, channel.Name.Value);
        Assert.Equal(legacyChannel.PermissionOverwrites.Value.Length, channel.PermissionOverwrites.Value.Length);
        using var richChannel = JsonDocument.Parse("""{"id":"2","permission_overwrites":[{"id":"3"}]}""");
        Assert.False(FluxerChannelJson.TryDeserialize(richChannel.RootElement, out _));
        using var linkChannel = JsonDocument.Parse("""{"id":"2","type":998,"url":null}""");
        Assert.True(FluxerChannelJson.TryDeserialize(linkChannel.RootElement, out var link));
        Assert.Equal(ChannelType.Link, link.Type);
        Assert.True(link.LinkUrl.IsSpecified);
        Assert.Null(link.LinkUrl.Value);
        const string voiceJson = """{"id":"7","type":2,"bitrate":64000,"user_limit":4,"rtc_region":null,"video_quality_mode":1}""";
        using var voiceDoc = JsonDocument.Parse(voiceJson);
        Assert.True(FluxerChannelJson.TryDeserialize(voiceDoc.RootElement, out var voice));
        var legacyVoice = JsonConvert.DeserializeObject<API.Channel>(voiceJson, Legacy)!;
        Assert.Equal(legacyVoice.Bitrate.Value, voice.Bitrate.Value);
        Assert.Equal(legacyVoice.UserLimit.Value, voice.UserLimit.Value);
        Assert.Equal(legacyVoice.RTCRegion.IsSpecified, voice.RTCRegion.IsSpecified);
        Assert.Null(voice.RTCRegion.Value);
        Assert.Equal(legacyVoice.VideoQualityMode.Value, voice.VideoQualityMode.Value);

        const string guildJson = """{"id":"4","name":"guild","owner_id":"5","roles":[],"emojis":[],"features":[]}""";
        using var guildDoc = JsonDocument.Parse(guildJson);
        Assert.True(FluxerGuildJson.TryDeserialize(guildDoc.RootElement, out var guild));
        var legacyGuild = JsonConvert.DeserializeObject<API.Guild>(guildJson, Legacy)!;
        Assert.Equal(legacyGuild.Id, guild.Id);
        Assert.Equal(legacyGuild.OwnerId, guild.OwnerId);
        Assert.Equal(legacyGuild.Features.Value, guild.Features.Value);
        using var richGuild = JsonDocument.Parse("""{"id":"4","roles":[{"id":"5","tags":{"bot_id":"6"}}]}""");
        Assert.False(FluxerGuildJson.TryDeserialize(richGuild.RootElement, out _));
    }

    [Fact]
    public void ScalarRoleAndGuildFeatureValuesMatchLegacy()
    {
        const string json = """{"id":"1","name":"role","icon":null,"color":16711680,"permissions":"8","position":1,"managed":false,"mentionable":true,"hoist":false,"flags":0}""";
        using var document = JsonDocument.Parse(json);
        Assert.True(FluxerRoleJson.TryDeserialize(document.RootElement, out var role));
        var legacy = JsonConvert.DeserializeObject<API.Role>(json, Legacy)!;
        Assert.Equal(legacy.Id, role.Id);
        Assert.Equal(legacy.Color, role.Color);
        Assert.Equal(legacy.Permissions, role.Permissions);
        Assert.Equal(legacy.Icon.IsSpecified, role.Icon.IsSpecified);
        Assert.Null(role.Icon.Value);
        Assert.Equal(legacy.Mentionable, role.Mentionable);

        const string guildJson = """{"id":"2","roles":[{"id":"1","permissions":"8"}],"features":["VERIFIED","FLUXER_UNKNOWN_FEATURE"]}""";
        using var guildDocument = JsonDocument.Parse(guildJson);
        Assert.True(FluxerGuildJson.TryDeserialize(guildDocument.RootElement, out var guild));
        var legacyGuild = JsonConvert.DeserializeObject<API.Guild>(guildJson, Legacy)!;
        Assert.Equal(legacyGuild.Roles[0].Id, guild.Roles[0].Id);
        Assert.Equal(legacyGuild.Features.Value, guild.Features.Value);
        Assert.Equal(legacyGuild.Features.Experimental, guild.Features.Experimental);
        using var complex = JsonDocument.Parse("""{"id":"1","colors":{"primary_color":42}}""");
        Assert.False(FluxerRoleJson.TryDeserialize(complex.RootElement, out _));
    }

    [Fact]
    public void CollectionConversionFallsBackForAnyUnsupportedElement()
    {
        using var simple = JsonDocument.Parse("""[{"id":"1","name":"role","permissions":"8"},{"id":"2","name":"other","permissions":"0"}]""");
        Assert.True(FluxerArrayJson.TryRoles(simple.RootElement, out var roles));
        Assert.Equal(new ulong[] { 1, 2 }, Array.ConvertAll(roles, role => role.Id));

        using var mixed = JsonDocument.Parse("""[{"id":"1"},{"id":"2","tags":{"bot_id":"3"}}]""");
        Assert.False(FluxerArrayJson.TryRoles(mixed.RootElement, out _));
        using var empty = JsonDocument.Parse("[]");
        Assert.True(FluxerArrayJson.TryMessages(empty.RootElement, out var messages));
        Assert.Empty(messages);
        using var nonArray = JsonDocument.Parse("null");
        Assert.False(FluxerArrayJson.TryChannels(nonArray.RootElement, out _));
    }

    [Fact]
    public void ReadyBotStubsMatchLegacyAndFullGuildFallsBack()
    {
        const string json = """{"user":{"id":"1","username":"bot"},"session_id":"session","guilds":[{"id":"2","unavailable":true}],"private_channels":[],"relationships":[]}""";
        using var doc = JsonDocument.Parse(json);
        Assert.True(FluxerReadyJson.TryDeserialize(doc.RootElement, out var ready));
        var legacy = JsonConvert.DeserializeObject<ReadyEvent>(json, Legacy)!;
        Assert.Equal(legacy.User.Id, ready.User.Id);
        Assert.Equal(legacy.SessionId, ready.SessionId);
        Assert.Equal(legacy.Guilds[0].Id, ready.Guilds[0].Id);
        Assert.Equal(legacy.Guilds[0].Unavailable, ready.Guilds[0].Unavailable);
        using var rich = JsonDocument.Parse("""{"user":{"id":"1"},"guilds":[{"id":"2","roles":[{"id":"3"}]}]}""");
        Assert.False(FluxerReadyJson.TryDeserialize(rich.RootElement, out _));
    }

    private static void AssertGatewayEquivalent(GatewayOpCode opcode, object payload)
    {
        Assert.True(FluxerGatewayJson.TrySerialize(opcode, payload, out var bytes));
        var legacy = JsonConvert.SerializeObject(new SocketFrame { Operation = (int)opcode, Payload = payload }, Legacy);
        Assert.True(JToken.DeepEquals(JToken.Parse(legacy), JToken.Parse(Encoding.UTF8.GetString(bytes))));
    }
}
