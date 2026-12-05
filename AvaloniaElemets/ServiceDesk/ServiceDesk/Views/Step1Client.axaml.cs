using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ServiceDesk.Views;

public partial class Step1Client : UserControl
{
    public Step1Client()
    {
        InitializeComponent();
    }

    private void NextClicked(object sender, RoutedEventArgs e)
    {
        MainWindow.NavPageInstance.PushAsync(new ContentPage
        {
            Header = "Шаг 2/3. Устройство", 
            Content = new Step2Device()
        });
    }

    private void Undo_OnClick(object? sender, RoutedEventArgs e)
    {
        MainWindow.NavPageInstance.PopAsync();
    }
}