using Avalonia.Controls;
using Avalonia.Input;
using System;
using System.Collections.Generic;

namespace Practica15_16
{
    public partial class MainWindow : Window
    {
        Random random = new Random();
        List<char> simbols = new List<char> { '-', '-', '+', '_', '=', '"', '[', '-', '@', '#', '$', '%', '^', '&', '?', '*', ')', '(', '!', ']' };

        public MainWindow()
        {
            InitializeComponent();
        }


        private void Language_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Language.Text != null)
            {
                Name.Text = "";
                if (Language.Text.ToLower() == "русский" || Language.Text.ToLower() == "английский")
                {
                    Error.Text = "";
                }
                else
                {
                    Error.Text = "Некорректный язык!";
                }
            }
        }

        private void Name_KeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            bool allgood = true;

            if (e.Key == Key.Enter && Name.Text != null && Language.Text != null)
            {
                string language = Language.Text.ToString().ToLower();
                if (language == "русский")
                {
                    foreach (char i in Name.Text)
                    {
                        if (i < 'А' || i > 'я')
                        {
                            allgood = false;
                        }
                    }
                }
                else if (language == "английский")
                {
                    foreach (char i in Name.Text)
                    {
                        if (i < 'A' || i > 'z')
                        {
                            allgood = false;
                        }
                    }
                }
                if (allgood == false)
                {
                    Name.Text = "";
                    Error.Text = "Некорректное имя!";
                }
                else
                {
                    Error.Text = "";
                    Login();
                }
            }
        }

        private void BirthDay_SelectedDateChanged(object? sender, DatePickerSelectedValueChangedEventArgs e)
        {
            if (BirthDay == null)
            {
                Error.Text = "Некорректная дата!";
            }
            else
            {
                Error.Text = "";
                Login();
            }
        }

        private void Login()
        {
            string first_part = "";
            if (Language.Text != null && BirthDay.SelectedDate != null && Name != null)
            {
                Error.Text = "";
                if (Language.Text.ToLower() == "русский")
                {
                    foreach (char i in Name.Text.ToUpper())
                    {
                        first_part += (int)(i - 'А' + 1);
                    }
                }
                else if (Language.Text.ToLower() == "английский")
                {
                    foreach (char i in Name.Text.ToUpper())
                    {
                        first_part += (int)(i - 'A' + 1);
                    }
                }
                string date = BirthDay.SelectedDate.ToString();
                string second_part = "" + ((int)(date[0] - '0') + (int)(date[1] - '0') + (int)(date[3] - '0') + (int)(date[4] - '0') + (int)(date[6] - '0') + (int)(date[7] - '0') + (int)(date[8] - '0') + (int)(date[9] - '0'));
                login.Text = first_part + second_part;
            }
            else
            {
                Error.Text = "Вы ввели не все параметры!";
            }
        }

        private void password_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string password = "";
                string hour = DateTime.Now.Hour.ToString();
                string minute = DateTime.Now.Minute.ToString();
                password += (char)random.Next((int)'A', (int)'Z');
                password += hour[0];
                password += simbols[random.Next(0, simbols.Count)];
                password += hour[1];
                password += (char)random.Next((int)'a', (int)'z');
                password += minute[0];
                password += (char)random.Next((int)'a', (int)'z');
                password += minute[1];
                password += (char)random.Next((int)'a', (int)'z');
                password += (char)random.Next((int)'a', (int)'z');

                Password.Text = password;
            }
        }
    }
}