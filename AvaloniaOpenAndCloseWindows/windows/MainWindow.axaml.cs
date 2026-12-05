using Avalonia.Controls;
using Avalonia.Interactivity;

namespace windows
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ClickButon(object? sender, RoutedEventArgs e)
        {
            var aboutWindow = new NameOfWindow();
            aboutWindow.Show();  // без this, без await
            Close();
        }
    }
}