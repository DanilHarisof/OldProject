using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using NightmareContinue.Models;
using NightmareContinue.ViewModels;

namespace NightmareContinue;

public partial class DataPage : UserControl
{
    DataPageViewModel viewModel { get; set; } = new DataPageViewModel();
    public DataPage()
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.Refresh();
    }

    private void TextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        viewModel.Refresh();
    }

    private async void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AddBook AddBookPage = new AddBook();


        if (TopLevel.GetTopLevel(this) is Window owner)
            await AddBookPage.ShowDialog(owner);

        viewModel.Refresh();
    }

    private async void Delete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var confirm = new DeleteWindow();

        if (BooksDG.SelectedItem != null && TopLevel.GetTopLevel(this) is Window owner && await confirm.ShowDialog<bool>(owner))
        {
            viewModel.Delete(BooksDG.SelectedItem as Book);
        }
    }

    private async void BooksDG_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        AddBook AddBookPage = new AddBook(BooksDG.SelectedItem as Book);

        if (TopLevel.GetTopLevel(this) is Window owner)
            await AddBookPage.ShowDialog(owner);

        viewModel.Refresh();
    }
}