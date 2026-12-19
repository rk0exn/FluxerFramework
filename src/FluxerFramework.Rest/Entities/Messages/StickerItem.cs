using System.Threading.Tasks;
using Model = FluxerFramework.API.StickerItem;

namespace FluxerFramework.Rest
{
    /// <summary>
    ///     Represents a partial sticker received in a message.
    /// </summary>
    public class StickerItem : RestEntity<ulong>, IStickerItem
    {
        /// <inheritdoc/>
        public string Name { get; }

        /// <inheritdoc/>
        public StickerFormatType Format { get; }

        internal StickerItem(BaseDiscordClient client, Model model)
            : base(client, model.Id)
        {
            Name = model.Name;
            Format = model.FormatType;
        }

        /// <summary>
        ///     Resolves this sticker item by fetching the <see cref="Sticker"/> from the API.
        /// </summary>
        /// <returns>
        ///     A task representing the download operation, the result of the task is a sticker object.
        /// </returns>
        public async Task<Sticker> ResolveStickerAsync()
        {
            var model = await Fluxer.ApiClient.GetStickerAsync(Id).ConfigureAwait(false);
            if (model == null)
                return null;

            return model.GuildId.IsSpecified
                ? CustomSticker.Create(Fluxer, model, model.GuildId.Value, model.User.GetValueOrDefault()?.Id)
                : Sticker.Create(Fluxer, model);
        }
    }
}
