using Avalonia.Controls;
using System;

namespace DaniarSamostoalka
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Input_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (Client.Text == null || Client.Text == "")
            {
                Result.Text = "введите имя клиента";
            }
            else if (City.Text == null || City.Text == "")
            {
                Result.Text = "введите город";
            }
            else if (GoIn.SelectedDate == null)
            {
                Result.Text = "выберите дату заезда";
            }
            else if (GoOut.SelectedDate == null)
            {
                Result.Text = "выберите дату выезда";
            }
            else if (GoIn.SelectedDate.Value.Date < DateTime.Now.Date)
            {
                Result.Text = "дата заезда не может быть прошедшей!";
            }
            else if (GoOut.SelectedDate.Value.Date <= GoIn.SelectedDate.Value.Date)
            {
                Result.Text = "дата выезда не может быть раньше даты заезда";
            }
            else
            {
                DateTime Into = GoIn.SelectedDate.Value.Date;
                DateTime Out = GoOut.SelectedDate.Value.Date;

                double totalCost = (Out - Into).Days * 4500;

                if ((Out - Into).Days > 7)
                {
                    totalCost = (Out - Into).Days * 4500 * 0.9;
                }
                if ((Into - DateTime.Now.Date).Days < 3)
                {
                    totalCost = totalCost * 1.05;
                }

                Result.Text = "Бронирование оформлено\n" +
                              "Клиент: " + Client.Text + "\n" +
                              "Город: " + City.Text + "\n" +
                              "Заезд: " + Into.ToString("dd.MM.yyyy") + "\n" +
                              "Выезд: " + Out.ToString("dd.MM.yyyy") + "\n" +
                              "Количество дней: " + (Out - Into).Days + "\n" +
                              "Стоимость: " + totalCost + " рублей\n" +
                              "До поездки: " + (Into - DateTime.Now.Date).Days + " дней";
            }
        }
    }
}