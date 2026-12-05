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
    /// Логика взаимодействия для Otchet.xaml
    /// </summary>
    public partial class Otchet : Page
    {
        private Users currentUser;

        public Otchet(Users user)
        {
            InitializeComponent();
            currentUser = user;
            dpFrom.SelectedDate = DateTime.Today.AddDays(-7);
            dpTo.SelectedDate = DateTime.Today;
            LoadReport();
        }

        private void btnShow_Click(object sender, RoutedEventArgs e) => LoadReport();

        private void LoadReport()
        {
            if (dpFrom.SelectedDate == null || dpTo.SelectedDate == null) return;
            DateTime from = dpFrom.SelectedDate.Value.Date;
            DateTime to = dpTo.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

            var salesData = ConnectionToBD.Context.Sales
                .Where(s => s.Date >= from && s.Date <= to)
                .ToList();

            var sales = salesData.Select(s => new
            {
                s.Sale_ID,
                s.Date,
                s.Time,
                Cashier = ConnectionToBD.Context.Users
                    .Where(u => u.User_ID == s.Cashier_ID)
                    .Select(u => u.FIO)
                    .FirstOrDefault() ?? "Неизвестно",
                Client = ConnectionToBD.Context.Clients
                    .Where(c => c.ID_Client == s.Client_ID)
                    .Select(c => c.First_Name + " " + c.Second_Name)
                    .FirstOrDefault() ?? "Без клиента",
                s.Type_of_payment,
                s.Discount_size,
                s.Final_price
            }).ToList();

            dgSales.ItemsSource = sales;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
