using System.Text.Json;
using FluxerFramework.Net.Converters;
using FluxerFramework.Net.Rest;
using Newtonsoft.Json;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class FluxerUserColorJsonTests
{
    private static readonly JsonSerializerSettings Legacy = new() { ContractResolver = new DiscordContractResolver() };

    [Theory]
    [InlineData("5793266", 5793266U)]
    [InlineData("16711680", 16711680U)]
    [InlineData("\"#5865F2\"", 5793266U)]
    public void NumericAndHexBannerColorsAgreeAcrossJsonPaths(string value, uint expected)
    {
        string json = "{\"id\":\"1\",\"banner_color\":" + value + ",\"avatar_color\":null}";
        using var document = JsonDocument.Parse(json);
        Assert.True(FluxerUserJson.TryDeserialize(document.RootElement, out var generated));
        var legacy = JsonConvert.DeserializeObject<API.User>(json, Legacy)!;
        Assert.Equal(expected, generated.BannerColor.Value!.Value.RawValue);
        Assert.Equal(expected, legacy.BannerColor.Value!.Value.RawValue);
    }

    [Fact]
    public void OutOfRangeBannerColorRetainsTheFallback()
    {
        using var document = JsonDocument.Parse("""{"id":"1","banner_color":16777216}""");
        Assert.False(FluxerUserJson.TryDeserialize(document.RootElement, out _));
    }
}
