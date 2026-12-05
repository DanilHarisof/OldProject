using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp2.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddPage.xaml
    /// </summary>
    public partial class AddPage : Window
    {
        public AddPage()
        {
            InitializeComponent();

            GroupsCB.ItemsSource = Db.Context.Groups.Select(u => u.GroupName).ToList();
        }

        public AddPage(Students student)
        {
            InitializeComponent();
            GroupsCB.ItemsSource = Db.Context.Groups.Select(u => u.GroupName).ToList();

            Db.Context.Students.Remove(student);
            FioTBox.Text = student.FIO.ToString();
            AvgMarkTBox.Text = student.AvgMark.ToString();
            BirthdayDP.SelectedDate = student.BirthDay.Value.Date;
            GroupsCB.SelectedIndex = student.GroupID - 1;
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (FioTBox.Text == "") MessageBox.Show("Введите ФИО!");
            else if (double.TryParse(AvgMarkTBox.Text, out double mark) == false) MessageBox.Show("Средний балл должен быть числом!");
            else if (double.Parse(AvgMarkTBox.Text) > 5 || double.Parse(AvgMarkTBox.Text) < 1) MessageBox.Show("Средний балл введена неверно!");
            else if (GroupsCB.SelectedItem == null) MessageBox.Show("Введите номер группы!");
            else
            {
                Students student = new Students
                {
                    FIO = FioTBox.Text,
                    AvgMark = double.Parse(AvgMarkTBox.Text),
                    BirthDay = BirthdayDP.SelectedDate.Value.Date,
                    GroupID = GroupsCB.SelectedIndex +1
                };
                Db.Context.Students.Add(student);
                Db.Context.SaveChanges();
                this.Close();
            }
        }
    }
}
