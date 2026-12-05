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
        }

        private void Bron_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Errors.Foreground = Brushes.Red;
            if (string.IsNullOrEmpty(Klient.Text))
                Errors.Text = "Введите ФИО!";
            else if (string.IsNullOrEmpty(Phone.Text))
                Errors.Text = "Введите телефон!";
            else if (Section.SelectedItem == null)
                Errors.Text = "Выберете секцию!";
            else if (DateStart.SelectedDate == null)
                Errors.Text = "Выберете дату начала занятий!";
            else if (DateStart.SelectedDate <= DateTime.Now)
                Errors.Text = "Дата не может быть прошедшей!";
            else if (TimeStart.SelectedTime == null)
                Errors.Text = "Выберете время начала занятий!";
            else if (Begginer.IsChecked == false && Midle.IsChecked == false && HardTrained.IsChecked == false)
                Errors.Text = "Выберете уровень подготовки";
            else
            {
                Errors.Text = "Вы приняты на занятия";
                Errors.Foreground = Brushes.Green;

                string level = "";
                string dopactivity = "";
                double cost = 2000;

                if (Begginer.IsChecked == true)
                    level = "начинающий";
                if (Midle.IsChecked == true)
                    level = "любитель";
                if (HardTrained.IsChecked == true)
                {
                    level = "профессионал";
                    cost *= 1.2;
                }

                if (Individ.IsChecked == true)
                {
                    dopactivity += " индивидуальные тренировки";
                    cost += 1000;
                }
                if (Inventar.IsChecked == true)
                {
                    dopactivity += ", аренда инвентаря";
                    cost += 500;
                }
                if (Medicine.IsChecked == true)
                {
                    dopactivity += ", медицинское сопрорвождение";
                    cost += 700;
                }

                Output.Text =
                                $"ФИО: {Klient.Text}\n" +
                                $"Телефон: {Phone.Text}\n" +
                                $"Секция: {Section.Text}\n" +
                                $"Дата начала: {DateStart.SelectedDate.Value.Date}\n" +
                                $"Время начала: {TimeStart.SelectedTime.Value}\n" +
                                $"Уровень подготовки: {level}\n" +
                                $"Доп услуги:{dopactivity}\n" +
                                $"Стоимость: {cost}";
            }
        }
    }
}