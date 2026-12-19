namespace Fluxer.Interop;

/// <summary>Resolves common entity interfaces through the complete explicit destination context.</summary>
public static class FluxerCommonEntityContextConversionExtensions
{
    public static Task<Fluxer.IGuild> ToFluxer(this Discord.IGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IGuild>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.IGuildUser> ToFluxer(this Discord.IGuildUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IGuildUser>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.IRole> ToFluxer(this Discord.IRole value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IRole>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.IUser> ToFluxer(this Discord.IUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IUser>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.IChannel> ToFluxer(this Discord.IChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IChannel>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.IMessage> ToFluxer(this Discord.IMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IMessage>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.IMessageChannel> ToFluxer(this Discord.IMessageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IMessageChannel>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.IGuildChannel> ToFluxer(this Discord.IGuildChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IGuildChannel>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.IUserMessage> ToFluxer(this Discord.IUserMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.IUserMessage>(value, context, FluxerEntityTransport.Automatic);

    public static Task<Fluxer.ISystemMessage> ToFluxer(this Discord.ISystemMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<Fluxer.ISystemMessage>(value, context, FluxerEntityTransport.Automatic);

}
