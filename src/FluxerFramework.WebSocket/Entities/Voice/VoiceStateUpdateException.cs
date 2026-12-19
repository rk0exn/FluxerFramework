using System;

namespace FluxerFramework.WebSocket;

/// <summary>A voice state update was refused by the Fluxer Gateway without closing the session.</summary>
public sealed class VoiceStateUpdateException : InvalidOperationException
{
    /// <summary>The Fluxer refusal code, such as VOICE_CHANNEL_FULL.</summary>
    public string Code { get; }

    /// <summary>The reason supplied by the Gateway.</summary>
    public string Reason { get; }

    internal VoiceStateUpdateException(string code, string reason)
        : base($"Fluxer refused a voice state update ({code}): {reason}")
    {
        Code = code;
        Reason = reason;
    }
}
