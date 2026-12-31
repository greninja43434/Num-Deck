using System;
using System.Collections.Generic;
using System.IO;
using NumDeck.Core.Models;

namespace NumDeck.Core.Catalog
{
    /// <summary>Labels, defaults, and dropdown choices for every action type.</summary>
    public static class ActionCatalog
    {
        private static readonly SelectOption[] TypeOptionList =
        {
            new SelectOption("OpenApp", "Open app or file", "Launch a program, document, or shortcut."),
            new SelectOption("OpenFolder", "Open folder", "Open a folder in File Explorer."),
            new SelectOption("OpenUrl", "Open website", "Open a web link in your default browser."),
            new SelectOption("RunCommand", "Run a command", "Run a command line in the background."),
            new SelectOption("CloseAll", "Close all apps", "Ask every open app to close."),
            new SelectOption("ShowDesktop", "Show desktop", "Jump to your wallpaper; run again to return."),
            new SelectOption("Media", "Media control", "Play, skip, adjust volume, or mute."),
            new SelectOption("Hotkey", "Send hotkey", "Send a key combination such as Ctrl + C."),
            new SelectOption("TypeText", "Type text", "Type a snippet into the active app."),
            new SelectOption("System", "System action", "Lock, sleep, screenshot, tools, and more."),
            new SelectOption("None", "Do nothing (pass through)", "Leave this key as its normal numpad key.")
        };

        private static readonly SelectOption[] MediaOptionList =
        {
            new SelectOption("PlayPause", "Play / Pause"),
            new SelectOption("NextTrack", "Next track"),
            new SelectOption("PreviousTrack", "Previous track"),
            new SelectOption("Stop", "Stop"),
            new SelectOption("VolumeUp", "Volume up"),
            new SelectOption("VolumeDown", "Volume down"),
            new SelectOption("Mute", "Mute")
        };

        private static readonly SelectOption[] SystemOptionList =
        {
            new SelectOption("Lock", "Lock PC"),
            new SelectOption("Sleep", "Sleep"),
            new SelectOption("ShutDown", "Shut down"),
            new SelectOption("Restart", "Restart"),
            new SelectOption("SignOut", "Sign out"),
            new SelectOption("TaskManager", "Task Manager"),
            new SelectOption("Screenshot", "Take a screenshot"),
            new SelectOption("WindowsSettings", "Windows Settings"),
            new SelectOption("Terminal", "Terminal")
        };

        private static readonly Dictionary<string, string> CategoryLabels = new Dictionary<string, string>
        {
            ["None"] = "Pass-through",
            ["OpenApp"] = "App",
            ["OpenFolder"] = "Folder",
            ["OpenUrl"] = "Website",
            ["RunCommand"] = "Command",
            ["CloseAll"] = "Close apps",
            ["ShowDesktop"] = "Desktop",
            ["Media"] = "Media",
            ["Hotkey"] = "Hotkey",
            ["TypeText"] = "Text",
            ["System"] = "System"
        };

        public static IReadOnlyList<SelectOption> ActionTypeOptions => TypeOptionList;
        public static IReadOnlyList<SelectOption> MediaOptions => MediaOptionList;
        public static IReadOnlyList<SelectOption> SystemOptions => SystemOptionList;

        public static ActionType ParseActionType(string? value)
        {
            return Enum.TryParse<ActionType>(value, true, out var parsed) ? parsed : ActionType.None;
        }

        public static MediaCommand ParseMedia(string? value)
        {
            return Enum.TryParse<MediaCommand>(value, true, out var parsed) ? parsed : MediaCommand.PlayPause;
        }

        public static SystemCommand ParseSystem(string? value)
        {
            return Enum.TryParse<SystemCommand>(value, true, out var parsed) ? parsed : SystemCommand.Lock;
        }

        public static string CategoryLabel(ActionType type)
        {
            return CategoryLabels.TryGetValue(type.ToString(), out var label) ? label : "Action";
        }

        public static string MediaLabel(MediaCommand media)
        {
            switch (media)
            {
                case MediaCommand.PlayPause: return "Play / Pause";
                case MediaCommand.NextTrack: return "Next track";
                case MediaCommand.PreviousTrack: return "Previous track";
                case MediaCommand.Stop: return "Stop";
                case MediaCommand.VolumeUp: return "Volume up";
                case MediaCommand.VolumeDown: return "Volume down";
                case MediaCommand.Mute: return "Mute";
                default: return "Media";
            }
        }

        public static string SystemLabel(SystemCommand system)
        {
            switch (system)
            {
                case SystemCommand.Lock: return "Lock PC";
                case SystemCommand.Sleep: return "Sleep";
                case SystemCommand.ShutDown: return "Shut down";
                case SystemCommand.Restart: return "Restart";
                case SystemCommand.SignOut: return "Sign out";
                case SystemCommand.TaskManager: return "Task Manager";
                case SystemCommand.Screenshot: return "Screenshot";
                case SystemCommand.WindowsSettings: return "Settings";
                case SystemCommand.Terminal: return "Terminal";
                default: return "System";
            }
        }

        /// <summary>The best automatic label for a key when the label field is empty.</summary>
        public static string AutoLabel(ActionConfig action)
        {
            switch (action.Type)
            {
                case ActionType.OpenApp:
                    return FileStem(action.Path) ?? "Open app";
                case ActionType.OpenFolder:
                    return FolderStem(action.Path) ?? "Open folder";
                case ActionType.OpenUrl:
                    return UrlStem(action.Url) ?? "Open website";
                case ActionType.RunCommand:
                    return "Run command";
                case ActionType.CloseAll:
                    return "Close all apps";
                case ActionType.ShowDesktop:
                    return "Show desktop";
                case ActionType.Media:
                    return MediaLabel(action.Media);
                case ActionType.Hotkey:
                    return HotkeyCatalog.Format(action.Modifiers, action.HotkeyKey);
                case ActionType.TypeText:
                    return "Type text";
                case ActionType.System:
                    return SystemLabel(action.System);
                case ActionType.None:
                default:
                    return "Pass through";
            }
        }

        public static string DisplayLabel(KeyBinding binding)
        {
            return string.IsNullOrWhiteSpace(binding.Label) ? AutoLabel(binding.Action) : binding.Label.Trim();
        }

        public static string DefaultIcon(ActionConfig action)
        {
            switch (action.Type)
            {
                case ActionType.OpenApp: return "app";
                case ActionType.OpenFolder: return "folder";
                case ActionType.OpenUrl: return "globe";
                case ActionType.RunCommand: return "terminal";
                case ActionType.CloseAll: return "closeBox";
                case ActionType.ShowDesktop: return "desktop";
                case ActionType.Hotkey: return "bolt";
                case ActionType.TypeText: return "text";
                case ActionType.None: return "grid";
                case ActionType.Media:
                    switch (action.Media)
                    {
                        case MediaCommand.NextTrack: return "next";
                        case MediaCommand.PreviousTrack: return "prev";
                        case MediaCommand.Stop: return "stop";
                        case MediaCommand.VolumeUp: return "volumeUp";
                        case MediaCommand.VolumeDown: return "volumeDown";
                        case MediaCommand.Mute: return "mute";
                        default: return "play";
                    }
                case ActionType.System:
                    switch (action.System)
                    {
                        case SystemCommand.Lock: return "lock";
                        case SystemCommand.Sleep: return "moon";
                        case SystemCommand.ShutDown: return "power";
                        case SystemCommand.Restart: return "restart";
                        case SystemCommand.SignOut: return "logout";
                        case SystemCommand.TaskManager: return "activity";
                        case SystemCommand.Screenshot: return "camera";
                        case SystemCommand.WindowsSettings: return "settings";
                        case SystemCommand.Terminal: return "terminal";
                        default: return "bolt";
                    }
                default:
                    return "grid";
            }
        }

        private static string? FileStem(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }
            var cleaned = path.Trim().Trim('"');
            string name;
            try
            {
                name = Path.GetFileName(cleaned);
            }
            catch (ArgumentException)
            {
                name = cleaned;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }
            var dot = name.LastIndexOf('.');
            if (dot > 0)
            {
                name = name.Substring(0, dot);
            }
            switch (name.ToLowerInvariant())
            {
                case "calc": return "Calculator";
                case "notepad": return "Notepad";
                case "explorer": return "File Explorer";
                case "wt": return "Terminal";
                case "cmd": return "Command Prompt";
                case "msedge": return "Microsoft Edge";
                case "chrome": return "Google Chrome";
                case "firefox": return "Firefox";
                case "code": return "VS Code";
                case "spotify": return "Spotify";
                case "discord": return "Discord";
                default: return Capitalize(name);
            }
        }

        private static string? FolderStem(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }
            var cleaned = path.Trim().Trim('"');
            if (cleaned.StartsWith("shell:", StringComparison.OrdinalIgnoreCase))
            {
                var part = cleaned.Substring(6).TrimEnd('\\', '/');
                var cut = part.LastIndexOf('\\');
                if (cut >= 0)
                {
                    part = part.Substring(cut + 1);
                }
                return string.IsNullOrWhiteSpace(part) ? "Open folder" : CleanFolderName(part);
            }
            var trimmed = cleaned.TrimEnd('\\', '/');
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return null;
            }
            var slash = trimmed.LastIndexOfAny(new[] { '\\', '/' });
            var name = slash >= 0 ? trimmed.Substring(slash + 1) : trimmed;
            return string.IsNullOrWhiteSpace(name) || name.EndsWith(":") ? "Open folder" : CleanFolderName(name);
        }

        private static string CleanFolderName(string name)
        {
            if (name.Equals("My Pictures", StringComparison.OrdinalIgnoreCase)) return "Pictures";
            if (name.Equals("My Music", StringComparison.OrdinalIgnoreCase)) return "Music";
            if (name.Equals("My Video", StringComparison.OrdinalIgnoreCase)) return "Videos";
            return Capitalize(name);
        }

        private static string? UrlStem(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }
            var cleaned = url.Trim();
            if (!cleaned.Contains("://"))
            {
                cleaned = "https://" + cleaned;
            }
            if (Uri.TryCreate(cleaned, UriKind.Absolute, out var uri) && !string.IsNullOrEmpty(uri.Host))
            {
                var host = uri.Host;
                if (host.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
                {
                    host = host.Substring(4);
                }
                if (host.Equals("youtube.com", StringComparison.OrdinalIgnoreCase)) return "YouTube";
                if (host.Equals("github.com", StringComparison.OrdinalIgnoreCase)) return "GitHub";
                if (host.Equals("google.com", StringComparison.OrdinalIgnoreCase)) return "Google";
                if (host.Equals("gmail.com", StringComparison.OrdinalIgnoreCase)) return "Gmail";
                return Capitalize(host);
            }
            return null;
        }

        private static string Capitalize(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            return char.ToUpperInvariant(text[0]) + text.Substring(1);
        }
    }
}
