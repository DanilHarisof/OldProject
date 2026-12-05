using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для Avtorization.xaml
    /// </summary>
    public partial class Avtorization : Page
    {
        public Avtorization()
        {
            InitializeComponent();
        }

        int count = 0;
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = ConnectionToBD.Context.Users.FirstOrDefault(
                u => u.Login == txtLogin.Text && u.Password == pbPassword.Password);

            if (user != null)
                NavigationService.Navigate(new MainPageMenu(user));
            else if (count < 2) 
            {
                Errors.Text = "Неверный логин или пароль!";
                count++;
            }
            else
            {
                Errors.Text = "Похоже, вы забыли пароль. Обратитесь к администратору";
            }
        }
    }
}
