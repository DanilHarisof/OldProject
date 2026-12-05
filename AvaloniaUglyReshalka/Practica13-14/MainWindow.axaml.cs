using Avalonia.Controls;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Drawing;
using static SkiaSharp.SKImageFilter;

namespace Practica13_14
{
    public partial class MainWindow : Window
    {
        Random random = new Random();
        int Answer = 0;
        int count = 1;
        int solved = 0;

        List<(string, int)> ListOfIncorrect = new List<(string, int)>();
        public MainWindow()
        {
            InitializeComponent();
            NewPrimer(ref Answer);
        }

        private void NewPrimer(ref int Answer)
        {
            int number1 = random.Next(0, 10);
            int number2 = random.Next(0, 10);
            Answer = number1 * number2;
            count = 1;

            Answer_field.Clear();
            if (ListOfIncorrect.Count > 0 && solved % 3 == 0)
            {
                Multiplirer.Text = ListOfIncorrect[0].Item1;
                Answer = ListOfIncorrect[0].Item2;
                ListOfIncorrect.RemoveAt(0);
            }
            else
            {
                Multiplirer.Text = "" + number1.ToString() + "x" + number2.ToString() + "=";
            }
        }

        int correctAnswers = 0;
        int incorrectAnswers = 0;
        int serieCorrect = 0;
        private void Answer_KeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            if (e.Key == Avalonia.Input.Key.Enter)
            {
                if (int.TryParse(Answer_field.Text.ToString(), out int User_Answer) && User_Answer == Answer)
                {
                    IsCorrect.Text = "Верно!";
                    IsCorrect.Foreground = new SolidColorBrush(Colors.Green);

                    solved++;
                    CountSolved.Text = solved.ToString();

                    serieCorrect++;
                    correctAnswers++;
                    NumberCorrect.Text = correctAnswers.ToString();
                    SerieCorrect.Text = serieCorrect.ToString();

                    NewPrimer(ref Answer);

                }
                else if (count == 3)
                {
                    IsCorrect.Text = $"Не верно! Правильный ответ был {Answer}";
                    IsCorrect.Foreground = new SolidColorBrush(Colors.Red);
                    solved++;

                    incorrectAnswers++;
                    NumberIncorrect.Text = incorrectAnswers.ToString();

                    NewPrimer(ref Answer);
                }
                else
                {
                    IsCorrect.Text = $"Не верно! ({count})";
                    IsCorrect.Foreground = new SolidColorBrush(Colors.Red);
                    count++;

                    ListOfIncorrect.Add((Multiplirer.Text.ToString(), Answer));

                    serieCorrect = 0;
                    incorrectAnswers++;
                    incorrectAnswers++;
                    NumberIncorrect.Text = incorrectAnswers.ToString();
                    SerieCorrect.Text = serieCorrect.ToString();
                }
            }
        }
    }
}