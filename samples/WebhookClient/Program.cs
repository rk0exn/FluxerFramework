using FluxerFramework;
using FluxerFramework.Rest;
using FluxerFramework.Webhook;
using System;
using System.Threading.Tasks;

namespace WebHookClient;

// This is a minimal example of using FluxerFramework's Webhook Client.
// Webhooks are send-only components that allow you to make a POST request
// to a channel specific URL to send a message to that channel.
class Program
{
    public static async Task Main()
    {
        // The webhook URL is "{API base}/v1/webhooks/{id}/{token}", where the API base is
        // the one returned by the instance's /.well-known/fluxer document.
        // Anyone with the webhook URL can use your webhook, so never hard code it.
        var webhookUrl = Environment.GetEnvironmentVariable("FLUXER_WEBHOOK_URL")
            ?? throw new InvalidOperationException("Set FLUXER_WEBHOOK_URL to the webhook URL.");

        // For a self-hosted instance, set FLUXER_INSTANCE_ORIGIN (default: https://fluxer.app).
        // The URL must belong to the configured instance.
        var config = new DiscordRestConfig();
        var origin = Environment.GetEnvironmentVariable("FLUXER_INSTANCE_ORIGIN");
        if (!string.IsNullOrWhiteSpace(origin))
            config.InstanceOrigin = origin;

        using var client = new DiscordWebhookClient(webhookUrl, config);

        var embed = new EmbedBuilder
        {
            Title = "Test Embed",
            Description = "Test Description"
        };

        // Webhooks are able to send multiple embeds per message
        // As such, your embeds must be passed as a collection.
        await client.SendMessageAsync(text: "Send a message to this webhook!", embeds: new[] { embed.Build() });
    }
}
