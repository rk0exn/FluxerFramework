using FluxerFramework.Rest;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class LinkChannelTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GenericRestFactoryCreatesLinkChannelAndRetainsRefreshedUrl(bool suppliedGuild)
    {
        var model = new API.Channel
        {
            Id = 123,
            GuildId = 456,
            Type = ChannelType.Link,
            Name = "resources",
            LinkUrl = "https://example.com/first"
        };
        var channel = suppliedGuild
            ? RestChannel.Create(null, model, new RestGuild(null, 456))
            : RestChannel.Create(null, model);

        var link = Assert.IsType<RestLinkChannel>(channel);
        Assert.Equal(ChannelType.Link, link.ChannelType);
        Assert.Equal(456UL, link.GuildId);
        Assert.Equal("resources", link.Name);
        Assert.Equal("https://example.com/first", link.Url);

        model.LinkUrl = "https://example.com/second";
        link.Update(model);
        Assert.Equal("https://example.com/second", link.Url);
        model.LinkUrl = (string)null;
        link.Update(model);
        Assert.Null(link.Url);
    }
}
