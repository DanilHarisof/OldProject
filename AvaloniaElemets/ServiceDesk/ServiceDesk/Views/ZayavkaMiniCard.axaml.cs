using Avalonia.Controls;
using Avalonia.Input;

namespace ServiceDesk.Views;

public partial class ZayavkaMiniCard : UserControl
{
    public ZayavkaMiniCard()
    {
        InitializeComponent();
    }

    public ZayavkaMiniCard(Zayavka zayavka)
    {
        InitializeComponent();
        NumberText.Text = zayavka.Number.ToString();
        ClientText.Text = zayavka.Client;
        ProgressBar.Value = zayavka.Progress;
        Badge.Status = zayavka.Status;
    }
    
    private void InputElement_OnTapped(object? sender, TappedEventArgs e)
    {
        MainWindow.NavPageInstance.PushAsync(new ContentPage
        {
            Header = "Карточка заявки", 
            Content = new ZayavkaCard()
        });
    }
}