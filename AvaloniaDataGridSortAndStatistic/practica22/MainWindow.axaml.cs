using Avalonia.Controls;
using practica22.MyData;
using System.Linq;
using System;

namespace practica22
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            TypeCB.ItemsSource = Enum.GetValues(typeof(Types));
            BrandCB.ItemsSource = Enum.GetValues(typeof(Brands));
            ShoesDG.ItemsSource = ShoeData.GetData();
            SizeCB.ItemsSource = Enumerable.Range(36, 10).ToArray();

            RefreshList();
        }

        private void BrandCB_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            RefreshList();
        }

        private void ModelTB_TextChanged(object? sender, TextChangedEventArgs e)
        {
            RefreshList();
        }

        private void TypeCB_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            RefreshList();
        }

        private void CostCB_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            RefreshList();
        }

        private void SizeCB_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            RefreshList();
        }

        private void SortCB_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            RefreshList();
        }

        private void Reset_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            BrandCB.SelectedItem = null;
            ModelTB.Text = null;
            TypeCB.SelectedItem = null;
            CostCB.SelectedItem = null;
            SizeCB.SelectedItem = null;
            SortCB.SelectedItem = null;

            RefreshList();
        }

        private void RefreshList()
        {
            var shoes = ShoeData.GetData();
            if (BrandCB.SelectedItem != null)
            {
                Brands selBrand = (Brands)(BrandCB.SelectedItem);
                shoes = shoes.Where(shoe => shoe.Brand == selBrand).ToList();
            }
            if (!string.IsNullOrWhiteSpace(ModelTB.Text))
            {
                shoes = shoes.Where(shoe => shoe.Model.ToLower().Contains(ModelTB.Text.ToLower())).ToList();
            }
            if (TypeCB.SelectedItem != null)
            {
                Types selType = (Types)(TypeCB.SelectedItem);
                shoes = shoes.Where(shoe => shoe.Type == selType).ToList();
            }
            if (CostCB.SelectedItem != null)
            {
                if (CostCB.SelectedIndex == 0)
                    shoes = shoes.Where(shoe => shoe.Cost <= 1000).ToList();
                else if (CostCB.SelectedIndex == 1)
                    shoes = shoes.Where(shoe => shoe.Cost > 1000 && shoe.Cost <= 3000).ToList();
                else if (CostCB.SelectedIndex == 2)
                    shoes = shoes.Where(shoe => shoe.Cost > 3000 && shoe.Cost <= 6000).ToList();
                else if (CostCB.SelectedIndex == 3)
                    shoes = shoes.Where(shoe => shoe.Cost > 6000).ToList();
            }
            if (SizeCB.SelectedItem != null)
            {
                shoes = shoes.Where(shoe => shoe.Size == (int)SizeCB.SelectedItem).ToList();
            }
            if (SortCB.SelectedItem != null)
            {
                if (SortCB.SelectedIndex == 0)
                    shoes = shoes.OrderBy(shoe => shoe.Cost).ToList();
                else if (SortCB.SelectedIndex == 1)
                    shoes = shoes.OrderByDescending(shoe => shoe.Cost).ToList(); 
                else if (SortCB.SelectedIndex == 2)
                    shoes = shoes.OrderBy(shoe => shoe.Size).ToList();
            }
            ShoesDG.ItemsSource = shoes;

            Output.Content =
                $"Типов обуви: {string.Join("\n", shoes.GroupBy(shoe => shoe.Type).Select(shoe => $"{shoe.Key}: {shoe.Count()}"))}\n" +
                $"Средняя: {shoes.Select(shoe => shoe.Cost).DefaultIfEmpty(0).Average()}\n" +
                $"Минимальная: {shoes.MinBy(shoe => shoe.Cost).Cost}\n" +
                $"Максимальная: {shoes.MaxBy(shoe => shoe.Cost).Cost}";
        }
    }
}