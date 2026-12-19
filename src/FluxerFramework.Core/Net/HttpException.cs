using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Net;

namespace FluxerFramework.Net
{
    /// <summary>
    ///     The exception that is thrown if an error occurs while processing an Discord HTTP request.
    /// </summary>
    public class HttpException : Exception
    {
        /// <summary>
        ///     Gets the HTTP status code returned by Fluxer.
        /// </summary>
        /// <returns>
        ///     An 
        ///     <see href="https://discord.com/developers/docs/topics/opcodes-and-status-codes#http">HTTP status code</see>
        ///     from Fluxer.
        /// </returns>
        public HttpStatusCode HttpCode { get; }
        /// <summary>
        ///     Gets the Discord-compatible error code when the server error has an equivalent.
        /// </summary>
        /// <returns>
        ///     A 
        ///     <see href="https://discord.com/developers/docs/topics/opcodes-and-status-codes#json">JSON error code</see>
        ///     from Discord, or <see langword="null" /> if none.
        /// </returns>
        public DiscordErrorCode? DiscordCode { get; }
        /// <summary>The Fluxer error code returned by the server, when present.</summary>
        public string FluxerCode { get; }
        /// <summary>
        ///     Gets the reason of the exception.
        /// </summary>
        public string Reason { get; }
        /// <summary>
        ///     Gets the request object used to send the request.
        /// </summary>
        public IRequest Request { get; }
        /// <summary>
        ///     Gets a collection of json errors describing what went wrong with the request.
        /// </summary>
        public IReadOnlyCollection<DiscordJsonError> Errors { get; }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HttpException" /> class.
        /// </summary>
        /// <param name="httpCode">The HTTP status code returned.</param>
        /// <param name="request">The request that was sent prior to the exception.</param>
        /// <param name="discordCode">The Discord status code returned.</param>
        /// <param name="reason">The reason behind the exception.</param>
        public HttpException(HttpStatusCode httpCode, IRequest request, DiscordErrorCode? discordCode = null, string reason = null, DiscordJsonError[] errors = null)
            : this(httpCode, request, discordCode, reason, errors, null, null)
        {
        }

        /// <summary>Initializes an exception that includes the native Fluxer error code.</summary>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
        public HttpException(HttpStatusCode httpCode, IRequest request, DiscordErrorCode? discordCode = null, string reason = null, DiscordJsonError[] errors = null, string fluxerCode = null)
            : this(httpCode, request, discordCode, reason, errors, fluxerCode, null)
        {
        }

        internal HttpException(HttpStatusCode httpCode, IRequest request, DiscordErrorCode? discordCode, string reason,
            DiscordJsonError[] errors, string fluxerCode, Exception innerException)
            : base(CreateMessage(httpCode, (int?)discordCode, reason, errors, fluxerCode), innerException)
        {
            HttpCode = httpCode;
            Request = request;
            DiscordCode = discordCode ?? GetCompatibleCode(fluxerCode);
            FluxerCode = fluxerCode;
            Reason = reason;
            Errors = errors?.ToImmutableArray() ?? ImmutableArray<DiscordJsonError>.Empty;
        }

        private static DiscordErrorCode? GetCompatibleCode(string fluxerCode) => fluxerCode switch
        {
            "UNKNOWN_APPLICATION" => DiscordErrorCode.UnknownApplication,
            "UNKNOWN_CHANNEL" => DiscordErrorCode.UnknownChannel,
            "UNKNOWN_GUILD" => DiscordErrorCode.UnknownGuild,
            "UNKNOWN_INVITE" => DiscordErrorCode.UnknownInvite,
            "UNKNOWN_MEMBER" => DiscordErrorCode.UnknownMember,
            "UNKNOWN_MESSAGE" => DiscordErrorCode.UnknownMessage,
            "UNKNOWN_ROLE" => DiscordErrorCode.UnknownRole,
            "UNKNOWN_USER" => DiscordErrorCode.UnknownUser,
            "UNKNOWN_EMOJI" => DiscordErrorCode.UnknownEmoji,
            "UNKNOWN_WEBHOOK" => DiscordErrorCode.UnknownWebhook,
            "UNKNOWN_BAN" => DiscordErrorCode.UnknownBan,
            "UNKNOWN_STICKER" => DiscordErrorCode.UnknownSticker,
            // These are the original Discord.NET names for Discord codes 50001 and 50013.
            "MISSING_ACCESS" => DiscordErrorCode.MissingPermissions,
            "MISSING_PERMISSIONS" => DiscordErrorCode.InsufficientPermissions,
            "INVALID_FORM_BODY" => DiscordErrorCode.InvalidFormBody,
            "INVALID_TOKEN" => DiscordErrorCode.InvalidAuthenticationToken,
            _ => null,
        };

        private static string CreateMessage(HttpStatusCode httpCode, int? discordCode = null, string reason = null, DiscordJsonError[] errors = null, string fluxerCode = null)
        {
            string msg;
            if (!string.IsNullOrEmpty(fluxerCode))
                msg = reason != null ? $"The server responded with error {fluxerCode}: {reason}" : $"The server responded with error {fluxerCode}: {httpCode}";
            else if (discordCode != null && discordCode != 0)
            {
                if (reason != null)
                    msg = $"The server responded with error {(int)discordCode}: {reason}";
                else
                    msg = $"The server responded with error {(int)discordCode}: {httpCode}";
            }
            else
            {
                if (reason != null)
                    msg = $"The server responded with error {(int)httpCode}: {reason}";
                else
                    msg = $"The server responded with error {(int)httpCode}: {httpCode}";
            }

            if (errors?.Length > 0)
            {
                msg += "\nInner Errors:";
                foreach (var error in errors)
                    if (error.Errors?.Count > 0)
                        foreach (var innerError in error.Errors)
                            msg += $"\n{innerError.Code}: {innerError.Message}";
            }

            return msg;
        }
    }
}
