using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FluxerFramework.Interactions
{
    /// <summary>
    ///     The default localization provider for Json resource files.
    /// </summary>
    public sealed class JsonLocalizationManager : ILocalizationManager
    {
        private const string NameIdentifier = "name";
        private const string DescriptionIdentifier = "description";
        private const string SpaceToken = "~";

        private readonly string _basePath;
        private readonly string _fileName;
        private readonly Regex _localeParserRegex = new Regex(@"\w+.(?<locale>\w{2}(?:-\w{2})?).json", RegexOptions.Singleline);

        /// <summary>
        ///     Initializes a new instance of the <see cref="JsonLocalizationManager"/> class.
        /// </summary>
        /// <param name="basePath">Base path of the Json file.</param>
        /// <param name="fileName">Name of the Json file.</param>
        public JsonLocalizationManager(string basePath, string fileName)
        {
            _basePath = basePath;
            _fileName = fileName;
        }

        /// <inheritdoc />
        public IDictionary<string, string> GetAllDescriptions(IList<string> key, LocalizationTarget destinationType) =>
            GetValues(key, DescriptionIdentifier);

        /// <inheritdoc />
        public IDictionary<string, string> GetAllNames(IList<string> key, LocalizationTarget destinationType) =>
            GetValues(key, NameIdentifier);

        private string[] GetAllFiles() =>
            Directory.GetFiles(_basePath, $"{_fileName}.*.json", SearchOption.TopDirectoryOnly);

        private IDictionary<string, string> GetValues(IList<string> key, string identifier)
        {
            var result = new Dictionary<string, string>();
            var files = GetAllFiles();

            foreach (var file in files)
            {
                var match = _localeParserRegex.Match(Path.GetFileName(file));
                if (!match.Success)
                    continue;

                var locale = match.Groups["locale"].Value;

                // JsonDocument uses metadata-free DOM parsing and does not require runtime
                // reflection or generated serializers for these arbitrary resource keys.
                using var stream = File.OpenRead(file);
                using var document = JsonDocument.Parse(stream, new JsonDocumentOptions
                {
                    AllowTrailingCommas = true,
                    CommentHandling = JsonCommentHandling.Skip
                });
                var current = document.RootElement;
                bool found = true;
                foreach (var segment in key)
                {
                    if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(segment, out current))
                    {
                        found = false;
                        break;
                    }
                }
                if (!found || current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(identifier, out var localized))
                    continue;

                // Json.NET previously accepted scalar values as strings as well as JSON strings.
                string value = localized.ValueKind switch
                {
                    JsonValueKind.String => localized.GetString(),
                    JsonValueKind.Number => localized.GetRawText(),
                    JsonValueKind.True => bool.TrueString,
                    JsonValueKind.False => bool.FalseString,
                    JsonValueKind.Null => null,
                    _ => throw new InvalidOperationException("A localization value must be a JSON scalar.")
                };
                if (value is not null)
                    result[locale] = value;
            }

            return result;
        }
    }
}
