using PracticaWPF1.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для CheckWindow.xaml
    /// </summary>

    public partial class CheckWindow : Page
    {
        private Users currentUser;
        private List<CartItem> cart;
        private Clients client;
        private double totalWithDiscount;
        private double discountAmount;
        private double subtotal;

        public CheckWindow(Users user, List<CartItem> cart, Clients client)
        {
            InitializeComponent();
            currentUser = user;
            this.cart = cart;
            this.client = client;

            subtotal = 0;
            foreach (var item in cart)
                subtotal += item.Tovar.Cost * item.Quantity;
            double discountPercent = 0;
            if (client != null)
                discountPercent = client.Discount;
            discountAmount = subtotal * discountPercent / 100;
            totalWithDiscount = subtotal - discountAmount;

            lstCheckItems.ItemsSource = cart;
            lstCheckItems.DisplayMemberPath = "DisplayText";

            txtSubtotal.Text = subtotal.ToString();
            txtDiscount.Text = discountAmount.ToString();
            txtTotal.Text = totalWithDiscount.ToString();
        }

        private void txtCashReceived_TextChanged(object sender, TextChangedEventArgs e)
        {
            ComboBoxItem selected = cmbPayment.SelectedItem as ComboBoxItem;
            if (selected != null && selected.Content.ToString() == "Наличные")
            {
                if (double.TryParse(txtCashReceived.Text, out double received))
                {
                    if (received < totalWithDiscount)
                    {
                        txtChange.Text = "0";
                        return;
                    }
                    txtChange.Text = (received - totalWithDiscount).ToString();
                }
                else txtChange.Text = "0";
            }
            else txtChange.Text = "0";
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxItem selected = cmbPayment.SelectedItem as ComboBoxItem;
            string paymentType = selected.Content.ToString();

            if (paymentType == "Наличные")
            {
                if (double.TryParse(txtCashReceived.Text, out double received) == false || received < totalWithDiscount)
                {
                    MessageBox.Show("Введите корректную сумму, не меньше итоговой!");
                    return;
                }
            }

            try
            {
                // Проверяем, что Client_ID существует в таблице Clients
                int clientId = 0;
                if (client != null)
                {
                    // Проверяем, существует ли клиент в БД
                    var existingClient = ConnectionToBD.Context.Clients.Find(client.ID_Client);
                    if (existingClient != null)
                        clientId = client.ID_Client;
                    else
                        clientId = 0; // или используйте null, если поле nullable
                }

                Sales sale = new Sales();
                sale.Date = DateTime.Now.Date;
                sale.Time = DateTime.Now.TimeOfDay;
                sale.Cashier_ID = currentUser.User_ID;
                sale.Client_ID = clientId; // 0 - означает "без клиента"
                sale.Type_of_payment = paymentType;
                sale.Discount_size = discountAmount;
                sale.Final_price = totalWithDiscount;

                ConnectionToBD.Context.Sales.Add(sale);
                ConnectionToBD.Context.SaveChanges();

                foreach (var item in cart)
                {
                    Sales_things saleThing = new Sales_things();
                    saleThing.sale_ID = sale.Sale_ID;
                    saleThing.ID_tovar = item.Tovar.ID_tovar;
                    saleThing.Amount = item.Quantity;
                    saleThing.Sale_price = item.Tovar.Cost;
                    ConnectionToBD.Context.Sales_things.Add(saleThing);

                    Tovars tovar = ConnectionToBD.Context.Tovars.Find(item.Tovar.ID_tovar);
                    if (tovar != null)
                        tovar.Ostatok -= item.Quantity;
                }
                ConnectionToBD.Context.SaveChanges();

                MessageBox.Show("Продажа оформлена успешно!");
                NavigationService.Navigate(new MainPageMenu(currentUser));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
