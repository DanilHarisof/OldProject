using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ListSheet.MyData;
using System.Linq;using System;

namespace ListSheet;

public partial class DataGridWindow : Window
{
    public DataGridWindow()
    {
        InitializeComponent();
        UsersDG.ItemsSource = UserDataContent.GetUser();
        UsersMyColumnDG.ItemsSource = UserDataContent.GetUser();
    }

    private void SearchTB_TextChanged(object? sender, TextChangedEventArgs e)
    {
        //var usersSearch = UserDataContent.GetUser();
        //usersSearch = usersSearch.Where(user => user.FIO.Split(" ")[1].ToLower().Contains(SearchTB.Text.ToLower())).ToList();
        //UsersDG.ItemsSource = usersSearch;

        //FilterCB.ItemsSource = Enum.GetValue(typeof(Role));
        RefreshList();
    }

    private void SortCB_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        //var usersSort = UserDataContent.GetUser();

        //if (SortCB.SelectedIndex == 1)
        //{
        //    usersSort = usersSort.OrderBy(user => user.FIO).ToList();
        //}
        //else if (SortCB.SelectedIndex == 2)
        //{
        //    usersSort = usersSort.OrderByDescending(user => user.FIO).ToList();
        //}

        //UsersDG.ItemsSource = usersSort;
        RefreshList();
    }

    private void FilterCB_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        //var usersFilter = UserDataContent.GetUser();
        //var selectRole = (Role)FilterCB.SelectedItem;
        //usersFilter = usersFilter.Where(user => user.Role == selectRole).ToList();
        //UsersDG.ItemsSource = usersFilter;

        RefreshList();
    }

    private void RefreshList()
    {
        var users = UserDataContent.GetUser();
        if (!string.IsNullOrWhiteSpace(SearchTB.Text))
        {
            users = users.Where(user => user.FIO.Split(" ")[1].ToLower().Contains(SearchTB.Text.ToLower())).ToList();
        }

        if (SortCB.SelectedItem != null)
        {
            if (SortCB.SelectedIndex == 1)
            {
                users = users.OrderBy(user => user.FIO).ToList();
            }
            else if (SortCB.SelectedIndex == 2)
            {
                users = users.OrderByDescending(user => user.FIO).ToList();
            }
        }
        if (FilterCB.SelectedItem != null)
        {
            Role selectedRole = (Role)FilterCB.SelectedItem;
            users = users.Where(user => user.Role == selectedRole).ToList();
        }


        UsersDG.ItemsSource = users;
    }
}

