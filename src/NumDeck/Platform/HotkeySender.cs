using System;
using System.IO;
using System.Text;
using NumDeck.Core.Models;

namespace NumDeck.Platform
{
    internal static class Log
    {
        private static readonly object Gate = new object();
        private static string? _logPath;

        public static string LogPath
        {
            get
            {
                if (_logPath == null)
                {
                    var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Num Deck");
                    _logPath = Path.Combine(dir, "numdeck.log");
                }
                return _logPath;
            }
        }

        public static void Error(string area, Exception exception)
        {
            Write(area + ": " + exception.GetType().Name + ": " + exception.Message);
        }

        public static void Write(string message)
        {
            try
            {
                lock (Gate)
                {
                    var dir = Path.GetDirectoryName(LogPath);
                    if (!string.IsNullOrEmpty(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }
                    var info = new FileInfo(LogPath);
                    if (info.Exists && info.Length > 256 * 1024)
                    {
                        File.Delete(LogPath);
                    }
                    File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + message + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch
            {
                // Logging must never break the deck.
            }
        }
    }

    /// <summary>Turns catalog key names into virtual-key codes for SendInput.</summary>
    internal static class HotkeySender
    {
        public static bool TryGetKey(string? key, out int virtualKey, out bool extended)
        {
            virtualKey = 0;
            extended = false;
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }
            if (key.Length == 1)
            {
                var c = key[0];
                if (c >= 'A' && c <= 'Z')
                {
                    virtualKey = c;
                    return true;
                }
                if (c >= '0' && c <= '9')
                {
                    virtualKey = c;
                    return true;
                }
            }
            if (key.Length >= 2 && key[0] == 'F' && int.TryParse(key.Substring(1), out var fn) && fn >= 1 && fn <= 24)
            {
                virtualKey = 0x70 + (fn - 1);
                return true;
            }

            switch (key)
            {
                case "Enter": virtualKey = 0x0D; return true;
                case "Tab": virtualKey = 0x09; return true;
                case "Escape": virtualKey = 0x1B; return true;
                case "Space": virtualKey = 0x20; return true;
                case "Backspace": virtualKey = 0x08; return true;
                case "Delete": virtualKey = 0x2E; extended = true; return true;
                case "Insert": virtualKey = 0x2D; extended = true; return true;
                case "Home": virtualKey = 0x24; extended = true; return true;
                case "End": virtualKey = 0x23; extended = true; return true;
                case "PageUp": virtualKey = 0x21; extended = true; return true;
                case "PageDown": virtualKey = 0x22; extended = true; return true;
                case "Up": virtualKey = 0x26; extended = true; return true;
                case "Down": virtualKey = 0x28; extended = true; return true;
                case "Left": virtualKey = 0x25; extended = true; return true;
                case "Right": virtualKey = 0x27; extended = true; return true;
                case "PrintScreen": virtualKey = 0x2C; extended = true; return true;
                case "Minus": virtualKey = 0xBD; return true;
                case "Equals": virtualKey = 0xBB; return true;
                case "Comma": virtualKey = 0xBC; return true;
                case "Period": virtualKey = 0xBE; return true;
                case "Slash": virtualKey = 0xBF; return true;
                default: return false;
            }
        }

        public static void Send(HotkeyModifiers modifiers, string? key)
        {
            if (TryGetKey(key, out var vk, out var extended))
            {
                NativeMethods.SendHotkey(modifiers, vk, extended);
            }
        }
    }
}
