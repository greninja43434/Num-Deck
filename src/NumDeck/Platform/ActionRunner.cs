using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using NumDeck.Core.Catalog;
using NumDeck.Core.Models;

namespace NumDeck.Platform
{
    /// <summary>Runs key actions one at a time on a background thread so the keyboard hook never blocks.</summary>
    public sealed class ActionRunner : IDisposable
    {
        private readonly BlockingCollection<KeyBinding> _queue = new BlockingCollection<KeyBinding>(new ConcurrentQueue<KeyBinding>());
        private readonly Thread _worker;
        private int _disposed;

        public ActionRunner()
        {
            _worker = new Thread(WorkerLoop)
            {
                IsBackground = true,
                Name = "Num Deck Actions"
            };
            _worker.Start();
        }

        /// <summary>Raised on the worker thread just before an action runs.</summary>
        public event Action<KeyBinding>? ActionStarted;

        public void Enqueue(KeyBinding binding)
        {
            if (binding == null || Volatile.Read(ref _disposed) != 0)
            {
                return;
            }
            try
            {
                if (!_queue.IsAddingCompleted)
                {
                    _queue.Add(binding);
                }
            }
            catch (InvalidOperationException)
            {
                // The queue is completing or already disposed.
            }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
            {
                return;
            }
            try
            {
                _queue.CompleteAdding();
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private void WorkerLoop()
        {
            try
            {
                foreach (var binding in _queue.GetConsumingEnumerable())
                {
                    try
                    {
                        ActionStarted?.Invoke(binding);
                        Execute(binding.Action);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("Action " + binding.KeyId + " (" + binding.Action?.Type + ")", ex);
                    }
                }
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private static void Execute(ActionConfig? action)
        {
            if (action == null)
            {
                return;
            }
            switch (action.Type)
            {
                case ActionType.None:
                    return;
                case ActionType.OpenApp:
                    OpenApp(action);
                    return;
                case ActionType.OpenFolder:
                    OpenFolder(action);
                    return;
                case ActionType.OpenUrl:
                    OpenUrl(action);
                    return;
                case ActionType.RunCommand:
                    RunCommand(action);
                    return;
                case ActionType.CloseAll:
                    CloseAllApps(action.ForceClose);
                    return;
                case ActionType.ShowDesktop:
                    NativeMethods.SendHotkey(HotkeyModifiers.Windows, 0x44, false); // Win + D
                    return;
                case ActionType.Media:
                    RunMedia(action.Media);
                    return;
                case ActionType.Hotkey:
                    HotkeySender.Send(action.Modifiers, action.HotkeyKey);
                    return;
                case ActionType.TypeText:
                    NativeMethods.SendUnicodeText(action.Text);
                    return;
                case ActionType.System:
                    RunSystem(action.System);
                    return;
            }
        }

        private static void OpenApp(ActionConfig action)
        {
            var target = ExpandPath(action.Path);
            if (string.IsNullOrWhiteSpace(target))
            {
                return;
            }

            var psi = new ProcessStartInfo
            {
                FileName = target,
                UseShellExecute = true
            };
            if (!string.IsNullOrWhiteSpace(action.Arguments))
            {
                psi.Arguments = Environment.ExpandEnvironmentVariables(action.Arguments.Trim());
            }
            if (action.RunAsAdmin)
            {
                psi.Verb = "runas";
            }
            if (Path.IsPathRooted(target) && File.Exists(target))
            {
                var folder = Path.GetDirectoryName(target);
                if (!string.IsNullOrEmpty(folder))
                {
                    psi.WorkingDirectory = folder;
                }
            }
            Process.Start(psi);
        }

        private static void OpenFolder(ActionConfig action)
        {
            var raw = ExpandPath(action.Path);
            string arguments;
            if (string.IsNullOrWhiteSpace(raw))
            {
                arguments = "";
            }
            else if (raw.StartsWith("shell:", StringComparison.OrdinalIgnoreCase) || raw.StartsWith("::", StringComparison.Ordinal))
            {
                arguments = raw;
            }
            else
            {
                arguments = "\"" + raw + "\"";
            }
            var psi = new ProcessStartInfo("explorer.exe", arguments) { UseShellExecute = true };
            Process.Start(psi);
        }

        private static void OpenUrl(ActionConfig action)
        {
            var url = action.Url?.Trim() ?? "";
            if (url.Length == 0)
            {
                return;
            }
            if (!url.Contains("://") && !url.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private static void RunCommand(ActionConfig action)
        {
            var command = action.Command?.Trim() ?? "";
            if (command.Length == 0)
            {
                return;
            }
            var arguments = "/s /c \"" + command + "\"";
            if (action.RunAsAdmin)
            {
                Process.Start(new ProcessStartInfo("cmd.exe", "/c " + command)
                {
                    UseShellExecute = true,
                    Verb = "runas"
                });
            }
            else
            {
                Process.Start(new ProcessStartInfo("cmd.exe", arguments)
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                });
            }
        }

        private static void RunMedia(MediaCommand media)
        {
            switch (media)
            {
                case MediaCommand.PlayPause:
                    NativeMethods.SendKeyPress(0xB3, true);
                    break;
                case MediaCommand.NextTrack:
                    NativeMethods.SendKeyPress(0xB0, true);
                    break;
                case MediaCommand.PreviousTrack:
                    NativeMethods.SendKeyPress(0xB1, true);
                    break;
                case MediaCommand.Stop:
                    NativeMethods.SendKeyPress(0xB2, true);
                    break;
                case MediaCommand.VolumeUp:
                    for (var i = 0; i < 3; i++) NativeMethods.SendKeyPress(0xAF, true);
                    break;
                case MediaCommand.VolumeDown:
                    for (var i = 0; i < 3; i++) NativeMethods.SendKeyPress(0xAE, true);
                    break;
                case MediaCommand.Mute:
                    NativeMethods.SendKeyPress(0xAD, true);
                    break;
            }
        }

        private static void RunSystem(SystemCommand command)
        {
            switch (command)
            {
                case SystemCommand.Lock:
                    NativeMethods.LockWorkStation();
                    break;
                case SystemCommand.Sleep:
                    NativeMethods.SetSuspendState(false, false, false);
                    break;
                case SystemCommand.ShutDown:
                    StartDetached("shutdown.exe", "/s /t 0");
                    break;
                case SystemCommand.Restart:
                    StartDetached("shutdown.exe", "/r /t 0");
                    break;
                case SystemCommand.SignOut:
                    StartDetached("shutdown.exe", "/l");
                    break;
                case SystemCommand.TaskManager:
                    StartShell("taskmgr.exe");
                    break;
                case SystemCommand.Screenshot:
                    StartShell("ms-screenclip:");
                    break;
                case SystemCommand.WindowsSettings:
                    StartShell("ms-settings:");
                    break;
                case SystemCommand.Terminal:
                    if (!TryStartShell("wt.exe"))
                    {
                        TryStartShell("cmd.exe");
                    }
                    break;
            }
        }

        private static void StartDetached(string fileName, string arguments)
        {
            Process.Start(new ProcessStartInfo(fileName, arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }

        private static void StartShell(string target)
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }

        private static bool TryStartShell(string target)
        {
            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string ExpandPath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return "";
            }
            var value = Environment.ExpandEnvironmentVariables(path.Trim());
            if (value.Length >= 2 &&
                ((value[0] == '"' && value[value.Length - 1] == '"') ||
                 (value[0] == '\'' && value[value.Length - 1] == '\'')))
            {
                value = value.Substring(1, value.Length - 2).Trim();
            }
            return value;
        }

        private static readonly HashSet<string> IgnoredWindowClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "Windows.UI.Core.CoreWindow",
            "MultitaskingViewFrame", "ForegroundStaging", "XamlExplorerHostIslandWindow",
            "TopLevelWindowForOverflowXamlIsland", "Shell_InputSwitchTopLevelWindow", "Shell_RequestViewHost",
            "TaskListThumbnailWnd", "DV2ControlHost"
        };

        private static readonly HashSet<string> ForceKillSkip = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "explorer", "ApplicationFrameHost", "ShellExperienceHost", "StartMenuExperienceHost", "SearchHost", "SearchApp",
            "TextInputHost", "LockApp", "System", "Idle", "Registry", "Memory Compression", "dwm", "csrss", "winlogon",
            "wininit", "services", "lsass", "smss", "svchost", "RuntimeBroker", "sihost", "taskhostw", "ctfmon",
            "fontdrvhost", "Widgets", "WidgetService", "SecurityHealthService", "MsMpEng"
        };

        /// <summary>Asks every visible app window to close. Num Deck itself is always skipped.</summary>
        private static void CloseAllApps(bool force)
        {
            var ownPid = (uint)Environment.ProcessId;
            var handles = new List<IntPtr>();

            NativeMethods.EnumWindows((hwnd, _) =>
            {
                try
                {
                    if (!NativeMethods.IsWindowVisible(hwnd))
                    {
                        return true;
                    }
                    if (NativeMethods.GetWindow(hwnd, NativeMethods.GW_OWNER) != IntPtr.Zero)
                    {
                        return true;
                    }
                    var className = new StringBuilder(256);
                    if (NativeMethods.GetClassName(hwnd, className, className.Capacity) > 0 &&
                        IgnoredWindowClasses.Contains(className.ToString()))
                    {
                        return true;
                    }
                    var exStyle = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GWL_EXSTYLE).ToInt64();
                    if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0)
                    {
                        return true;
                    }
                    NativeMethods.GetWindowThreadProcessId(hwnd, out var pid);
                    if (pid == 0 || pid == ownPid)
                    {
                        return true;
                    }
                    handles.Add(hwnd);
                }
                catch
                {
                    // Keep enumerating other windows.
                }
                return true;
            }, IntPtr.Zero);

            foreach (var hwnd in handles)
            {
                NativeMethods.PostMessage(hwnd, NativeMethods.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            }

            if (!force || handles.Count == 0)
            {
                return;
            }

            Thread.Sleep(1500);
            foreach (var hwnd in handles)
            {
                try
                {
                    if (!NativeMethods.IsWindow(hwnd) || !NativeMethods.IsWindowVisible(hwnd))
                    {
                        continue;
                    }
                    NativeMethods.GetWindowThreadProcessId(hwnd, out var pid);
                    if (pid == 0 || pid == ownPid)
                    {
                        continue;
                    }
                    using var process = Process.GetProcessById((int)pid);
                    if (process.HasExited || ForceKillSkip.Contains(process.ProcessName))
                    {
                        continue;
                    }
                    process.Kill();
                }
                catch
                {
                    // A process that already closed or cannot be stopped is fine.
                }
            }
        }
    }
}
