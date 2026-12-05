using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace NightmareContinue;

public partial class DeleteWindow : Window
{
    public DeleteWindow()
    {
        InitializeComponent();
    }

    private void Yes_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(true);
    }

    private void No_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(false);
    }
}