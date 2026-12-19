using FluxerFramework;
using FluxerFramework.WebSocket;

var token = Environment.GetEnvironmentVariable("FLUXER_BOT_TOKEN");
if (string.IsNullOrWhiteSpace(token))
{
    Console.Error.WriteLine("Set FLUXER_BOT_TOKEN before starting the bot.");
    return 1;
}

token = token.Trim();
var origin = Environment.GetEnvironmentVariable("FLUXER_INSTANCE_ORIGIN");
var config = new DiscordSocketConfig();
if (!string.IsNullOrWhiteSpace(origin))
    config.InstanceOrigin = origin.Trim();

using var shutdown = new CancellationTokenSource();
Console.CancelKeyPress += OnCancel;
using var client = new DiscordSocketClient(config);
client.Log += entry =>
{
    // Provider errors can contain request data; scrub the token before logging.
    Console.WriteLine(entry.ToString().Replace(token, "[redacted]", StringComparison.Ordinal));
    return Task.CompletedTask;
};
client.Ready += () =>
{
    Console.WriteLine("Connected. Send !ping to the bot to receive pong.");
    return Task.CompletedTask;
};
client.MessageReceived += async message =>
{
    if (!message.Author.IsBot && message.Content == "!ping")
        await message.Channel.SendMessageAsync("pong");
};

try
{
    await client.LoginAsync(TokenType.Bot, token);
    await client.StartAsync();
    await Task.Delay(Timeout.InfiniteTimeSpan, shutdown.Token);
}
catch (OperationCanceledException) when (shutdown.IsCancellationRequested)
{
    // Ctrl+C is a normal shutdown.
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.ToString().Replace(token, "[redacted]", StringComparison.Ordinal));
    return 1;
}
finally
{
    Console.CancelKeyPress -= OnCancel;
    await client.StopAsync();
}
return 0;

void OnCancel(object? sender, ConsoleCancelEventArgs e)
{
    e.Cancel = true;
    shutdown.Cancel();
}
