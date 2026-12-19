using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using Model = FluxerFramework.API.Sticker;

namespace FluxerFramework.WebSocket
{
    /// <summary>
    ///     Represents a general sticker received over the gateway.
    /// </summary>
    [DebuggerDisplay(@"{DebuggerDisplay,nq}")]
    public class SocketSticker : SocketEntity<ulong>, ISticker
    {
        /// <inheritdoc/>
        public virtual ulong PackId { get; private set; }

        /// <inheritdoc/>
        public string Name { get; protected set; }

        /// <inheritdoc/>
        public virtual string Description { get; private set; }

        /// <inheritdoc/>
        public virtual IReadOnlyCollection<string> Tags { get; private set; }

        /// <inheritdoc/>
        public virtual StickerType Type { get; private set; }

        /// <inheritdoc/>
        public StickerFormatType Format { get; protected set; }

        /// <inheritdoc/>
        public virtual bool? IsAvailable { get; protected set; }

        /// <inheritdoc/>
        public virtual int? SortOrder { get; private set; }

        /// <inheritdoc/>
        public string GetStickerUrl()
            => CDN.WithMediaBase(CDN.GetStickerUrl(Id, Format), Fluxer?.ApiClient.DiscoveredMediaUrl);

        internal SocketSticker(DiscordSocketClient client, ulong id)
            : base(client, id) { }

        internal static SocketSticker Create(DiscordSocketClient client, Model model)
        {
            var guild = model.GuildId.IsSpecified ? client.GetGuild(model.GuildId.Value) : null;
            var entity = guild != null
                ? new SocketCustomSticker(client, model.Id, guild, model.User.GetValueOrDefault()?.Id)
                : new SocketSticker(client, model.Id);

            entity.Update(model);
            return entity;
        }

        internal virtual void Update(Model model)
        {
            Name = model.Name;
            Description = model.Description;
            PackId = model.PackId;
            IsAvailable = model.Available;
            Format = model.FormatType;
            Type = model.Type;
            SortOrder = model.SortValue;

            Tags = model.Tags == null ? ImmutableArray<string>.Empty : model.Tags.ToImmutableArray();
        }

        internal string DebuggerDisplay => $"{Name} ({Id})";

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            if (obj is Model stickerModel)
            {
                return stickerModel.Name == Name &&
                    stickerModel.Description == Description &&
                    stickerModel.FormatType == Format &&
                    stickerModel.Id == Id &&
                    stickerModel.PackId == PackId &&
                    stickerModel.Type == Type &&
                    stickerModel.SortValue == SortOrder &&
                    stickerModel.Available == IsAvailable &&
                    (stickerModel.Tags == null || stickerModel.Tags.SequenceEqual(Tags));
            }

            return base.Equals(obj);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
