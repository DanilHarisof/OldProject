using Avalonia.Controls;

namespace Buttons
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void HelloBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameTb.Text))
            {
                PrintLb.Content = $"Привет, {NameTb.Text}!";
            }
        }

        private void OpenWindowBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ExampleOpenWindow exampleOpenWindow = new ExampleOpenWindow();
            exampleOpenWindow.Show();
            this.Close();
        }
    }
}