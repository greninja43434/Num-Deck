using System.Windows;
using System.Windows.Input;

namespace NumDeck
{
    /// <summary>A themed replacement for the stock Windows message box.</summary>
    public partial class ConfirmDialog : Window
    {
        public ConfirmDialog(string title, string message, string confirmText, string cancelText = "Cancel", bool danger = false)
        {
            InitializeComponent();
            TitleText.Text = title;
            MessageText.Text = message;
            ConfirmButton.Content = confirmText;
            CancelButton.Content = cancelText;
            if (danger)
            {
                ConfirmButton.Style = (Style)FindResource("DangerSolidButton");
            }
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Root_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                try
                {
                    DragMove();
                }
                catch
                {
                }
            }
        }
    }
}
