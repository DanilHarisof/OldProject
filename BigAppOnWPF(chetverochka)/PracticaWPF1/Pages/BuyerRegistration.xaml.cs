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
    /// Логика взаимодействия для BuyerRegistration.xaml
    /// </summary>

    public partial class BuyerRegistration : Page
    {
        private Users currentUser;
        private string phone;
        private Korzina korzinaPage;

        public BuyerRegistration(Users user, string phone, Korzina korzinaPage)
        {
            InitializeComponent();
            currentUser = user;
            this.phone = phone;
            this.korzinaPage = korzinaPage;
            txtPhone.Text = phone;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Проверка: только цифры
            bool isDigits = true;
            foreach (char c in phone)
                if (char.IsDigit(c) == false)
                {
                    isDigits = false;
                    break;
                }
            if (string.IsNullOrEmpty(txtLastName.Text) || string.IsNullOrEmpty(txtFirstName.Text) || isDigits == false)
            {
                MessageBox.Show("Заполните все поля (телефон должен содержать только цифры)!");
                return;
            }
            if (ConnectionToBD.Context.Clients.Any(c => c.Phone == phone))
            {
                MessageBox.Show("Клиент с таким номером уже существует!");
                return;
            }
            Clients client = new Clients();
            client.Phone = phone;
            client.Second_Name = txtLastName.Text;
            client.First_Name = txtFirstName.Text;
            client.BirthDay = dpBirth.SelectedDate.Value;
            client.Discount = 5;
            ConnectionToBD.Context.Clients.Add(client);
            ConnectionToBD.Context.SaveChanges();
            MessageBox.Show("Клиент зарегистрирован!");
            korzinaPage.SetClient(client);
            NavigationService.GoBack();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
