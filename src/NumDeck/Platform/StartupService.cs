using System;
using Microsoft.Win32;

namespace NumDeck.Platform
{
    /// <summary>Adds or removes the per-user Windows startup entry.</summary>
    public static class StartupService
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "NumDeck";

        public static bool SetEnabled(bool enabled, bool startMinimized)
        {
            try
            {
                if (!enabled)
                {
                    using var existing = Registry.CurrentUser.OpenSubKey(RunKey, true);
                    existing?.DeleteValue(ValueName, false);
                    return true;
                }

                var exe = Environment.ProcessPath;
                if (string.IsNullOrWhiteSpace(exe))
                {
                    return false;
                }
                using var key = Registry.CurrentUser.CreateSubKey(RunKey, true);
                if (key == null)
                {
                    return false;
                }
                var command = "\"" + exe + "\"" + (startMinimized ? " --minimized" : "");
                key.SetValue(ValueName, command, RegistryValueKind.String);
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("Startup", ex);
                return false;
            }
        }
    }
}
