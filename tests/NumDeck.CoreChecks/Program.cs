using System.Globalization;
using System.Text.Json;
using NumDeck.Core.Catalog;
using NumDeck.Core.Defaults;
using NumDeck.Core.Models;
using NumDeck.Core.Storage;
using NumDeck.Core.Theming;

var failures = new List<string>();
var checks = 0;

void Check(bool condition, string message)
{
    checks++;
    if (!condition)
    {
        failures.Add(message);
    }
}

void CheckEqual(string expected, string actual, string message)
{
    checks++;
    if (expected != actual)
    {
        failures.Add($"{message}: expected '{expected}', got '{actual}'");
    }
}

// 1. Numpad layout and scan-code separation
Check(NumpadLayout.ActionKeys.Count == 16, "There must be 16 remappable keys");
Check(NumpadLayout.ActionKeys.Select(k => k.Id).Distinct().Count() == 16, "Key IDs must be unique");
Check(NumpadLayout.ActionKeys.Select(k => k.ScanCode | (k.Extended ? 0x100 : 0)).Distinct().Count() == 16, "Key signatures must be unique");
CheckEqual("num7", NumpadLayout.IdFromScan(0x47, false) ?? "null", "Numpad 7 (non-extended) maps to num7");
CheckEqual("null", NumpadLayout.IdFromScan(0x47, true) ?? "null", "Dedicated Home (extended 0x47) must be ignored");
CheckEqual("null", NumpadLayout.IdFromScan(0x48, true) ?? "null", "Dedicated Up arrow must be ignored");
CheckEqual("null", NumpadLayout.IdFromScan(0x35, false) ?? "null", "Top-row slash (non-extended 0x35) must be ignored");
CheckEqual("numDivide", NumpadLayout.IdFromScan(0x35, true) ?? "null", "Numpad slash (extended 0x35) maps to numDivide");
CheckEqual("null", NumpadLayout.IdFromScan(0x1C, false) ?? "null", "Main Enter (non-extended 0x1C) must be ignored");
CheckEqual("numEnter", NumpadLayout.IdFromScan(0x1C, true) ?? "null", "Numpad Enter (extended 0x1C) maps to numEnter");
CheckEqual("num0", NumpadLayout.IdFromScan(0x52, false) ?? "null", "Numpad 0/Insert maps to num0");
CheckEqual("null", NumpadLayout.IdFromScan(0x52, true) ?? "null", "Dedicated Insert (extended 0x52) must be ignored");
foreach (var def in NumpadLayout.ActionKeys)
{
    CheckEqual(def.Id, NumpadLayout.IdFromScan(def.ScanCode, def.Extended) ?? "null", "Scan round-trip for " + def.Id);
    CheckEqual("null", NumpadLayout.IdFromScan(def.ScanCode, !def.Extended) ?? "null", "Wrong extended flag is ignored for " + def.Id);
}

// 2. Defaults
var defaults = DefaultSettings.Create();
Check(defaults.NumLockOn.Keys.Count == 16, "Numbers layer has 16 keys");
Check(defaults.NumLockOff.Keys.Count == 16, "Navigation layer has 16 keys");
foreach (var layer in new[] { defaults.NumLockOn, defaults.NumLockOff })
{
    foreach (var binding in layer.Keys)
    {
        Check(binding.Action.Type != ActionType.None, $"Default key {binding.KeyId} should do something");
        Check(IconLibrary.IsValid(binding.Icon), $"Default icon for {binding.KeyId} must exist");
        Check(TilePalette.IsValid(binding.Color), $"Default color for {binding.KeyId} must exist");
        Check(!string.IsNullOrWhiteSpace(binding.Label), $"Default label for {binding.KeyId} must not be empty");
        CheckEqual(binding.Label, ActionCatalog.DisplayLabel(binding), $"Default label for {binding.KeyId} matches action");
    }
}

// 3. Settings JSON round trip and normalization
var store = new SettingsStore(Path.Combine(Path.GetTempPath(), "numdeck-checks-" + Guid.NewGuid().ToString("N")));
var tiny = new AppSettings
{
    ShowToast = false,
    NumLockOn = new LayerConfig { Keys = { new KeyBinding { KeyId = "num7", Label = "Custom", Icon = "rocket", Color = "nope", Action = new ActionConfig { Type = ActionType.OpenUrl, Url = "example.com" } } } },
    NumLockOff = null!,
    Theme = new ThemeConfig { Preset = "custom", Background = "bad", Surface = "#fff", Accent = "7c8cff", Text = "#123456", CornerRadius = 999 }
};
var normalized = SettingsNormalizer.Normalize(tiny);
Check(normalized.NumLockOn.Keys.Count == 16, "Normalize completes missing keys");
Check(normalized.NumLockOff.Keys.Count == 16, "Normalize replaces a null layer");
CheckEqual("example.com", normalized.NumLockOn.Find("num7")?.Action.Url ?? "", "Normalize keeps URL");
CheckEqual("globe", normalized.NumLockOn.Find("num7")?.Icon ?? "", "Unknown icon falls back to the action default");
CheckEqual("accent", normalized.NumLockOn.Find("num7")?.Color ?? "", "Unknown color falls back to accent");
CheckEqual("#FFFFFF", normalized.Theme.Surface, "Short hex expands");
CheckEqual("#7C8CFF", normalized.Theme.Accent, "Hex without hash normalizes");
CheckEqual("custom", normalized.Theme.Preset, "Invalid preset becomes custom");
Check(normalized.Theme.CornerRadius == 24, "Corner radius clamps to 24");
Check(!normalized.ShowToast, "Normalize keeps behavior flags");
Check(store.Save(normalized), "Save settings succeeds");
var loaded = store.Load();
Check(loaded.NumLockOn.Keys.Count == 16, "Load returns all keys");
CheckEqual("Custom", loaded.NumLockOn.Find("num7")?.Label ?? "", "Load keeps label");
Check(!loaded.ShowToast, "Load keeps flags");
File.WriteAllText(store.SettingsPath, "{ this is not json");
var recovered = store.Load();
Check(store.LoadWarning != null, "Broken settings report a warning");
Check(recovered.NumLockOn.Keys.Count == 16, "Broken settings recover to defaults");
Check(Directory.GetFiles(store.SettingsDirectory, "settings.broken-*.json").Length == 1, "Broken file is backed up");
var exportPath = Path.Combine(store.SettingsDirectory, "export.numdeck.json");
Check(store.Export(defaults, exportPath), "Export succeeds");
Check(store.TryImport(exportPath, out var imported, out _), "Import succeeds");
Check(imported != null && imported.NumLockOff.Keys.Count == 16, "Import returns a full setup");
File.WriteAllText(exportPath, "not json");
Check(!store.TryImport(exportPath, out _, out var importError) && importError.Length > 0, "Bad import reports a clear error");
Directory.Delete(store.SettingsDirectory, true);

// 4. Clone independence
var clone = defaults.Clone();
clone.NumLockOn.Keys[0].Label = "Changed";
clone.NumLockOn.Keys[0].Action.Url = "https://changed";
Check(defaults.NumLockOn.Keys[0].Label != "Changed", "Clone does not share labels");
Check(defaults.NumLockOn.Keys[0].Action.Url != "https://changed", "Clone does not share actions");

// 5. Themes and color helpers
Check(ThemePresets.All.Count >= 6, "At least six themes exist");
foreach (var preset in ThemePresets.All)
{
    var cfg = ThemePresets.CreateConfig(preset.Key);
    CheckEqual(preset.Background, cfg.Background, $"{preset.Key} background");
    var derived = ThemeDerivation.Derive(cfg);
    foreach (var hex in new[] { derived.Background, derived.Sidebar, derived.Surface, derived.SurfaceAlt, derived.SurfaceElevated, derived.SurfaceHover, derived.Input, derived.Border, derived.BorderStrong, derived.TextPrimary, derived.TextSecondary, derived.TextMuted, derived.Accent, derived.AccentHover, derived.AccentPressed, derived.TextOnAccent, derived.Danger, derived.DangerSolid, derived.Success, derived.SwitchOff, derived.ScrollThumb })
    {
        Check(ColorUtil.TryNormalizeHex(hex, out _), $"{preset.Key} derived color {hex} must be valid hex");
    }
    var detail = ThemeDerivation.Normalize(new ThemeConfig { Preset = "custom", Background = "oops", Surface = "oops", Accent = "oops", Text = "oops", CornerRadius = 1 });
    Check(detail.CornerRadius == 6, "Normalized theme clamps corner radius");
}
Check(ColorUtil.TryNormalizeHex("#abc", out var shortHex) && shortHex == "#AABBCC", "3-digit hex expands");
Check(!ColorUtil.TryNormalizeHex("#12345", out _), "5-digit hex is rejected");
Check(!ColorUtil.TryNormalizeHex("zzzzzz", out _), "Non-hex is rejected");
CheckEqual("#FFFFFF", ColorUtil.ContrastText("#0B1020"), "Dark accents get white text");
CheckEqual("#08101F", ColorUtil.ContrastText("#22D3EE"), "Bright accents get dark text");
Check(ThemeDerivation.Derive(ThemePresets.CreateConfig("daylight")).IsLight, "Daylight is a light theme");
Check(!ThemeDerivation.Derive(ThemePresets.CreateConfig("midnight")).IsLight, "Midnight is a dark theme");

// 6. Icons and path markup
Check(IconLibrary.PickerIcons.Count >= 36, "At least 36 picker icons exist");
Check(IconLibrary.PickerIcons.Select(i => i.Key).Distinct().Count() == IconLibrary.PickerIcons.Count, "Icon keys must be unique");
var validators = IconLibrary.PickerIcons.Select(i => (i.Key, i.PathData))
    .Concat(new[]
    {
        ("winMin", IconLibrary.GetPathData("winMin")), ("winMax", IconLibrary.GetPathData("winMax")),
        ("winRestore", IconLibrary.GetPathData("winRestore")), ("winClose", IconLibrary.GetPathData("winClose")),
        ("chevronDown", IconLibrary.GetPathData("chevronDown")), ("chevronRight", IconLibrary.GetPathData("chevronRight")),
        ("check", IconLibrary.GetPathData("check")), ("arrowRight", IconLibrary.GetPathData("arrowRight")),
        ("plus", IconLibrary.GetPathData("plus")), ("keyboard", IconLibrary.GetPathData("keyboard")),
        ("info", IconLibrary.GetPathData("info")), ("circle", IconLibrary.GetPathData("circle")),
        ("stop", IconLibrary.GetPathData("stop"))
    });
foreach (var (key, data) in validators)
{
    var error = PathMarkupValidator.Validate(data);
    Check(error == null, $"Icon '{key}' path error: {error}");
}

// 7. Catalog helpers
CheckEqual("Ctrl + Shift + C", HotkeyCatalog.Format(HotkeyModifiers.Control | HotkeyModifiers.Shift, "C"), "Hotkey formatting");
CheckEqual("Win + D", HotkeyCatalog.Format(HotkeyModifiers.Windows, "D"), "Windows hotkey formatting");
Check(HotkeyCatalog.IsValidKey("F12"), "F12 is a valid hotkey");
Check(!HotkeyCatalog.IsValidKey("Rocket"), "Unknown hotkey is rejected");
CheckEqual("YouTube", ActionCatalog.AutoLabel(new ActionConfig { Type = ActionType.OpenUrl, Url = "https://www.youtube.com/watch?v=1" }), "YouTube auto label");
CheckEqual("Downloads", ActionCatalog.AutoLabel(new ActionConfig { Type = ActionType.OpenFolder, Path = "shell:Downloads" }), "Folder auto label uses the shell folder name");
CheckEqual("Calculator", ActionCatalog.AutoLabel(new ActionConfig { Type = ActionType.OpenApp, Path = "calc.exe" }), "App auto label");
CheckEqual("Play / Pause", ActionCatalog.AutoLabel(new ActionConfig { Type = ActionType.Media, Media = MediaCommand.PlayPause }), "Media auto label");
Check(ActionCatalog.ActionTypeOptions.Count == 11, "All 11 action types are listed");
Check(ActionCatalog.MediaOptions.Count == 7, "All 7 media commands are listed");
Check(ActionCatalog.SystemOptions.Count == 9, "All 9 system actions are listed");
Check(TilePalette.All.Count == 10, "10 tile colors are listed");

// 8. JSON enum strings stay readable
var json = JsonSerializer.Serialize(defaults, SettingsStore.JsonOptions);
Check(json.Contains("\"openUrl\"", StringComparison.OrdinalIgnoreCase) || json.Contains("\"OpenUrl\"", StringComparison.OrdinalIgnoreCase), "JSON stores action types as names");
Check(json.Contains("\"numLockOn\"", StringComparison.Ordinal), "JSON uses camelCase properties");

Console.WriteLine($"Ran {checks} checks.");
if (failures.Count > 0)
{
    Console.WriteLine($"FAILED: {failures.Count}");
    foreach (var failure in failures)
    {
        Console.WriteLine(" - " + failure);
    }
    return 1;
}
Console.WriteLine("All core checks passed.");
return 0;

internal static class PathMarkupValidator
{
    private static readonly HashSet<char> Commands = new("MmZzLlHhVvCcSsQqTtAa");

    public static string? Validate(string? data)
    {
        if (string.IsNullOrWhiteSpace(data))
        {
            return "empty path";
        }

        var tokens = Tokenize(data);
        var i = 0;
        var command = '\0';
        var started = false;

        while (i < tokens.Count)
        {
            var token = tokens[i];
            if (token.Length == 1 && Commands.Contains(token[0]))
            {
                command = token[0];
                i++;
                if (command == 'Z' || command == 'z')
                {
                    continue;
                }
                if (command == 'M' || command == 'm')
                {
                    started = true;
                }
                if (!started)
                {
                    return "path does not start with M";
                }
            }
            else if (command == '\0')
            {
                return $"number '{token}' before any command";
            }

            var upper = char.ToUpperInvariant(command);
            if (upper == 'Z')
            {
                return $"unexpected number '{token}' after Z";
            }

            var count = upper switch
            {
                'M' or 'L' or 'T' => 2,
                'H' or 'V' => 1,
                'C' => 6,
                'S' or 'Q' => 4,
                'A' => 7,
                _ => 0
            };

            if (i + count > tokens.Count)
            {
                return $"not enough numbers for {command}";
            }

            for (var k = 0; k < count; k++)
            {
                if (tokens[i + k].Length == 1 && Commands.Contains(tokens[i + k][0]))
                {
                    return $"missing number for {command}";
                }
                if (!double.TryParse(tokens[i + k], NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || double.IsNaN(number) || double.IsInfinity(number))
                {
                    return $"bad number '{tokens[i + k]}' for {command}";
                }
                if (upper == 'A' && (k == 3 || k == 4) && number != 0 && number != 1)
                {
                    return $"arc flag must be 0 or 1 for {command}";
                }
            }

            i += count;
            if (upper == 'M')
            {
                command = command == 'M' ? 'L' : 'l';
            }
        }

        if (!started)
        {
            return "no starting M command";
        }
        return null;
    }

    private static List<string> Tokenize(string data)
    {
        var tokens = new List<string>();
        var i = 0;
        while (i < data.Length)
        {
            var c = data[i];
            if (char.IsWhiteSpace(c) || c == ',')
            {
                i++;
                continue;
            }
            if (Commands.Contains(c))
            {
                tokens.Add(c.ToString());
                i++;
                continue;
            }
            var start = i;
            if (c == '+' || c == '-')
            {
                i++;
            }
            var dots = 0;
            while (i < data.Length && (char.IsDigit(data[i]) || data[i] == '.'))
            {
                if (data[i] == '.')
                {
                    dots++;
                }
                i++;
            }
            if (i == start || (i == start + 1 && (c == '+' || c == '-')) || dots > 1)
            {
                tokens.Add("?" + data.Substring(start, Math.Max(1, i - start)));
                i = Math.Max(i, start + 1);
            }
            else
            {
                tokens.Add(data.Substring(start, i - start));
            }
        }
        return tokens;
    }
}
