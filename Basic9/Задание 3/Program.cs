using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> marks = new Dictionary<string, int>() { { "Даник", 2 }, { "Тузя", 5 }, { "Михалков", 5 } };
            Dictionary<string, int> exam = new Dictionary<string, int>() { { "Костя", 2 }, { "Саша", 4 }, { "Валерий", 3 } };
            Console.WriteLine("\n\tЧТО ВЫ ХОТИТЕ СДЕЛАТЬ?\n1.Посмотреть оценки\n2.Вывести средний балл\n3.Добавить оценку\n4.Вывести успеваемость");
            string doing = Console.ReadLine();

            switch (doing)
            {
                case ("1"):
                    Console.WriteLine($"ОЦЕНКИ ЗА УРОК:\n {marks.}\n ОЦЕНКИ ЗА ЭКЗАМЕН: {exam}\n");
                    break;

                case ("2"):
                    int sum = 0;
                    int sum_exam = 0;
                    foreach (int i in marks.Values)
                    {
                        sum += i;
                    }
                    Console.WriteLine($"СРЕДНИЙ БАЛ ОЦЕНОК ЗА УРОК СОСТАВЛЯЕТ: {sum/marks.Count}");
                    foreach (int i in exam.Values)
                    {
                        sum_exam += i;
                    }
                    Console.WriteLine($"СРЕДНИЙ БАЛ ОЦЕНОК ЗА ЭКЗАМЕН СОСТАВЛЯЕТ: {sum_exam / exam.Count}");
                    break;

                case ("3"):
                    Console.WriteLine("ОЦЕНКУ ЗА ЧТО ВЫ ХОТИТЕ ВЫСТАВИТЬ?\n1.Урок\n2.Экзамен");
                    string command = Console.ReadLine();
                    if (command == "1")
                    {
                        Console.WriteLine("ВВЕДИТЕ ИМЯ СТУДЕНТА:");
                        string name = Console.ReadLine();
                        Console.WriteLine("ВВЕДИТЕ ОЦЕНКУ:");
                        string mark = Console.ReadLine();
                        if (int.TryParse(mark, out int result) && result >= 2 && result <= 5)
                        {
                            marks[name] = result;
                        }
                        else
                        {
                            Console.WriteLine("ЭТО НЕ ОЦЕНКА!");
                        }
                    }
                    else if (command == "2")
                    {
                        Console.WriteLine("ВВЕДИТЕ ИМЯ СТУДЕНТА:");
                        string name = Console.ReadLine();
                        Console.WriteLine("ВВЕДИТЕ ОЦЕНКУ:");
                        string mark = Console.ReadLine();
                        if (int.TryParse(mark, out int result) && result >= 2 && result <= 5)
                        {
                            exam[name] = result;
                        }
                        else
                        {
                            Console.WriteLine("ЭТО НЕ ОЦЕНКА!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("ТАКОГО ВАРИАНТА НЕТ!");
                    }
                    break;

                case ("4"):
                    int good = 0;
                    foreach (int i in marks.Values)
                    {
                        if (i > 2)
                        {
                            good += i;
                        }
                    }
                    Console.WriteLine($"АБСОЛЮТНАЯ УСПЕВАЕМОСТЬ ЗА УРОК СОСТАВЛЯЕТ: {good / marks.Count * 100}%");
                    int best = 0;
                    foreach (int i in marks.Values)
                    {
                        if (i > 3)
                        {
                            best += i;
                        }
                    }
                    Console.WriteLine($"КАЧЕСТВЕННАЯ УСПЕВАЕМОСТЬ ЗА УРОК СОСТАВЛЯЕТ: {best / marks.Count * 100}%");
                    break;
                
            }
        }
    }
}
