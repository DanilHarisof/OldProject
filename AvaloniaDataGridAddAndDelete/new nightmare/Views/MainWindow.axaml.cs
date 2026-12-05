using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using new_nightmare.Models;
using new_nightmare.ViewModels;
using System.Collections.ObjectModel;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace new_nightmare.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            StudentsDG.ItemsSource = Models.DbConnection.avaloniaPracticaContext.Students
                .Include(u => u.Group).ToList();
        }

        void Refresh()
        {
            var query = Models.DbConnection.avaloniaPracticaContext.Students
                .Include(u => u.Group).ToList();

            string? search = SearchBox.Text;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.Fio.ToLower().Contains(search.ToLower())).ToList();
            }
            StudentsDG.ItemsSource = query;
        }

        private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
        {
            Refresh();
        }

        private async void DeleteBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var confirm = new ConfirmPage();
            if (StudentsDG.SelectedItem != null && await confirm.ShowDialog<bool>(this))
            {
                Models.DbConnection.avaloniaPracticaContext.Students.Remove(StudentsDG.SelectedItem as Student);
                Models.DbConnection.avaloniaPracticaContext.SaveChanges();
                Refresh();
            }
        }

        private async void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var addStudent = new AddStudentWindow();
            Student? result = await addStudent.ShowDialog<Student>(this);
            if (result != null)
            {
                Models.DbConnection.avaloniaPracticaContext.Students.Add(result);
                Models.DbConnection.avaloniaPracticaContext.SaveChanges();
                Refresh();
            }

        }

    }
}