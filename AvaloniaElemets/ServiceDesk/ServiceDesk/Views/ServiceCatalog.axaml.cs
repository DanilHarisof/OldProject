using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ServiceDesk.Views;

public partial class ServiceCatalog : UserControl
{
    public ServiceCatalog()
    {
        InitializeComponent();

        List<string> uslugi = new List<string>
        {
            "Диагностика — 500 ₽",
            "Замена экрана — 3000 ₽",
            "Чистка от пыли — 800 ₽"
        };

        CatalogList.ItemsSource = uslugi;
    }

    private void Undo_OnClick(object? sender, RoutedEventArgs e)
    {
        MainWindow.NavPageInstance.PopAsync();
    }
}