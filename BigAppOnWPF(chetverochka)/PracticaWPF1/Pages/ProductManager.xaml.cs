using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для ProductManager.xaml
    /// </summary>
    public partial class ProductManager : Page
    {
        private Users currentUser;
        private List<Categories> categories;
        private Tovars editingTovar = null;

        public ProductManager(Users user)
        {
            InitializeComponent();
            currentUser = user;
            LoadCategories();
            LoadProducts();
            panelEdit.Visibility = Visibility.Collapsed;
        }

        private void LoadCategories()
        {
            categories = ConnectionToBD.Context.Categories.ToList();
            List<string> names = new List<string> { "Все" };
            foreach (var c in categories)
                names.Add(c.Name_category);
            cmbCategoryFilter.ItemsSource = names;
            cmbCategoryFilter.SelectedIndex = 0;

            cmbCategory.ItemsSource = categories.Select(c => c.Name_category).ToList();
            if (categories.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        private void LoadProducts(string search = "", int categoryId = -1)
        {
            var query = ConnectionToBD.Context.Tovars.Include("Categories").AsQueryable();
            if (string.IsNullOrEmpty(search) == false)
                query = query.Where(t => t.Name_tovar.Contains(search) || t.Shtrihcode.Contains(search));
            if (categoryId > 0)
                query = query.Where(t => t.Category_ID == categoryId);
            dgProducts.ItemsSource = query.ToList();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
        private void cmbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilter();
        private void btnRefresh_Click(object sender, RoutedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            string search = txtSearch.Text;
            int categoryId = -1;
            if (cmbCategoryFilter.SelectedIndex > 0)
            {
                string catName = cmbCategoryFilter.SelectedItem.ToString();
                Categories cat = categories.FirstOrDefault(c => c.Name_category == catName);
                if (cat != null)
                    categoryId = cat.ID_category;
            }
            LoadProducts(search, categoryId);
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            editingTovar = null;
            txtName.Text = "";
            txtCost.Text = "";
            txtOstatok.Text = "";
            txtShtrihcode.Text = "";
            if (categories.Count > 0)
                cmbCategory.SelectedIndex = 0;
            panelEdit.Visibility = Visibility.Visible;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            Tovars selected = dgProducts.SelectedItem as Tovars;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            // Просто используем выбранный объект, не загружаем заново
            editingTovar = selected;

            txtName.Text = editingTovar.Name_tovar;
            txtCost.Text = editingTovar.Cost.ToString();
            txtOstatok.Text = editingTovar.Ostatok.ToString();
            txtShtrihcode.Text = editingTovar.Shtrihcode;

            // Ищем категорию по ID
            var cat = ConnectionToBD.Context.Categories
                .FirstOrDefault(c => c.ID_category == editingTovar.Category_ID);
            if (cat != null)
                cmbCategory.SelectedItem = cat.Name_category;

            panelEdit.Visibility = Visibility.Visible;
        }

        private void btnSaveProduct_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtCost.Text) ||
                string.IsNullOrEmpty(txtOstatok.Text) || string.IsNullOrEmpty(txtShtrihcode.Text) ||
                cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (double.TryParse(txtCost.Text, out double cost) == false || cost < 0)
            {
                MessageBox.Show("Некорректная цена!");
                return;
            }
            if (int.TryParse(txtOstatok.Text, out int ostatok) == false || ostatok < 0)
            {
                MessageBox.Show("Некорректный остаток!");
                return;
            }

            string shtrih = txtShtrihcode.Text;

            try
            {
                // Получаем категорию
                string catName = cmbCategory.SelectedItem.ToString();
                int categoryId = ConnectionToBD.Context.Categories
                    .Where(c => c.Name_category == catName)
                    .Select(c => c.ID_category)
                    .FirstOrDefault();

                if (editingTovar == null)
                {
                    // Создаём новый товар
                    Tovars tovar = new Tovars();
                    tovar.Name_tovar = txtName.Text;
                    tovar.Cost = cost;
                    tovar.Ostatok = ostatok;
                    tovar.Shtrihcode = shtrih;
                    tovar.Category_ID = categoryId;
                    tovar.Sold_out = false;

                    ConnectionToBD.Context.Tovars.Add(tovar);
                }
                else
                {
                    // Обновляем существующий товар
                    // Находим товар в БД
                    var tovar = ConnectionToBD.Context.Tovars.Find(editingTovar.ID_tovar);
                    if (tovar == null)
                    {
                        MessageBox.Show("Товар не найден в БД.");
                        return;
                    }

                    tovar.Name_tovar = txtName.Text;
                    tovar.Cost = cost;
                    tovar.Ostatok = ostatok;
                    tovar.Shtrihcode = shtrih;
                    tovar.Category_ID = categoryId;
                    // tovar.Sold_out не меняем
                }

                ConnectionToBD.Context.SaveChanges();
                MessageBox.Show("Товар сохранён!");
                panelEdit.Visibility = Visibility.Collapsed;
                editingTovar = null;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                string errorMsg = "Ошибка при сохранении: " + ex.Message;
                if (ex.InnerException != null)
                    errorMsg += "\n\nПодробнее: " + ex.InnerException.Message;
                MessageBox.Show(errorMsg);
            }
        }

        private void btnCancelProduct_Click(object sender, RoutedEventArgs e) => panelEdit.Visibility = Visibility.Collapsed;

        private void btnToggleSoldOut_Click(object sender, RoutedEventArgs e)
        {
            Tovars selected = dgProducts.SelectedItem as Tovars;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }
            Tovars tovar = ConnectionToBD.Context.Tovars.Find(selected.ID_tovar);
            if (tovar != null)
            {
                tovar.Sold_out = !tovar.Sold_out;
                ConnectionToBD.Context.SaveChanges();
                ApplyFilter();
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
