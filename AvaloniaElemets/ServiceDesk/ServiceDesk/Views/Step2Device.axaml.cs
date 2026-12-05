using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ServiceDesk.Views;

public partial class Step2Device : UserControl
{
    public Step2Device()
    {
        InitializeComponent();
    }

    private void NextClicked(object sender, RoutedEventArgs e)
    {
        MainWindow.NavPageInstance.PushAsync(new ContentPage
        {
            Header = "Шаг 3/3. Стоимость и срок",
            Content = new Step3Cost()
        });
    }
    
    private void Undo_OnClick(object? sender, RoutedEventArgs e)
    {
        MainWindow.NavPageInstance.PopAsync();
    }
}