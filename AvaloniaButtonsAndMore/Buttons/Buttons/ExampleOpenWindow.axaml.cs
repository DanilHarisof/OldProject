using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml;
using Avalonia.Media;

namespace Buttons;

public partial class ExampleOpenWindow : Window
{
    public ExampleOpenWindow()
    {
        InitializeComponent();
        UniformGrid uniformGrid = new UniformGrid();
        uniformGrid.Columns = 15;
        for (int i =5; i<= 1000; i++)
        {
            Button button = new Button()
            {
                Content = $"+{i}",
                Background = Brushes.Green,
                Foreground = Brushes.White,
                Margin = new Thickness(3)
            };
            button.Click += AddButton_Click; 
            uniformGrid.Children.Add(button);
        }
        MainSP.Children.Add(uniformGrid);
    }

    private void AddButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        //1
        Button clickButton = sender as Button;
        string contentBtn = clickButton.Content.ToString();

        //2
        string clickbuttonContent = (sender as Button).Content.ToString();

        PrintLb.Content = int.Parse(PrintLb.Content.ToString()) +
            int.Parse(clickbuttonContent.Substring(1));
    }
}