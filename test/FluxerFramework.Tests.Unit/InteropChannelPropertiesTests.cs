using System;
using System.Collections.Generic;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;

namespace FluxerFramework.Tests;

public class InteropChannelPropertiesTests
{
    [Fact]
    public void ChannelPropertiesPreserveOptionalStateAndCopyCollections()
    {
        var overwrites = new List<Discord.Overwrite>
        {
            new(12, Discord.PermissionTarget.Role, new Discord.OverwritePermissions(4UL, 8UL))
        };
        var source = new Discord.GuildChannelProperties
        {
            Name = new Discord.Optional<string>(null),
            CategoryId = new Discord.Optional<ulong?>(null),
            PermissionOverwrites = overwrites
        };

        var result = source.ToFluxer();
        Assert.True(result.Name.IsSpecified);
        Assert.Null(result.Name.Value);
        Assert.True(result.CategoryId.IsSpecified);
        Assert.Null(result.CategoryId.Value);
        Assert.False(result.Position.IsSpecified);
        overwrites.Clear();
        var overwrite = Assert.Single(result.PermissionOverwrites.Value);
        Assert.Equal(12UL, overwrite.TargetId);
        Assert.Equal(4UL, overwrite.Permissions.AllowValue);
        Assert.Equal(8UL, overwrite.Permissions.DenyValue);
    }

    [Fact]
    public void DispatchPreservesDerivedTypeAndHiddenBaseProperties()
    {
        var voice = new Discord.VoiceChannelProperties { Bitrate = 64000 };
        ((Discord.TextChannelProperties)voice).Topic = "base topic";
        Discord.GuildChannelProperties asBase = voice;
        var converted = Assert.IsType<FluxerFramework.VoiceChannelProperties>(asBase.ToFluxer());
        Assert.Equal("base topic", ((FluxerFramework.TextChannelProperties)converted).Topic.Value);
        Assert.Equal(64000, converted.Bitrate.Value);

        var forum = new Discord.ForumChannelProperties();
        ((Discord.TextChannelProperties)forum).SlowModeInterval = 7;
        Assert.Equal(7, ((FluxerFramework.TextChannelProperties)forum.ToFluxer()).SlowModeInterval.Value);
        Assert.Throws<NotSupportedException>(() => new CustomChannelProperties().ToFluxer());
    }

    [Fact]
    public void ForumTagsCopyKnownValuesAndRejectUnknownImplementations()
    {
        Discord.IForumTag source = new Discord.ForumTagBuilder
        {
            Name = "tag", Emoji = new Discord.Emoji("👍"), IsModerated = true
        }.Build();
        var forum = new Discord.ForumChannelProperties { Tags = new[] { source } };
        var converted = forum.ToFluxer();
        var tag = Assert.Single(converted.Tags.Value);
        Assert.Equal("tag", tag.Name);
        Assert.Equal("👍", tag.Emoji.Name);
        Assert.True(tag.IsModerated);
        Assert.Throws<NotSupportedException>(() => Substitute.For<Discord.IForumTag>().ToFluxer());
    }

    private sealed class CustomChannelProperties : Discord.GuildChannelProperties { }
}
