using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using NumDeck.Platform;

namespace NumDeck
{
    /// <summary>A tiny click-through popup that confirms which action ran. It never takes focus.</summary>
    public partial class ToastWindow : Window
    {
        private readonly DispatcherTimer _timer;
        private bool _closing;
        private int _generation;

        public ToastWindow()
        {
            InitializeComponent();
            _timer = new DispatcherTimer();
            _timer.Tick += OnTimerTick;
            SourceInitialized += OnSourceInitialized;
        }

        public void ShowAction(string label, string hint, string iconKey, string colorKey)
        {
            if (_closing)
            {
                return;
            }
            ToastLabel.Text = label;
            ToastHint.Text = hint;
            ToastIcon.IconKey = iconKey;
            ToastIcon.Stroke = TileBrushes.Get(colorKey, false);
            IconBadge.Background = TileBrushes.Get(colorKey, true);

            var workArea = SystemParameters.WorkArea;
            Left = workArea.Left + (workArea.Width - Width) / 2.0;
            Top = workArea.Bottom - Height - 12;

            _timer.Stop();
            _generation++;
            BeginAnimation(OpacityProperty, null);
            Opacity = 0;
            if (!IsVisible)
            {
                Show();
            }
            BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(130)));
            _timer.Interval = TimeSpan.FromMilliseconds(1550);
            _timer.Start();
        }

        public void CloseForExit()
        {
            _closing = true;
            _timer.Stop();
            try
            {
                Close();
            }
            catch
            {
            }
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            _timer.Stop();
            var generation = _generation;
            var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(240));
            fade.Completed += (_, _) =>
            {
                if (!_closing && generation == _generation)
                {
                    Hide();
                }
            };
            BeginAnimation(OpacityProperty, fade);
        }

        private void OnSourceInitialized(object? sender, EventArgs e)
        {
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                const int wsExTransparent = 0x20;
                var exStyle = NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE);
                exStyle |= (int)(NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW | wsExTransparent);
                NativeMethods.SetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE, exStyle);
            }
            catch (Exception ex)
            {
                Log.Error("Toast style", ex);
            }
        }
    }
}
