using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using NightmareContinue.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace NightmareContinue.ViewModels
{
    internal partial class DataPageViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ObservableCollection<Book> _books = new();

        [ObservableProperty]
        private string _searchText = "";

        public DataPageViewModel()
        {
            Refresh();
        }

        public void OnSearchTextChanged()
        {
            Refresh();
        }

        public void Refresh()
        {
            var query = Db.NightmareContinueContext.Books.Include(t => t.Genre).ToList();
            if (string.IsNullOrEmpty(SearchText) == false)
                query = query.Where(t => t.Name.ToLower().Contains(SearchText.ToLower())).ToList();
            Books = new ObservableCollection<Book>(query);
        }

        public void Delete(Book book)
        {
            Db.NightmareContinueContext.Books.Remove(book);
            Db.NightmareContinueContext.SaveChanges();
            Refresh();
        }
    }
}
