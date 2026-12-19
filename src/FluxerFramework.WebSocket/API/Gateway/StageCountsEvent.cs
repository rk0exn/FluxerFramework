using FluxerFramework.WebSocket;
using Newtonsoft.Json;

namespace FluxerFramework.API.Gateway;

internal sealed class StageCountsEvent
{
    [JsonProperty("guild_id")] public ulong GuildId { get; set; }
    [JsonProperty("channel_id")] public ulong ChannelId { get; set; }
    [JsonProperty("listener_count")] public int ListenerCount { get; set; }
    [JsonProperty("speaker_count")] public int SpeakerCount { get; set; }
    [JsonProperty("request_count")] public int RequestCount { get; set; }
    [JsonProperty("video_enabled")] public bool VideoEnabled { get; set; }

    internal SocketStageCounts ToEntity() => new(ListenerCount, SpeakerCount, RequestCount, VideoEnabled);
}
