using System;
using System.Drawing;
using System.Windows;
using NumDeck.Core.Models;
using NumDeck.Core.Theming;
using Forms = System.Windows.Forms;

namespace NumDeck.Platform
{
    /// <summary>Small notification-area icon that keeps Num Deck reachable while its window is hidden.</summary>
    public sealed class TrayIconService : IDisposable
    {
        private readonly AppController _controller;
        private Forms.NotifyIcon? _icon;
        private Forms.ContextMenuStrip? _menu;
        private Forms.ToolStripMenuItem? _pauseItem;
        private bool _disposed;

        public TrayIconService(AppController controller)
        {
            _controller = controller;
        }

        public void Initialize()
        {
            Icon? appIcon = null;
            try
            {
                var resource = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/NumDeck.ico"));
                if (resource != null)
                {
                    // Keep the resource stream alive for the lifetime of the icon.
                    appIcon = new Icon(resource.Stream);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Tray icon", ex);
            }

            _menu = new Forms.ContextMenuStrip
            {
                ShowImageMargin = false,
                ShowCheckMargin = false,
                Padding = new Forms.Padding(4)
            };

            var openItem = new Forms.ToolStripMenuItem("Open Num Deck");
            openItem.Font = new Font(openItem.Font, System.Drawing.FontStyle.Bold);
            openItem.Click += (_, _) => _controller.ShowMainWindow(null);

            _pauseItem = new Forms.ToolStripMenuItem("Pause deck");
            _pauseItem.Click += (_, _) => _controller.TogglePause();

            var settingsItem = new Forms.ToolStripMenuItem("Settings...");
            settingsItem.Click += (_, _) => _controller.ShowMainWindow("settings");

            var exitItem = new Forms.ToolStripMenuItem("Exit Num Deck");
            exitItem.Click += (_, _) => _controller.Exit();

            _menu.Items.Add(openItem);
            _menu.Items.Add(new Forms.ToolStripSeparator());
            _menu.Items.Add(_pauseItem);
            _menu.Items.Add(settingsItem);
            _menu.Items.Add(new Forms.ToolStripSeparator());
            _menu.Items.Add(exitItem);
            _menu.Opening += (_, _) => UpdateState();

            _icon = new Forms.NotifyIcon
            {
                Icon = appIcon ?? SystemIcons.Application,
                Text = "Num Deck",
                Visible = true,
                ContextMenuStrip = _menu
            };
            _icon.MouseClick += (_, e) =>
            {
                if (e.Button == Forms.MouseButtons.Left)
                {
                    _controller.ShowMainWindow(null);
                }
            };

            UpdateState();
            ApplyTheme(WpfTheme.Current);
        }

        public void UpdateState()
        {
            if (_icon == null)
            {
                return;
            }
            var state = _controller.IsPaused ? "Paused" : "Active";
            var layer = NativeMethods.IsNumLockOn() ? "Lock ON" : "Lock OFF";
            var text = "Num Deck - " + state + " - " + layer;
            _icon.Text = text.Length > 63 ? text.Substring(0, 63) : text;
            if (_pauseItem != null)
            {
                _pauseItem.Text = _controller.IsPaused ? "Resume deck" : "Pause deck";
            }
        }

        public void ShowBackgroundTip()
        {
            if (_icon == null)
            {
                return;
            }
            try
            {
                _icon.ShowBalloonTip(3500, "Num Deck is still running", "Your numpad deck stays active. Right-click the tray icon to pause or exit.", Forms.ToolTipIcon.Info);
            }
            catch
            {
                // Balloon tips are optional.
            }
        }

        public void ApplyTheme(ThemeConfig theme)
        {
            if (_menu == null)
            {
                return;
            }
            var d = ThemeDerivation.Derive(theme);
            var background = ToColor(d.SurfaceElevated);
            var hover = ToColor(ColorUtil.Mix(d.SurfaceElevated, d.TextPrimary, 0.10));
            var text = ToColor(d.TextPrimary);
            var border = ToColor(d.BorderStrong);
            var muted = ToColor(d.TextMuted);

            _menu.BackColor = background;
            _menu.ForeColor = text;
            _menu.Renderer = new TrayMenuRenderer(background, hover, text, border, muted);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            try
            {
                if (_icon != null)
                {
                    _icon.Visible = false;
                    _icon.Dispose();
                    _icon = null;
                }
                _menu?.Dispose();
                _menu = null;
            }
            catch
            {
            }
        }

        private static Color ToColor(string hex)
        {
            var (r, g, b) = ColorUtil.Parse(hex);
            return Color.FromArgb(255, r, g, b);
        }

        private sealed class TrayMenuRenderer : Forms.ToolStripProfessionalRenderer
        {
            private readonly Color _background;
            private readonly Color _hover;
            private readonly Color _text;
            private readonly Color _border;
            private readonly Color _muted;

            public TrayMenuRenderer(Color background, Color hover, Color text, Color border, Color muted)
                : base(new TrayColorTable(background, border))
            {
                _background = background;
                _hover = hover;
                _text = text;
                _border = border;
                _muted = muted;
            }

            protected override void OnRenderToolStripBackground(Forms.ToolStripRenderEventArgs e)
            {
                using var brush = new SolidBrush(_background);
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }

            protected override void OnRenderToolStripBorder(Forms.ToolStripRenderEventArgs e)
            {
                using var pen = new Pen(_border);
                var rect = new Rectangle(0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }

            protected override void OnRenderMenuItemBackground(Forms.ToolStripItemRenderEventArgs e)
            {
                if (e.Item.Selected && e.Item.Enabled)
                {
                    using var brush = new SolidBrush(_hover);
                    e.Graphics.FillRectangle(brush, new Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2));
                }
            }

            protected override void OnRenderItemText(Forms.ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = e.Item.Enabled ? _text : _muted;
                base.OnRenderItemText(e);
            }

            protected override void OnRenderSeparator(Forms.ToolStripSeparatorRenderEventArgs e)
            {
                using var pen = new Pen(_border);
                var y = e.Item.Height / 2;
                e.Graphics.DrawLine(pen, 10, y, e.Item.Width - 10, y);
            }
        }

        private sealed class TrayColorTable : Forms.ProfessionalColorTable
        {
            private readonly Color _background;
            private readonly Color _border;

            public TrayColorTable(Color background, Color border)
            {
                _background = background;
                _border = border;
            }

            public override Color ToolStripDropDownBackground => _background;
            public override Color MenuBorder => _border;
            public override Color MenuItemBorder => _background;
            public override Color MenuItemSelected => _background;
            public override Color ImageMarginGradientBegin => _background;
            public override Color ImageMarginGradientMiddle => _background;
            public override Color ImageMarginGradientEnd => _background;
            public override Color SeparatorDark => _border;
            public override Color SeparatorLight => _border;
        }
    }
}
