# Localization

The editor ships with English and Simplified Chinese (`zh-Hans`). This document describes how the
UI strings are organized, how to add or improve a translation, and the rules that keep translations
from breaking the editor.

## How it works

- Every user facing string is looked up through `CP2077SaveEditor.Localization.Localizer`:

  ```csharp
  button.Text = Localizer.T("Main.LoadSave");
  label.Text = Localizer.T("Save.LoadFailed", path);
  ```

- The texts live in `CP2077SaveEditor/Localization/Lang/<language>.json`, as a flat JSON object:

  ```json
  {
    "_meta": { "language": "zh-Hans", "name": "简体中文" },
    "Main.LoadSave": "读取存档"
  }
  ```

- The files are embedded into the executable (`CP2077SaveEditor.csproj`), so a language can never be
  missing from a release.
- `en.json` is the **reference language**. A key that is missing from a translation falls back to
  English, and finally to the key itself, so a partially translated language never shows empty labels.
- The language is selected at startup, before any form is created:

  ```json
  { "Language": "zh-Hans" }
  ```

  in `config.json`. `"auto"` (or no value) follows the Windows display language: any `zh-*` culture
  uses `zh-Hans`, everything else uses English.

## Key naming

Keys are semantic, dot separated, and grouped by area:

```
<Area>.<Section>.<Element>
```

| Area         | Used for                                                        |
| ------------ | --------------------------------------------------------------- |
| `App`        | Window title, status bar, update check, unhandled error dialog  |
| `Common`     | Reusable button and dialog captions (`Common.Error`, `Common.Undo`) |
| `Menu`       | Sidebar page names (`Menu.Inventory`, `Menu.PlayerStats`, …)     |
| `Main`       | Main form buttons (`Main.LoadSave`, `Main.Save`, …)              |
| `Save`       | Loading, saving and undo related messages                        |
| `SaveBrowser`| The save list page                                               |
| `Inventory`, `Stats`, `Perks`, `Cyberware`, `Vehicles`, `QuestFacts`, `Appearance`, `Extras` | The matching editor page |

Rules:

- Names describe the **meaning**, not the English wording. `Save.UnsupportedGameVersion` survives
  rewording the English text; `Save.UnsupportedGameVersionMessage` does not.
- Reuse an existing key when the same text is shown in the same context. Do not create synonyms.
- Never key on the English text itself, and never reuse a key for a different meaning.

## What can and cannot be translated

Translatable:

- Labels, buttons, tooltips, column headers, dialog titles and messages, status bar texts.
- The descriptive part of file dialog filters, while keeping the extension:
  `"Cyberpunk 2077 Save File|*.dat"` → `"赛博朋克2077 存档文件|*.dat"`.

**Not translatable** (translating these breaks the editor):

- Embedded resource names such as `Perks`, `Cyberware`, `ItemClasses` (`Properties.Resources.*`).
  They are identifiers, not display text. Use a `Menu.*` key for the sidebar label instead.
- Archive data keys, enum names, JSON property names and RED4 class names
  (`Items.money`, `GameConstantStatModifierData`, `lifePath`, …).
- Enum values that are written back to the save (`Female`/`Male` for body gender, the stat modifier
  types `Addition`/`Constant`/…). If the user has to see them, add a display mapping in code first.
- Save metadata values shown in the save browser (`lifePath`, `bodyGender`, `buildPatch`); they come
  from the game data.
- File paths, file names (`sav.dat`, `metadata.9.json`, `kraken.dll`), log messages, and the
  developer facing `Logger` texts.
- Perk tier names `Novice`/`Adept`/`Expert`/`Master` and perk attribute names
  `Body`/`Reflexes`/`Intelligence`/`Cool`/`TechnicalAbility`/`Espionage` in `PerksControl`: they are
  matched against the bundled `Perks.json`. Their `*Control` display labels are already translated.

## Translation rules

- Keep every `{0}`, `{1}`, … placeholder, including the index. The test suite fails the build if a
  placeholder is missing or renumbered.
- Keep leading/trailing spaces when the string is concatenated with a value, and keep line breaks
  (`\r\n`) that structure a dialog.
- Keep product and library names untranslated: `CyberCAT-SimpleGUI`, `kraken.dll`,
  `Appearance Change Unlocker`, `Relic`, `Nexus`, `Phantom Liberty` → use the official localized game
  name where one exists (`往日之影`), otherwise keep English.
- Use the language's own punctuation. Chinese uses full width punctuation (`，。：（）`) and does not
  put spaces between sentences; English keeps a space after punctuation.
- Prefer short texts: several controls are fixed size (`AutoSize = false`). If a translation is much
  longer than the English original, check the layout in the running editor.
- The `_meta.name` value is the native name of the language, shown by the editor.

## Adding a language

1. Copy `Localization/Lang/en.json` to `Localization/Lang/<language code>.json`, for example
   `de.json` or `pt-BR.json`. Use a BCP 47 code.
2. Set `_meta.language` to the code and `_meta.name` to the native language name.
3. Translate every value. Do not remove, add or rename keys.
4. Run the tests (see below). They verify that keys, placeholders and non-empty values match English.
5. Start the editor and set `"Language": "<code>"` in `config.json`, then check the main window, the
   save browser and each page for clipped or broken layout.
6. Update the supported languages in the `README.md` overview.

## Migrating a new hard-coded string

When adding a feature:

1. Pick a key following the naming rules above and add it to **all** language files (at minimum
   `en.json` and `zh-Hans.json`). Keep both files sorted alphabetically by key.
2. Replace the literal in the code with `Localizer.T("<key>")` and pass values via parameters
   instead of string concatenation:

   ```csharp
   // Before
   MessageBox.Show($"Failed to load save: {path}", "Error");
   // After
   MessageBox.Show(Localizer.T("Save.LoadFailed", path), Localizer.T("Common.Error"));
   ```

3. For forms created in the WinForms designer, replace the generated `.Text = "…"` line with a
   `Localizer.T("…")` call. Note that re-generating the designer file overrides this, so re-apply
   it after using the designer.
4. For controls that are built in code (`new Button { Text = "…" }`), use `Localizer.T` directly.

## Tests

`CP2077SaveEditor.Tests/LocalizationTests.cs` checks that:

- every language defines exactly the keys of `en.json` (no missing, no unknown keys),
- no value is empty or whitespace,
- format placeholders match English,
- an unknown language falls back to English and an unknown key falls back to the key.

Run them with:

```
dotnet test CP2077SaveEditor.Tests/CP2077SaveEditor.Tests.csproj -p:Platform=x64
```

The `".NET 10 SDK"` workflow (`.github/workflows/build.yml`) runs the same tests on every push, so a
broken translation file is caught before a release.

## Migration status

Migrated (uses `Localizer.T`, no hard-coded UI text left):

- `Program.cs`
- `Views/MainForm.cs`, `Views/MainForm.Designer.cs`
- `Views/Controls/SaveBrowserControl.cs`
- Sidebar menu labels (from `IGameControl.GameControlName` through the `Menu.*` keys)

Still to migrate (tracked for the next commits):

- `Views/Controls/InventoryControl.cs` (+ designer)
- `Views/Controls/PlayerStatsControl.cs` (+ designer)
- `Views/Controls/PerksControl.cs`, `CyberwareControl.cs`, `VehiclesControl.cs`,
  `QuestFactsControl.cs`, `ExtrasControl.cs`, `AppearanceControl.cs` (+ designers)
- `Views/AddItem.cs`, `AddFact.cs`, `AddStat.cs`, `ItemDetails.cs`, `ModNodeDetails.cs`,
  `StatDetails.cs`, `StatsForm.cs`, `AdvancedAppearanceDialog.cs`, `WrongDefaultDialog.cs`,
  `CraftingComponentsDialog.cs` (+ designers)
- `Utils/UpdateChecker.cs`, `Utils/SaveFileHelper.cs` and mod support messages

## Known limitations

- The language is applied at startup; changing `Language` in `config.json` requires restarting the
  editor.
- Item, vehicle and perk **names** come from the bundled game data (`DisplayNames.json`,
  `Perks.json`) and are shown in English (Portuguese and English in-game names are supported through
  `ResourceHelper`). Translating item names is out of scope for this localization layer.
