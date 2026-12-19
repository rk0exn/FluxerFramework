namespace FluxerFramework.Interop;

/// <summary>Resolves standard entity classes and interfaces through explicit destination identities and clients.</summary>
public static class FluxerEntityConversionExtensions
{
    public static Task<global::FluxerFramework.Rest.RestIntegrationApplication> ToFluxer(this global::Discord.Rest.RestIntegrationApplication value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestIntegrationApplication>(value, context, FluxerEntityTransport.Rest);

    public static Task<global::FluxerFramework.IIntegrationApplication> ToFluxer(this global::Discord.IIntegrationApplication value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IIntegrationApplication>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IApplication> ToFluxer(this global::Discord.IApplication value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IApplication>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IApplicationCommand> ToFluxer(this global::Discord.IApplicationCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IApplicationCommand>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IApplicationCommandInteraction> ToFluxer(this global::Discord.IApplicationCommandInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IApplicationCommandInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IAudioChannel> ToFluxer(this global::Discord.IAudioChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IAudioChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IAutoModRule> ToFluxer(this global::Discord.IAutoModRule value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IAutoModRule>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IAutocompleteInteraction> ToFluxer(this global::Discord.IAutocompleteInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IAutocompleteInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IBan> ToFluxer(this global::Discord.IBan value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IBan>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IComponentInteraction> ToFluxer(this global::Discord.IComponentInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IComponentInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IConnection> ToFluxer(this global::Discord.IConnection value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IConnection>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IDiscordInteraction> ToFluxer(this global::Discord.IDiscordInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IDiscordInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IEntitlement> ToFluxer(this global::Discord.IEntitlement value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IEntitlement>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IGroupUser> ToFluxer(this global::Discord.IGroupUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IGroupUser>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IGuildOnboarding> ToFluxer(this global::Discord.IGuildOnboarding value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IGuildOnboarding>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IGuildOnboardingPrompt> ToFluxer(this global::Discord.IGuildOnboardingPrompt value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IGuildOnboardingPrompt>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IGuildOnboardingPromptOption> ToFluxer(this global::Discord.IGuildOnboardingPromptOption value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IGuildOnboardingPromptOption>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IGuildScheduledEvent> ToFluxer(this global::Discord.IGuildScheduledEvent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IGuildScheduledEvent>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IIntegration> ToFluxer(this global::Discord.IIntegration value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IIntegration>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IIntegrationChannel> ToFluxer(this global::Discord.IIntegrationChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IIntegrationChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IInvite> ToFluxer(this global::Discord.IInvite value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IInvite>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IInviteMetadata> ToFluxer(this global::Discord.IInviteMetadata value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IInviteMetadata>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IMessageCommandInteraction> ToFluxer(this global::Discord.IMessageCommandInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IMessageCommandInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IModalInteraction> ToFluxer(this global::Discord.IModalInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IModalInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.INestedChannel> ToFluxer(this global::Discord.INestedChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.INestedChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IPrivateChannel> ToFluxer(this global::Discord.IPrivateChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IPrivateChannel>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.ISelfUser> ToFluxer(this global::Discord.ISelfUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.ISelfUser>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.ISlashCommandInteraction> ToFluxer(this global::Discord.ISlashCommandInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.ISlashCommandInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.ISticker> ToFluxer(this global::Discord.ISticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.ISticker>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IStickerItem> ToFluxer(this global::Discord.IStickerItem value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IStickerItem>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.ISubscription> ToFluxer(this global::Discord.ISubscription value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.ISubscription>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.ITeam> ToFluxer(this global::Discord.ITeam value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.ITeam>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.ITeamMember> ToFluxer(this global::Discord.ITeamMember value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.ITeamMember>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IThreadUser> ToFluxer(this global::Discord.IThreadUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IThreadUser>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IUserCommandInteraction> ToFluxer(this global::Discord.IUserCommandInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IUserCommandInteraction>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IUserGuild> ToFluxer(this global::Discord.IUserGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IUserGuild>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IVoiceRegion> ToFluxer(this global::Discord.IVoiceRegion value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IVoiceRegion>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IWebhook> ToFluxer(this global::Discord.IWebhook value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IWebhook>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.IWebhookUser> ToFluxer(this global::Discord.IWebhookUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.IWebhookUser>(value, context, FluxerEntityTransport.Automatic, preserveConcrete: false);

    public static Task<global::FluxerFramework.Rest.CustomSticker> ToFluxer(this global::Discord.Rest.CustomSticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.CustomSticker>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.IRestAudioChannel> ToFluxer(this global::Discord.Rest.IRestAudioChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.IRestAudioChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: false);

    public static Task<global::FluxerFramework.Rest.IRestMessageChannel> ToFluxer(this global::Discord.Rest.IRestMessageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.IRestMessageChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: false);

    public static Task<global::FluxerFramework.Rest.IRestPrivateChannel> ToFluxer(this global::Discord.Rest.IRestPrivateChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.IRestPrivateChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: false);

    public static Task<global::FluxerFramework.Rest.RestApplication> ToFluxer(this global::Discord.Rest.RestApplication value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestApplication>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestApplicationCommand> ToFluxer(this global::Discord.Rest.RestApplicationCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestApplicationCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestAutoModRule> ToFluxer(this global::Discord.Rest.RestAutoModRule value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestAutoModRule>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestAutocompleteInteraction> ToFluxer(this global::Discord.Rest.RestAutocompleteInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestAutocompleteInteraction>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestBan> ToFluxer(this global::Discord.Rest.RestBan value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestBan>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestCategoryChannel> ToFluxer(this global::Discord.Rest.RestCategoryChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestCategoryChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestChannel> ToFluxer(this global::Discord.Rest.RestChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestCommandBase> ToFluxer(this global::Discord.Rest.RestCommandBase value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestCommandBase>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestConnection> ToFluxer(this global::Discord.Rest.RestConnection value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestConnection>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestDMChannel> ToFluxer(this global::Discord.Rest.RestDMChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestDMChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestEntitlement> ToFluxer(this global::Discord.Rest.RestEntitlement value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestEntitlement>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestFollowupMessage> ToFluxer(this global::Discord.Rest.RestFollowupMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestFollowupMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestForumChannel> ToFluxer(this global::Discord.Rest.RestForumChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestForumChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGlobalCommand> ToFluxer(this global::Discord.Rest.RestGlobalCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGlobalCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGroupChannel> ToFluxer(this global::Discord.Rest.RestGroupChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGroupChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGroupUser> ToFluxer(this global::Discord.Rest.RestGroupUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGroupUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGuild> ToFluxer(this global::Discord.Rest.RestGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGuild>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGuildChannel> ToFluxer(this global::Discord.Rest.RestGuildChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGuildChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGuildCommand> ToFluxer(this global::Discord.Rest.RestGuildCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGuildCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGuildEvent> ToFluxer(this global::Discord.Rest.RestGuildEvent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGuildEvent>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGuildOnboarding> ToFluxer(this global::Discord.Rest.RestGuildOnboarding value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGuildOnboarding>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGuildOnboardingPrompt> ToFluxer(this global::Discord.Rest.RestGuildOnboardingPrompt value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGuildOnboardingPrompt>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGuildOnboardingPromptOption> ToFluxer(this global::Discord.Rest.RestGuildOnboardingPromptOption value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGuildOnboardingPromptOption>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestGuildUser> ToFluxer(this global::Discord.Rest.RestGuildUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestGuildUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestIntegration> ToFluxer(this global::Discord.Rest.RestIntegration value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestIntegration>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestInteraction> ToFluxer(this global::Discord.Rest.RestInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestInteraction>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestInteractionMessage> ToFluxer(this global::Discord.Rest.RestInteractionMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestInteractionMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestInvite> ToFluxer(this global::Discord.Rest.RestInvite value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestInvite>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestInviteMetadata> ToFluxer(this global::Discord.Rest.RestInviteMetadata value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestInviteMetadata>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestMediaChannel> ToFluxer(this global::Discord.Rest.RestMediaChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestMediaChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestMessage> ToFluxer(this global::Discord.Rest.RestMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestMessageCommand> ToFluxer(this global::Discord.Rest.RestMessageCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestMessageCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestMessageComponent> ToFluxer(this global::Discord.Rest.RestMessageComponent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestMessageComponent>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestModal> ToFluxer(this global::Discord.Rest.RestModal value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestModal>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestNewsChannel> ToFluxer(this global::Discord.Rest.RestNewsChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestNewsChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestPingInteraction> ToFluxer(this global::Discord.Rest.RestPingInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestPingInteraction>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestRole> ToFluxer(this global::Discord.Rest.RestRole value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestRole>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestSelfUser> ToFluxer(this global::Discord.Rest.RestSelfUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestSelfUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestSlashCommand> ToFluxer(this global::Discord.Rest.RestSlashCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestSlashCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestStageChannel> ToFluxer(this global::Discord.Rest.RestStageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestStageChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestSubscription> ToFluxer(this global::Discord.Rest.RestSubscription value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestSubscription>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestSystemMessage> ToFluxer(this global::Discord.Rest.RestSystemMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestSystemMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestTeam> ToFluxer(this global::Discord.Rest.RestTeam value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestTeam>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestTeamMember> ToFluxer(this global::Discord.Rest.RestTeamMember value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestTeamMember>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestTextChannel> ToFluxer(this global::Discord.Rest.RestTextChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestTextChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestThreadChannel> ToFluxer(this global::Discord.Rest.RestThreadChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestThreadChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestThreadUser> ToFluxer(this global::Discord.Rest.RestThreadUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestThreadUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestUser> ToFluxer(this global::Discord.Rest.RestUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestUserCommand> ToFluxer(this global::Discord.Rest.RestUserCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestUserCommand>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestUserGuild> ToFluxer(this global::Discord.Rest.RestUserGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestUserGuild>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestUserMessage> ToFluxer(this global::Discord.Rest.RestUserMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestUserMessage>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestVoiceChannel> ToFluxer(this global::Discord.Rest.RestVoiceChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestVoiceChannel>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestVoiceRegion> ToFluxer(this global::Discord.Rest.RestVoiceRegion value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestVoiceRegion>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestWebhook> ToFluxer(this global::Discord.Rest.RestWebhook value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestWebhook>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestWebhookUser> ToFluxer(this global::Discord.Rest.RestWebhookUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestWebhookUser>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.Sticker> ToFluxer(this global::Discord.Rest.Sticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.Sticker>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.StickerItem> ToFluxer(this global::Discord.Rest.StickerItem value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.StickerItem>(value, context, FluxerEntityTransport.Rest, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.ISocketAudioChannel> ToFluxer(this global::Discord.WebSocket.ISocketAudioChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.ISocketAudioChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: false);

    public static Task<global::FluxerFramework.WebSocket.ISocketMessageChannel> ToFluxer(this global::Discord.WebSocket.ISocketMessageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.ISocketMessageChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: false);

    public static Task<global::FluxerFramework.WebSocket.ISocketPrivateChannel> ToFluxer(this global::Discord.WebSocket.ISocketPrivateChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.ISocketPrivateChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: false);

    public static Task<global::FluxerFramework.WebSocket.SocketApplicationCommand> ToFluxer(this global::Discord.WebSocket.SocketApplicationCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketApplicationCommand>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketAutoModRule> ToFluxer(this global::Discord.WebSocket.SocketAutoModRule value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketAutoModRule>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketAutocompleteInteraction> ToFluxer(this global::Discord.WebSocket.SocketAutocompleteInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketAutocompleteInteraction>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketCategoryChannel> ToFluxer(this global::Discord.WebSocket.SocketCategoryChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketCategoryChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketChannel> ToFluxer(this global::Discord.WebSocket.SocketChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketCommandBase> ToFluxer(this global::Discord.WebSocket.SocketCommandBase value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketCommandBase>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketCustomSticker> ToFluxer(this global::Discord.WebSocket.SocketCustomSticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketCustomSticker>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketDMChannel> ToFluxer(this global::Discord.WebSocket.SocketDMChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketDMChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketEntitlement> ToFluxer(this global::Discord.WebSocket.SocketEntitlement value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketEntitlement>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketForumChannel> ToFluxer(this global::Discord.WebSocket.SocketForumChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketForumChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGroupChannel> ToFluxer(this global::Discord.WebSocket.SocketGroupChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGroupChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGroupUser> ToFluxer(this global::Discord.WebSocket.SocketGroupUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGroupUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGuild> ToFluxer(this global::Discord.WebSocket.SocketGuild value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGuild>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGuildChannel> ToFluxer(this global::Discord.WebSocket.SocketGuildChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGuildChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGuildEvent> ToFluxer(this global::Discord.WebSocket.SocketGuildEvent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGuildEvent>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGuildOnboarding> ToFluxer(this global::Discord.WebSocket.SocketGuildOnboarding value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGuildOnboarding>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGuildOnboardingPrompt> ToFluxer(this global::Discord.WebSocket.SocketGuildOnboardingPrompt value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGuildOnboardingPrompt>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGuildOnboardingPromptOption> ToFluxer(this global::Discord.WebSocket.SocketGuildOnboardingPromptOption value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGuildOnboardingPromptOption>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketGuildUser> ToFluxer(this global::Discord.WebSocket.SocketGuildUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketGuildUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketInteraction> ToFluxer(this global::Discord.WebSocket.SocketInteraction value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketInteraction>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketInvite> ToFluxer(this global::Discord.WebSocket.SocketInvite value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketInvite>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketMediaChannel> ToFluxer(this global::Discord.WebSocket.SocketMediaChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketMediaChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketMessage> ToFluxer(this global::Discord.WebSocket.SocketMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketMessage>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketMessageCommand> ToFluxer(this global::Discord.WebSocket.SocketMessageCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketMessageCommand>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketMessageComponent> ToFluxer(this global::Discord.WebSocket.SocketMessageComponent value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketMessageComponent>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketModal> ToFluxer(this global::Discord.WebSocket.SocketModal value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketModal>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketNewsChannel> ToFluxer(this global::Discord.WebSocket.SocketNewsChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketNewsChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketRole> ToFluxer(this global::Discord.WebSocket.SocketRole value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketRole>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketSelfUser> ToFluxer(this global::Discord.WebSocket.SocketSelfUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketSelfUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketSlashCommand> ToFluxer(this global::Discord.WebSocket.SocketSlashCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketSlashCommand>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketStageChannel> ToFluxer(this global::Discord.WebSocket.SocketStageChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketStageChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketSticker> ToFluxer(this global::Discord.WebSocket.SocketSticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketSticker>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketSubscription> ToFluxer(this global::Discord.WebSocket.SocketSubscription value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketSubscription>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketSystemMessage> ToFluxer(this global::Discord.WebSocket.SocketSystemMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketSystemMessage>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketTextChannel> ToFluxer(this global::Discord.WebSocket.SocketTextChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketTextChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketThreadChannel> ToFluxer(this global::Discord.WebSocket.SocketThreadChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketThreadChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketThreadUser> ToFluxer(this global::Discord.WebSocket.SocketThreadUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketThreadUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketUnknownSticker> ToFluxer(this global::Discord.WebSocket.SocketUnknownSticker value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketUnknownSticker>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketUnknownUser> ToFluxer(this global::Discord.WebSocket.SocketUnknownUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketUnknownUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketUser> ToFluxer(this global::Discord.WebSocket.SocketUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketUserCommand> ToFluxer(this global::Discord.WebSocket.SocketUserCommand value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketUserCommand>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketUserMessage> ToFluxer(this global::Discord.WebSocket.SocketUserMessage value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketUserMessage>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketVoiceChannel> ToFluxer(this global::Discord.WebSocket.SocketVoiceChannel value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketVoiceChannel>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.WebSocket.SocketWebhookUser> ToFluxer(this global::Discord.WebSocket.SocketWebhookUser value, FluxerEntityConversionContext context)
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketWebhookUser>(value, context, FluxerEntityTransport.Socket, preserveConcrete: true);

    public static Task<global::FluxerFramework.Rest.RestEntity<TId>> ToFluxer<TId>(this global::Discord.Rest.RestEntity<TId> value, FluxerEntityConversionContext context)
        where TId : IEquatable<TId>
        => FluxerEntityResolver.Resolve<global::FluxerFramework.Rest.RestEntity<TId>>(value, context, FluxerEntityTransport.Rest);

    public static Task<global::FluxerFramework.WebSocket.SocketEntity<TId>> ToFluxer<TId>(this global::Discord.WebSocket.SocketEntity<TId> value, FluxerEntityConversionContext context)
        where TId : IEquatable<TId>
        => FluxerEntityResolver.Resolve<global::FluxerFramework.WebSocket.SocketEntity<TId>>(value, context, FluxerEntityTransport.Socket);

}
