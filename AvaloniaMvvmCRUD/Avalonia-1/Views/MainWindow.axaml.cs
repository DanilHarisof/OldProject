using Avalonia.Controls;

namespace Avalonia_1.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MainControl.Content = new LoginPage();
    }
}