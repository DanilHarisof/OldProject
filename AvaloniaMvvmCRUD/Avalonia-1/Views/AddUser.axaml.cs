using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia_1.Models;
using Avalonia_1.ViewModels;

namespace Avalonia_1.Views
{
    public partial class AddUser : Window
    {
        public AddUser(User? user = null)
        {
            InitializeComponent();
            DataContext = new AddViewModel(user);
        }

        private void btnAdd_Click(object? sender, RoutedEventArgs e)
        {
            if (DataContext is AddViewModel viewModel)
            {
                viewModel.Save();
                this.Close();
            }
        }
    }
}