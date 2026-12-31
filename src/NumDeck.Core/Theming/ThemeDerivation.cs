using System;
using NumDeck.Core.Models;

namespace NumDeck.Core.Theming
{
    /// <summary>All colors the UI needs, derived from just five theme values.</summary>
    public sealed class DerivedTheme
    {
        public bool IsLight { get; set; }
        public string Background { get; set; } = "";
        public string Sidebar { get; set; } = "";
        public string Surface { get; set; } = "";
        public string SurfaceAlt { get; set; } = "";
        public string SurfaceElevated { get; set; } = "";
        public string SurfaceHover { get; set; } = "";
        public string Input { get; set; } = "";
        public string Border { get; set; } = "";
        public string BorderStrong { get; set; } = "";
        public string TextPrimary { get; set; } = "";
        public string TextSecondary { get; set; } = "";
        public string TextMuted { get; set; } = "";
        public string Accent { get; set; } = "";
        public string AccentHover { get; set; } = "";
        public string AccentPressed { get; set; } = "";
        public string TextOnAccent { get; set; } = "";
        public string Danger { get; set; } = "";
        public string DangerSolid { get; set; } = "";
        public string DangerSolidHover { get; set; } = "";
        public string Success { get; set; } = "";
        public string Warning { get; set; } = "";
        public string SwitchOff { get; set; } = "";
        public string ScrollThumb { get; set; } = "";
    }

    public static class ThemeDerivation
    {
        public static ThemeConfig Normalize(ThemeConfig? input)
        {
            var fallback = ThemePresets.CreateConfig("midnight");
            if (input == null)
            {
                return fallback;
            }
            var preset = ThemePresets.Find(input.Preset);
            var normalized = new ThemeConfig
            {
                Preset = preset?.Key ?? "custom",
                Background = ColorUtil.NormalizeOrFallback(input.Background, preset?.Background ?? fallback.Background),
                Surface = ColorUtil.NormalizeOrFallback(input.Surface, preset?.Surface ?? fallback.Surface),
                Accent = ColorUtil.NormalizeOrFallback(input.Accent, preset?.Accent ?? fallback.Accent),
                Text = ColorUtil.NormalizeOrFallback(input.Text, preset?.Text ?? fallback.Text),
                CornerRadius = Math.Clamp(input.CornerRadius, 6, 24)
            };
            return normalized;
        }

        public static DerivedTheme Derive(ThemeConfig? input)
        {
            var theme = Normalize(input);
            var bg = theme.Background;
            var surface = theme.Surface;
            var accent = theme.Accent;
            var text = theme.Text;
            var isLight = ColorUtil.IsLight(bg);

            return new DerivedTheme
            {
                IsLight = isLight,
                Background = bg,
                Sidebar = isLight ? ColorUtil.Mix(bg, text, 0.035) : ColorUtil.Mix(bg, "#000000", 0.25),
                Surface = surface,
                SurfaceAlt = ColorUtil.Mix(surface, text, 0.055),
                SurfaceElevated = ColorUtil.Mix(surface, text, 0.028),
                SurfaceHover = ColorUtil.Mix(ColorUtil.Mix(surface, text, 0.055), text, 0.055),
                Input = ColorUtil.Mix(surface, bg, isLight ? 0.55 : 0.40),
                Border = ColorUtil.Mix(surface, text, 0.14),
                BorderStrong = ColorUtil.Mix(surface, text, 0.25),
                TextPrimary = text,
                TextSecondary = ColorUtil.Mix(text, bg, 0.16),
                TextMuted = ColorUtil.Mix(text, bg, 0.42),
                Accent = accent,
                AccentHover = isLight ? ColorUtil.Mix(accent, "#000000", 0.10) : ColorUtil.Mix(accent, "#FFFFFF", 0.12),
                AccentPressed = ColorUtil.Mix(accent, "#000000", 0.18),
                TextOnAccent = ColorUtil.ContrastText(accent),
                Danger = isLight ? "#DC2626" : "#F87171",
                DangerSolid = isLight ? "#DC2626" : "#EF4444",
                DangerSolidHover = isLight ? "#B91C1C" : "#DC2626",
                Success = isLight ? "#059669" : "#34D399",
                Warning = isLight ? "#D97706" : "#FBBF24",
                SwitchOff = ColorUtil.Mix(ColorUtil.Mix(surface, text, 0.055), text, 0.22),
                ScrollThumb = ColorUtil.Mix(ColorUtil.Mix(surface, text, 0.055), text, 0.26)
            };
        }
    }
}
