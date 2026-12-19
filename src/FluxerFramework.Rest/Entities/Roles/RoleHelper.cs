using System;
using System.Linq;
using System.Threading.Tasks;
using BulkParams = FluxerFramework.API.Rest.ModifyGuildRolesParams;
using Model = FluxerFramework.API.Role;

namespace FluxerFramework.Rest
{
    internal static class RoleHelper
    {
        #region General
        public static Task DeleteAsync(IRole role, BaseDiscordClient client, RequestOptions options)
            => client.ApiClient.DeleteGuildRoleAsync(role.Guild.Id, role.Id, options);

        public static async Task<Model> ModifyAsync(IRole role, BaseDiscordClient client,
            Action<RoleProperties> func, RequestOptions options)
        {
            var args = new RoleProperties();
            func(args);

            if (args.Icon.IsSpecified || args.Emoji.IsSpecified)
            {
                if ((args.Icon.IsSpecified && args.Icon.Value != null) && (args.Emoji.IsSpecified && args.Emoji.Value != null))
                {
                    throw new ArgumentException("Emoji and Icon properties cannot be present on a role at the same time.");
                }
            }

            if (args.Colors is { IsSpecified: true, Value.IsSolidColor: false })
                throw new NotSupportedException("Fluxer roles support a single solid color, not gradients or holographic colors.");
            if (args.Color.IsSpecified && args.Colors.IsSpecified && args.Color.Value != args.Colors.Value.PrimaryColor)
                throw new ArgumentException("Color and Colors specify different role colors.");

            var apiArgs = new API.Rest.ModifyGuildRoleParams
            {
                Color = args.Colors.IsSpecified ? new Optional<uint>(args.Colors.Value.PrimaryColor.RawValue)
                    : args.Color.IsSpecified ? new Optional<uint>(args.Color.Value.RawValue) : Optional<uint>.Unspecified,
                Hoist = args.Hoist,
                Mentionable = args.Mentionable,
                Name = args.Name,
                Permissions = args.Permissions.IsSpecified ? args.Permissions.Value.RawValue.ToString() : Optional.Create<string>(),
                Icon = args.Icon.IsSpecified ? args.Icon.Value?.ToModel() ?? null : Optional<API.Image?>.Unspecified,
                Emoji = args.Emoji.IsSpecified ? new Optional<string>(args.Emoji.Value?.Name) : Optional<string>.Unspecified,
            };

            if ((args.Icon.IsSpecified && args.Icon.Value != null) && role.Emoji != null)
            {
                apiArgs.Emoji = Optional<string>. Unspecified;
            }

            if ((args.Emoji.IsSpecified && args.Emoji.Value != null) && !string.IsNullOrEmpty(role.Icon))
            {
                apiArgs.Icon = Optional<API.Image?>.Unspecified;
            }

            var model = await client.ApiClient.ModifyGuildRoleAsync(role.Guild.Id, role.Id, apiArgs, options).ConfigureAwait(false);

            if (args.Position.IsSpecified)
            {
                var bulkArgs = new[] { new BulkParams(role.Id, args.Position.Value) };
                var roles = await client.ApiClient.ModifyGuildRolesAsync(role.Guild.Id, bulkArgs, options).ConfigureAwait(false);
                model = roles.FirstOrDefault(x => x.Id == role.Id) ?? model;
            }
            return model;
        }
        #endregion
    }
}
