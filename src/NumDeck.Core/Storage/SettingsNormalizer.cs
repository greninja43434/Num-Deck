using System;
using System.Collections.Generic;
using NumDeck.Core.Catalog;
using NumDeck.Core.Defaults;
using NumDeck.Core.Models;
using NumDeck.Core.Theming;

namespace NumDeck.Core.Storage
{
    /// <summary>Repairs and completes a settings object loaded from disk or an import.</summary>
    public static class SettingsNormalizer
    {
        public static AppSettings Normalize(AppSettings? input)
        {
            var defaults = DefaultSettings.Create();
            if (input == null)
            {
                return defaults;
            }

            var result = new AppSettings
            {
                SchemaVersion = AppSettings.CurrentSchemaVersion,
                Theme = ThemeDerivation.Normalize(input.Theme),
                CloseToTray = input.CloseToTray,
                StartWithWindows = input.StartWithWindows,
                StartMinimized = input.StartMinimized,
                ShowToast = input.ShowToast,
                NumLockOn = NormalizeLayer(input.NumLockOn, defaults.NumLockOn, true),
                NumLockOff = NormalizeLayer(input.NumLockOff, defaults.NumLockOff, false)
            };
            return result;
        }

        private static LayerConfig NormalizeLayer(LayerConfig? input, LayerConfig fallback, bool numLockOn)
        {
            var result = new LayerConfig();
            foreach (var def in NumpadLayout.ActionKeys)
            {
                var existing = input?.Find(def.Id);
                var source = existing ?? fallback.Find(def.Id);
                if (source == null)
                {
                    source = new KeyBinding { KeyId = def.Id };
                }
                var binding = NormalizeBinding(source.Clone(), def.Id, numLockOn);
                result.Keys.Add(binding);
            }
            return result;
        }

        private static KeyBinding NormalizeBinding(KeyBinding binding, string keyId, bool numLockOn)
        {
            binding.KeyId = keyId;
            binding.Label = binding.Label?.Trim() ?? "";
            binding.Action = NormalizeAction(binding.Action);
            if (!IconLibrary.IsValid(binding.Icon))
            {
                binding.Icon = ActionCatalog.DefaultIcon(binding.Action);
            }
            if (!TilePalette.IsValid(binding.Color))
            {
                binding.Color = "accent";
            }
            return binding;
        }

        private static ActionConfig NormalizeAction(ActionConfig? input)
        {
            var action = input?.Clone() ?? new ActionConfig();
            action.Path ??= "";
            action.Arguments ??= "";
            action.Url ??= "";
            action.Command ??= "";
            action.Text ??= "";
            if (!Enum.IsDefined(typeof(ActionType), action.Type))
            {
                action.Type = ActionType.None;
            }
            if (!Enum.IsDefined(typeof(MediaCommand), action.Media))
            {
                action.Media = MediaCommand.PlayPause;
            }
            if (!Enum.IsDefined(typeof(SystemCommand), action.System))
            {
                action.System = SystemCommand.Lock;
            }
            if (!HotkeyCatalog.IsValidKey(action.HotkeyKey))
            {
                action.HotkeyKey = "C";
            }
            action.Modifiers &= HotkeyModifiers.Control | HotkeyModifiers.Alt | HotkeyModifiers.Shift | HotkeyModifiers.Windows;
            return action;
        }
    }
}
