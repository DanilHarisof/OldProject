using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using SR1;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace SR1
{
    public partial class MainWindow : Window
    {
        // Основная коллекция, которая всегда хранит исходные данные
        public ObservableCollection<Student> Students { get; set; }
        static bool Order = false;
        public MainWindow()
        {
            InitializeComponent();

            // Инициализация тестовыми данными
            Students = new ObservableCollection<Student>
            {
                new Student("Иванов И.И.", "ПИ-21", 2, FormOfStudy.Очная, 4.5),
                new Student("Петров П.П.", "ПИ-21", 2, FormOfStudy.Очная, 3.8),
                new Student("Сидоров С.С.", "ПИ-22", 2, FormOfStudy.Заочная, 5.0),
                new Student("Кузнецова А.А.", "ПИ-20", 3, FormOfStudy.Очная, 4.9),
                new Student("Смирнов Д.В.", "ПИ-20", 3, FormOfStudy.ОчноЗаочная, 3.2)
            };

            // Добавляем экзамены для наглядности
            Students[0].ExamResults.Add(new ExamResult(85, Grade.Хорошо));
            Students[0].ExamResults.Add(new ExamResult(92, Grade.Отлично));
            Students[1].ExamResults.Add(new ExamResult(65, Grade.Удовлетворительно));
            Students[2].ExamResults.Add(new ExamResult(100, Grade.Отлично));
            Students[3].ExamResults.Add(new ExamResult(95, Grade.Отлично));
            Students[4].ExamResults.Add(new ExamResult(60, Grade.Удовлетворительно));

            // Настраиваем колонки DataGrid программно (без Binding в XAML)
            SetupDataGridColumns();

            dataGrid.ItemsSource = Students;
            BtnCalculate_Click();
        }

        // Метод для создания колонок в code-behind
        private void SetupDataGridColumns()
        {
            dataGrid.Columns.Clear();

            // ФИО
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "ФИО",
                Binding = new Binding("FullName"),
                Width = new DataGridLength(150)
            });

            // Группа
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Группа",
                Binding = new Binding("Group"),
                Width = new DataGridLength(80)
            });

            // Курс
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Курс",
                Binding = new Binding("Course"),
                Width = new DataGridLength(60)
            });

            // Форма обучения
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Форма обучения",
                Binding = new Binding("Form"),
                Width = new DataGridLength(120)
            });

            // Средний балл
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Ср. балл",
                Binding = new Binding("AverageScore"),
                Width = new DataGridLength(80)
            });

            // Результаты экзаменов (используем вычисляемое свойство)
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Результаты экзаменов",
                Binding = new Binding("ExamResultsDisplay"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
            });

            BtnCalculate_Click();
        }

        // Поиск по группе (без учёта регистра)
        private void txtSearchGroup_TextChanged(object? sender, TextChangedEventArgs e)
        { 
            string searchText = txtSearchGroup.Text.ToLower();

            var filtered = Students.Where(s => s.Form.ToString().ToLower().Contains(searchText)).ToList();
            dataGrid.ItemsSource = filtered;
            BtnCalculate_Click();
        }

        // Сортировка по среднему баллу (по убыванию)
        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            if (Order == false)
            {
                var sorted = Students.OrderByDescending(s => s.AverageScore).ToList();
                dataGrid.ItemsSource = sorted;
                Order = true;
            }
            else
            {
                var sorted = Students.OrderBy(s => s.AverageScore).ToList();
                dataGrid.ItemsSource = sorted;
                Order = false;
            }
            BtnCalculate_Click();
        }

        // Сброс фильтров
        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            txtSearchGroup.Text = string.Empty;
            dataGrid.ItemsSource = Students;
            txtResult.Text = "Данные сброшены к исходному состоянию.";
            BtnCalculate_Click();
        }

        // Вычисления
        private void BtnCalculate_Click()
        {
            if (Students.Count == 0)
            {
                txtResult.Text = "Нет данных для вычислений.";
                return;
            }

            double avgScore = Students.Average(s => s.AverageScore);
            var bestStudent = Students.OrderByDescending(s => s.AverageScore).FirstOrDefault();
            int excellentCount = Students.Count(s => s.AverageScore >= 4.5);
            double excellentPercent = (double)excellentCount / Students.Count * 100;

            var courseStats = Students.GroupBy(s => s.Course)
                                      .OrderBy(g => g.Key)
                                      .Select(g => $"Курс {g.Key}: {g.Count()} чел.")
                                      .ToList();
            string courseStr = string.Join("; ", courseStats);

            txtResult.Text = $"Средний балл: {avgScore}\n" +
                             $"Лучший студент: {bestStudent?.FullName} ({bestStudent?.AverageScore})\n" +
                             $"Отличники (ср. балл >= 4.5): {excellentCount} чел. ({excellentPercent}%)\n" +
                             $"Распределение по курсам: {courseStr}";
        }
    }
}