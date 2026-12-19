using FluxerFramework;
using FluxerFramework.Net;
using FluxerFramework.Rest;
using FluxerFramework.WebSocket;

internal static class LiveStageChecks
{
    internal static async Task RunAsync(RestGuild guild, DiscordSocketClient observer, TimeSpan timeout,
        DiscordSocketClient? sender = null)
    {
        RestStageChannel? stage = null;
        var start = new TaskCompletionSource<ulong?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var update = new TaskCompletionSource<(string, string, bool)>(TaskCreationOptions.RunContinuationsAsynchronously);
        var stop = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        Task OnStart(SocketStageChannel channel)
        {
            if (channel.Id == stage?.Id && channel.IsLive)
                start.TrySetResult(channel.InstanceId);
            return Task.CompletedTask;
        }
        Task OnUpdate(SocketStageChannel before, SocketStageChannel after)
        {
            if (after.Id == stage?.Id)
                update.TrySetResult((before.StageTopic, after.StageTopic, after.IsLive));
            return Task.CompletedTask;
        }
        Task OnStop(SocketStageChannel channel)
        {
            if (channel.Id == stage?.Id)
                stop.TrySetResult(!channel.IsLive && channel.StageTopic == null && channel.InstanceId == null);
            return Task.CompletedTask;
        }

        observer.StageStarted += OnStart;
        observer.StageUpdated += OnUpdate;
        observer.StageEnded += OnStop;
        try
        {
            try
            {
                stage = await guild.CreateStageChannelAsync("fluxerframework-live-stage").WaitAsync(timeout);
                Console.WriteLine($"  created stage check channel {stage.Id} (type {stage.ChannelType})");
                if (stage.ChannelType != ChannelType.Stage)
                    throw new InvalidOperationException("The service did not create a stage channel.");
                using var deadline = new CancellationTokenSource(timeout);
                while (observer.GetGuild(guild.Id)?.GetStageChannel(stage.Id) == null)
                    await Task.Delay(50, deadline.Token);
                await stage.StartStageAsync("FluxerFramework stage start").WaitAsync(timeout);
            }
            catch (HttpException error) when (error.FluxerCode == "STAGE_CHANNELS_UNAVAILABLE")
            {
                Console.WriteLine("  STAGE_CHANNELS_UNAVAILABLE, stage lifecycle unverified");
                return;
            }
            var id = await start.Task.WaitAsync(timeout);
            if (id is null or 0 || id != stage.InstanceId || !stage.IsLive)
                throw new InvalidOperationException("Stage server and Gateway start did not match.");
            var remote = await observer.Rest.GetGuildAsync(guild.Id).WaitAsync(timeout);
            var other = await remote.GetStageChannelAsync(stage.Id).WaitAsync(timeout);
            if (other?.StageTopic != "FluxerFramework stage start" || other.InstanceId != id || !other.IsLive)
                throw new InvalidOperationException("The stage was not retrieved through GET.");
            await stage.ModifyInstanceAsync(p => p.Topic = "FluxerFramework stage edit").WaitAsync(timeout);
            var change = await update.Task.WaitAsync(timeout);
            await other.UpdateAsync().WaitAsync(timeout);
            if (change != ("FluxerFramework stage start", "FluxerFramework stage edit", true) ||
                other.StageTopic != change.Item2 || other.InstanceId != id || !other.IsLive)
                throw new InvalidOperationException("Stage cache or topic did not match the edited stage.");
            // Use only the new, disposable channel and a test bot as the target.
            var overwrite = new OverwritePermissions(requestToSpeak: PermValue.Allow, moderateStage: PermValue.Deny);
            await stage.AddPermissionOverwriteAsync(observer.CurrentUser, overwrite).WaitAsync(timeout);
            await other.UpdateAsync().WaitAsync(timeout);
            if (other.GetPermissionOverwrite(observer.CurrentUser) is not
                { RequestToSpeak: PermValue.Allow, ModerateStage: PermValue.Deny })
                throw new InvalidOperationException("Stage permission bits did not round-trip.");
            await stage.RemovePermissionOverwriteAsync(observer.CurrentUser).WaitAsync(timeout);
            await other.UpdateAsync().WaitAsync(timeout);
            if (other.GetPermissionOverwrite(observer.CurrentUser) != null)
                throw new InvalidOperationException("The stage permission overwrite was not removed.");
            Console.WriteLine("  stage request and moderation permission overwrite passed");
            if (sender != null)
                await LiveStageAudio.RunAsync(sender, observer, guild.Id, stage.Id, timeout);
            await stage.StopStageAsync().WaitAsync(timeout);
            await other.RefreshInstanceAsync().WaitAsync(timeout);
            if (!await stop.Task.WaitAsync(timeout) || other.IsLive || other.InstanceId != null || other.StageTopic != null)
                throw new InvalidOperationException("Stage instance remained active after deletion.");
            Console.WriteLine("  stage start, GET, topic edit, end, inactive refresh and Gateway events passed");
        }
        finally
        {
            observer.StageStarted -= OnStart;
            observer.StageUpdated -= OnUpdate;
            observer.StageEnded -= OnStop;
            if (stage != null)
            {
                try { if (stage.IsLive) await stage.StopStageAsync().WaitAsync(timeout); }
                finally { await stage.DeleteAsync().WaitAsync(timeout); }
            }
        }
    }
}
