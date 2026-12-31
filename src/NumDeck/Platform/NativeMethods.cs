using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using NumDeck.Core.Models;

namespace NumDeck.Platform
{
    internal static class NativeMethods
    {
        public const int WH_KEYBOARD_LL = 13;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const int WM_CLOSE = 0x0010;

        public const uint LLKHF_EXTENDED = 0x01;
        public const uint LLKHF_INJECTED = 0x10;

        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;
        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;
        public const int VK_NUMLOCK = 0x90;

        public const int VK_LSHIFT = 0xA0;
        public const int VK_LCONTROL = 0xA2;
        public const int VK_LMENU = 0xA4;

        public const uint KEYEVENTF_KEYUP = 0x0002;
        public const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        public const uint KEYEVENTF_UNICODE = 0x0004;

        public const uint GW_OWNER = 4;
        public const int GWL_EXSTYLE = -20;
        public const long WS_EX_TOOLWINDOW = 0x00000080;
        public const long WS_EX_NOACTIVATE = 0x08000000;

        public const int GWL_STYLE = -16;
        public const int WS_CAPTION = 0x00C00000;

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern short GetKeyState(int nVirtKey);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string? lpModuleName);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool LockWorkStation();

        [DllImport("powrprof.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetSuspendState(bool hibernate, bool forceCritical, bool disableWakeEvent);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        public static bool IsNumLockOn()
        {
            return (GetKeyState(VK_NUMLOCK) & 0x0001) != 0;
        }

        public static bool IsKeyDown(int virtualKey)
        {
            return (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
        }

        public static INPUT KeyInput(int virtualKey, bool keyUp, bool extended)
        {
            var flags = 0u;
            if (keyUp)
            {
                flags |= KEYEVENTF_KEYUP;
            }
            if (extended)
            {
                flags |= KEYEVENTF_EXTENDEDKEY;
            }
            return new INPUT
            {
                type = 1,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = (ushort)virtualKey,
                        wScan = 0,
                        dwFlags = flags,
                        time = 0,
                        dwExtraInfo = IntPtr.Zero
                    }
                }
            };
        }

        public static INPUT UnicodeInput(char character, bool keyUp)
        {
            return new INPUT
            {
                type = 1,
                U = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = 0,
                        wScan = character,
                        dwFlags = KEYEVENTF_UNICODE | (keyUp ? KEYEVENTF_KEYUP : 0),
                        time = 0,
                        dwExtraInfo = IntPtr.Zero
                    }
                }
            };
        }

        public static bool SendInputs(INPUT[] inputs)
        {
            if (inputs.Length == 0)
            {
                return true;
            }
            return SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>()) == inputs.Length;
        }

        public static void SendKeyPress(int virtualKey, bool extended)
        {
            SendInputs(new[] { KeyInput(virtualKey, false, extended), KeyInput(virtualKey, true, extended) });
        }

        public static void SendHotkey(HotkeyModifiers modifiers, int virtualKey, bool extended)
        {
            var inputs = new List<INPUT>(10);

            if ((modifiers & HotkeyModifiers.Control) != 0) inputs.Add(KeyInput(VK_LCONTROL, false, false));
            if ((modifiers & HotkeyModifiers.Alt) != 0) inputs.Add(KeyInput(VK_LMENU, false, false));
            if ((modifiers & HotkeyModifiers.Shift) != 0) inputs.Add(KeyInput(VK_LSHIFT, false, false));
            if ((modifiers & HotkeyModifiers.Windows) != 0) inputs.Add(KeyInput(VK_LWIN, false, false));

            inputs.Add(KeyInput(virtualKey, false, extended));
            inputs.Add(KeyInput(virtualKey, true, extended));

            if ((modifiers & HotkeyModifiers.Windows) != 0) inputs.Add(KeyInput(VK_LWIN, true, false));
            if ((modifiers & HotkeyModifiers.Shift) != 0) inputs.Add(KeyInput(VK_LSHIFT, true, false));
            if ((modifiers & HotkeyModifiers.Alt) != 0) inputs.Add(KeyInput(VK_LMENU, true, false));
            if ((modifiers & HotkeyModifiers.Control) != 0) inputs.Add(KeyInput(VK_LCONTROL, true, false));

            SendInputs(inputs.ToArray());
        }

        public static void SendUnicodeText(string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            var inputs = new List<INPUT>(text.Length * 2);
            foreach (var ch in text)
            {
                if (ch == '\r')
                {
                    continue;
                }
                if (ch == '\n')
                {
                    inputs.Add(KeyInput(0x0D, false, false));
                    inputs.Add(KeyInput(0x0D, true, false));
                    continue;
                }
                if (ch == '\t')
                {
                    inputs.Add(KeyInput(0x09, false, false));
                    inputs.Add(KeyInput(0x09, true, false));
                    continue;
                }
                inputs.Add(UnicodeInput(ch, false));
                inputs.Add(UnicodeInput(ch, true));
            }
            if (inputs.Count > 0)
            {
                SendInputs(inputs.ToArray());
            }
        }
    }
}
