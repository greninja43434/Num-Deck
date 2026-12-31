using System.Collections.Generic;
using NumDeck.Core.Catalog;

namespace NumDeck.Core.Models
{
    public sealed class LayerConfig
    {
        public List<KeyBinding> Keys { get; set; } = new List<KeyBinding>();

        public LayerConfig Clone()
        {
            var copy = new LayerConfig();
            foreach (var key in Keys)
            {
                copy.Keys.Add(key.Clone());
            }
            return copy;
        }

        public KeyBinding? Find(string keyId)
        {
            foreach (var key in Keys)
            {
                if (key.KeyId == keyId)
                {
                    return key;
                }
            }
            return null;
        }
    }

    public sealed class ThemeConfig
    {
        public string Preset { get; set; } = "midnight";
        public string Background { get; set; } = "#0B1020";
        public string Surface { get; set; } = "#121A2E";
        public string Accent { get; set; } = "#7C8CFF";
        public string Text { get; set; } = "#F1F5FF";
        public int CornerRadius { get; set; } = 16;

        public ThemeConfig Clone()
        {
            return new ThemeConfig
            {
                Preset = Preset,
                Background = Background,
                Surface = Surface,
                Accent = Accent,
                Text = Text,
                CornerRadius = CornerRadius
            };
        }
    }

    public sealed class AppSettings
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion { get; set; } = CurrentSchemaVersion;
        public ThemeConfig Theme { get; set; } = new ThemeConfig();
        public bool CloseToTray { get; set; } = true;
        public bool StartWithWindows { get; set; } = true;
        public bool StartMinimized { get; set; } = true;
        public bool ShowToast { get; set; } = true;
        public LayerConfig NumLockOn { get; set; } = new LayerConfig();
        public LayerConfig NumLockOff { get; set; } = new LayerConfig();

        public LayerConfig GetLayer(bool numLockOn)
        {
            return numLockOn ? NumLockOn : NumLockOff;
        }

        public AppSettings Clone()
        {
            return new AppSettings
            {
                SchemaVersion = SchemaVersion,
                Theme = Theme?.Clone() ?? new ThemeConfig(),
                CloseToTray = CloseToTray,
                StartWithWindows = StartWithWindows,
                StartMinimized = StartMinimized,
                ShowToast = ShowToast,
                NumLockOn = NumLockOn?.Clone() ?? new LayerConfig(),
                NumLockOff = NumLockOff?.Clone() ?? new LayerConfig()
            };
        }
    }
}
