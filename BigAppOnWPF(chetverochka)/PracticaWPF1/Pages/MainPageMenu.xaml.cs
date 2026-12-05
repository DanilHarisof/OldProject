using PracticaWPF1.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PracticaWPF1.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPageMenu.xaml
    /// </summary>
    public partial class MainPageMenu : Page
    {
        private Users currentUser;
        private string roleName;

        public MainPageMenu(Users user)
        {
            InitializeComponent();
            currentUser = user;
            Roles role = ConnectionToBD.Context.Roles.Find(user.Role_ID);
            if (role != null)
                roleName = role.Name_Role;

            WelcomeMessage.Text = $"Добро пожаловать {user.FIO} ({roleName})";
            btnKorzina.Visibility = Visibility.Visible;
            if (roleName == "Менеджер" || roleName == "Администратор")
            {
                btnProductManager.Visibility = Visibility.Visible;
                btnOtchet.Visibility = Visibility.Visible;
            }
            else
            {
                btnProductManager.Visibility = Visibility.Collapsed;
                btnOtchet.Visibility = Visibility.Collapsed;
            }
            if (roleName == "Администратор")
                btnClientManager.Visibility = Visibility.Visible;
            else
                btnClientManager.Visibility = Visibility.Collapsed;
        }

        private void btnKorzina_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new Korzina(currentUser));
        private void btnProductManager_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ProductManager(currentUser));
        private void btnOtchet_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new Otchet(currentUser));
        private void btnClientManager_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ClientManager(currentUser));
        private void btnExit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}
