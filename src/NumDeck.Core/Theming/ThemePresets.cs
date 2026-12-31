using System;
using System.Collections.Generic;
using NumDeck.Core.Models;

namespace NumDeck.Core.Theming
{
    public sealed class ThemePreset
    {
        public ThemePreset(string key, string name, string description, string background, string surface, string accent, string text, int cornerRadius)
        {
            Key = key;
            Name = name;
            Description = description;
            Background = background;
            Surface = surface;
            Accent = accent;
            Text = text;
            CornerRadius = cornerRadius;
        }

        public string Key { get; }
        public string Name { get; }
        public string Description { get; }
        public string Background { get; }
        public string Surface { get; }
        public string Accent { get; }
        public string Text { get; }
        public int CornerRadius { get; }
        public bool IsLight => ColorUtil.IsLight(Background);
    }

    public static class ThemePresets
    {
        private static readonly ThemePreset[] PresetList =
        {
            new ThemePreset("midnight", "Midnight", "Deep navy with soft periwinkle", "#0B1020", "#121A2E", "#7C8CFF", "#F1F5FF", 16),
            new ThemePreset("graphite", "Graphite", "Charcoal with warm orange", "#111214", "#1A1C20", "#FB923C", "#F5F5F4", 16),
            new ThemePreset("ocean", "Ocean", "Dark teal with bright cyan", "#06191E", "#0C252C", "#22D3EE", "#ECFEFF", 16),
            new ThemePreset("forest", "Forest", "Deep green with fresh mint", "#0B1511", "#122019", "#4ADE80", "#EEF7F0", 16),
            new ThemePreset("blossom", "Blossom", "Plum night with soft pink", "#1A0F16", "#25161F", "#FB7185", "#FFF1F5", 16),
            new ThemePreset("daylight", "Daylight", "Clean light with indigo", "#F3F5FA", "#FFFFFF", "#4F46E5", "#131A2A", 16)
        };

        private static readonly Dictionary<string, ThemePreset> ByKey = BuildLookup();

        public static IReadOnlyList<ThemePreset> All => PresetList;

        public static ThemePreset? Find(string? key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            return ByKey.TryGetValue(key, out var preset) ? preset : null;
        }

        public static string PresetName(string? key)
        {
            return Find(key)?.Name ?? "Custom";
        }

        public static ThemeConfig CreateConfig(string key, int? cornerRadius = null)
        {
            var preset = Find(key) ?? PresetList[0];
            return new ThemeConfig
            {
                Preset = preset.Key,
                Background = preset.Background,
                Surface = preset.Surface,
                Accent = preset.Accent,
                Text = preset.Text,
                CornerRadius = Math.Clamp(cornerRadius ?? preset.CornerRadius, 6, 24)
            };
        }

        private static Dictionary<string, ThemePreset> BuildLookup()
        {
            var map = new Dictionary<string, ThemePreset>(StringComparer.OrdinalIgnoreCase);
            foreach (var preset in PresetList)
            {
                map[preset.Key] = preset;
            }
            return map;
        }
    }
}
