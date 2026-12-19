using Newtonsoft.Json;
using System;

namespace FluxerFramework.API.Rest;

internal sealed class ChannelPinsPage
{
    [JsonProperty("items")]
    public ChannelPin[] Items { get; set; }

    [JsonProperty("has_more")]
    public bool HasMore { get; set; }
}

internal sealed class ChannelPin
{
    [JsonProperty("message")]
    public Message Message { get; set; }

    [JsonProperty("pinned_at")]
    public DateTimeOffset PinnedAt { get; set; }
}
