using FluxerFramework;
using FluxerFramework.Audio;
using FluxerFramework.WebSocket;

namespace Audio;

internal class Program
{
    public enum AudioMode
    {
        Playback,
        Recording
    }

    private static DiscordSocketClient _client = null!;
    private static AudioMode _audioMode;

    static async Task Main(string[] args)
    {
        _audioMode = SelectMode();

        AudioSetupHandler audioSetup = new AudioSetupHandler();

        if (!await audioSetup.PrepareAsync())
        {
            Console.WriteLine("The setup process was cancelled by the user. The files required to continue are not available, so execution will be terminated.");
            return;
        }

        _client = new DiscordSocketClient(new DiscordSocketConfig
        {
            // Fluxer voice uses LiveKit; Discord gateway intents and libdave are not used.
            GatewayIntents = GatewayIntents.AllUnprivileged
        });

        _client.Ready += OnReadyAsync;

        await _client.LoginAsync(TokenType.Bot, Environment.GetEnvironmentVariable("FLUXER_BOT_TOKEN")
            ?? throw new InvalidOperationException("Set FLUXER_BOT_TOKEN to the bot token."));
        await _client.StartAsync();

        await Task.Delay(Timeout.Infinite);
    }

    private static AudioMode SelectMode()
    {
        Console.WriteLine("Select the audio mode:");
        Console.WriteLine("[1] Play");
        Console.WriteLine("[2] Record");

        ConsoleKey key = Console.ReadKey(true).Key;

        return key switch
        {
            ConsoleKey.D1 or ConsoleKey.NumPad1 => AudioMode.Playback,
            ConsoleKey.D2 or ConsoleKey.NumPad2 => AudioMode.Recording,
            _ => AudioMode.Playback
        };
    }

    private static async Task OnReadyAsync()
    {
        if (!ulong.TryParse(Environment.GetEnvironmentVariable("FLUXER_GUILD_ID"), out ulong guildId))
            throw new InvalidOperationException("Set FLUXER_GUILD_ID to the guild ID.");

        if (!ulong.TryParse(Environment.GetEnvironmentVariable("FLUXER_VOICE_CHANNEL_ID"), out ulong channelId))
            throw new InvalidOperationException("Set FLUXER_VOICE_CHANNEL_ID to the voice channel ID.");

        SocketGuild guild = _client.GetGuild(guildId);
        SocketVoiceChannel voiceChannel = guild.GetVoiceChannel(channelId);
        IAudioClient audioClient = await voiceChannel.ConnectAsync(selfDeaf: false, selfMute: false, external: false);

        audioClient.Connected += () =>
        {
            Console.WriteLine("[Audio] Connected");
            return Task.CompletedTask;
        };

        audioClient.Disconnected += (ex) =>
        {
            Console.WriteLine($"[Audio] Disconnected: {ex.Message}");
            return Task.CompletedTask;
        };

        audioClient.StreamCreated += (userId, stream) =>
        {
            Console.WriteLine($"[Audio] Stream Created for User {userId}");
            return Task.CompletedTask;
        };

        audioClient.StreamDestroyed += (userId) =>
        {
            Console.WriteLine($"[Audio] Stream Destroyed for User {userId}");
            return Task.CompletedTask;
        };

        audioClient.SpeakingUpdated += (userId, speaking) =>
        {
            Console.WriteLine($"[Audio] Speaking Updated: User {userId} = {speaking}");
            return Task.CompletedTask;
        };

        await StartAsync(voiceChannel, audioClient);
    }

    private static async Task StartAsync(SocketVoiceChannel voiceChannel, IAudioClient audioClient)
    {
        switch (_audioMode)
        {
            case AudioMode.Playback:
                Player player = new Player();
                await player.PlayAsync(audioClient);
                break;

            case AudioMode.Recording:
                Recorder recorder = new Recorder();
                await recorder.RecordAsync(voiceChannel, audioClient);
                break;
        }
    }
}
