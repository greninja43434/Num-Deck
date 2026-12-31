using System;
using System.Globalization;

namespace NumDeck.Core.Theming
{
    /// <summary>Small, dependency-free color helpers used by themes and checks.</summary>
    public static class ColorUtil
    {
        public static bool TryNormalizeHex(string? input, out string hex)
        {
            hex = "";
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }
            var value = input.Trim();
            if (value.StartsWith("#"))
            {
                value = value.Substring(1);
            }
            if (value.Length == 3)
            {
                value = new string(new[] { value[0], value[0], value[1], value[1], value[2], value[2] });
            }
            if (value.Length != 6)
            {
                return false;
            }
            for (var i = 0; i < value.Length; i++)
            {
                if (!Uri.IsHexDigit(value[i]))
                {
                    return false;
                }
            }
            hex = "#" + value.ToUpperInvariant();
            return true;
        }

        public static string NormalizeOrFallback(string? input, string fallback)
        {
            if (TryNormalizeHex(input, out var normalized))
            {
                return normalized;
            }
            return TryNormalizeHex(fallback, out var fb) ? fb : "#000000";
        }

        public static (int R, int G, int B) Parse(string hex)
        {
            var normalized = NormalizeOrFallback(hex, "#000000");
            var r = int.Parse(normalized.Substring(1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            var g = int.Parse(normalized.Substring(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            var b = int.Parse(normalized.Substring(5, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return (r, g, b);
        }

        public static string ToHex(int r, int g, int b)
        {
            r = Math.Clamp(r, 0, 255);
            g = Math.Clamp(g, 0, 255);
            b = Math.Clamp(b, 0, 255);
            return $"#{r:X2}{g:X2}{b:X2}";
        }

        /// <summary>Blends color a toward color b. amount 0 returns a, amount 1 returns b.</summary>
        public static string Mix(string a, string b, double amount)
        {
            amount = Math.Clamp(amount, 0.0, 1.0);
            var ca = Parse(a);
            var cb = Parse(b);
            return ToHex(
                (int)Math.Round(ca.R + (cb.R - ca.R) * amount),
                (int)Math.Round(ca.G + (cb.G - ca.G) * amount),
                (int)Math.Round(ca.B + (cb.B - ca.B) * amount));
        }

        /// <summary>WCAG relative luminance, used to decide light or dark surfaces.</summary>
        public static double RelativeLuminance(string hex)
        {
            var c = Parse(hex);
            var r = Linear(c.R / 255.0);
            var g = Linear(c.G / 255.0);
            var b = Linear(c.B / 255.0);
            return 0.2126 * r + 0.7152 * g + 0.0722 * b;
        }

        public static bool IsLight(string hex)
        {
            return RelativeLuminance(hex) > 0.42;
        }

        /// <summary>Returns a dark or white text color with better contrast on the given background.</summary>
        public static string ContrastText(string backgroundHex)
        {
            return RelativeLuminance(backgroundHex) > 0.24 ? "#08101F" : "#FFFFFF";
        }

        private static double Linear(double channel)
        {
            return channel <= 0.03928 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
        }
    }
}
