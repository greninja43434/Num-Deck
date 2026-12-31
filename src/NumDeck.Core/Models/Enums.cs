using System;

namespace NumDeck.Core.Models
{
    public enum ActionType
    {
        None,
        OpenApp,
        OpenFolder,
        OpenUrl,
        RunCommand,
        CloseAll,
        ShowDesktop,
        Media,
        Hotkey,
        TypeText,
        System
    }

    public enum MediaCommand
    {
        PlayPause,
        NextTrack,
        PreviousTrack,
        Stop,
        VolumeUp,
        VolumeDown,
        Mute
    }

    public enum SystemCommand
    {
        Lock,
        Sleep,
        ShutDown,
        Restart,
        SignOut,
        TaskManager,
        Screenshot,
        WindowsSettings,
        Terminal
    }

    [Flags]
    public enum HotkeyModifiers
    {
        None = 0,
        Control = 1,
        Alt = 2,
        Shift = 4,
        Windows = 8
    }
}
