using System.Collections.Immutable;

namespace Fluxer.Interop;

/// <summary>Copies detached presence values; a user's live presence needs an entity context.</summary>
public static class FluxerPresenceConversionExtensions
{
    public static Fluxer.WebSocket.SocketPresence ToFluxer(this Discord.WebSocket.SocketPresence value)
        => value.ToFluxer(static activity => activity.ToFluxer());

    public static Fluxer.WebSocket.SocketPresence ToFluxer(this Discord.WebSocket.SocketPresence value,
        Func<Discord.IActivity, Fluxer.IActivity> mapActivity)
    {
        ConversionGuard.Exact(value);
        ArgumentNullException.ThrowIfNull(mapActivity);
        var target = new Fluxer.WebSocket.SocketPresence();
        FluxerSmallValueAccessors.Status(target) = value.Status.ToFluxer();
        FluxerSmallValueAccessors.Clients(target) = value.ActiveClients?.Select(static client => client.ToFluxer()).ToImmutableList()!;
        FluxerSmallValueAccessors.Activities(target) = value.Activities?.Select(activity => activity is null ? null! :
            mapActivity(activity) ?? throw new FluxerMappingException("The activity mapper returned null.")).ToImmutableList()!;
        return target;
    }

    public static Fluxer.IPresence ToFluxer(this Discord.IPresence value,
        Func<Discord.IPresence, Fluxer.IPresence>? mapCustom = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.GetType() == typeof(Discord.WebSocket.SocketPresence)
            ? ((Discord.WebSocket.SocketPresence)value).ToFluxer()
            : mapCustom is not null ? mapCustom(value) ?? throw new FluxerMappingException("The presence mapper returned null.")
            : throw new NotSupportedException("Live users require an entity context; custom presence implementations require an explicit mapper.");
    }

    public static async Task<Fluxer.IPresence> ToFluxer(this Discord.IPresence value, FluxerEntityConversionContext context)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(context);
        context.Token.ThrowIfCancellationRequested();
        return value is Discord.IUser user
            ? await FluxerEntityResolver.Resolve<Fluxer.IUser>(user, context, FluxerEntityTransport.Automatic).ConfigureAwait(false)
            : value.ToFluxer();
    }
}
