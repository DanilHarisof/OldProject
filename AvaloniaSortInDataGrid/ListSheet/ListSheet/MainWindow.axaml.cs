using Avalonia.Controls;
using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace ListSheet
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataGridWindow dataGridWindow = new DataGridWindow();
            dataGridWindow.Show();
            

            List<string> users = new List<string>()
            {
                "Иван Иванов",
                "Егор Сергеевич",
                "Миха Константинов"
            };
            //UserLB.ItemsSource = users;



            //без испольования папки ресурсов ресурсов
            List<Image> userPhotoImg = new List<Image>()
            {
               new Image(){ Source = new Bitmap(@"..\..\..\MyImages\frame.png"), Height = 55 },
               new Image(){ Source = new Bitmap(@"..\..\..\MyImages\frame.png"), Height = 55 },
               new Image(){ Source = new Bitmap(@"..\..\..\MyImages\frame.png"), Height = 55 },
               new Image(){ Source = new Bitmap(@"..\..\..\MyImages\frame.png"), Height = 55 }
            };
            //UserLB.ItemsSource = userPhotoImg;


            //с использованием ресурсов
            //List<Image> userPhotoImg1 = new List<Image>()
            //{
            //   new Image(){ Source = new Bitmap(@"avares://AvaloniaControls/Assets/frame.png"), Height = 55 }
            //};
            //UserLB.ItemsSource = userPhotoImg1;

        }

        private void UserLB_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            SelectUserTB.Text = UserLB.SelectedItem as string;
        }
    }
}