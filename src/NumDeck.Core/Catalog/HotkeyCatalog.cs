using System.Collections.Generic;
using System.Text;
using NumDeck.Core.Models;

namespace NumDeck.Core.Catalog
{
    public static class HotkeyCatalog
    {
        private static readonly SelectOption[] Keys = BuildKeys();
        private static readonly Dictionary<string, SelectOption> ByValue = BuildLookup();

        /// <summary>All keys that a custom hotkey can send.</summary>
        public static IReadOnlyList<SelectOption> KeyOptions => Keys;

        public static bool IsValidKey(string? value)
        {
            return !string.IsNullOrEmpty(value) && ByValue.ContainsKey(value);
        }

        public static string KeyLabel(string? value)
        {
            if (!string.IsNullOrEmpty(value) && ByValue.TryGetValue(value, out var opt))
            {
                return opt.Label;
            }
            return "C";
        }

        public static string Format(HotkeyModifiers modifiers, string? key)
        {
            var sb = new StringBuilder();
            if ((modifiers & HotkeyModifiers.Control) != 0) sb.Append("Ctrl + ");
            if ((modifiers & HotkeyModifiers.Alt) != 0) sb.Append("Alt + ");
            if ((modifiers & HotkeyModifiers.Shift) != 0) sb.Append("Shift + ");
            if ((modifiers & HotkeyModifiers.Windows) != 0) sb.Append("Win + ");
            sb.Append(KeyLabel(key));
            return sb.ToString();
        }

        private static SelectOption[] BuildKeys()
        {
            var list = new List<SelectOption>();
            for (char c = 'A'; c <= 'Z'; c++)
            {
                list.Add(new SelectOption(c.ToString(), c.ToString()));
            }
            for (char c = '0'; c <= '9'; c++)
            {
                list.Add(new SelectOption(c.ToString(), c.ToString()));
            }
            for (var i = 1; i <= 12; i++)
            {
                list.Add(new SelectOption("F" + i, "F" + i));
            }

            list.AddRange(new[]
            {
                new SelectOption("Enter", "Enter"),
                new SelectOption("Tab", "Tab"),
                new SelectOption("Escape", "Esc"),
                new SelectOption("Space", "Space"),
                new SelectOption("Backspace", "Backspace"),
                new SelectOption("Delete", "Delete"),
                new SelectOption("Insert", "Insert"),
                new SelectOption("Home", "Home"),
                new SelectOption("End", "End"),
                new SelectOption("PageUp", "Page Up"),
                new SelectOption("PageDown", "Page Down"),
                new SelectOption("Up", "Up arrow"),
                new SelectOption("Down", "Down arrow"),
                new SelectOption("Left", "Left arrow"),
                new SelectOption("Right", "Right arrow"),
                new SelectOption("PrintScreen", "Print Screen"),
                new SelectOption("Minus", "Minus (-)"),
                new SelectOption("Equals", "Equals (=)"),
                new SelectOption("Comma", "Comma (,)"),
                new SelectOption("Period", "Period (.)"),
                new SelectOption("Slash", "Slash (/)")
            });
            return list.ToArray();
        }

        private static Dictionary<string, SelectOption> BuildLookup()
        {
            var map = new Dictionary<string, SelectOption>();
            foreach (var opt in Keys)
            {
                map[opt.Value] = opt;
            }
            return map;
        }
    }
}
