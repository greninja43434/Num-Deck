using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using NumDeck.Core.Models;

namespace NumDeck.Controls
{
    /// <summary>A small themed dropdown built from a button, popup, and list box.</summary>
    public partial class SelectBox : UserControl
    {
        private readonly List<SelectOption> _options = new List<SelectOption>();
        private bool _suppress;
        private DateTime _lastClosedUtc = DateTime.MinValue;

        public SelectBox()
        {
            InitializeComponent();
            PreviewKeyDown += OnPreviewKeyDown;
            DropDown.Closed += (_, _) => _lastClosedUtc = DateTime.UtcNow;
        }

        public event EventHandler? SelectionChanged;

        public string SelectedValue { get; private set; } = "";

        public void SetOptions(IEnumerable<SelectOption> options, string? selectedValue)
        {
            _suppress = true;
            _options.Clear();
            _options.AddRange(options);
            OptionsList.ItemsSource = null;
            OptionsList.ItemsSource = _options;

            var match = _options.FirstOrDefault(o => string.Equals(o.Value, selectedValue, StringComparison.Ordinal))
                        ?? _options.FirstOrDefault();
            SelectedValue = match?.Value ?? "";
            OptionsList.SelectedItem = match;
            SelectedText.Text = match?.Label ?? "Select...";
            _suppress = false;
        }

        public void SetSelectedValue(string? value)
        {
            var match = _options.FirstOrDefault(o => string.Equals(o.Value, value, StringComparison.Ordinal));
            if (match == null)
            {
                return;
            }
            _suppress = true;
            SelectedValue = match.Value;
            OptionsList.SelectedItem = match;
            SelectedText.Text = match.Label;
            _suppress = false;
        }

        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (_options.Count == 0)
            {
                return;
            }
            if (DropDown.IsOpen)
            {
                DropDown.IsOpen = false;
                return;
            }
            // Clicking the button while the popup is open closes the popup on mouse-down.
            // Ignore that same click so the popup does not reopen immediately.
            if ((DateTime.UtcNow - _lastClosedUtc).TotalMilliseconds < 140)
            {
                return;
            }
            PopupBorder.Width = Math.Max(ActualWidth, 180);
            DropDown.IsOpen = true;
            if (OptionsList.SelectedItem is SelectOption selected)
            {
                OptionsList.ScrollIntoView(selected);
            }
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (DropDown.IsOpen)
                {
                    OptionsList.Focus();
                }
            }), DispatcherPriority.Input);
        }

        private void OptionsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppress)
            {
                return;
            }
            if (OptionsList.SelectedItem is SelectOption option)
            {
                Commit(option);
            }
        }

        private void OptionsList_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var container = ItemsControl.ContainerFromElement(OptionsList, e.OriginalSource as DependencyObject) as ListBoxItem;
            if (container?.DataContext is SelectOption option)
            {
                Commit(option);
                e.Handled = true;
            }
        }

        private void OptionsList_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                DropDown.IsOpen = false;
                ToggleButton.Focus();
                e.Handled = true;
            }
        }

        private void Commit(SelectOption option)
        {
            var changed = !string.Equals(SelectedValue, option.Value, StringComparison.Ordinal);
            _suppress = true;
            SelectedValue = option.Value;
            SelectedText.Text = option.Label;
            OptionsList.SelectedItem = option;
            _suppress = false;
            DropDown.IsOpen = false;
            if (changed)
            {
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && DropDown.IsOpen)
            {
                DropDown.IsOpen = false;
                ToggleButton.Focus();
                e.Handled = true;
                return;
            }
            if (!DropDown.IsOpen && ToggleButton.IsKeyboardFocused &&
                (e.Key == Key.Enter || e.Key == Key.Space || e.Key == Key.Down || e.Key == Key.Up))
            {
                ToggleButton_Click(ToggleButton, new RoutedEventArgs());
                e.Handled = true;
            }
        }
    }
}
