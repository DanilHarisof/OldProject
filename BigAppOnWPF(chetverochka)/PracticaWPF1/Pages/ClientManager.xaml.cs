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
    /// Логика взаимодействия для ClientManager.xaml
    /// </summary>
    public partial class ClientManager : Page
    {
        private Users currentUser;

        public ClientManager(Users user)
        {
            InitializeComponent();
            currentUser = user;
            LoadUsers();
            LoadRoles();
            panelAddUser.Visibility = Visibility.Collapsed;
        }

        private void LoadUsers()
        {
            dgUsers.ItemsSource = ConnectionToBD.Context.Users.Include("Roles").ToList();
        }

        private void LoadRoles()
        {
            var roles = ConnectionToBD.Context.Roles.ToList();
            cmbRole.ItemsSource = roles.Select(r => r.Name_Role).ToList();
            if (cmbRole.Items.Count > 0)
                cmbRole.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            txtFIO.Text = "";
            txtLogin.Text = "";
            txtPassword.Password = "";
            if (cmbRole.Items.Count > 0)
                cmbRole.SelectedIndex = 0;
            panelAddUser.Visibility = Visibility.Visible;
        }

        private void btnSaveUser_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFIO.Text) || string.IsNullOrEmpty(txtLogin.Text) ||
                string.IsNullOrEmpty(txtPassword.Password) || cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            string login = txtLogin.Text;
            if (ConnectionToBD.Context.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Логин уже существует!");
                return;
            }
            string roleName = cmbRole.SelectedItem.ToString();
            Roles role = ConnectionToBD.Context.Roles.First(r => r.Name_Role == roleName);
            Users newUser = new Users();
            newUser.FIO = txtFIO.Text;
            newUser.Login = login;
            newUser.Password = txtPassword.Password;
            newUser.Role_ID = role.Id_Role;
            newUser.Blocked = false;
            ConnectionToBD.Context.Users.Add(newUser);
            ConnectionToBD.Context.SaveChanges();
            MessageBox.Show("Пользователь добавлен!");
            panelAddUser.Visibility = Visibility.Collapsed;
            LoadUsers();
        }

        private void btnCancelUser_Click(object sender, RoutedEventArgs e) => panelAddUser.Visibility = Visibility.Collapsed;

        private void btnBlock_Click(object sender, RoutedEventArgs e)
        {
            Users selected = dgUsers.SelectedItem as Users;
            if (selected == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }
            Users user = ConnectionToBD.Context.Users.Find(selected.User_ID);
            if (user != null)
            {
                user.Blocked = !user.Blocked;
                ConnectionToBD.Context.SaveChanges();
                LoadUsers();
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
