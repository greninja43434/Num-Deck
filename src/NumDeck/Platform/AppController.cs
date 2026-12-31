using System;
using System.Windows;
using NumDeck.Core.Catalog;
using NumDeck.Core.Models;
using NumDeck.Core.Storage;
using NumDeck.Core.Theming;

namespace NumDeck.Platform
{
    /// <summary>Owns the live settings, keyboard hook, action runner, tray icon, and toast.</summary>
    public sealed class AppController : IDisposable
    {
        private bool _disposed;

        public AppController()
        {
            Store = new SettingsStore();
            Settings = Store.Load();
            WpfTheme.Apply(Settings.Theme);

            Runner = new ActionRunner();
            Runner.ActionStarted += OnActionStarted;

            Hook = new KeyboardHookService(Runner);
            Hook.UpdateMappings(Settings);

            Tray = new TrayIconService(this);
        }

        public AppSettings Settings { get; private set; }
        public SettingsStore Store { get; }
        public ActionRunner Runner { get; }
        public KeyboardHookService Hook { get; }
        public TrayIconService Tray { get; }
        public ToastWindow? Toast { get; private set; }
        public bool IsPaused { get; private set; }
        public bool Exiting { get; private set; }
        public string? HookError => Hook.InstallError;
        public bool HookInstalled => Hook.IsInstalled;

        public event Action? PauseChanged;
        public event Action? ThemeChanged;
        public event Action? SettingsReplaced;

        public void Initialize()
        {
            Toast = new ToastWindow();
            Tray.Initialize();
            Hook.SetEnabled(!IsPaused);
            Hook.Install();
            StartupService.SetEnabled(Settings.StartWithWindows, Settings.StartMinimized);
        }

        public bool SaveAndRefresh()
        {
            var saved = Store.Save(Settings);
            Hook.UpdateMappings(Settings);
            return saved;
        }

        public void SetPaused(bool paused)
        {
            if (IsPaused == paused)
            {
                return;
            }
            IsPaused = paused;
            Hook.SetEnabled(!IsPaused);
            Tray.UpdateState();
            PauseChanged?.Invoke();
        }

        public void TogglePause()
        {
            SetPaused(!IsPaused);
        }

        public bool ApplyThemeAndSave()
        {
            WpfTheme.Apply(Settings.Theme);
            Tray.ApplyTheme(Settings.Theme);
            var saved = Store.Save(Settings);
            ThemeChanged?.Invoke();
            return saved;
        }

        /// <summary>Replaces the whole setup after an import or a full reset.</summary>
        public void ReplaceSettings(AppSettings replacement)
        {
            Settings = SettingsNormalizer.Normalize(replacement);
            Store.Save(Settings);
            WpfTheme.Apply(Settings.Theme);
            Hook.UpdateMappings(Settings);
            Hook.SetEnabled(!IsPaused);
            StartupService.SetEnabled(Settings.StartWithWindows, Settings.StartMinimized);
            Tray.ApplyTheme(Settings.Theme);
            Tray.UpdateState();
            ThemeChanged?.Invoke();
            SettingsReplaced?.Invoke();
        }

        public void ShowMainWindow(string? page)
        {
            if (Application.Current?.MainWindow is MainWindow main)
            {
                main.ShowMainWindow(page);
            }
        }

        public void ShowToast(string label, string hint, string iconKey, string colorKey, bool force = false)
        {
            if (Exiting || Toast == null || (!Settings.ShowToast && !force))
            {
                return;
            }
            Toast.ShowAction(label, hint, iconKey, colorKey);
        }

        public void Exit()
        {
            if (Exiting)
            {
                return;
            }
            Exiting = true;
            Store.Save(Settings);
            Application.Current?.Shutdown();
        }

        public void PrepareForExit()
        {
            Exiting = true;
            try
            {
                Store.Save(Settings);
            }
            catch
            {
            }
            Hook.Dispose();
            Runner.Dispose();
            Tray.Dispose();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            Exiting = true;
            try
            {
                Store.Save(Settings);
            }
            catch
            {
            }
            Hook.Dispose();
            Runner.Dispose();
            Tray.Dispose();
            if (Toast != null)
            {
                Toast.CloseForExit();
                Toast = null;
            }
        }

        private void OnActionStarted(KeyBinding binding)
        {
            if (Exiting || !Settings.ShowToast)
            {
                return;
            }
            var app = Application.Current;
            if (app == null)
            {
                return;
            }
            var label = ActionCatalog.DisplayLabel(binding);
            var hint = ActionCatalog.CategoryLabel(binding.Action.Type);
            var icon = binding.Icon;
            var color = binding.Color;
            app.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!Exiting && Settings.ShowToast)
                {
                    Toast?.ShowAction(label, hint, icon, color);
                }
            }));
        }
    }
}
