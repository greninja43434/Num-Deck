using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using NumDeck.Controls;
using NumDeck.Core.Catalog;
using NumDeck.Core.Defaults;
using NumDeck.Core.Models;
using NumDeck.Core.Theming;
using NumDeck.Platform;

namespace NumDeck
{
    public partial class MainWindow : Window
    {
        private static readonly Dictionary<string, (int Row, int Col, int RowSpan, int ColSpan)> TilePositions =
            new Dictionary<string, (int, int, int, int)>
            {
                ["num7"] = (1, 0, 1, 1),
                ["num8"] = (1, 1, 1, 1),
                ["num9"] = (1, 2, 1, 1),
                ["numDivide"] = (0, 1, 1, 1),
                ["numMultiply"] = (0, 2, 1, 1),
                ["numSubtract"] = (0, 3, 1, 1),
                ["numAdd"] = (1, 3, 2, 1),
                ["num4"] = (2, 0, 1, 1),
                ["num5"] = (2, 1, 1, 1),
                ["num6"] = (2, 2, 1, 1),
                ["num1"] = (3, 0, 1, 1),
                ["num2"] = (3, 1, 1, 1),
                ["num3"] = (3, 2, 1, 1),
                ["numDecimal"] = (4, 2, 1, 1),
                ["num0"] = (4, 0, 1, 2),
                ["numEnter"] = (3, 3, 2, 1)
            };

        private readonly AppController _controller;
        private readonly ObservableCollection<KeyTileViewModel> _tiles = new ObservableCollection<KeyTileViewModel>();
        private readonly DispatcherTimer _numLockTimer;
        private readonly Dictionary<string, Button> _themeCards = new Dictionary<string, Button>();
        private readonly Dictionary<string, TextBox> _colorBoxes = new Dictionary<string, TextBox>();
        private readonly Dictionary<string, Border> _colorSwatches = new Dictionary<string, Border>();

        private bool _initialized;
        private bool _previewLayerOn = true;
        private bool _actualLayerOn;
        private bool _layerPinned;
        private bool _loadingLayerRadios;
        private string _selectedKeyId = "num7";
        private KeyBinding? _selectedConfig;
        private bool _loadingEditor;
        private bool _loadingNav;
        private bool _settingsLoading;
        private bool _handleReady;
        private bool _trayTipShown;
        private bool _lastSaveOk = true;
        private string _currentPage = "deck";

        public MainWindow(AppController controller)
        {
            _controller = controller;
            InitializeComponent();

            // Fit comfortably on smaller laptop screens and high display scaling.
            var workArea = SystemParameters.WorkArea;
            Width = Math.Max(MinWidth, Math.Min(1230, workArea.Width - 24));
            Height = Math.Max(MinHeight, Math.Min(800, workArea.Height - 24));

            KeypadItems.ItemsSource = _tiles;
            _numLockTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(350) };
            _numLockTimer.Tick += NumLockTimer_Tick;

            _controller.PauseChanged += OnPauseChanged;
            _controller.ThemeChanged += OnThemeChanged;
            _controller.SettingsReplaced += OnSettingsReplaced;

            _actualLayerOn = NativeMethods.IsNumLockOn();
            _previewLayerOn = _actualLayerOn;
            _initialized = true;

            BuildColorFields();
            BuildThemeCards();
            SyncSettingsPage();

            _loadingNav = true;
            NavDeck.IsChecked = true;
            _loadingNav = false;
            ShowPage("deck");

            LoadEditor();
            BuildKeypadTiles();
            UpdateLiveStatus();
        }

        /// <summary>Called when Num Deck starts with --minimized; the window stays hidden until needed.</summary>
        public void PrepareHidden()
        {
            _numLockTimer.Stop();
        }

        public void ShowMainWindow(string? page)
        {
            if (!IsVisible)
            {
                Show();
            }
            if (WindowState == WindowState.Minimized)
            {
                WindowState = WindowState.Normal;
            }
            if (!string.IsNullOrEmpty(page))
            {
                ShowPage(page);
            }
            _layerPinned = false;
            _actualLayerOn = NativeMethods.IsNumLockOn();
            SetPreviewLayer(_actualLayerOn, false);
            UpdateLiveStatus();
            Activate();
        }

        protected override void OnClosed(EventArgs e)
        {
            _numLockTimer.Stop();
            _controller.PauseChanged -= OnPauseChanged;
            _controller.ThemeChanged -= OnThemeChanged;
            _controller.SettingsReplaced -= OnSettingsReplaced;
            base.OnClosed(e);
        }

        // ============================================================ Window chrome

        private void Window_SourceInitialized(object? sender, EventArgs e)
        {
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                var corner = 2; // DWMWCP_ROUND on Windows 11; ignored on Windows 10.
                NativeMethods.DwmSetWindowAttribute(hwnd, 33, ref corner, sizeof(int));
                _handleReady = true;
                ApplyDwmDarkMode();
            }
            catch
            {
                // Older Windows versions do not support these attributes.
            }
        }

        private void ApplyDwmDarkMode()
        {
            if (!_handleReady)
            {
                return;
            }
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                var dark = ColorUtil.IsLight(WpfTheme.Current.Background) ? 0 : 1;
                NativeMethods.DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));
            }
            catch
            {
            }
        }

        private void Window_StateChanged(object? sender, EventArgs e)
        {
            if (MaxIcon == null || MaxButton == null)
            {
                return;
            }
            var maximized = WindowState == WindowState.Maximized;
            MaxIcon.IconKey = maximized ? "winRestore" : "winMax";
            MaxButton.ToolTip = maximized ? "Restore" : "Maximize";
        }

        private void Window_IsVisibleChanged(object? sender, DependencyPropertyChangedEventArgs e)
        {
            if (!_initialized)
            {
                return;
            }
            if (IsVisible)
            {
                _actualLayerOn = NativeMethods.IsNumLockOn();
                _numLockTimer.Start();
                UpdateLiveStatus();
            }
            else
            {
                _numLockTimer.Stop();
            }
        }

        private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _numLockTimer.Stop();
            if (_controller.Exiting)
            {
                return;
            }
            if (_controller.Settings.CloseToTray)
            {
                e.Cancel = true;
                Hide();
                if (!_trayTipShown)
                {
                    _trayTipShown = true;
                    _controller.Tray.ShowBackgroundTip();
                }
                return;
            }
            e.Cancel = true;
            Dispatcher.BeginInvoke(new Action(() => _controller.Exit()));
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void Maximize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _controller.TogglePause();
        }

        // ============================================================ State changes

        private void OnPauseChanged()
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(UpdatePauseUi));
                return;
            }
            UpdatePauseUi();
        }

        private void OnThemeChanged()
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(HandleThemeChanged));
                return;
            }
            HandleThemeChanged();
        }

        private void HandleThemeChanged()
        {
            ApplyDwmDarkMode();
            RefreshThemeIndicators();
            if (_selectedConfig != null)
            {
                BuildColorSwatches(_selectedConfig.Color);
            }
            BuildKeypadTiles();
            UpdateLiveStatus();
            UpdateSavedIndicator(_lastSaveOk);
        }

        private void OnSettingsReplaced()
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(HandleSettingsReplaced));
                return;
            }
            HandleSettingsReplaced();
        }

        private void HandleSettingsReplaced()
        {
            _layerPinned = false;
            _actualLayerOn = NativeMethods.IsNumLockOn();
            SyncSettingsPage();
            SetPreviewLayer(_actualLayerOn, false);
            UpdateLiveStatus();
            UpdateSavedIndicator(true);
        }

        private void NumLockTimer_Tick(object? sender, EventArgs e)
        {
            if (!IsVisible)
            {
                return;
            }
            var now = NativeMethods.IsNumLockOn();
            if (now == _actualLayerOn)
            {
                return;
            }
            _actualLayerOn = now;
            UpdateLiveStatus();
            _controller.Tray.UpdateState();
            if (!_layerPinned)
            {
                SetPreviewLayer(now, false);
            }
            else
            {
                BuildKeypadTiles();
            }
        }

        private void UpdateLiveStatus()
        {
            NumLockChipText.Text = _actualLayerOn ? "Num Lock ON" : "Num Lock OFF";
            NumLockDot.Fill = (Brush)FindResource(_actualLayerOn ? "SuccessBrush" : "WarningBrush");
            UpdatePauseUi();
        }

        private void UpdatePauseUi()
        {
            var paused = _controller.IsPaused;
            PauseButtonText.Text = paused ? "Resume deck" : "Pause deck";
            PauseIcon.IconKey = paused ? "play" : "pause";
            PauseButton.Style = (Style)FindResource(paused ? "PrimaryButton" : "SecondaryButton");
            PauseButton.ToolTip = paused ? "Resume the numpad deck" : "Pause the numpad deck";

            if (!_controller.HookInstalled)
            {
                SidebarStatusDot.Fill = (Brush)FindResource("DangerBrush");
                SidebarStatusText.Text = "Deck not active";
                SidebarLayerText.Text = "Restart Num Deck to retry the keyboard hook.";
                SidebarStatusText.ToolTip = _controller.HookError;
                SidebarLayerText.ToolTip = _controller.HookError;
                return;
            }

            SidebarStatusText.ToolTip = null;
            SidebarLayerText.ToolTip = null;
            if (paused)
            {
                SidebarStatusDot.Fill = (Brush)FindResource("WarningBrush");
                SidebarStatusText.Text = "Deck paused";
                SidebarLayerText.Text = "Numpad keys type normally while paused.";
            }
            else
            {
                SidebarStatusDot.Fill = (Brush)FindResource("SuccessBrush");
                SidebarStatusText.Text = "Deck active";
                SidebarLayerText.Text = _actualLayerOn ? "Live: Num Lock ON · Numbers" : "Live: Num Lock OFF · Navigation";
            }
        }

        // ============================================================ Navigation

        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _loadingNav)
            {
                return;
            }
            if (ReferenceEquals(sender, NavDeck))
            {
                ShowPage("deck");
            }
            else if (ReferenceEquals(sender, NavSettings))
            {
                ShowPage("settings");
            }
            else if (ReferenceEquals(sender, NavGuide))
            {
                ShowPage("guide");
            }
        }

        private void ShowPage(string page)
        {
            if (page != "settings" && page != "guide")
            {
                page = "deck";
            }
            _currentPage = page;
            _loadingNav = true;
            NavDeck.IsChecked = page == "deck";
            NavSettings.IsChecked = page == "settings";
            NavGuide.IsChecked = page == "guide";
            _loadingNav = false;

            DeckPage.Visibility = page == "deck" ? Visibility.Visible : Visibility.Collapsed;
            SettingsPage.Visibility = page == "settings" ? Visibility.Visible : Visibility.Collapsed;
            GuidePage.Visibility = page == "guide" ? Visibility.Visible : Visibility.Collapsed;
            TopPageTitle.Text = page == "deck" ? "Deck" : page == "settings" ? "Settings" : "Guide";

            if (page == "settings")
            {
                SyncSettingsPage();
            }
        }

        // ============================================================ Layers and tiles

        private void LayerRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _loadingLayerRadios)
            {
                return;
            }
            var on = ReferenceEquals(sender, LayerNumbersRadio);
            if (on == _previewLayerOn && _layerPinned)
            {
                return;
            }
            _previewLayerOn = on;
            _layerPinned = true;
            LoadEditor();
            BuildKeypadTiles();
        }

        private void SetPreviewLayer(bool on, bool pinned)
        {
            _previewLayerOn = on;
            _layerPinned = pinned;
            _loadingLayerRadios = true;
            if (on)
            {
                LayerNumbersRadio.IsChecked = true;
            }
            else
            {
                LayerNavigationRadio.IsChecked = true;
            }
            _loadingLayerRadios = false;
            LoadEditor();
            BuildKeypadTiles();
        }

        private void BuildKeypadTiles()
        {
            _tiles.Clear();
            var layer = _controller.Settings.GetLayer(_previewLayerOn);

            _tiles.Add(new KeyTileViewModel
            {
                IsNumLock = true,
                GridRow = 0,
                GridColumn = 0,
                KeyChip = "NumLock",
                Category = "LIVE",
                Label = _actualLayerOn ? "Num Lock ON" : "Num Lock OFF",
                ActionHint = "Switch layer · click to preview",
                IconKey = "keyboard",
                ColorKey = "accent",
                IsSelected = false,
                Tooltip = "Press Num Lock on your keyboard to switch the live layer. Num Lock is never remapped. Click this tile to preview the other layer here."
            });

            foreach (var def in NumpadLayout.ActionKeys)
            {
                var binding = layer.Find(def.Id) ?? new KeyBinding { KeyId = def.Id };
                var position = TilePositions[def.Id];
                var label = ActionCatalog.DisplayLabel(binding);
                var category = ActionCatalog.CategoryLabel(binding.Action.Type);
                var detail = DescribeDetail(binding);
                var chip = _previewLayerOn ? def.OnLabel : def.OffLabel;
                var layerName = _previewLayerOn ? "Numbers layer · Num Lock ON" : "Navigation layer · Num Lock OFF";
                _tiles.Add(new KeyTileViewModel
                {
                    KeyId = def.Id,
                    GridRow = position.Row,
                    GridColumn = position.Col,
                    RowSpan = position.RowSpan,
                    ColumnSpan = position.ColSpan,
                    KeyChip = chip,
                    Category = category,
                    Label = label,
                    ActionHint = detail,
                    IconKey = binding.Icon,
                    ColorKey = binding.Color,
                    IsSelected = def.Id == _selectedKeyId,
                    Tooltip = def.KeyName + " · " + layerName + "\n" + category + ": " + detail + "\nClick to edit this key."
                });
            }
        }

        private static string DescribeDetail(KeyBinding binding)
        {
            var action = binding.Action;
            string text;
            switch (action.Type)
            {
                case ActionType.OpenApp:
                    text = string.IsNullOrWhiteSpace(action.Path) ? "Choose an app" : FileNameOf(action.Path);
                    break;
                case ActionType.OpenFolder:
                    text = string.IsNullOrWhiteSpace(action.Path) ? "File Explorer" : Shorten(action.Path.Trim(), 30);
                    break;
                case ActionType.OpenUrl:
                    text = HostOf(action.Url);
                    break;
                case ActionType.RunCommand:
                    text = string.IsNullOrWhiteSpace(action.Command) ? "Choose a command" : Shorten(action.Command.Trim(), 30);
                    break;
                case ActionType.CloseAll:
                    text = action.ForceClose ? "Force close all" : "Ask apps to close";
                    break;
                case ActionType.ShowDesktop:
                    text = "Toggle desktop";
                    break;
                case ActionType.Media:
                    text = ActionCatalog.MediaLabel(action.Media);
                    break;
                case ActionType.Hotkey:
                    text = HotkeyCatalog.Format(action.Modifiers, action.HotkeyKey);
                    break;
                case ActionType.TypeText:
                    text = string.IsNullOrWhiteSpace(action.Text) ? "Type text" : "\"" + Shorten(action.Text.Trim().Replace("\r", " ").Replace("\n", " "), 22) + "\"";
                    break;
                case ActionType.System:
                    text = ActionCatalog.SystemLabel(action.System);
                    break;
                default:
                    text = "Types normally";
                    break;
            }
            return text;
        }

        private static string FileNameOf(string path)
        {
            var cleaned = path.Trim().Trim('"');
            try
            {
                var name = Path.GetFileName(cleaned);
                return string.IsNullOrWhiteSpace(name) ? Shorten(cleaned, 30) : Shorten(name, 30);
            }
            catch (ArgumentException)
            {
                return Shorten(cleaned, 30);
            }
        }

        private static string HostOf(string url)
        {
            var cleaned = (url ?? "").Trim();
            if (cleaned.Length == 0)
            {
                return "Choose a website";
            }
            if (!cleaned.Contains("://"))
            {
                cleaned = "https://" + cleaned;
            }
            if (Uri.TryCreate(cleaned, UriKind.Absolute, out var uri) && !string.IsNullOrEmpty(uri.Host))
            {
                var host = uri.Host;
                return host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? host.Substring(4) : host;
            }
            return Shorten(url!.Trim(), 30);
        }

        private static string Shorten(string text, int max)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "";
            }
            return text.Length <= max ? text : text.Substring(0, Math.Max(1, max - 1)).TrimEnd() + "…";
        }

        private void Tile_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.DataContext is not KeyTileViewModel tile)
            {
                return;
            }
            if (tile.IsNumLock)
            {
                SetPreviewLayer(!_previewLayerOn, true);
                return;
            }
            if (!string.IsNullOrEmpty(tile.KeyId) && tile.KeyId != _selectedKeyId)
            {
                _selectedKeyId = tile.KeyId!;
                LoadEditor();
                BuildKeypadTiles();
            }
        }

        private void CopyLayer_Click(object sender, RoutedEventArgs e)
        {
            var sourceName = _previewLayerOn ? "Numbers" : "Navigation";
            var destinationName = _previewLayerOn ? "Navigation" : "Numbers";
            var confirmed = ShowConfirm(
                "Copy this layer?",
                "This copies all 16 keys from the " + sourceName + " layer to the " + destinationName + " layer. The " + destinationName + " layer's current keys will be replaced.",
                "Copy layer");
            if (!confirmed)
            {
                return;
            }

            var source = _controller.Settings.GetLayer(_previewLayerOn);
            var destination = _controller.Settings.GetLayer(!_previewLayerOn);
            destination.Keys = source.Keys.Select(k => k.Clone()).ToList();
            _lastSaveOk = _controller.SaveAndRefresh();
            BuildKeypadTiles();
            UpdateSavedIndicator(_lastSaveOk);
            _controller.ShowToast("Layer copied", destinationName + " layer updated", "copy", "accent", true);
        }

        // ============================================================ Editor

        private void LoadEditor()
        {
            var layer = _controller.Settings.GetLayer(_previewLayerOn);
            var keyDef = NumpadLayout.Find(_selectedKeyId);
            if (keyDef == null)
            {
                keyDef = NumpadLayout.ActionKeys[0];
                _selectedKeyId = keyDef.Id;
            }
            var config = layer.Find(_selectedKeyId);
            if (config == null)
            {
                config = new KeyBinding { KeyId = _selectedKeyId };
                layer.Keys.Add(config);
            }
            _selectedConfig = config;
            var action = config.Action;

            _loadingEditor = true;

            var cap = _previewLayerOn ? keyDef.OnLabel : keyDef.OffLabel;
            EditorKeyCap.Text = cap;
            EditorKeyCap.FontSize = cap.Length <= 2 ? 18 : cap.Length <= 3 ? 13 : 11.5;
            EditorKeyTitle.Text = keyDef.KeyName;
            if (_previewLayerOn)
            {
                EditorKeySubtitle.Text = "Numbers layer · Num Lock ON";
            }
            else
            {
                EditorKeySubtitle.Text = keyDef.OffLabel == keyDef.OnLabel
                    ? "Navigation layer · Num Lock OFF"
                    : "Navigation layer · Num Lock OFF · " + keyDef.OffLabel + " key";
            }

            LabelBox.Text = config.Label ?? "";
            ActionSelect.SetOptions(ActionCatalog.ActionTypeOptions, action.Type.ToString());

            AppPathBox.Text = action.Path ?? "";
            AppArgsBox.Text = action.Arguments ?? "";
            AppAdminCheck.IsChecked = action.RunAsAdmin;
            FolderPathBox.Text = action.Path ?? "";
            UrlBox.Text = action.Url ?? "";
            CommandBox.Text = action.Command ?? "";
            CommandAdminCheck.IsChecked = action.RunAsAdmin;
            CloseForceCheck.IsChecked = action.ForceClose;
            TypeTextBox.Text = action.Text ?? "";

            MediaSelect.SetOptions(ActionCatalog.MediaOptions, action.Media.ToString());
            SystemSelect.SetOptions(ActionCatalog.SystemOptions, action.System.ToString());
            CtrlCheck.IsChecked = (action.Modifiers & HotkeyModifiers.Control) != 0;
            AltCheck.IsChecked = (action.Modifiers & HotkeyModifiers.Alt) != 0;
            ShiftCheck.IsChecked = (action.Modifiers & HotkeyModifiers.Shift) != 0;
            WinCheck.IsChecked = (action.Modifiers & HotkeyModifiers.Windows) != 0;
            HotkeyKeySelect.SetOptions(HotkeyCatalog.KeyOptions, action.HotkeyKey);

            _oldAutoLabel = ActionCatalog.AutoLabel(action);
            BuildIconGrid(config.Icon);
            BuildColorSwatches(config.Color);
            UpdateActionPanels();

            _loadingEditor = false;
        }

        private string _oldAutoLabel = "";

        private void UpdateActionPanels()
        {
            var type = _selectedConfig?.Action.Type ?? ActionType.None;
            AppPanel.Visibility = type == ActionType.OpenApp ? Visibility.Visible : Visibility.Collapsed;
            FolderPanel.Visibility = type == ActionType.OpenFolder ? Visibility.Visible : Visibility.Collapsed;
            UrlPanel.Visibility = type == ActionType.OpenUrl ? Visibility.Visible : Visibility.Collapsed;
            CommandPanel.Visibility = type == ActionType.RunCommand ? Visibility.Visible : Visibility.Collapsed;
            CloseAllPanel.Visibility = type == ActionType.CloseAll ? Visibility.Visible : Visibility.Collapsed;
            DesktopPanel.Visibility = type == ActionType.ShowDesktop ? Visibility.Visible : Visibility.Collapsed;
            MediaPanel.Visibility = type == ActionType.Media ? Visibility.Visible : Visibility.Collapsed;
            HotkeyPanel.Visibility = type == ActionType.Hotkey ? Visibility.Visible : Visibility.Collapsed;
            TextPanel.Visibility = type == ActionType.TypeText ? Visibility.Visible : Visibility.Collapsed;
            SystemPanel.Visibility = type == ActionType.System ? Visibility.Visible : Visibility.Collapsed;
            NonePanel.Visibility = type == ActionType.None ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BuildIconGrid(string selectedIcon)
        {
            IconGrid.Children.Clear();
            foreach (var icon in IconLibrary.PickerIcons)
            {
                var radio = new RadioButton
                {
                    Style = (Style)FindResource("IconChoiceStyle"),
                    GroupName = "IconChoice",
                    IsChecked = string.Equals(icon.Key, selectedIcon, StringComparison.OrdinalIgnoreCase),
                    ToolTip = icon.Label,
                    Tag = icon.Key
                };
                var path = new IconPath
                {
                    IconKey = icon.Key,
                    Width = 18,
                    Height = 18,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                path.SetBinding(System.Windows.Shapes.Shape.StrokeProperty, new Binding("Foreground")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(RadioButton), 1)
                });
                radio.Content = path;
                radio.Click += IconChoice_Click;
                IconGrid.Children.Add(radio);
            }
        }

        private void BuildColorSwatches(string selectedColor)
        {
            ColorPanel.Children.Clear();
            foreach (var color in TilePalette.All)
            {
                var radio = new RadioButton
                {
                    Style = (Style)FindResource("SwatchChoiceStyle"),
                    GroupName = "TileColorChoice",
                    Background = TileBrushes.GetSwatch(color.Key),
                    IsChecked = string.Equals(color.Key, selectedColor, StringComparison.OrdinalIgnoreCase),
                    ToolTip = color.Label,
                    Tag = color.Key
                };
                radio.Click += ColorChoice_Click;
                ColorPanel.Children.Add(radio);
            }
        }

        private void IconChoice_Click(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            if (sender is RadioButton radio && radio.Tag is string key && _selectedConfig.Icon != key)
            {
                _selectedConfig.Icon = key;
                ApplyEdit();
            }
        }

        private void ColorChoice_Click(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            if (sender is RadioButton radio && radio.Tag is string key && _selectedConfig.Color != key)
            {
                _selectedConfig.Color = key;
                ApplyEdit();
            }
        }

        private void ApplyEdit()
        {
            if (_loadingEditor || _selectedConfig == null)
            {
                return;
            }
            _lastSaveOk = _controller.SaveAndRefresh();
            BuildKeypadTiles();
            UpdateSavedIndicator(_lastSaveOk);
        }

        private void UpdateSavedIndicator(bool ok)
        {
            _lastSaveOk = ok;
            SavedIcon.IconKey = ok ? "check" : "info";
            SavedIcon.Stroke = (Brush)FindResource(ok ? "SuccessBrush" : "DangerBrush");
            SavedText.Text = ok ? "All changes saved" : "Could not save changes";
            SavedText.Foreground = (Brush)FindResource(ok ? "TextMutedBrush" : "DangerBrush");
        }

        /// <summary>Keeps auto labels in sync without touching a custom label.</summary>
        private void UpdateAutoLabel(ActionConfig action, string oldAutoLabel)
        {
            if (_selectedConfig == null)
            {
                return;
            }
            var newAuto = ActionCatalog.AutoLabel(action);
            if (string.IsNullOrWhiteSpace(_selectedConfig.Label) || _selectedConfig.Label == oldAutoLabel)
            {
                _selectedConfig.Label = newAuto;
                _loadingEditor = true;
                LabelBox.Text = newAuto;
                _loadingEditor = false;
            }
            _oldAutoLabel = newAuto;
        }

        private void LabelBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            _selectedConfig.Label = LabelBox.Text;
            ApplyEdit();
        }

        private void EditorText_Changed(object sender, TextChangedEventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            var action = _selectedConfig.Action;
            var oldAuto = ActionCatalog.AutoLabel(action);
            if (action.Type == ActionType.OpenFolder)
            {
                action.Path = FolderPathBox.Text;
            }
            else if (action.Type == ActionType.OpenApp)
            {
                action.Path = AppPathBox.Text;
            }
            action.Arguments = AppArgsBox.Text;
            action.Url = UrlBox.Text;
            action.Command = CommandBox.Text;
            action.Text = TypeTextBox.Text;
            UpdateAutoLabel(action, oldAuto);
            ApplyEdit();
        }

        private void EditorCheck_Changed(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            var action = _selectedConfig.Action;
            if (action.Type == ActionType.OpenApp)
            {
                action.RunAsAdmin = AppAdminCheck.IsChecked == true;
            }
            else if (action.Type == ActionType.RunCommand)
            {
                action.RunAsAdmin = CommandAdminCheck.IsChecked == true;
            }
            action.ForceClose = CloseForceCheck.IsChecked == true;
            ApplyEdit();
        }

        private void ActionSelect_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            var action = _selectedConfig.Action;
            var newType = ActionCatalog.ParseActionType(ActionSelect.SelectedValue);
            if (newType == action.Type)
            {
                return;
            }
            var oldAuto = ActionCatalog.AutoLabel(action);
            var oldType = action.Type;
            action.Type = newType;

            if ((newType == ActionType.OpenApp || newType == ActionType.OpenFolder) &&
                oldType != newType)
            {
                action.Path = "";
            }

            _loadingEditor = true;
            AppPathBox.Text = action.Path ?? "";
            FolderPathBox.Text = action.Path ?? "";
            AppArgsBox.Text = action.Arguments ?? "";
            AppAdminCheck.IsChecked = action.RunAsAdmin;
            CommandAdminCheck.IsChecked = action.RunAsAdmin;
            _loadingEditor = false;

            var newIcon = ActionCatalog.DefaultIcon(action);
            if (!string.Equals(_selectedConfig.Icon, newIcon, StringComparison.OrdinalIgnoreCase))
            {
                _selectedConfig.Icon = newIcon;
                _loadingEditor = true;
                BuildIconGrid(newIcon);
                _loadingEditor = false;
            }

            _loadingEditor = true;
            UpdateAutoLabel(action, oldAuto);
            _loadingEditor = false;
            UpdateActionPanels();
            ApplyEdit();
        }

        private void MediaSelect_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            var action = _selectedConfig.Action;
            var newMedia = ActionCatalog.ParseMedia(MediaSelect.SelectedValue);
            if (newMedia == action.Media)
            {
                return;
            }
            var oldAuto = ActionCatalog.AutoLabel(action);
            var oldDefaultIcon = ActionCatalog.DefaultIcon(action);
            action.Media = newMedia;
            var newDefaultIcon = ActionCatalog.DefaultIcon(action);
            if (string.Equals(_selectedConfig.Icon, oldDefaultIcon, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(oldDefaultIcon, newDefaultIcon, StringComparison.OrdinalIgnoreCase))
            {
                _selectedConfig.Icon = newDefaultIcon;
                _loadingEditor = true;
                BuildIconGrid(newDefaultIcon);
                _loadingEditor = false;
            }
            UpdateAutoLabel(action, oldAuto);
            ApplyEdit();
        }

        private void SystemSelect_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            var action = _selectedConfig.Action;
            var newSystem = ActionCatalog.ParseSystem(SystemSelect.SelectedValue);
            if (newSystem == action.System)
            {
                return;
            }
            var oldAuto = ActionCatalog.AutoLabel(action);
            var oldDefaultIcon = ActionCatalog.DefaultIcon(action);
            action.System = newSystem;
            var newDefaultIcon = ActionCatalog.DefaultIcon(action);
            if (string.Equals(_selectedConfig.Icon, oldDefaultIcon, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(oldDefaultIcon, newDefaultIcon, StringComparison.OrdinalIgnoreCase))
            {
                _selectedConfig.Icon = newDefaultIcon;
                _loadingEditor = true;
                BuildIconGrid(newDefaultIcon);
                _loadingEditor = false;
            }
            UpdateAutoLabel(action, oldAuto);
            ApplyEdit();
        }

        private void HotkeyMod_Changed(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            var action = _selectedConfig.Action;
            var oldAuto = ActionCatalog.AutoLabel(action);
            var modifiers = HotkeyModifiers.None;
            if (CtrlCheck.IsChecked == true) modifiers |= HotkeyModifiers.Control;
            if (AltCheck.IsChecked == true) modifiers |= HotkeyModifiers.Alt;
            if (ShiftCheck.IsChecked == true) modifiers |= HotkeyModifiers.Shift;
            if (WinCheck.IsChecked == true) modifiers |= HotkeyModifiers.Windows;
            action.Modifiers = modifiers;
            UpdateAutoLabel(action, oldAuto);
            ApplyEdit();
        }

        private void HotkeyKeySelect_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_initialized || _loadingEditor || _selectedConfig == null)
            {
                return;
            }
            var action = _selectedConfig.Action;
            var newKey = HotkeyKeySelect.SelectedValue;
            if (string.IsNullOrEmpty(newKey) || newKey == action.HotkeyKey)
            {
                return;
            }
            var oldAuto = ActionCatalog.AutoLabel(action);
            action.HotkeyKey = newKey;
            UpdateAutoLabel(action, oldAuto);
            ApplyEdit();
        }

        private void BrowseApp_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Choose an app, file, or shortcut",
                Filter = "Programs and shortcuts|*.exe;*.lnk;*.bat;*.cmd;*.url;*.appref-ms|All files|*.*",
                CheckFileExists = true,
                Multiselect = false
            };
            try
            {
                var current = AppPathBox.Text.Trim().Trim('"');
                var directory = Path.GetDirectoryName(current);
                if (!string.IsNullOrEmpty(directory) && Directory.Exists(directory))
                {
                    dialog.InitialDirectory = directory;
                }
            }
            catch
            {
            }
            if (dialog.ShowDialog(this) == true)
            {
                AppPathBox.Text = dialog.FileName;
            }
        }

        private void BrowseFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog
            {
                Title = "Choose a folder",
                Multiselect = false
            };
            try
            {
                var current = FolderPathBox.Text.Trim().Trim('"');
                if (!string.IsNullOrEmpty(current) && Directory.Exists(current))
                {
                    dialog.InitialDirectory = current;
                }
            }
            catch
            {
            }
            if (dialog.ShowDialog(this) == true)
            {
                FolderPathBox.Text = dialog.FolderName;
            }
        }

        private void ResetKey_Click(object sender, RoutedEventArgs e)
        {
            var fallback = DefaultSettings.CreateDefaultForKey(_selectedKeyId, _previewLayerOn);
            if (fallback == null)
            {
                return;
            }
            var layer = _controller.Settings.GetLayer(_previewLayerOn);
            var index = layer.Keys.FindIndex(k => k.KeyId == _selectedKeyId);
            if (index >= 0)
            {
                layer.Keys[index] = fallback;
            }
            else
            {
                layer.Keys.Add(fallback);
            }
            _lastSaveOk = _controller.SaveAndRefresh();
            LoadEditor();
            BuildKeypadTiles();
            UpdateSavedIndicator(_lastSaveOk);
        }

        // ============================================================ Settings page

        private void BuildColorFields()
        {
            ColorFieldsPanel.Children.Clear();
            _colorBoxes.Clear();
            _colorSwatches.Clear();
            AddColorField("Accent", "Accent color");
            AddColorField("Background", "Background");
            AddColorField("Surface", "Card surface");
            AddColorField("Text", "Text color");
        }

        private void AddColorField(string key, string label)
        {
            var panel = new StackPanel { Margin = new Thickness(0, 0, 14, 10) };
            panel.Children.Add(new TextBlock
            {
                Text = label,
                Style = (Style)FindResource("FieldLabel")
            });

            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var swatch = new Border
            {
                Width = 26,
                Height = 26,
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };
            swatch.SetResourceReference(Border.BorderBrushProperty, "BorderStrongBrush");

            var box = new TextBox
            {
                Style = (Style)FindResource("InputTextBox"),
                FontFamily = (FontFamily)FindResource("MonoFont"),
                FontSize = 12,
                MaxLength = 7,
                Margin = new Thickness(8, 0, 0, 0),
                Tag = key
            };
            box.TextChanged += ColorBox_TextChanged;
            box.LostFocus += ColorBox_LostFocus;
            Grid.SetColumn(box, 1);

            row.Children.Add(swatch);
            row.Children.Add(box);

            panel.Children.Add(row);
            _colorBoxes[key] = box;
            _colorSwatches[key] = swatch;
            ColorFieldsPanel.Children.Add(panel);
        }

        private void BuildThemeCards()
        {
            ThemePresetPanel.Children.Clear();
            _themeCards.Clear();
            foreach (var preset in ThemePresets.All)
            {
                var content = new StackPanel();
                var dots = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 9) };
                foreach (var hex in new[] { preset.Background, preset.Surface, preset.Accent, preset.Text })
                {
                    dots.Children.Add(new Border
                    {
                        Width = 15,
                        Height = 15,
                        CornerRadius = new CornerRadius(5),
                        Background = WpfTheme.MakeBrush(hex),
                        Margin = new Thickness(0, 0, 4, 0)
                    });
                }
                content.Children.Add(dots);

                var name = new TextBlock
                {
                    Text = preset.Name,
                    FontSize = 12.5,
                    FontWeight = FontWeights.SemiBold
                };
                name.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimaryBrush");
                content.Children.Add(name);

                var description = new TextBlock
                {
                    Text = preset.Description,
                    FontSize = 10.5,
                    Margin = new Thickness(0, 3, 0, 0),
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                description.SetResourceReference(TextBlock.ForegroundProperty, "TextMutedBrush");
                content.Children.Add(description);

                var button = new Button
                {
                    Style = (Style)FindResource("ThemeCardButton"),
                    Width = 174,
                    Height = 86,
                    Margin = new Thickness(0, 0, 10, 10),
                    Tag = preset.Key,
                    Content = content,
                    ToolTip = preset.Description
                };
                button.Click += ThemeCard_Click;
                _themeCards[preset.Key] = button;
                ThemePresetPanel.Children.Add(button);
            }
        }

        private void SyncSettingsPage()
        {
            if (!_initialized)
            {
                return;
            }
            _settingsLoading = true;
            var settings = _controller.Settings;
            CloseTrayToggle.IsChecked = settings.CloseToTray;
            StartWithWindowsToggle.IsChecked = settings.StartWithWindows;
            StartHiddenToggle.IsChecked = settings.StartMinimized;
            ToastToggle.IsChecked = settings.ShowToast;
            SettingsPathText.Text = "Saved at " + _controller.Store.SettingsPath;
            StartupHint.Text = settings.StartWithWindows
                ? "Uses your Windows sign-in startup list."
                : "Num Deck will not open by itself at sign-in.";
            StartupHint.SetResourceReference(TextBlock.ForegroundProperty, "TextMutedBrush");
            _settingsLoading = false;
            SyncThemeControls();
        }

        private void SyncThemeControls()
        {
            if (!_initialized)
            {
                return;
            }
            _settingsLoading = true;
            var theme = _controller.Settings.Theme;
            foreach (var pair in _colorBoxes)
            {
                pair.Value.Text = ThemeValue(pair.Key);
            }
            foreach (var pair in _colorSwatches)
            {
                pair.Value.Background = WpfTheme.MakeBrush(ThemeValue(pair.Key));
            }
            CornerSlider.Value = theme.CornerRadius;
            CornerValueText.Text = theme.CornerRadius + " px";
            ThemeStatusText.Text = ThemePresets.Find(theme.Preset) != null
                ? ThemePresets.PresetName(theme.Preset) + " theme"
                : "Custom colors";
            _settingsLoading = false;
            RefreshThemeCardHighlights();
        }

        private void RefreshThemeIndicators()
        {
            if (!_initialized)
            {
                return;
            }
            foreach (var pair in _colorSwatches)
            {
                pair.Value.Background = WpfTheme.MakeBrush(ThemeValue(pair.Key));
            }
            CornerValueText.Text = _controller.Settings.Theme.CornerRadius + " px";
            ThemeStatusText.Text = ThemePresets.Find(_controller.Settings.Theme.Preset) != null
                ? ThemePresets.PresetName(_controller.Settings.Theme.Preset) + " theme"
                : "Custom colors";
            RefreshThemeCardHighlights();
        }

        private void RefreshThemeCardHighlights()
        {
            var selectedPreset = _controller.Settings.Theme.Preset;
            var accent = (Brush)FindResource("AccentBrush");
            var border = (Brush)FindResource("BorderBrush");
            foreach (var pair in _themeCards)
            {
                var selected = string.Equals(selectedPreset, pair.Key, StringComparison.OrdinalIgnoreCase);
                pair.Value.BorderBrush = selected ? accent : border;
                pair.Value.BorderThickness = new Thickness(selected ? 1.5 : 1);
            }
        }

        private string ThemeValue(string key)
        {
            var theme = _controller.Settings.Theme;
            switch (key)
            {
                case "Accent": return theme.Accent;
                case "Background": return theme.Background;
                case "Surface": return theme.Surface;
                case "Text": return theme.Text;
                default: return "#000000";
            }
        }

        private void SetThemeValue(string key, string hex)
        {
            var theme = _controller.Settings.Theme;
            switch (key)
            {
                case "Accent": theme.Accent = hex; break;
                case "Background": theme.Background = hex; break;
                case "Surface": theme.Surface = hex; break;
                case "Text": theme.Text = hex; break;
            }
        }

        private void ThemeCard_Click(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _settingsLoading)
            {
                return;
            }
            if (sender is Button button && button.Tag is string key)
            {
                _controller.Settings.Theme = ThemePresets.CreateConfig(key);
                _controller.ApplyThemeAndSave();
                SyncThemeControls();
            }
        }

        private void ColorBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_initialized || _settingsLoading)
            {
                return;
            }
            if (sender is not TextBox box || box.Tag is not string key)
            {
                return;
            }
            if (!ColorUtil.TryNormalizeHex(box.Text, out var hex))
            {
                return;
            }
            if (string.Equals(hex, ThemeValue(key), StringComparison.Ordinal))
            {
                return;
            }
            SetThemeValue(key, hex);
            _controller.Settings.Theme.Preset = "custom";
            if (_colorSwatches.TryGetValue(key, out var swatch))
            {
                swatch.Background = WpfTheme.MakeBrush(hex);
            }
            _controller.ApplyThemeAndSave();
        }

        private void ColorBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _settingsLoading)
            {
                return;
            }
            if (sender is TextBox box && box.Tag is string key)
            {
                _settingsLoading = true;
                box.Text = ThemeValue(key);
                _settingsLoading = false;
            }
        }

        private void CornerSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_initialized || _settingsLoading)
            {
                return;
            }
            var radius = (int)Math.Round(e.NewValue);
            if (radius == _controller.Settings.Theme.CornerRadius)
            {
                return;
            }
            _controller.Settings.Theme.CornerRadius = radius;
            _controller.Settings.Theme.Preset = "custom";
            CornerValueText.Text = radius + " px";
            _controller.ApplyThemeAndSave();
        }

        private void SettingsToggle_Changed(object sender, RoutedEventArgs e)
        {
            if (!_initialized || _settingsLoading)
            {
                return;
            }
            if (sender is not CheckBox toggle || toggle.Tag is not string key)
            {
                return;
            }
            var enabled = toggle.IsChecked == true;
            var settings = _controller.Settings;
            switch (key)
            {
                case "closeTray":
                    settings.CloseToTray = enabled;
                    _controller.Store.Save(settings);
                    break;
                case "startWindows":
                    settings.StartWithWindows = enabled;
                    ApplyStartupSetting();
                    _controller.Store.Save(settings);
                    break;
                case "startHidden":
                    settings.StartMinimized = enabled;
                    if (settings.StartWithWindows)
                    {
                        ApplyStartupSetting();
                    }
                    _controller.Store.Save(settings);
                    break;
                case "toast":
                    settings.ShowToast = enabled;
                    _controller.Store.Save(settings);
                    break;
            }
        }

        private void ApplyStartupSetting()
        {
            var ok = StartupService.SetEnabled(_controller.Settings.StartWithWindows, _controller.Settings.StartMinimized);
            if (!ok && _controller.Settings.StartWithWindows)
            {
                StartupHint.Text = "Windows did not let Num Deck add its startup entry. Turn this off and on to try again.";
                StartupHint.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
            }
            else
            {
                StartupHint.Text = _controller.Settings.StartWithWindows
                    ? "Uses your Windows sign-in startup list."
                    : "Num Deck will not open by itself at sign-in.";
                StartupHint.SetResourceReference(TextBlock.ForegroundProperty, "TextMutedBrush");
            }
        }

        private void OpenSettingsFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Directory.CreateDirectory(_controller.Store.SettingsDirectory);
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + _controller.Store.SettingsDirectory + "\"")
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Log.Error("Open settings folder", ex);
                _controller.ShowToast("Could not open folder", ex.Message, "closeBox", "red", true);
            }
        }

        private void ExportSetup_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Export Num Deck setup",
                Filter = "Num Deck setup (*.numdeck.json)|*.numdeck.json|JSON file (*.json)|*.json",
                FileName = "NumDeck-setup.numdeck.json",
                AddExtension = true,
                OverwritePrompt = true
            };
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }
            if (_controller.Store.Export(_controller.Settings, dialog.FileName))
            {
                _controller.ShowToast("Setup exported", Path.GetFileName(dialog.FileName), "download", "green", true);
            }
            else
            {
                _controller.ShowToast("Export failed", _controller.Store.LastError ?? "Could not write the file.", "closeBox", "red", true);
            }
        }

        private void ImportSetup_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Import Num Deck setup",
                Filter = "Num Deck setup (*.numdeck.json;*.json)|*.numdeck.json;*.json|All files (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }
            if (!_controller.Store.TryImport(dialog.FileName, out var imported, out var error) || imported == null)
            {
                _controller.ShowToast("Import failed", error, "closeBox", "red", true);
                return;
            }
            if (!ShowConfirm(
                    "Import this setup?",
                    "This replaces your current keys, both layers, theme, and behavior settings with the ones in the file.",
                    "Import setup"))
            {
                return;
            }
            _controller.ReplaceSettings(imported);
            _controller.ShowToast("Setup imported", "Your deck is ready", "check", "green", true);
        }

        private void ResetEverything_Click(object sender, RoutedEventArgs e)
        {
            if (!ShowConfirm(
                    "Reset Num Deck?",
                    "Every key on both layers, your theme, and your behavior settings go back to the defaults. This cannot be undone.",
                    "Reset everything",
                    danger: true))
            {
                return;
            }
            _controller.ReplaceSettings(DefaultSettings.Create());
            _controller.ShowToast("Num Deck reset", "Everything is back to the defaults", "restart", "accent", true);
        }

        private bool ShowConfirm(string title, string message, string confirmText, string cancelText = "Cancel", bool danger = false)
        {
            var dialog = new ConfirmDialog(title, message, confirmText, cancelText, danger);
            if (IsVisible)
            {
                dialog.Owner = this;
            }
            return dialog.ShowDialog() == true;
        }
    }
}
