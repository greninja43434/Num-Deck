using System.Collections.Generic;
using NumDeck.Core.Catalog;
using NumDeck.Core.Models;
using NumDeck.Core.Theming;

namespace NumDeck.Core.Defaults
{
    /// <summary>The deck that is ready to use on first launch.</summary>
    public static class DefaultSettings
    {
        public static AppSettings Create()
        {
            var preset = ThemePresets.Find("midnight") ?? ThemePresets.All[0];
            var settings = new AppSettings
            {
                Theme = ThemePresets.CreateConfig(preset.Key),
                NumLockOn = BuildNumbersLayer(),
                NumLockOff = BuildNavigationLayer()
            };
            return settings;
        }

        public static KeyBinding? CreateDefaultForKey(string keyId, bool numLockOn)
        {
            var layer = numLockOn ? BuildNumbersLayer() : BuildNavigationLayer();
            return layer.Find(keyId)?.Clone();
        }

        private static LayerConfig BuildNumbersLayer()
        {
            var layer = new LayerConfig();
            layer.Keys.AddRange(new[]
            {
                Url("num7", "YouTube", "play", "rose", "https://www.youtube.com"),
                Url("num8", "Google", "globe", "blue", "https://www.google.com"),
                Url("num9", "GitHub", "code", "violet", "https://github.com"),
                App("numDivide", "Explorer", "folder", "amber", "explorer.exe"),
                Sys("numMultiply", "Screenshot", "camera", "teal", SystemCommand.Screenshot),
                MediaBind("numSubtract", "Volume down", "volumeDown", "slate", MediaCommand.VolumeDown),
                MediaBind("numAdd", "Volume up", "volumeUp", "slate", MediaCommand.VolumeUp),
                ShowDesktopBind("num4", "Show desktop", "desktop", "teal"),
                MediaBind("num5", "Play / Pause", "play", "green", MediaCommand.PlayPause),
                CloseAllBind("num6", "Close all apps", "closeBox", "rose"),
                App("num1", "Calculator", "calculator", "amber", "calc.exe"),
                App("num2", "Notepad", "edit", "amber", "notepad.exe"),
                Sys("num3", "Task Manager", "activity", "orange", SystemCommand.TaskManager),
                MediaBind("num0", "Mute", "mute", "slate", MediaCommand.Mute),
                MediaBind("numDecimal", "Next track", "next", "green", MediaCommand.NextTrack),
                Sys("numEnter", "Lock PC", "lock", "violet", SystemCommand.Lock)
            });
            return layer;
        }

        private static LayerConfig BuildNavigationLayer()
        {
            var layer = new LayerConfig();
            layer.Keys.AddRange(new[]
            {
                ShowDesktopBind("num7", "Show desktop", "desktop", "teal"),
                MediaBind("num8", "Volume up", "volumeUp", "slate", MediaCommand.VolumeUp),
                Sys("num9", "Screenshot", "camera", "teal", SystemCommand.Screenshot),
                App("numDivide", "Settings", "settings", "blue", "ms-settings:"),
                Sys("numMultiply", "Terminal", "terminal", "amber", SystemCommand.Terminal),
                MediaBind("numSubtract", "Volume down", "volumeDown", "slate", MediaCommand.VolumeDown),
                MediaBind("numAdd", "Mute", "mute", "slate", MediaCommand.Mute),
                MediaBind("num4", "Previous track", "prev", "green", MediaCommand.PreviousTrack),
                MediaBind("num5", "Play / Pause", "play", "green", MediaCommand.PlayPause),
                MediaBind("num6", "Next track", "next", "green", MediaCommand.NextTrack),
                CloseAllBind("num1", "Close all apps", "closeBox", "rose"),
                App("num2", "Calculator", "calculator", "amber", "calc.exe"),
                Sys("num3", "Lock PC", "lock", "violet", SystemCommand.Lock),
                App("num0", "File Explorer", "folder", "amber", "explorer.exe"),
                Sys("numDecimal", "Task Manager", "activity", "orange", SystemCommand.TaskManager),
                Sys("numEnter", "Sleep", "moon", "violet", SystemCommand.Sleep)
            });
            return layer;
        }

        private static KeyBinding Base(string id, string label, string icon, string color, ActionConfig action)
        {
            return new KeyBinding { KeyId = id, Label = label, Icon = icon, Color = color, Action = action };
        }

        private static KeyBinding App(string id, string label, string icon, string color, string path)
            => Base(id, label, icon, color, new ActionConfig { Type = ActionType.OpenApp, Path = path });

        private static KeyBinding Url(string id, string label, string icon, string color, string url)
            => Base(id, label, icon, color, new ActionConfig { Type = ActionType.OpenUrl, Url = url });

        private static KeyBinding Sys(string id, string label, string icon, string color, SystemCommand system)
            => Base(id, label, icon, color, new ActionConfig { Type = ActionType.System, System = system });

        private static KeyBinding MediaBind(string id, string label, string icon, string color, MediaCommand media)
            => Base(id, label, icon, color, new ActionConfig { Type = ActionType.Media, Media = media });

        private static KeyBinding ShowDesktopBind(string id, string label, string icon, string color)
            => Base(id, label, icon, color, new ActionConfig { Type = ActionType.ShowDesktop });

        private static KeyBinding CloseAllBind(string id, string label, string icon, string color)
            => Base(id, label, icon, color, new ActionConfig { Type = ActionType.CloseAll, ForceClose = false });
    }
}
