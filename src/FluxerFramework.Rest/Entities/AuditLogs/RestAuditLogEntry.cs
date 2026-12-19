using System;
using System.Linq;
using EntryModel = FluxerFramework.API.AuditLogEntry;
using Model = FluxerFramework.API.AuditLog;

namespace FluxerFramework.Rest
{
    /// <summary>
    ///     Represents a REST-based audit log entry.
    /// </summary>
    public class RestAuditLogEntry : RestEntity<ulong>, IAuditLogEntry
    {
        internal RestAuditLogEntry(BaseDiscordClient client, ulong id, ActionType action, IAuditLogData data,
            IUser user, string reason, string rawTargetId) : base(client, id)
        {
            Action = action;
            Data = data;
            User = user;
            Reason = reason;
            RawTargetId = rawTargetId;
        }

        private RestAuditLogEntry(BaseDiscordClient discord, Model fullLog, EntryModel model, IUser user)
            : base(discord, model.Id)
        {
            Action = model.Action;
            Data = AuditLogHelper.CreateData(discord, model, fullLog);
            User = user;
            Reason = model.Reason;
            RawTargetId = model.RawTargetId;
        }

        internal static RestAuditLogEntry Create(BaseDiscordClient discord, Model fullLog, EntryModel model)
        {
            var userInfo = model.UserId != null ? fullLog?.Users?.FirstOrDefault(x => x.Id == model.UserId) : null;
            IUser user = null;
            if (userInfo != null)
                user = RestUser.Create(discord, userInfo);

            return new RestAuditLogEntry(discord, fullLog, model, user);
        }

        /// <inheritdoc/>
        public DateTimeOffset CreatedAt => SnowflakeUtils.FromSnowflake(Id);
        /// <inheritdoc/>
        public ActionType Action { get; }
        /// <inheritdoc/>
        public IAuditLogData Data { get; }
        /// <inheritdoc/>
        public IUser User { get; }
        /// <inheritdoc/>
        public string Reason { get; }

        /// <summary>
        ///     Gets the target as recorded by Fluxer: an entity ID, an invite code,
        ///     or <see langword="null"/> when this action has no target.
        /// </summary>
        public string RawTargetId { get; }
    }
}
