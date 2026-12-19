using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;

namespace FluxerFramework.Tests;

public class InteropAttachmentAndChoiceTests
{
    [Fact]
    public void AttachmentKeepsEveryMetadataFieldAndAnIndependentlyEditedWaveform()
    {
        var created = DateTimeOffset.Parse("2026-11-07T00:01:02+09:00");
        var source = NewAttachment(19, "file.bin", "https://source.test/file", "", int.MaxValue, 0, null,
            true, "", null, double.NaN, "AQID", (Discord.AttachmentFlags)(1 << 20), "title",
            Array.Empty<Discord.Rest.RestUser>(), created);
        source.WaveformBytes[1] = 99;
        var target = Assert.IsType<FluxerFramework.Attachment>(((Discord.IAttachment)source).ToFluxer());
        Assert.Equal(source.Id, target.Id);
        Assert.Equal(source.CreatedAt, target.CreatedAt);
        Assert.Equal("file.bin", target.Filename);
        Assert.Equal("https://source.test/file", target.Url);
        Assert.Equal("", target.ProxyUrl);
        Assert.Equal(int.MaxValue, target.Size);
        Assert.Equal(0, target.Height);
        Assert.Null(target.Width);
        Assert.True(target.Ephemeral);
        Assert.Equal("", target.Description);
        Assert.Null(target.ContentType);
        Assert.True(double.IsNaN(target.Duration.Value));
        Assert.Equal("AQID", target.Waveform);
        Assert.Equal(new byte[] { 1, 99, 3 }, target.WaveformBytes);
        Assert.Equal((FluxerFramework.AttachmentFlags)(1 << 20), target.Flags);
        Assert.Equal("title", target.Title);
        Assert.Equal(created, target.ClipCreatedAt);
        Assert.Empty(target.ClipParticipants);
        Assert.NotSame(source.WaveformBytes, target.WaveformBytes);
        source.WaveformBytes[0] = 42;
        target.WaveformBytes[2] = 43;
        Assert.Equal(1, target.WaveformBytes[0]);
        Assert.Equal(3, source.WaveformBytes[2]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void AttachmentPreservesAbsentOrEmptyWaveformAndNullParticipants(string waveform)
    {
        var source = NewAttachment(1, null, "", null, -1, null, -2, null, null, "", null, waveform,
            Discord.AttachmentFlags.None, null, null, null);
        var target = source.ToFluxer();
        Assert.Null(target.Filename);
        Assert.Equal("", target.Url);
        Assert.Null(target.ProxyUrl);
        Assert.Equal(-1, target.Size);
        Assert.Null(target.Height);
        Assert.Equal(-2, target.Width);
        Assert.False(target.Ephemeral);
        Assert.Null(target.Description);
        Assert.Equal("", target.ContentType);
        Assert.Null(target.Duration);
        Assert.Equal(waveform, target.Waveform);
        if (waveform is null) Assert.Null(target.WaveformBytes);
        else Assert.Empty(target.WaveformBytes);
        Assert.Null(target.Title);
        Assert.Null(target.ClipCreatedAt);
        Assert.Null(target.ClipParticipants);
    }

    [Fact]
    public void ClipParticipantsRequireExplicitMappingsAndKeepCollectionAndNullState()
    {
        var user = NewSourceUser(null, 7);
        var mappedUser = new FluxerFramework.Rest.RestUser(null, 70);
        var participants = new List<Discord.Rest.RestUser> { user, null };
        var source = NewAttachment(1, "clip", null, null, 0, null, null, false, null, null, null, null,
            Discord.AttachmentFlags.None, null, participants, null);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => null));
        var calls = 0;
        var target = source.ToFluxer(value => { calls++; Assert.Same(user, value); return mappedUser; });
        participants.Clear();
        Assert.Equal(1, calls);
        Assert.Equal(2, target.ClipParticipants.Count);
        Assert.Same(mappedUser, target.ClipParticipants.First());
        Assert.Null(target.ClipParticipants.Last());
        Assert.Same(mappedUser, ((FluxerFramework.IAttachment)target).ClipParticipants.First());
    }

    [Fact]
    public void CustomAttachmentImplementationsAreRejectedOrExplicitlyMapped()
    {
        var source = Substitute.For<Discord.IAttachment>();
        var target = Substitute.For<FluxerFramework.IAttachment>();
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Same(target, source.ToFluxer(mapCustom: original => { Assert.Same(source, original); return target; }));
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(mapCustom: _ => null));
        Assert.Throws<ArgumentNullException>(() => ((Discord.Attachment)null).ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((Discord.IAttachment)null).ToFluxer(mapCustom: _ => throw new Exception()));
    }

    [Fact]
    public void ChoiceKeepsNullEmptyAndImmutableValues()
    {
        var unspecified = new Discord.Interactions.ParameterChoice(null, null).ToFluxer(_ => throw new Exception());
        Assert.Null(unspecified.Name);
        Assert.Null(unspecified.Value);
        var integer = new Discord.Interactions.ParameterChoice("", ulong.MaxValue).ToFluxer();
        Assert.Equal("", integer.Name);
        Assert.Equal(ulong.MaxValue, Assert.IsType<ulong>(integer.Value));
        var signedZero = new Discord.Interactions.ParameterChoice("value", -0.0d).ToFluxer();
        Assert.Equal(BitConverter.DoubleToInt64Bits(-0.0), BitConverter.DoubleToInt64Bits((double)signedZero.Value));
    }

    [Fact]
    public void ChoiceMutableValuesRequireMappingAndUnknownSubtypesAreNotTruncated()
    {
        var values = new[] { "original" };
        var source = new Discord.Interactions.ParameterChoice("name", values);
        Assert.Throws<NotSupportedException>(() => source.ToFluxer());
        Assert.Throws<FluxerMappingException>(() => source.ToFluxer(_ => null));
        var target = source.ToFluxer(value => ((string[])value).ToArray());
        values[0] = "changed";
        Assert.Equal("original", Assert.IsType<string[]>(target.Value)[0]);
        Assert.Throws<NotSupportedException>(() => new DerivedChoice().ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((Discord.Interactions.ParameterChoice)null).ToFluxer());
    }

    private sealed class DerivedChoice() : Discord.Interactions.ParameterChoice("extra", 1);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern Discord.Attachment NewAttachment(ulong id, string filename, string url, string proxyUrl,
        int size, int? height, int? width, bool? ephemeral, string description, string contentType, double? duration,
        string waveform, Discord.AttachmentFlags flags, string title,
        IReadOnlyCollection<Discord.Rest.RestUser> participants, DateTimeOffset? createdAt);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern Discord.Rest.RestUser NewSourceUser(Discord.Rest.BaseDiscordClient client, ulong id);
}
