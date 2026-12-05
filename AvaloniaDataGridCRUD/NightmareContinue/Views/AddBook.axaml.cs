using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using NightmareContinue.Models;
using NightmareContinue.ViewModels;

namespace NightmareContinue;

public partial class AddBook : Window
{
    AddBookViewModel addBookViewModel { get; set; } = new AddBookViewModel();
    public AddBook()
    {
        InitializeComponent();
        DataContext = addBookViewModel;
    }

    public AddBook(Book book)
    {
        InitializeComponent();
        Author.Text = book.Author;
        Genre.Text = book.GenreId.ToString();
        NameBook.Text = book.Name;
        Year.Text = book.Year.ToString();
    }

    private void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Book newBook = new Book
        {
            Author = Author.Text,
            GenreId = int.Parse(Genre.Text),
            Name = NameBook.Text,
            Year = int.Parse(Year.Text)
        };

        addBookViewModel.Add(newBook);
        Close();
    }
}