using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Avalonia_1.Views
{
    public partial class ConfirmDialog : Window
    {
        public ConfirmDialog(string text)
        {
            InitializeComponent();
            QuestionText.Text = text;
        }

        private void btnYes_Click(object? sender, RoutedEventArgs e) => Close(true);
        private void btnNo_Click(object? sender, RoutedEventArgs e) => Close(false);
    }
}