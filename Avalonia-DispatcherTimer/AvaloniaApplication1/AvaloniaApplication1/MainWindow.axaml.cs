using Avalonia.Controls;
using System;
using System.Data;
using Avalonia.Threading;
using System.Threading;
using Avalonia.Media;

namespace AvaloniaApplication1
{
    public partial class MainWindow : Window
    {
        DispatcherTimer dispatcherTimerClock = new DispatcherTimer();
        DispatcherTimer dispatcherTimerToOrder = new DispatcherTimer();
        public MainWindow()
        {
            InitializeComponent();
            BirtOfDay.DisplayDateStart = DateTime.Now.AddYears(-120);
            BirtOfDay.DisplayDateEnd = DateTime.Now.AddYears(-18);
            OrderDay.DisplayDateStart = DateTime.Now;
            OrderDay.DisplayDateEnd = DateTime.Now.AddMonths(1);

            dispatcherTimerClock.Interval = TimeSpan.FromSeconds(1);
            dispatcherTimerClock.Tick += DispatcherTimerClock_Tick;
            dispatcherTimerClock.Start();
        }

        private void DispatcherTimerClock_Tick(object? sender, EventArgs e)
        {
            ClockLb.Content = DateTime.Now.ToString("hh:mm:ss");
        }

        private void OrderDay_SelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
        {
            NumberOrder();
        }

        private void OrderTime_SelectedTimeChanged(object? sender, TimePickerSelectedValueChangedEventArgs e)
        {
            dispatcherTimerToOrder.Interval = TimeSpan.FromSeconds(1);
            dispatcherTimerToOrder.Tick += DispatcherTimerToOrder_Tick;
            dispatcherTimerToOrder.Start();
            NumberOrder();
        }

        private void DispatcherTimerToOrder_Tick(object? sender, EventArgs e)
        {
            var timeSpanToOrder = OrderTime.SelectedTime - DateTime.Now.TimeOfDay;
            if (timeSpanToOrder.Value.TotalSeconds < 30)
            {
                TimeToOrder.Foreground = Brushes.Red;
            }
            else
            {
                TimeToOrder.Foreground = Brushes.Green;
            }
            if (timeSpanToOrder.Value.TotalSeconds < 0)
            {
                dispatcherTimerToOrder.Stop();
            }
            TimeToOrder.Content = timeSpanToOrder.Value.ToString("mm:ss");
        }

        private void NumberOrder()
        {
            if (OrderDay.SelectedDate != null && OrderTime.SelectedTime != null)
            {
                var selectedDateCalendar = OrderDay.SelectedDate;
                var day = selectedDateCalendar.Value.Day;
                var month = selectedDateCalendar.Value.Month;
                var year = selectedDateCalendar.Value.Year % 100;
                var hours = OrderTime.SelectedTime.ToString().Split(':')[0];
                var minutes = OrderTime.SelectedTime.ToString().Split(':')[1];
                OrderNumber.Content = $"{day}-{month}-{year}-{hours}-{minutes}";

            }
        }
    }
}