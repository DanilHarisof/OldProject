using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using new_nightmare.Models;
using new_nightmare.ViewModels;

namespace new_nightmare;

public partial class ConfirmPage : Window
{
    public ConfirmPage()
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