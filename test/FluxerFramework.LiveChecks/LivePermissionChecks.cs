using FluxerFramework;
using FluxerFramework.Rest;
using FluxerFramework.WebSocket;

internal static class LivePermissionChecks
{
    internal static async Task RunAsync(DiscordSocketClient bot, ITextChannel channel, IRole role, TimeSpan timeout)
    {
        if (channel is not RestGuildChannel || channel.GuildId != role.Guild.Id)
            throw new InvalidOperationException("Permission checks require a REST channel and its temporary guild role.");

        var original = channel.GetPermissionOverwrite(role);
        var needsRemoval = false;
        try
        {
            var denied = new OverwritePermissions(sendMessages: PermValue.Deny);
            needsRemoval = true;
            await channel.AddPermissionOverwriteAsync(role, denied).WaitAsync(timeout);
            await AssertStateAsync(bot, channel, role, denied, timeout);

            var allowed = new OverwritePermissions(sendMessages: PermValue.Allow);
            await channel.AddPermissionOverwriteAsync(role, allowed).WaitAsync(timeout);
            await AssertStateAsync(bot, channel, role, allowed, timeout);

            await channel.RemovePermissionOverwriteAsync(role).WaitAsync(timeout);
            needsRemoval = false;
            await AssertStateAsync(bot, channel, role, null, timeout);
            Console.WriteLine("  role permission overwrite deny, replace, remove and local/REST state passed");
        }
        finally
        {
            if (original.HasValue)
                await channel.AddPermissionOverwriteAsync(role, original.Value).WaitAsync(timeout);
            else if (needsRemoval)
                await channel.RemovePermissionOverwriteAsync(role).WaitAsync(timeout);
        }
    }

    private static async Task AssertStateAsync(DiscordSocketClient bot, ITextChannel local, IRole role,
        OverwritePermissions? expected, TimeSpan timeout)
    {
        var fresh = await bot.Rest.GetChannelAsync(local.Id).WaitAsync(timeout) as IGuildChannel
            ?? throw new InvalidOperationException("Permission overwrite check could not fetch its channel.");
        foreach (var channel in new IGuildChannel[] { local, fresh })
        {
            var actual = channel.GetPermissionOverwrite(role);
            var matches = channel.PermissionOverwrites
                .Where(overwrite => overwrite.TargetId == role.Id && overwrite.TargetType == PermissionTarget.Role).ToArray();
            if (actual.HasValue != expected.HasValue || matches.Length != (expected.HasValue ? 1 : 0) ||
                (expected.HasValue && (actual!.Value.AllowValue != expected.Value.AllowValue ||
                    actual.Value.DenyValue != expected.Value.DenyValue ||
                    matches[0].Permissions.AllowValue != expected.Value.AllowValue ||
                    matches[0].Permissions.DenyValue != expected.Value.DenyValue)))
                throw new InvalidOperationException("Role permission overwrite differs between the requested, local and fetched state.");
        }
    }
}
