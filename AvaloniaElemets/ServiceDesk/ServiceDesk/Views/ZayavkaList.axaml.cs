using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ServiceDesk.Views;

public partial class ZayavkaList : UserControl
{
    public ZayavkaList()
    {
        InitializeComponent();

        List<Zayavka> list = new List<Zayavka>
        {
            new Zayavka { Number = 1, Client = "Иван", Status = "В работе", Progress = 23 },
            new Zayavka { Number = 2, Client = "Костя", Status = "Принята", Progress = 56 },
            new Zayavka { Number = 3, Client = "Валентина", Status = "Готова", Progress = 79 }
        };

        foreach (Zayavka z in list)
        {
            CardsHost.Children.Add(new ZayavkaMiniCard(z));
        }
    }

    private void NewClicked(object sender, RoutedEventArgs e)
    {
        MainWindow.NavPageInstance.PushAsync(new ContentPage
        {
            Header = "Шаг 1/3. Клиент",
            Foreground = Foreground = Avalonia.Media.Brushes.White,
            Content = new Step1Client()
        });
    }
}