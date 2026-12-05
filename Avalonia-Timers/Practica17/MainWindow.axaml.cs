using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Data;
using System.Threading;


namespace Practica17
{
    public partial class MainWindow : Window
    {
        DispatcherTimer Timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            Date.DisplayDateStart = DateTime.Now;
        }


        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (Date.SelectedDate != null && Time.SelectedTime != null)
            {
                var timeSpan = (Date.SelectedDate - DateTime.Now.Date).Value.Add((Time.SelectedTime - DateTime.Now.TimeOfDay).Value);
                if (timeSpan <= new TimeSpan(0))
                {
                    WakeUp.Content = "ÂÑÒÀÂÀÉ!";
                    TimeOstalos.Content = "00:00:00:00";
                    TimeOstalos.Foreground = Brushes.Red;
                }
                else
                {
                    TimeOstalos.Content = timeSpan.ToString(@"dd\.hh\:mm\:ss");
                }
            }
        }

        private void Time_SelectedTimeChanged(object? sender, TimePickerSelectedValueChangedEventArgs e)
        {
            WakeUp.Content = "";
            TimeOstalos.Foreground = Brushes.Black;
            if (Time.SelectedTime != null && Date.SelectedDate != null && Time.SelectedTime.Value < DateTime.Now.TimeOfDay && Date.SelectedDate.Value == DateTime.Now.Date)
            {
                Date.SelectedDate = Date.SelectedDate.Value.AddDays(1);
            }
            Timer.Interval = TimeSpan.FromSeconds(1);
            Timer.Tick += Timer_Tick;
            Timer.Start();
        }

        private void Date_SelectedDateChanged(object? sender, SelectionChangedEventArgs e)
        {
            WakeUp.Content = "";
            TimeOstalos.Foreground = Brushes.Black;
            if (Time.SelectedTime != null && Date.SelectedDate != null && Time.SelectedTime.Value < DateTime.Now.TimeOfDay && Date.SelectedDate.Value == DateTime.Now.Date)
            {
                Date.SelectedDate = Date.SelectedDate.Value.AddDays(1);
            }
            Timer.Interval = TimeSpan.FromSeconds(1);
            Timer.Tick += Timer_Tick;
            Timer.Start();
        }
    }
}