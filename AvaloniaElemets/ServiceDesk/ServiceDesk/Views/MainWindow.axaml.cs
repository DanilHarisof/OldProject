using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace ServiceDesk.Views;

public partial class MainWindow : Window
{
    public static NavigationPage NavPageInstance { get; set; }
    public static ContentPage RootPage { get; set; }

    public MainWindow()
    {
        InitializeComponent();
        NavPageInstance = NavPage;
        RootPage = new ContentPage
        {
            Header = "Заявки", 
            Content = new ZayavkaList(), 
            Background = Brushes.Black
        };
    }

    private void ZayavkiTapped(object sender, TappedEventArgs e)
    {
        NavPageInstance.PushAsync(RootPage);
    }

    private void CatalogTapped(object sender, TappedEventArgs e)
    {
        NavPageInstance.PushAsync(new ContentPage
        {
            Header = "Каталог услуг", 
            Content = new ServiceCatalog()
        });
    }

    private void MenuClicked(object sender, RoutedEventArgs e)
    {
        Shell.IsOpen = true;
    }

    private void ReportClicked(object sender, RoutedEventArgs e)
    {
        ReportWindow window = new ReportWindow();
        window.Show();
    }
}