using Avalonia.Controls;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Harisoff
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            List<Gender> genders = new List<Gender>()
            {
                new Gender() {Id = 1, Name = "Самолет" },
                new Gender() {Id = 1, Name = "Ламинат" }
            };
            Gender2.ItemsSource = genders.Select(x => x.Name);

        }

        private void Bron_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Errors.Foreground = Brushes.Red;
            if (string.IsNullOrEmpty(Klient.Text))
                Errors.Text = "Введите имя!";
            else if (Gender.SelectedItem == null)
                Errors.Text = "Выберете пол!";
            else if (string.IsNullOrEmpty(City.Text))
                Errors.Text = "Введите город!";
            else if (Zaezd.SelectedDate == null || Veezd.SelectedDate == null)
                Errors.Text = "Выберете даты проживания!";
            else if (Zaezd.SelectedDate.Value < DateTime.Now.Date)
                Errors.Text = "Дата заезда не может быть прошедшей датой!";
            else if (Zaezd.SelectedDate.Value > Veezd.SelectedDate.Value)
                Errors.Text = "Дата выезда не может быть раньше даты заезда!";
            else if (NoBreakfast.IsChecked == false && YesBreakfast.IsChecked == false)
                Errors.Text = "А завтрак?";
            else
            {
                Errors.Text = "Бронирование оформлено";
                Errors.Foreground = Brushes.Green;

                double cost = 4500;
                int daysDo = (Zaezd.SelectedDate.Value.Date - DateTime.Now).Days;
                int daysInto = Veezd.SelectedDate.Value.Day - Zaezd.SelectedDate.Value.Day;
                string breakfest = "Нет";
                if (daysInto > 7)
                {
                    cost *= 0.9;
                }
                if (daysDo < 3)
                {
                    cost *= 1.05;
                }
                if (YesBreakfast.IsChecked == true)
                {
                    cost += 3500;
                    breakfest = "Да";
                }
                Cost.Text = cost.ToString();

                KlientItog.Text = "Клиент: " + Klient.Text + "\nПол: " + Gender.Text;
                CytiItog.Text = "Город: " + City.Text;
                ZaezsItog.Text = "Заезд: " + Zaezd.SelectedDate.Value.Date.ToString();
                VeezdItog.Text = "Выезд: " + Veezd.SelectedDate.Value.Date.ToString();
                DaysCount.Text = "Количество дней: " + daysInto + "\nЗавтрак: " + breakfest;
                CostItog.Text = "Стоимость: " + double.Parse(Cost.Text) * (Veezd.SelectedDate.Value.Date - Zaezd.SelectedDate.Value.Date).Days;
                OstalosDays.Text = "До поездки: " + daysDo.ToString();
            }
        }
    }

    class Gender
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}