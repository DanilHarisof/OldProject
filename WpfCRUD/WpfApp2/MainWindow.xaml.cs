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
using WpfApp2.Pages;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Refrash();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var AddWindow = new AddPage();
            AddWindow.ShowDialog();
            Refrash();
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                Db.Context.Students.Remove(StudentsDG.SelectedItem as Students);
                Refrash();
            }
        }

        private void StudentsDG_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var AddWindow = new AddPage(StudentsDG.SelectedItem as Students);
            AddWindow.ShowDialog();
            Refrash();
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            List<Students> ChangeList = Db.Context.Students.ToList();
            if (Search.Text != "")
            {
                ChangeList = Db.Context.Students.ToList().Where(t => t.FIO.ToLower().Contains(Search.Text.ToLower())).ToList();
            }
            StudentsDG.ItemsSource = ChangeList;
            StatisticTB.Text =
                $"Всего студентов: {ChangeList.Count()}" +
                $"\nСредний бал: {Math.Round(ChangeList.ToList().Average(u => u.AvgMark), 3)}";
        }

        void Refrash()
        {
            Db.Context.SaveChanges();
            StudentsDG.ItemsSource = Db.Context.Students.ToList();

            StatisticTB.Text = 
                $"Всего студентов: {Db.Context.Students.Count()}" +
                $"\nСредний бал: {Math.Round(Db.Context.Students.ToList().Average(u => u.AvgMark), 3)}";
        }
    }
}
