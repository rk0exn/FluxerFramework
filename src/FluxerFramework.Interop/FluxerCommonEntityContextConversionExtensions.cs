namespace FluxerFramework.Interop;

/// <summary>Resolves common entity interfaces through the complete explicit destination context.</summary>
public static class FluxerCommonEntityContextConversionExtensions
{
    public static Task<FluxerFramework.IGuild> ToFluxer(this Discord.IGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IGuild>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IGuildUser> ToFluxer(this Discord.IGuildUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IGuildUser>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IRole> ToFluxer(this Discord.IRole value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IRole>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IUser> ToFluxer(this Discord.IUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IUser>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IChannel> ToFluxer(this Discord.IChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IChannel>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IMessage> ToFluxer(this Discord.IMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IMessage>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IMessageChannel> ToFluxer(this Discord.IMessageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IMessageChannel>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IGuildChannel> ToFluxer(this Discord.IGuildChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IGuildChannel>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.IUserMessage> ToFluxer(this Discord.IUserMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.IUserMessage>(value, context, FluxerEntityTransport.Automatic);

    public static Task<FluxerFramework.ISystemMessage> ToFluxer(this Discord.ISystemMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<FluxerFramework.ISystemMessage>(value, context, FluxerEntityTransport.Automatic);

}
