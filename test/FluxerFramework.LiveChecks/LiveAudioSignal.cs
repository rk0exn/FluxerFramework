using System.Buffers.Binary;
using System.Runtime.InteropServices;
using FluxerFramework.Audio;

/// <summary>Generates a known tone and verifies the decoded stereo PCM at the peer.</summary>
internal static class LiveAudioSignal
{
    private const int Rate = 48000;
    private const int Samples = Rate / 50;
    private const int Channels = 2;
    private const int ToneHz = 440;

    internal static string Format => Environment.GetEnvironmentVariable("FLUXER_LIVE_AUDIO_FORMAT") switch
    {
        null or "" or "pcm" => "pcm",
        "opus" => "opus",
        "direct-opus" => "direct-opus",
        "direct-pcm" => "direct-pcm",
        _ => throw new ArgumentException("Unknown FLUXER_LIVE_AUDIO_FORMAT.")
    };

    internal static AudioOutStream Create(IAudioClient client) => Format switch
    {
        "opus" => client.CreateOpusStream(),
        "direct-opus" => client.CreateDirectOpusStream(),
        "direct-pcm" => client.CreateDirectPCMStream(AudioApplication.Music),
        _ => client.CreatePCMStream(AudioApplication.Music)
    };

    internal static async Task WriteAsync(AudioOutStream output, CancellationToken token, int frequency = ToneHz)
    {
        var pcm = new byte[Samples * Channels * sizeof(short)];
        var packet = new byte[4000];
        bool opus = Format is "opus" or "direct-opus";
        bool direct = Format is "direct-opus" or "direct-pcm";
        nint encoder = 0;
        try
        {
            if (opus)
            {
                encoder = CreateEncoder(Rate, Channels, 2049, out int error);
                if (encoder == 0 || error != 0)
                    throw new InvalidOperationException($"Cannot create the test Opus encoder ({error}).");
            }
            for (var frame = 0; frame < 75; frame++)
            {
                for (int sample = 0; sample < Samples; sample++)
                {
                    var value = (short)(Math.Sin((frame * Samples + sample) * 2 * Math.PI * frequency / Rate) * 2400);
                    BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(sample * 4), value);
                    BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(sample * 4 + 2), value);
                }
                if (opus)
                {
                    int size = Encode(encoder, pcm, Samples, packet, packet.Length);
                    if (size <= 0) throw new InvalidOperationException($"Cannot encode test Opus packet ({size}).");
                    output.WriteHeader((ushort)frame, (uint)(frame * Samples), false);
                    await output.WriteAsync(packet, 0, size, token);
                }
                else
                    await output.WriteAsync(pcm, token);

                // Direct streams do not queue audio. Let the peer play out each 20 ms frame.
                if (direct) await Task.Delay(20, token);
            }
            await output.FlushAsync(token);
        }
        finally
        {
            if (encoder != 0) DestroyEncoder(encoder);
        }
    }

    internal static async Task ReadAsync(AudioInStream stream, TaskCompletionSource result, CancellationToken token)
    {
        try
        {
            int matching = 0;
            while (true)
            {
                var frame = await stream.ReadFrameAsync(token);
                if (frame.Missed || !ContainsTone(frame.Payload)) continue;
                if (++matching < 5) continue;
                result.TrySetResult();
                return;
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception exception) { result.TrySetException(exception); }
    }

    // Correlate with the reference tone at both phases so silence and unrelated audio cannot pass.
    internal static bool ContainsTone(byte[] pcm, int frequency = ToneHz)
    {
        int count = pcm.Length / (Channels * sizeof(short));
        if (count < Rate / 100) return false;
        double sin = 0, cos = 0, energy = 0;
        for (int i = 0; i < count; i++)
        {
            var value = BinaryPrimitives.ReadInt16LittleEndian(pcm.AsSpan(i * 4));
            var phase = i * 2 * Math.PI * frequency / Rate;
            sin += value * Math.Sin(phase);
            cos += value * Math.Cos(phase);
            energy += (double)value * value;
        }
        return energy > count * 100 && 2 * (sin * sin + cos * cos) > 0.5 * count * energy;
    }

    [DllImport("opus", EntryPoint = "opus_encoder_create", CallingConvention = CallingConvention.Cdecl)]
    private static extern nint CreateEncoder(int rate, int channels, int application, out int error);

    [DllImport("opus", EntryPoint = "opus_encode", CallingConvention = CallingConvention.Cdecl)]
    private static extern int Encode(nint encoder, byte[] pcm, int samples, [Out] byte[] packet, int capacity);

    [DllImport("opus", EntryPoint = "opus_encoder_destroy", CallingConvention = CallingConvention.Cdecl)]
    private static extern void DestroyEncoder(nint encoder);
}
