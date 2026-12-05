using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ServiceDesk.Views;

public partial class Step3Cost : UserControl
{
    public Step3Cost()
    {
        InitializeComponent();
    }

    private void SaveClicked(object sender, RoutedEventArgs e)
    {
        MainWindow.NavPageInstance.PushAsync(MainWindow.RootPage);
    }
    
    private void Undo_OnClick(object? sender, RoutedEventArgs e)
    {
        MainWindow.NavPageInstance.PopAsync();
    }
}