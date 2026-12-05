using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Data;
using System.Threading;

namespace Timer
{
    public partial class MainWindow : Window
    {
        DispatcherTimer Timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
        }


        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (Time.SelectedTime != null)
            {
                var timeSpan = (Time.SelectedTime - DateTime.Now.TimeOfDay).Value;
                if (timeSpan <= new TimeSpan(0))
                {
                    WakeUp.Content = "Время вышло!";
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
            Timer.Interval = TimeSpan.FromSeconds(1);
            Timer.Tick += Timer_Tick;
            Timer.Start();
        }

        private void Date_SelectedDateChanged(object? sender, SelectionChangedEventArgs e)
        {
            WakeUp.Content = "";
            TimeOstalos.Foreground = Brushes.Black;
            Timer.Interval = TimeSpan.FromSeconds(1);
            Timer.Tick += Timer_Tick;
            Timer.Start();
        }
    }
}