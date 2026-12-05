using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using new_nightmare.Models;
using new_nightmare.ViewModels;
using System;

namespace new_nightmare;

public partial class AddStudentWindow : Window
{
    public AddStudentWindow()
    {
        InitializeComponent();
    }

    private void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(
            new Student()
            {
                Fio = FIO.Text,
                AvgMark = int.Parse(AvgScore.Text),
                Birthday = DateOnly.FromDateTime(Birthday.SelectedDate.Value.Date),
                GroupId = int.Parse(GroupID.Text),
            });
    }
}