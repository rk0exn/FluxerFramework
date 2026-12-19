using FluxerFramework;
using FluxerFramework.WebSocket;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BasicBot;

// This is a minimal, bare-bones example of using FluxerFramework.
//
// For prefix commands, use FluxerFramework.Commands. Check the repository README for Fluxer feature support.
//
// You can find samples of using the command framework:
// - Here, under the TextCommandFramework sample
// The InteractionFramework sample is inherited compatibility code; see the README
// for the instance's current interactions support.
class Program
{
    // Non-static readonly fields can only be assigned in a constructor.
    // If you want to assign it elsewhere, consider removing the readonly keyword.
    private static DiscordSocketClient _client;

    // FluxerFramework heavily utilizes TAP for async, so we create
    // an asynchronous context from the beginning.
    public static async Task Main(string[] args)
    {
        // Config used by DiscordSocketClient
        // Define intents for the client
        // Note that GatewayIntents.MessageContent is a privileged intent, and requires extra setup in the developer portal.
        var config = new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent
        };

        // It is recommended to Dispose of a client when you are finished
        // using it, at the end of your app's lifetime.
        _client = new DiscordSocketClient(config);

        // Subscribing to client events, so that we may receive them whenever they're invoked.
        _client.Log += LogAsync;
        _client.Ready += ReadyAsync;
        _client.MessageReceived += MessageReceivedAsync;
        _client.InteractionCreated += InteractionCreatedAsync;


        // Tokens should be considered secret data, and never hard-coded.
        await _client.LoginAsync(TokenType.Bot, Environment.GetEnvironmentVariable("FLUXER_BOT_TOKEN")
            ?? throw new InvalidOperationException("Set FLUXER_BOT_TOKEN to the bot token."));
        // Different approaches to making your token a secret is by putting them in local .json, .yaml, .xml or .txt files, then reading them on startup.

        await _client.StartAsync();

        // Block the program until it is closed.
        await Task.Delay(Timeout.Infinite);
    }

    private static Task LogAsync(LogMessage log)
    {
        Console.WriteLine(log.ToString());
        return Task.CompletedTask;
    }

    // The Ready event indicates that the client has opened a
    // connection and it is now safe to access the cache.
    private static Task ReadyAsync()
    {
        Console.WriteLine($"{_client.CurrentUser} is connected!");

        return Task.CompletedTask;
    }

    // This is not the recommended way to write a bot - consider
    // reading over the Commands Framework sample.
    private static async Task MessageReceivedAsync(SocketMessage message)
    {
        // The bot should never respond to itself.
        if (message.Author.Id == _client.CurrentUser.Id)
            return;


        if (message.Content == "!ping")
        {
            // Create a new ComponentBuilder, in which dropdowns & buttons can be created.
            var cb = new ComponentBuilder()
                .WithButton("Click me!", "unique-id", ButtonStyle.Primary);

            // Send a message with content 'pong', including a button.
            // This button needs to be build by calling .Build() before being passed into the call.
            await message.Channel.SendMessageAsync("pong!", components: cb.Build());
        }
    }

    // For better functionality & a more developer-friendly approach to handling any kind of interaction, refer to:
    // https://discordnet.dev/guides/int_framework/intro.html
    private static async Task InteractionCreatedAsync(SocketInteraction interaction)
    {
        // safety-casting is the best way to prevent something being cast from being null.
        // If this check does not pass, it could not be cast to said type.
        if (interaction is SocketMessageComponent component)
        {
            // Check for the ID created in the button mentioned above.
            if (component.Data.CustomId == "unique-id")
                await interaction.RespondAsync("Thank you for clicking my button!");

            else
                Console.WriteLine("An ID has been received that has no handler!");
        }
    }
}
