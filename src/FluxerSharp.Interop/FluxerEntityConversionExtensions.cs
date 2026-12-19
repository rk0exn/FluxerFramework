namespace Fluxer.Interop;

/// <summary>Resolves standard entity classes and interfaces through explicit destination identities and clients.</summary>
public static class FluxerEntityConversionExtensions
{
    public static Task<global::Fluxer.Rest.RestIntegrationApplication> ToFluxer(this global::Discord.Rest.RestIntegrationApplication value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestIntegrationApplication>(value, context, FluxerEntityTransport.Rest);

    public static Task<global::Fluxer.IIntegrationApplication> ToFluxer(this global::Discord.IIntegrationApplication value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IIntegrationApplication>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IApplication> ToFluxer(this global::Discord.IApplication value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IApplication>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IApplicationCommand> ToFluxer(this global::Discord.IApplicationCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IApplicationCommand>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IApplicationCommandInteraction> ToFluxer(this global::Discord.IApplicationCommandInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IApplicationCommandInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IAudioChannel> ToFluxer(this global::Discord.IAudioChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IAudioChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IAutoModRule> ToFluxer(this global::Discord.IAutoModRule value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IAutoModRule>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IAutocompleteInteraction> ToFluxer(this global::Discord.IAutocompleteInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IAutocompleteInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IBan> ToFluxer(this global::Discord.IBan value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IBan>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IComponentInteraction> ToFluxer(this global::Discord.IComponentInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IComponentInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IConnection> ToFluxer(this global::Discord.IConnection value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IConnection>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IDiscordInteraction> ToFluxer(this global::Discord.IDiscordInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IDiscordInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IEntitlement> ToFluxer(this global::Discord.IEntitlement value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IEntitlement>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IGroupUser> ToFluxer(this global::Discord.IGroupUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IGroupUser>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IGuildOnboarding> ToFluxer(this global::Discord.IGuildOnboarding value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IGuildOnboarding>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IGuildOnboardingPrompt> ToFluxer(this global::Discord.IGuildOnboardingPrompt value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IGuildOnboardingPrompt>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IGuildOnboardingPromptOption> ToFluxer(this global::Discord.IGuildOnboardingPromptOption value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IGuildOnboardingPromptOption>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IGuildScheduledEvent> ToFluxer(this global::Discord.IGuildScheduledEvent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IGuildScheduledEvent>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IIntegration> ToFluxer(this global::Discord.IIntegration value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IIntegration>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IIntegrationChannel> ToFluxer(this global::Discord.IIntegrationChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IIntegrationChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IInvite> ToFluxer(this global::Discord.IInvite value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IInvite>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IInviteMetadata> ToFluxer(this global::Discord.IInviteMetadata value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IInviteMetadata>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IMessageCommandInteraction> ToFluxer(this global::Discord.IMessageCommandInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IMessageCommandInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IModalInteraction> ToFluxer(this global::Discord.IModalInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IModalInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.INestedChannel> ToFluxer(this global::Discord.INestedChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.INestedChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IPrivateChannel> ToFluxer(this global::Discord.IPrivateChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IPrivateChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.ISelfUser> ToFluxer(this global::Discord.ISelfUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.ISelfUser>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.ISlashCommandInteraction> ToFluxer(this global::Discord.ISlashCommandInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.ISlashCommandInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.ISticker> ToFluxer(this global::Discord.ISticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.ISticker>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IStickerItem> ToFluxer(this global::Discord.IStickerItem value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IStickerItem>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.ISubscription> ToFluxer(this global::Discord.ISubscription value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.ISubscription>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.ITeam> ToFluxer(this global::Discord.ITeam value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.ITeam>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.ITeamMember> ToFluxer(this global::Discord.ITeamMember value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.ITeamMember>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IThreadUser> ToFluxer(this global::Discord.IThreadUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IThreadUser>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IUserCommandInteraction> ToFluxer(this global::Discord.IUserCommandInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IUserCommandInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IUserGuild> ToFluxer(this global::Discord.IUserGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IUserGuild>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IVoiceRegion> ToFluxer(this global::Discord.IVoiceRegion value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IVoiceRegion>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IWebhook> ToFluxer(this global::Discord.IWebhook value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IWebhook>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.IWebhookUser> ToFluxer(this global::Discord.IWebhookUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.IWebhookUser>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::Fluxer.Rest.CustomSticker> ToFluxer(this global::Discord.Rest.CustomSticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.CustomSticker>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.IRestAudioChannel> ToFluxer(this global::Discord.Rest.IRestAudioChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.IRestAudioChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: false);

    public static Task<global::Fluxer.Rest.IRestMessageChannel> ToFluxer(this global::Discord.Rest.IRestMessageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.IRestMessageChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: false);

    public static Task<global::Fluxer.Rest.IRestPrivateChannel> ToFluxer(this global::Discord.Rest.IRestPrivateChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.IRestPrivateChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: false);

    public static Task<global::Fluxer.Rest.RestApplication> ToFluxer(this global::Discord.Rest.RestApplication value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestApplication>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestApplicationCommand> ToFluxer(this global::Discord.Rest.RestApplicationCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestApplicationCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestAutoModRule> ToFluxer(this global::Discord.Rest.RestAutoModRule value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestAutoModRule>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestAutocompleteInteraction> ToFluxer(this global::Discord.Rest.RestAutocompleteInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestAutocompleteInteraction>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestBan> ToFluxer(this global::Discord.Rest.RestBan value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestBan>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestCategoryChannel> ToFluxer(this global::Discord.Rest.RestCategoryChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestCategoryChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestChannel> ToFluxer(this global::Discord.Rest.RestChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestCommandBase> ToFluxer(this global::Discord.Rest.RestCommandBase value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestCommandBase>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestConnection> ToFluxer(this global::Discord.Rest.RestConnection value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestConnection>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestDMChannel> ToFluxer(this global::Discord.Rest.RestDMChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestDMChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestEntitlement> ToFluxer(this global::Discord.Rest.RestEntitlement value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestEntitlement>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestFollowupMessage> ToFluxer(this global::Discord.Rest.RestFollowupMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestFollowupMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestForumChannel> ToFluxer(this global::Discord.Rest.RestForumChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestForumChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGlobalCommand> ToFluxer(this global::Discord.Rest.RestGlobalCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGlobalCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGroupChannel> ToFluxer(this global::Discord.Rest.RestGroupChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGroupChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGroupUser> ToFluxer(this global::Discord.Rest.RestGroupUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGroupUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGuild> ToFluxer(this global::Discord.Rest.RestGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGuild>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGuildChannel> ToFluxer(this global::Discord.Rest.RestGuildChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGuildChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGuildCommand> ToFluxer(this global::Discord.Rest.RestGuildCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGuildCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGuildEvent> ToFluxer(this global::Discord.Rest.RestGuildEvent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGuildEvent>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGuildOnboarding> ToFluxer(this global::Discord.Rest.RestGuildOnboarding value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGuildOnboarding>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGuildOnboardingPrompt> ToFluxer(this global::Discord.Rest.RestGuildOnboardingPrompt value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGuildOnboardingPrompt>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGuildOnboardingPromptOption> ToFluxer(this global::Discord.Rest.RestGuildOnboardingPromptOption value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGuildOnboardingPromptOption>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestGuildUser> ToFluxer(this global::Discord.Rest.RestGuildUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestGuildUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestIntegration> ToFluxer(this global::Discord.Rest.RestIntegration value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestIntegration>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestInteraction> ToFluxer(this global::Discord.Rest.RestInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestInteraction>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestInteractionMessage> ToFluxer(this global::Discord.Rest.RestInteractionMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestInteractionMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestInvite> ToFluxer(this global::Discord.Rest.RestInvite value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestInvite>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestInviteMetadata> ToFluxer(this global::Discord.Rest.RestInviteMetadata value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestInviteMetadata>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestMediaChannel> ToFluxer(this global::Discord.Rest.RestMediaChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestMediaChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestMessage> ToFluxer(this global::Discord.Rest.RestMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestMessageCommand> ToFluxer(this global::Discord.Rest.RestMessageCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestMessageCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestMessageComponent> ToFluxer(this global::Discord.Rest.RestMessageComponent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestMessageComponent>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestModal> ToFluxer(this global::Discord.Rest.RestModal value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestModal>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestNewsChannel> ToFluxer(this global::Discord.Rest.RestNewsChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestNewsChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestPingInteraction> ToFluxer(this global::Discord.Rest.RestPingInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestPingInteraction>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestRole> ToFluxer(this global::Discord.Rest.RestRole value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestRole>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestSelfUser> ToFluxer(this global::Discord.Rest.RestSelfUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestSelfUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestSlashCommand> ToFluxer(this global::Discord.Rest.RestSlashCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestSlashCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestStageChannel> ToFluxer(this global::Discord.Rest.RestStageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestStageChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestSubscription> ToFluxer(this global::Discord.Rest.RestSubscription value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestSubscription>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestSystemMessage> ToFluxer(this global::Discord.Rest.RestSystemMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestSystemMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestTeam> ToFluxer(this global::Discord.Rest.RestTeam value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestTeam>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestTeamMember> ToFluxer(this global::Discord.Rest.RestTeamMember value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestTeamMember>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestTextChannel> ToFluxer(this global::Discord.Rest.RestTextChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestTextChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestThreadChannel> ToFluxer(this global::Discord.Rest.RestThreadChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestThreadChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestThreadUser> ToFluxer(this global::Discord.Rest.RestThreadUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestThreadUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestUser> ToFluxer(this global::Discord.Rest.RestUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestUserCommand> ToFluxer(this global::Discord.Rest.RestUserCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestUserCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestUserGuild> ToFluxer(this global::Discord.Rest.RestUserGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestUserGuild>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestUserMessage> ToFluxer(this global::Discord.Rest.RestUserMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestUserMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestVoiceChannel> ToFluxer(this global::Discord.Rest.RestVoiceChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestVoiceChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestVoiceRegion> ToFluxer(this global::Discord.Rest.RestVoiceRegion value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestVoiceRegion>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestWebhook> ToFluxer(this global::Discord.Rest.RestWebhook value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestWebhook>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestWebhookUser> ToFluxer(this global::Discord.Rest.RestWebhookUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestWebhookUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.Sticker> ToFluxer(this global::Discord.Rest.Sticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.Sticker>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.StickerItem> ToFluxer(this global::Discord.Rest.StickerItem value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.StickerItem>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.ISocketAudioChannel> ToFluxer(this global::Discord.WebSocket.ISocketAudioChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.ISocketAudioChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: false);

    public static Task<global::Fluxer.WebSocket.ISocketMessageChannel> ToFluxer(this global::Discord.WebSocket.ISocketMessageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.ISocketMessageChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: false);

    public static Task<global::Fluxer.WebSocket.ISocketPrivateChannel> ToFluxer(this global::Discord.WebSocket.ISocketPrivateChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.ISocketPrivateChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: false);

    public static Task<global::Fluxer.WebSocket.SocketApplicationCommand> ToFluxer(this global::Discord.WebSocket.SocketApplicationCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketApplicationCommand>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketAutoModRule> ToFluxer(this global::Discord.WebSocket.SocketAutoModRule value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketAutoModRule>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketAutocompleteInteraction> ToFluxer(this global::Discord.WebSocket.SocketAutocompleteInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketAutocompleteInteraction>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketCategoryChannel> ToFluxer(this global::Discord.WebSocket.SocketCategoryChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketCategoryChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketChannel> ToFluxer(this global::Discord.WebSocket.SocketChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketCommandBase> ToFluxer(this global::Discord.WebSocket.SocketCommandBase value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketCommandBase>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketCustomSticker> ToFluxer(this global::Discord.WebSocket.SocketCustomSticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketCustomSticker>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketDMChannel> ToFluxer(this global::Discord.WebSocket.SocketDMChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketDMChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketEntitlement> ToFluxer(this global::Discord.WebSocket.SocketEntitlement value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketEntitlement>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketForumChannel> ToFluxer(this global::Discord.WebSocket.SocketForumChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketForumChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGroupChannel> ToFluxer(this global::Discord.WebSocket.SocketGroupChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGroupChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGroupUser> ToFluxer(this global::Discord.WebSocket.SocketGroupUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGroupUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGuild> ToFluxer(this global::Discord.WebSocket.SocketGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGuild>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGuildChannel> ToFluxer(this global::Discord.WebSocket.SocketGuildChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGuildChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGuildEvent> ToFluxer(this global::Discord.WebSocket.SocketGuildEvent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGuildEvent>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGuildOnboarding> ToFluxer(this global::Discord.WebSocket.SocketGuildOnboarding value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGuildOnboarding>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGuildOnboardingPrompt> ToFluxer(this global::Discord.WebSocket.SocketGuildOnboardingPrompt value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGuildOnboardingPrompt>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGuildOnboardingPromptOption> ToFluxer(this global::Discord.WebSocket.SocketGuildOnboardingPromptOption value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGuildOnboardingPromptOption>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketGuildUser> ToFluxer(this global::Discord.WebSocket.SocketGuildUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketGuildUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketInteraction> ToFluxer(this global::Discord.WebSocket.SocketInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketInteraction>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketInvite> ToFluxer(this global::Discord.WebSocket.SocketInvite value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketInvite>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketMediaChannel> ToFluxer(this global::Discord.WebSocket.SocketMediaChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketMediaChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketMessage> ToFluxer(this global::Discord.WebSocket.SocketMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketMessage>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketMessageCommand> ToFluxer(this global::Discord.WebSocket.SocketMessageCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketMessageCommand>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketMessageComponent> ToFluxer(this global::Discord.WebSocket.SocketMessageComponent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketMessageComponent>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketModal> ToFluxer(this global::Discord.WebSocket.SocketModal value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketModal>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketNewsChannel> ToFluxer(this global::Discord.WebSocket.SocketNewsChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketNewsChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketRole> ToFluxer(this global::Discord.WebSocket.SocketRole value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketRole>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketSelfUser> ToFluxer(this global::Discord.WebSocket.SocketSelfUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketSelfUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketSlashCommand> ToFluxer(this global::Discord.WebSocket.SocketSlashCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketSlashCommand>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketStageChannel> ToFluxer(this global::Discord.WebSocket.SocketStageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketStageChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketSticker> ToFluxer(this global::Discord.WebSocket.SocketSticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketSticker>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketSubscription> ToFluxer(this global::Discord.WebSocket.SocketSubscription value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketSubscription>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketSystemMessage> ToFluxer(this global::Discord.WebSocket.SocketSystemMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketSystemMessage>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketTextChannel> ToFluxer(this global::Discord.WebSocket.SocketTextChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketTextChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketThreadChannel> ToFluxer(this global::Discord.WebSocket.SocketThreadChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketThreadChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketThreadUser> ToFluxer(this global::Discord.WebSocket.SocketThreadUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketThreadUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketUnknownSticker> ToFluxer(this global::Discord.WebSocket.SocketUnknownSticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketUnknownSticker>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketUnknownUser> ToFluxer(this global::Discord.WebSocket.SocketUnknownUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketUnknownUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketUser> ToFluxer(this global::Discord.WebSocket.SocketUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketUserCommand> ToFluxer(this global::Discord.WebSocket.SocketUserCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketUserCommand>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketUserMessage> ToFluxer(this global::Discord.WebSocket.SocketUserMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketUserMessage>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketVoiceChannel> ToFluxer(this global::Discord.WebSocket.SocketVoiceChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketVoiceChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.WebSocket.SocketWebhookUser> ToFluxer(this global::Discord.WebSocket.SocketWebhookUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketWebhookUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::Fluxer.Rest.RestEntity<TId>> ToFluxer<TId>(this global::Discord.Rest.RestEntity<TId> value, FluxerEntityConversionContext context)
        where TId : IEquatable<TId>
        => FluxerEntityResolver.Resolve<global::Fluxer.Rest.RestEntity<TId>>(value, context, FluxerEntityTransport.Rest);

    public static Task<global::Fluxer.WebSocket.SocketEntity<TId>> ToFluxer<TId>(this global::Discord.WebSocket.SocketEntity<TId> value, FluxerEntityConversionContext context)
        where TId : IEquatable<TId>
        => FluxerEntityResolver.Resolve<global::Fluxer.WebSocket.SocketEntity<TId>>(value, context, FluxerEntityTransport.Socket);

}
