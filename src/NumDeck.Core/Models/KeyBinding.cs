namespace NumDeck.Core.Models
{
    /// <summary>Everything a single numpad key can do.</summary>
    public sealed class ActionConfig
    {
        public ActionType Type { get; set; } = ActionType.None;

        // Open app / file
        public string Path { get; set; } = "";
        public string Arguments { get; set; } = "";
        public bool RunAsAdmin { get; set; }

        // Open website
        public string Url { get; set; } = "";

        // Run command
        public string Command { get; set; } = "";

        // Close all apps
        public bool ForceClose { get; set; }

        // Media
        public MediaCommand Media { get; set; } = MediaCommand.PlayPause;

        // Hotkey
        public HotkeyModifiers Modifiers { get; set; } = HotkeyModifiers.Control;
        public string HotkeyKey { get; set; } = "C";

        // Type text
        public string Text { get; set; } = "";

        // System
        public SystemCommand System { get; set; } = SystemCommand.Lock;

        public ActionConfig Clone()
        {
            return new ActionConfig
            {
                Type = Type,
                Path = Path,
                Arguments = Arguments,
                RunAsAdmin = RunAsAdmin,
                Url = Url,
                Command = Command,
                ForceClose = ForceClose,
                Media = Media,
                Modifiers = Modifiers,
                HotkeyKey = HotkeyKey,
                Text = Text,
                System = System
            };
        }
    }

    /// <summary>One key slot on one layer.</summary>
    public sealed class KeyBinding
    {
        public string KeyId { get; set; } = "";
        public string Label { get; set; } = "";
        public string Icon { get; set; } = "grid";
        public string Color { get; set; } = "accent";
        public ActionConfig Action { get; set; } = new ActionConfig();

        public KeyBinding Clone()
        {
            return new KeyBinding
            {
                KeyId = KeyId,
                Label = Label,
                Icon = Icon,
                Color = Color,
                Action = Action?.Clone() ?? new ActionConfig()
            };
        }
    }
}
