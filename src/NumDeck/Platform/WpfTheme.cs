using System;
using System.Windows;
using System.Windows.Media;
using NumDeck.Core.Catalog;
using NumDeck.Core.Models;
using NumDeck.Core.Theming;

namespace NumDeck.Platform
{
    /// <summary>Pushes a ThemeConfig into WPF resources. Styles use DynamicResource, so they update live.</summary>
    public static class WpfTheme
    {
        public static ThemeConfig Current { get; private set; } = ThemePresets.CreateConfig("midnight");

        public static void Apply(ThemeConfig theme)
        {
            var normalized = ThemeDerivation.Normalize(theme);
            Current = normalized;
            var d = ThemeDerivation.Derive(normalized);
            var resources = Application.Current.Resources;

            Set(resources, "WindowBackgroundBrush", d.Background);
            Set(resources, "SidebarBrush", d.Sidebar);
            Set(resources, "SurfaceBrush", d.Surface);
            Set(resources, "SurfaceAltBrush", d.SurfaceAlt);
            Set(resources, "SurfaceElevatedBrush", d.SurfaceElevated);
            Set(resources, "SurfaceHoverBrush", d.SurfaceHover);
            Set(resources, "InputBrush", d.Input);
            Set(resources, "BorderBrush", d.Border);
            Set(resources, "BorderStrongBrush", d.BorderStrong);
            Set(resources, "TextPrimaryBrush", d.TextPrimary);
            Set(resources, "TextSecondaryBrush", d.TextSecondary);
            Set(resources, "TextMutedBrush", d.TextMuted);
            Set(resources, "AccentBrush", d.Accent);
            Set(resources, "AccentHoverBrush", d.AccentHover);
            Set(resources, "AccentPressedBrush", d.AccentPressed);
            Set(resources, "AccentSoftBrush", d.Accent, 0x2B);
            Set(resources, "AccentBorderBrush", d.Accent, 0x70);
            Set(resources, "TextOnAccentBrush", d.TextOnAccent);
            Set(resources, "TextOnDangerBrush", "#FFFFFF");
            Set(resources, "DangerBrush", d.Danger);
            Set(resources, "DangerSolidBrush", d.DangerSolid);
            Set(resources, "DangerSolidHoverBrush", d.DangerSolidHover);
            Set(resources, "DangerSoftBrush", d.Danger, 0x24);
            Set(resources, "DangerBorderBrush", d.Danger, 0x66);
            Set(resources, "SuccessBrush", d.Success);
            Set(resources, "SuccessSoftBrush", d.Success, 0x24);
            Set(resources, "WarningBrush", d.Warning);
            Set(resources, "SwitchOffBrush", d.SwitchOff);
            Set(resources, "ScrollThumbBrush", d.ScrollThumb);

            foreach (var color in TilePalette.All)
            {
                if (color.Hex == null)
                {
                    continue;
                }
                var suffix = char.ToUpperInvariant(color.Key[0]) + color.Key.Substring(1);
                Set(resources, "Tile" + suffix + "Brush", color.Hex);
                Set(resources, "Tile" + suffix + "SoftBrush", color.Hex, 0x30);
            }

            resources["CardCornerRadius"] = new CornerRadius(Math.Clamp(normalized.CornerRadius, 6, 24));
            resources["SmallCornerRadius"] = new CornerRadius(Math.Clamp(normalized.CornerRadius * 0.62, 7, 12));
            resources["TinyCornerRadius"] = new CornerRadius(Math.Clamp(normalized.CornerRadius * 0.42, 5, 8));
            resources["BadgeCornerRadius"] = new CornerRadius(Math.Clamp(normalized.CornerRadius * 0.7, 8, 12));
        }

        public static SolidColorBrush MakeBrush(string hex, byte alpha = 255)
        {
            var normalized = ColorUtil.NormalizeOrFallback(hex, "#000000");
            var (r, g, b) = ColorUtil.Parse(normalized);
            var brush = new SolidColorBrush(Color.FromArgb(alpha, (byte)r, (byte)g, (byte)b));
            brush.Freeze();
            return brush;
        }

        private static void Set(ResourceDictionary resources, string key, string hex, byte alpha = 255)
        {
            resources[key] = MakeBrush(hex, alpha);
        }
    }

    /// <summary>Resolves tile palette keys to brushes for the current theme.</summary>
    public static class TileBrushes
    {
        public static Brush Get(string? colorKey, bool soft)
        {
            var key = TilePalette.IsValid(colorKey) ? colorKey! : "accent";
            var resourceKey = key == "accent"
                ? (soft ? "AccentSoftBrush" : "AccentBrush")
                : "Tile" + char.ToUpperInvariant(key[0]) + key.Substring(1) + (soft ? "SoftBrush" : "Brush");
            return Application.Current?.TryFindResource(resourceKey) as Brush ?? Brushes.Transparent;
        }

        public static Brush GetSwatch(string? colorKey)
        {
            var color = TilePalette.Find(colorKey);
            if (color?.Hex != null)
            {
                return WpfTheme.MakeBrush(color.Hex);
            }
            return Application.Current?.TryFindResource("AccentBrush") as Brush ?? Brushes.Transparent;
        }
    }
}
