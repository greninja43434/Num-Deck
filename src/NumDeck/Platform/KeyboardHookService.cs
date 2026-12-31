using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using NumDeck.Core.Catalog;
using NumDeck.Core.Models;

namespace NumDeck.Platform
{
    /// <summary>
    /// Low-level keyboard hook that captures only numpad keys (by scan code) and
    /// leaves the top number row, dedicated navigation cluster, and modifier combos alone.
    /// </summary>
    public sealed class KeyboardHookService : IDisposable
    {
        private readonly ActionRunner _runner;
        private readonly NativeMethods.LowLevelKeyboardProc _callback;
        private readonly bool[] _pressed = new bool[512];
        private IntPtr _hook;
        private volatile Dictionary<int, KeyBinding> _onMap = new Dictionary<int, KeyBinding>();
        private volatile Dictionary<int, KeyBinding> _offMap = new Dictionary<int, KeyBinding>();
        private volatile bool _enabled = true;
        private int _loggedError;

        public KeyboardHookService(ActionRunner runner)
        {
            _runner = runner;
            _callback = HookCallback;
        }

        public bool IsInstalled => _hook != IntPtr.Zero;
        public string? InstallError { get; private set; }

        public void UpdateMappings(AppSettings settings)
        {
            _onMap = BuildMap(settings.NumLockOn);
            _offMap = BuildMap(settings.NumLockOff);
        }

        public void SetEnabled(bool enabled)
        {
            _enabled = enabled;
        }

        public bool Install()
        {
            if (_hook != IntPtr.Zero)
            {
                return true;
            }
            _hook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _callback, NativeMethods.GetModuleHandle(null), 0);
            if (_hook == IntPtr.Zero)
            {
                var code = Marshal.GetLastWin32Error();
                InstallError = new Win32Exception(code).Message;
                Log.Write("Keyboard hook install failed (" + code + "): " + InstallError);
                return false;
            }
            InstallError = null;
            return true;
        }

        public void Dispose()
        {
            if (_hook != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_hook);
                _hook = IntPtr.Zero;
            }
        }

        private static Dictionary<int, KeyBinding> BuildMap(LayerConfig layer)
        {
            var map = new Dictionary<int, KeyBinding>();
            foreach (var binding in layer.Keys)
            {
                if (binding.Action == null || binding.Action.Type == ActionType.None)
                {
                    continue; // Pass-through keys keep their normal numpad behavior.
                }
                var def = NumpadLayout.Find(binding.KeyId);
                if (def == null)
                {
                    continue;
                }
                // Clone so the worker reads a stable snapshot while the editor changes settings.
                map[def.ScanCode | (def.Extended ? 0x100 : 0)] = binding.Clone();
            }
            return map;
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                try
                {
                    var info = Marshal.PtrToStructure<NativeMethods.KBDLLHOOKSTRUCT>(lParam);
                    if ((info.flags & NativeMethods.LLKHF_INJECTED) == 0)
                    {
                        var scan = (int)(info.scanCode & 0xFF);
                        var extended = (info.flags & NativeMethods.LLKHF_EXTENDED) != 0;
                        var id = scan | (extended ? 0x100 : 0);
                        var message = wParam.ToInt32();
                        var isDown = message == NativeMethods.WM_KEYDOWN || message == NativeMethods.WM_SYSKEYDOWN;
                        var isUp = message == NativeMethods.WM_KEYUP || message == NativeMethods.WM_SYSKEYUP;

                        if (isDown)
                        {
                            if (_pressed[id])
                            {
                                // Auto-repeat of a key we already swallowed.
                                return (IntPtr)1;
                            }
                            if (_enabled && !IsBlockedModifierDown())
                            {
                                var map = NativeMethods.IsNumLockOn() ? _onMap : _offMap;
                                if (map.TryGetValue(id, out var binding))
                                {
                                    _pressed[id] = true;
                                    _runner.Enqueue(binding);
                                    return (IntPtr)1;
                                }
                            }
                        }
                        else if (isUp && _pressed[id])
                        {
                            _pressed[id] = false;
                            return (IntPtr)1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (System.Threading.Interlocked.Exchange(ref _loggedError, 1) == 0)
                    {
                        Log.Error("Keyboard hook", ex);
                    }
                }
            }
            return NativeMethods.CallNextHookEx(_hook, nCode, wParam, lParam);
        }

        private static bool IsBlockedModifierDown()
        {
            return NativeMethods.IsKeyDown(NativeMethods.VK_CONTROL) ||
                   NativeMethods.IsKeyDown(NativeMethods.VK_MENU) ||
                   NativeMethods.IsKeyDown(NativeMethods.VK_SHIFT) ||
                   NativeMethods.IsKeyDown(NativeMethods.VK_LWIN) ||
                   NativeMethods.IsKeyDown(NativeMethods.VK_RWIN);
        }
    }
}
