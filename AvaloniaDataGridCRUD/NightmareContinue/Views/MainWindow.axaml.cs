using Avalonia.Controls;

namespace NightmareContinue.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new DataPage();
        }
    }
}