namespace FluxerFramework.WebSocket;

/// <summary>Server-reported counts for a stage, including listeners not visible in the member cache.</summary>
/// <param name="ListenerCount">Audience size.</param>
/// <param name="SpeakerCount">Number of speakers.</param>
/// <param name="RequestCount">Audience members with raised hands.</param>
/// <param name="VideoEnabled">Whether speakers may share video.</param>
public readonly record struct SocketStageCounts(int ListenerCount, int SpeakerCount, int RequestCount, bool VideoEnabled);
