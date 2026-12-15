using System;
using System.Globalization;
using System.Windows.Media;

namespace WpfShell
{
    /// <summary>Colour helpers for the HUD personalisation options.</summary>
    public static class HudColors
    {
        public const string DefaultText = "#E5E7EB";
        public const string DefaultBackground = "#111827";

        public static Color Parse(string hex, Color fallback)
        {
            Color? parsed = TryParse(hex);
            return parsed ?? fallback;
        }

        public static Color? TryParse(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return null;
            string value = hex.Trim();
            if (value.StartsWith("#", StringComparison.Ordinal)) value = value.Substring(1);
            if (value.Length == 3) value = "" + value[0] + value[0] + value[1] + value[1] + value[2] + value[2];
            if (value.Length != 6) return null;
            int rgb;
            if (!int.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out rgb)) return null;
            return Color.FromRgb((byte)((rgb >> 16) & 0xFF), (byte)((rgb >> 8) & 0xFF), (byte)(rgb & 0xFF));
        }

        /// <summary>Normalises user input to "#RRGGBB", or returns null when it is not a colour.</summary>
        public static string Normalize(string hex)
        {
            Color? parsed = TryParse(hex);
            if (!parsed.HasValue) return null;
            return ToHex(parsed.Value);
        }

        public static string ToHex(Color c)
        {
            return "#" + c.R.ToString("X2", CultureInfo.InvariantCulture) + c.G.ToString("X2", CultureInfo.InvariantCulture) + c.B.ToString("X2", CultureInfo.InvariantCulture);
        }

        /// <summary>Blends the text colour toward the background: 100 = full text colour, 0 = background.</summary>
        public static Color Mix(Color text, Color background, int depthPercent)
        {
            double w = Math.Max(0, Math.Min(100, depthPercent)) / 100.0;
            return Color.FromRgb(
                (byte)Math.Round(text.R * w + background.R * (1 - w)),
                (byte)Math.Round(text.G * w + background.G * (1 - w)),
                (byte)Math.Round(text.B * w + background.B * (1 - w)));
        }

        public static bool IsDark(Color c)
        {
            double luminance = (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;
            return luminance < 0.5;
        }

        /// <summary>Near-white chrome text on dark backgrounds, near-black on light ones.</summary>
        public static Color ReadableOn(Color background)
        {
            return IsDark(background) ? Color.FromRgb(243, 244, 246) : Color.FromRgb(17, 24, 39);
        }
    }
}
