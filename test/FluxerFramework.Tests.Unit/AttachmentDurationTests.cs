using FluxerFramework.Net.Converters;
using Newtonsoft.Json;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class AttachmentDurationTests
{
    [Theory]
    [InlineData("\"duration\":7", 7)]
    [InlineData("\"duration_secs\":2.5", 2.5)]
    [InlineData("\"duration_secs\":2.5,\"duration\":7", 7)]
    [InlineData("\"duration\":7,\"duration_secs\":2.5", 7)]
    public void NativeDurationIsPreservedWithLegacyFallback(string durationFields, double expected)
    {
        var model = JsonConvert.DeserializeObject<API.Attachment>(
            "{\"id\":\"12\",\"filename\":\"audio.ogg\",\"size\":40," + durationFields + "}",
            new JsonSerializerSettings { ContractResolver = new DiscordContractResolver() });

        Assert.Equal(expected, Attachment.Create(model, null).Duration);
    }

    [Fact]
    public void OmittedDurationRemainsUnknown()
        => Assert.Null(Attachment.Create(new API.Attachment { Id = 12, Filename = "file.txt" }, null).Duration);
}
