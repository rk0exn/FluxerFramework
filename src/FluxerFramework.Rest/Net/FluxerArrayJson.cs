using System;
using System.Collections.Generic;
using System.Text.Json;

namespace FluxerFramework.Net.Rest
{
    /// <summary>Conservatively maps arrays whose elements all have a supported fixed shape.</summary>
    internal static class FluxerArrayJson
    {
        internal delegate bool Decoder<T>(JsonElement element, out T result);

        public static bool TryRoles(JsonElement element, out API.Role[] result)
            => TryArray(element, FluxerRoleJson.TryDeserialize, out result);

        public static bool TryChannels(JsonElement element, out API.Channel[] result)
            => TryArray(element, FluxerChannelJson.TryDeserialize, out result);

        public static bool TryMessages(JsonElement element, out API.Message[] result)
            => TryArray(element, FluxerIncomingMessageJson.TryDeserialize, out result);

        public static bool TryUsers(JsonElement element, out API.User[] result)
            => TryArray(element, FluxerUserJson.TryDeserialize, out result);

        public static bool TryEmojis(JsonElement element, out API.Emoji[] result)
            => TryArray(element, FluxerGuildEntityJson.TryEmoji, out result);

        public static bool TryMembers(JsonElement element, out API.GuildMember[] result)
            => TryArray(element, FluxerGuildEntityJson.TryMember, out result);

        public static bool TryStickers(JsonElement element, out API.Sticker[] result)
            => TryArray(element, FluxerGuildEntityJson.TrySticker, out result);

        internal static bool TryArray<T>(JsonElement element, Decoder<T> decode, out T[] result)
        {
            result = null;
            if (element.ValueKind != JsonValueKind.Array) return false;
            var values = new List<T>(element.GetArrayLength());
            foreach (var item in element.EnumerateArray())
            {
                if (!decode(item, out var value)) return false;
                values.Add(value);
            }
            result = values.ToArray();
            return true;
        }
    }
}
