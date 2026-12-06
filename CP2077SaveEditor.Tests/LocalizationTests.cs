using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using CP2077SaveEditor.Localization;
using Xunit;

namespace CP2077SaveEditor.Tests
{
    /// <summary>
    /// Guards the translation files: every language must define the same keys as English, with the same
    /// format placeholders, so a missing or mistyped translation can't reach a release.
    /// See docs/LOCALIZATION.md.
    /// </summary>
    public class LocalizationTests
    {
        private const string ResourcePrefix = "CP2077SaveEditor.Localization.Lang.";

        public static IEnumerable<object[]> Languages()
        {
            foreach (var language in DiscoverLanguages())
            {
                yield return new object[] { language };
            }
        }

        [Fact]
        public void ReferenceLanguageIsAvailable()
        {
            Assert.Contains(Localizer.ReferenceLanguage, DiscoverLanguages());
        }

        [Theory]
        [MemberData(nameof(Languages))]
        public void TranslationDefinesTheSameKeysAsEnglish(string language)
        {
            var reference = LoadLanguage(Localizer.ReferenceLanguage);
            var translation = LoadLanguage(language);

            var missing = reference.Keys.Except(translation.Keys).OrderBy(x => x).ToList();
            var unknown = translation.Keys.Except(reference.Keys).OrderBy(x => x).ToList();

            Assert.True(missing.Count == 0, $"{language} is missing keys: {string.Join(", ", missing)}");
            Assert.True(unknown.Count == 0, $"{language} has keys that are not in en.json: {string.Join(", ", unknown)}");
        }

        [Theory]
        [MemberData(nameof(Languages))]
        public void TranslationHasNoEmptyValues(string language)
        {
            var empty = LoadLanguage(language).Where(x => string.IsNullOrWhiteSpace(x.Value)).Select(x => x.Key).OrderBy(x => x).ToList();
            Assert.True(empty.Count == 0, $"{language} has empty translations: {string.Join(", ", empty)}");
        }

        [Theory]
        [MemberData(nameof(Languages))]
        public void TranslationKeepsFormatPlaceholders(string language)
        {
            var reference = LoadLanguage(Localizer.ReferenceLanguage);
            var translation = LoadLanguage(language);

            foreach (var (key, english) in reference)
            {
                if (!translation.TryGetValue(key, out var translated))
                {
                    continue; // Reported by TranslationDefinesTheSameKeysAsEnglish
                }

                var expected = Placeholders(english);
                var actual = Placeholders(translated);
                Assert.True(expected.SetEquals(actual),
                    $"{language} \"{key}\" placeholders differ: expected {{{string.Join(",", expected)}}}, got {{{string.Join(",", actual)}}}");
            }
        }

        [Fact]
        public void TranslatorReturnsTranslatedText()
        {
            Localizer.Initialize("zh-Hans");

            Assert.Equal("zh-Hans", Localizer.CurrentLanguage);
            Assert.Equal("读取存档", Localizer.T("Main.LoadSave"));
            Assert.Equal("读取存档失败：测试", Localizer.T("Save.LoadFailed", "测试"));
        }

        [Fact]
        public void UnknownLanguageFallsBackToEnglish()
        {
            Localizer.Initialize("xx-Unknown");

            Assert.Equal(Localizer.ReferenceLanguage, Localizer.CurrentLanguage);
            Assert.Equal("Load Save", Localizer.T("Main.LoadSave"));
        }

        [Fact]
        public void UnknownKeyReturnsTheKey()
        {
            Localizer.Initialize("en");

            Assert.Equal("No.Such.Key", Localizer.T("No.Such.Key"));
        }

        private static HashSet<char> Placeholders(string text) =>
            Regex.Matches(text, @"\{(\d+)\}").Select(x => x.Groups[1].Value[0]).ToHashSet();

        private static List<string> DiscoverLanguages()
        {
            return typeof(Localizer).Assembly.GetManifestResourceNames()
                .Where(x => x.StartsWith(ResourcePrefix, StringComparison.Ordinal) && x.EndsWith(".json", StringComparison.Ordinal))
                .Select(x => x.Substring(ResourcePrefix.Length, x.Length - ResourcePrefix.Length - ".json".Length))
                .OrderBy(x => x)
                .ToList();
        }

        private static Dictionary<string, string> LoadLanguage(string language)
        {
            var assembly = typeof(Localizer).Assembly;
            using var stream = assembly.GetManifestResourceStream(ResourcePrefix + language + ".json");
            Assert.NotNull(stream);

            using var document = JsonDocument.Parse(stream!);
            return document.RootElement.EnumerateObject()
                .Where(x => x.Name != "_meta")
                .ToDictionary(x => x.Name, x => x.Value.GetString() ?? "");
        }
    }
}
