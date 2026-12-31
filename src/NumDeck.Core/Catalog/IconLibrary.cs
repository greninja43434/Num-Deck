using System;
using System.Collections.Generic;

namespace NumDeck.Core.Catalog
{
    public sealed class IconDef
    {
        public IconDef(string key, string label, string pathData)
        {
            Key = key;
            Label = label;
            PathData = pathData;
        }

        public string Key { get; }
        public string Label { get; }
        public string PathData { get; }
    }

    /// <summary>
    /// Small stroke icons drawn on a 24x24 grid. Keeping them as path data avoids
    /// icon fonts and keeps every icon crisp at any size.
    /// </summary>
    public static class IconLibrary
    {
        private static readonly IconDef[] PickerDefinitions =
        {
            new IconDef("grid", "Keypad", "M4 4 H10 V10 H4 Z M14 4 H20 V10 H14 Z M4 14 H10 V20 H4 Z M14 14 H20 V20 H14 Z"),
            new IconDef("app", "App window", "M4 5 H20 V19 H4 Z M4 9 H20 M7 7 H7.01 M9.5 7 H9.51"),
            new IconDef("globe", "Website", "M12 3 A9 9 0 1 0 12 21 A9 9 0 1 0 12 3 M3 12 H21 M12 3 C8.5 7 8.5 17 12 21 M12 3 C15.5 7 15.5 17 12 21"),
            new IconDef("folder", "Folder", "M3 6.5 C3 5.7 3.7 5 4.5 5 H9 L11 7.5 H19.5 C20.3 7.5 21 8.2 21 9 V18 C21 18.8 20.3 19.5 19.5 19.5 H4.5 C3.7 19.5 3 18.8 3 18 Z"),
            new IconDef("download", "Downloads", "M12 4 V15 M7.5 10.5 L12 15 L16.5 10.5 M4 19.5 H20"),
            new IconDef("terminal", "Terminal", "M4 5 H20 V19 H4 Z M7.5 9.5 L10.5 12 L7.5 14.5 M12.5 14.5 H16.5"),
            new IconDef("code", "Code", "M8.5 8 L4.5 12 L8.5 16 M15.5 8 L19.5 12 L15.5 16 M13.5 5.5 L10.5 18.5"),
            new IconDef("desktop", "Desktop", "M3 4.5 H21 V16 H3 Z M9 20 H15 M12 16 V20"),
            new IconDef("closeBox", "Close all", "M4 6 H20 V18 H4 Z M9 9 L15 15 M15 9 L9 15"),
            new IconDef("lock", "Lock", "M6 11 H18 V20 H6 Z M8.5 11 V8 A3.5 3.5 0 0 1 15.5 8 V11"),
            new IconDef("power", "Power", "M12 3 V11 M17.5 7 A7.8 7.8 0 1 1 6.5 7"),
            new IconDef("restart", "Restart", "M20 11 A8 8 0 1 0 18 16.5 M20 5 V11 H14"),
            new IconDef("moon", "Sleep", "M20 14.5 A8.5 8.5 0 1 1 9.5 4 A8 8 0 0 0 20 14.5 Z"),
            new IconDef("logout", "Sign out", "M10 4 H5 V20 H10 M9 12 H21 M17 8 L21 12 L17 16"),
            new IconDef("camera", "Screenshot", "M4 8 H8 L10 5 H14 L16 8 H20 V19 H4 Z M12 10 A3.5 3.5 0 1 0 12 17 A3.5 3.5 0 1 0 12 10"),
            new IconDef("calculator", "Calculator", "M5 3.5 H19 V20.5 H5 Z M8 7 H16 V10 H8 Z M8.5 13.5 H8.51 M12 13.5 H12.01 M15.5 13.5 H15.51 M8.5 17 H8.51 M12 17 H12.01 M15.5 17 H15.51"),
            new IconDef("edit", "Notepad", "M5 4 H15 L19 8 V20 H5 Z M15 4 V8 H19 M8 12 H16 M8 16 H14"),
            new IconDef("settings", "Sliders", "M4 7 H20 M4 12 H20 M4 17 H20 M9 4.5 V9.5 M15 9.5 V14.5 M8 14.5 V19.5"),
            new IconDef("activity", "Activity", "M3 12 H7 L10 4 L14 20 L17 12 H21"),
            new IconDef("trash", "Trash", "M4 7 H20 M9 7 V4.5 H15 V7 M6.5 7 L7.5 20 H16.5 L17.5 7 M10 11 V16 M14 11 V16"),
            new IconDef("heart", "Heart", "M12 20 C4 15 3 9 6.5 6.5 C9 4.5 11 6 12 8 C13 6 15 4.5 17.5 6.5 C21 9 20 15 12 20 Z"),
            new IconDef("star", "Star", "M12 3 L14.8 8.8 L21 9.7 L16.5 14.1 L17.6 20.3 L12 17.3 L6.4 20.3 L7.5 14.1 L3 9.7 L9.2 8.8 Z"),
            new IconDef("music", "Music", "M9 18 V6 L19 4 V16 M9 18 A2.5 2.5 0 1 1 4 18 A2.5 2.5 0 1 1 9 18 M19 16 A2.5 2.5 0 1 1 14 16 A2.5 2.5 0 1 1 19 16"),
            new IconDef("play", "Play", "M8 5 L19 12 L8 19 Z"),
            new IconDef("pause", "Pause", "M8 5 V19 M16 5 V19"),
            new IconDef("next", "Next", "M6 5 L15 12 L6 19 Z M18 5 V19"),
            new IconDef("prev", "Previous", "M18 5 L9 12 L18 19 Z M6 5 V19"),
            new IconDef("volumeUp", "Volume up", "M4 9 H8 L13 5 V19 L8 15 H4 Z M16 9 C17 10 17 14 16 15 M18.5 7 C21 9.5 21 14.5 18.5 17"),
            new IconDef("volumeDown", "Volume down", "M4 9 H8 L13 5 V19 L8 15 H4 Z M16.5 9 C15.5 10 15.5 14 16.5 15"),
            new IconDef("mute", "Mute", "M4 9 H8 L13 5 V19 L8 15 H4 Z M16.5 9.5 L21 14.5 M21 9.5 L16.5 14.5"),
            new IconDef("mail", "Mail", "M3 6 H21 V18 H3 Z M3 7 L12 13 L21 7"),
            new IconDef("chat", "Chat", "M4 5 H20 V16 H10 L6 20 V16 H4 Z M8 9.5 H16 M8 12.5 H13"),
            new IconDef("bolt", "Quick action", "M13 3 L5 13.5 H11 L10 21 L19 10 H13 Z"),
            new IconDef("mic", "Microphone", "M12 4 A2.5 2.5 0 0 1 14.5 6.5 V12 A2.5 2.5 0 0 1 9.5 12 V6.5 A2.5 2.5 0 0 1 12 4 Z M6.5 11.5 A5.5 5.5 0 0 0 17.5 11.5 M12 17 V21 M8.5 21 H15.5"),
            new IconDef("image", "Image", "M4 5 H20 V19 H4 Z M4 16 L9 11 L13 15 L16 12 L20 16"),
            new IconDef("link", "Link", "M10 14 A4 4 0 0 0 15.5 14 L18.5 11 A4 4 0 0 0 13 5.5 L11.8 6.7 M14 10 A4 4 0 0 0 8.5 10 L5.5 13 A4 4 0 0 0 11 18.5 L12.2 17.3"),
            new IconDef("copy", "Copy", "M8 8 H20 V20 H8 Z M5 16 H4 V4 H16 V5"),
            new IconDef("shield", "Shield", "M12 3 L20 6 V12 C20 17 16.5 20.2 12 21.5 C7.5 20.2 4 17 4 12 V6 Z"),
            new IconDef("gamepad", "Game", "M7 8 H17 C19.5 8 21 10.5 21 13.5 C21 16.5 19.5 18.5 17.5 18.5 C16 18.5 15 17 13.5 17 H10.5 C9 17 8 18.5 6.5 18.5 C4.5 18.5 3 16.5 3 13.5 C3 10.5 4.5 8 7 8 Z M8 11 V15 M6 13 H10 M15.5 12 H15.51 M18 14 H18.01"),
            new IconDef("coffee", "Coffee", "M4 9 H16 V15 A4 4 0 0 1 12 19 H8 A4 4 0 0 1 4 15 Z M16 10 H18 A2.5 2.5 0 0 1 18 15 H16 M8 3.5 V6 M12 3.5 V6"),
            new IconDef("compass", "Compass", "M12 3 A9 9 0 1 0 12 21 A9 9 0 1 0 12 3 M15.5 8.5 L13.5 13.5 L8.5 15.5 L10.5 10.5 Z"),
            new IconDef("sparkles", "Sparkles", "M12 3 L13.8 9.2 L20 11 L13.8 12.8 L12 19 L10.2 12.8 L4 11 L10.2 9.2 Z M19 16 V20 M17 18 H21"),
            new IconDef("text", "Text", "M5 6 H19 M12 6 V19 M9 19 H15"),
            new IconDef("send", "Send", "M21 3 L3 10.5 L10 13 L13 20 Z M10 13 L21 3"),
            new IconDef("briefcase", "Work", "M4 8 H20 V19 H4 Z M9 8 V5.5 H15 V8 M4 12.5 C9 14.5 15 14.5 20 12.5 M12 12 V15"),
            new IconDef("bell", "Bell", "M6 16 V11 A6 6 0 0 1 18 11 V16 L20 18 H4 Z M10 21 H14")
        };

        private static readonly Dictionary<string, IconDef> Picker = BuildPicker();
        private static readonly Dictionary<string, string> UiPaths = new Dictionary<string, string>
        {
            ["winMin"] = "M5 12 H19",
            ["winMax"] = "M6 6 H18 V18 H6 Z",
            ["winRestore"] = "M8 8 H18 V18 H8 Z M6 16 V6 H16",
            ["winClose"] = "M6 6 L18 18 M18 6 L6 18",
            ["chevronDown"] = "M6 9 L12 15 L18 9",
            ["chevronRight"] = "M9 6 L15 12 L9 18",
            ["check"] = "M5 12.5 L10 17.5 L19 7",
            ["arrowRight"] = "M4 12 H20 M14 6 L20 12 L14 18",
            ["plus"] = "M12 5 V19 M5 12 H19",
            ["keyboard"] = "M3 6 H21 V18 H3 Z M6.5 10 H7 M10 10 H10.5 M13.5 10 H14 M17 10 H17.5 M7 14 H17",
            ["info"] = "M12 3 A9 9 0 1 0 12 21 A9 9 0 1 0 12 3 M12 11 V16 M12 8 H12.01",
            ["circle"] = "M12 4 A8 8 0 1 0 12 20 A8 8 0 1 0 12 4",
            ["stop"] = "M6 6 H18 V18 H6 Z"
        };

        public static IReadOnlyList<IconDef> PickerIcons => PickerDefinitions;

        public static bool IsValid(string? key)
        {
            return !string.IsNullOrEmpty(key) && Picker.ContainsKey(key);
        }

        /// <summary>Returns the path markup for an icon key, or the grid icon for unknown keys.</summary>
        public static string GetPathData(string? key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return Picker["grid"].PathData;
            }
            if (Picker.TryGetValue(key, out var def))
            {
                return def.PathData;
            }
            if (UiPaths.TryGetValue(key, out var ui))
            {
                return ui;
            }
            return Picker["grid"].PathData;
        }

        private static Dictionary<string, IconDef> BuildPicker()
        {
            var map = new Dictionary<string, IconDef>(StringComparer.OrdinalIgnoreCase);
            foreach (var def in PickerDefinitions)
            {
                map[def.Key] = def;
            }
            return map;
        }
    }
}
