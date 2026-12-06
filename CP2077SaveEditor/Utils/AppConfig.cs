using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CP2077SaveEditor.Utils
{
    /// <summary>
    /// Optional config.json in the working directory or next to the executable, e.g. { "Theme": 2 }.
    /// </summary>
    public static class AppConfig
    {
        private static readonly Dictionary<string, JsonElement> s_values = Load();

        /// <summary>
        /// Shows work in progress features. "EnableWIPFeatures": 1
        /// </summary>
        public static bool EnableWipFeatures => GetInt("EnableWIPFeatures") == 1;

        /// <summary>
        /// 0 follows Windows, 1 light, 2 dark. "Theme": 2
        /// </summary>
        public static int Theme => GetInt("Theme");

        /// <summary>
        /// Looks for a newer GitHub release on startup, on by default. "CheckForUpdates": 0 turns it off
        /// </summary>
        public static bool CheckForUpdates => GetInt("CheckForUpdates", 1) == 1;

        /// <summary>
        /// How many edits Ctrl+Z can undo, 10 by default. Each step keeps a copy of the save in memory (~4 MB). "UndoSteps": 0 turns it off
        /// </summary>
        public static int UndoSteps => GetInt("UndoSteps", 10);

        /// <summary>
        /// UI language, for example "en" or "zh-Hans". "auto" (the default) follows the Windows display language.
        /// "Language": "zh-Hans"
        /// </summary>
        public static string Language => GetString("Language");

        private static int GetInt(string key, int fallback = 0)
        {
            return s_values.TryGetValue(key, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
                ? number
                : fallback;
        }

        private static string GetString(string key)
        {
            return s_values.TryGetValue(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        }

        private static Dictionary<string, JsonElement> Load()
        {
            var path = new[] { Environment.CurrentDirectory, AppContext.BaseDirectory }
                .Select(x => Path.Combine(x, "config.json"))
                .FirstOrDefault(File.Exists);
            if (path == null)
            {
                return new(StringComparer.OrdinalIgnoreCase);
            }

            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                var values = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
                foreach (var property in document.RootElement.EnumerateObject())
                {
                    values[property.Name] = property.Value.Clone();
                }

                return values;
            }
            catch (Exception e)
            {
                Logger.Error($"Unable to read {path}", e);
                return new(StringComparer.OrdinalIgnoreCase);
            }
        }
    }
}
