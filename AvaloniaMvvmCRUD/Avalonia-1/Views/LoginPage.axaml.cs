using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia_1.Models;
using Avalonia_1.ViewModels;

namespace Avalonia_1.Views
{
    public partial class LoginPage : UserControl
    {
        private LoginPageViewModel viewModel { get; set; }

        public LoginPage()
        {
            InitializeComponent();
            viewModel = new LoginPageViewModel();
            DataContext = viewModel;
        }
       

        private async void btnTest_Click(object? sender, RoutedEventArgs e)
        {
            var window = new AddUser();

            if (TopLevel.GetTopLevel(this) is Window owner)
                await window.ShowDialog(owner);   // ждём закрытия окна 
            else
                window.Show();

            viewModel.Refresh();                  // обновляем список ПОСЛЕ сохранения 
        }

        private async void MainDataGridUsers_DoubleTapped(object? sender, TappedEventArgs e)
        {
            if (viewModel.SelectedUser is not User selected) return;

            var window = new AddUser(selected);   // режим редактирования 
            if (TopLevel.GetTopLevel(this) is Window owner)
                await window.ShowDialog(owner);

            viewModel.Refresh();
        }

        private async void btnDelete_Click(object? sender, RoutedEventArgs e)
        {
            if (viewModel.SelectedUser is not User selected) return;
            var dialog = new ConfirmDialog($"Удалить пользователя {selected.Name}?");
            if (TopLevel.GetTopLevel(this) is Window owner
            && await dialog.ShowDialog<bool>(owner))
            {
                viewModel.DeleteSelected();
            }
        }
    }
}