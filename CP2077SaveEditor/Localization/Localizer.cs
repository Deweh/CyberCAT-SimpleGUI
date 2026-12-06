using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using CP2077SaveEditor.Utils;

namespace CP2077SaveEditor.Localization
{
    /// <summary>
    /// Lightweight JSON based UI localization.
    /// <para>
    /// All user facing strings live in <c>CP2077SaveEditor/Localization/Lang/*.json</c> and are looked up
    /// with semantic keys such as <c>Common.Cancel</c> or <c>Inventory.MoveToStash</c>. English (<c>en</c>)
    /// is the reference language: a key missing from a translation falls back to the English text and
    /// finally to the key itself, so a partially translated language never shows empty labels.
    /// </para>
    /// <para>
    /// See <c>docs/LOCALIZATION.md</c> for the key naming rules and the translation workflow.
    /// </para>
    /// </summary>
    public static class Localizer
    {
        /// <summary>
        /// Reference language. Every key must exist in this language.
        /// </summary>
        public const string ReferenceLanguage = "en";

        private const string ResourcePrefix = "CP2077SaveEditor.Localization.Lang.";
        private const string ResourceSuffix = ".json";
        private const string MetaKey = "_meta";

        private static readonly Dictionary<string, string> s_reference = new(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> s_current = new(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> s_languageNames = new(StringComparer.Ordinal);
        private static readonly List<string> s_availableLanguages = new();

        /// <summary>
        /// Language code the UI is currently displayed in, for example <c>en</c> or <c>zh-Hans</c>.
        /// </summary>
        public static string CurrentLanguage { get; private set; } = ReferenceLanguage;

        /// <summary>
        /// Language codes that ship with the editor, including the reference language.
        /// </summary>
        public static IReadOnlyList<string> AvailableLanguages => s_availableLanguages;

        /// <summary>
        /// Native name of a language, read from its <c>_meta.name</c> entry.
        /// </summary>
        public static string GetLanguageDisplayName(string languageCode) =>
            s_languageNames.GetValueOrDefault(languageCode, languageCode);

        /// <summary>
        /// Loads the language selected in config.json. <c>"auto"</c> (or a missing value) follows the
        /// Windows display language. Call once at startup, before any form is created.
        /// </summary>
        public static void Initialize(string requestedLanguage)
        {
            s_reference.Clear();
            s_current.Clear();
            s_languageNames.Clear();
            s_availableLanguages.Clear();

            foreach (var name in typeof(Localizer).Assembly.GetManifestResourceNames()
                         .Where(x => x.StartsWith(ResourcePrefix, StringComparison.Ordinal) && x.EndsWith(ResourceSuffix, StringComparison.Ordinal)))
            {
                var code = name.Substring(ResourcePrefix.Length, name.Length - ResourcePrefix.Length - ResourceSuffix.Length);
                if (string.Equals(code, ReferenceLanguage, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                s_availableLanguages.Add(code);
            }

            s_availableLanguages.Insert(0, ReferenceLanguage);

            Load(ReferenceLanguage, s_reference);

            var language = ResolveLanguage(requestedLanguage);
            CurrentLanguage = language;
            if (string.Equals(language, ReferenceLanguage, StringComparison.Ordinal))
            {
                foreach (var (key, value) in s_reference)
                {
                    s_current[key] = value;
                }
            }
            else
            {
                Load(language, s_current);
            }
        }

        /// <summary>
        /// Translated text for <paramref name="key"/>. Falls back to English, then to the key itself.
        /// </summary>
        public static string T(string key)
        {
            return T(key, Array.Empty<object>());
        }

        /// <summary>
        /// Translated text for <paramref name="key"/> with <see cref="string.Format(IFormatProvider, string, object[])"/>
        /// placeholders, e.g. <c>Localizer.T("Inventory.MovedCount", count, name)</c>.
        /// </summary>
        public static string T(string key, params object[] args)
        {
            if (!s_current.TryGetValue(key, out var value) && !s_reference.TryGetValue(key, out value))
            {
                System.Diagnostics.Debug.WriteLine($"Missing localization key \"{key}\" in {CurrentLanguage}");
                value = key;
            }

            return args.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, args);
        }

        /// <summary>
        /// True when <paramref name="key"/> is defined at least in the reference language.
        /// </summary>
        public static bool HasKey(string key) => s_reference.ContainsKey(key);

        /// <summary>
        /// Maps a requested language ("auto", "zh-CN", …) to a language shipped with the editor.
        /// </summary>
        private static string ResolveLanguage(string requested)
        {
            var automatic = string.IsNullOrWhiteSpace(requested) || string.Equals(requested, "auto", StringComparison.OrdinalIgnoreCase);
            if (automatic)
            {
                requested = CultureInfo.CurrentUICulture.Name;
            }

            var exact = s_availableLanguages.FirstOrDefault(x => string.Equals(x, requested, StringComparison.OrdinalIgnoreCase));
            if (exact != null)
            {
                return exact;
            }

            // "zh-CN", "zh-SG" and plain "zh" all use the Simplified Chinese translation
            if (requested.StartsWith("zh", StringComparison.OrdinalIgnoreCase) && s_availableLanguages.Contains("zh-Hans"))
            {
                return "zh-Hans";
            }

            // "de-AT" matches "de"; only follow the Windows culture this far when the language was not
            // requested explicitly, so an unknown "Language" value in config.json falls back to English
            if (automatic && requested.Length >= 2)
            {
                var twoLetter = requested.Substring(0, 2);
                var prefix = s_availableLanguages.FirstOrDefault(x =>
                    x.Equals(twoLetter, StringComparison.OrdinalIgnoreCase) ||
                    (x.Length > 2 && x.Substring(0, 2).Equals(twoLetter, StringComparison.OrdinalIgnoreCase)));
                if (prefix != null)
                {
                    return prefix;
                }
            }

            return ReferenceLanguage;
        }

        private static void Load(string language, Dictionary<string, string> target)
        {
            var resourceName = ResourcePrefix + language + ResourceSuffix;
            try
            {
                using var stream = typeof(Localizer).Assembly.GetManifestResourceStream(resourceName);
                if (stream == null)
                {
                    Logger.Error($"Language file {resourceName} was not found", null);
                    return;
                }

                using var document = JsonDocument.Parse(stream);
                foreach (var property in document.RootElement.EnumerateObject())
                {
                    if (property.Name == MetaKey)
                    {
                        if (property.Value.TryGetProperty("name", out var displayName))
                        {
                            s_languageNames[language] = displayName.GetString() ?? language;
                        }

                        continue;
                    }

                    target[property.Name] = property.Value.GetString() ?? string.Empty;
                }
            }
            catch (Exception e)
            {
                Logger.Error($"Unable to load language file {resourceName}", e);
            }

            s_languageNames.TryAdd(language, language);
        }
    }
}
