using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Data data = new Data();
            while (true) {
                Console.Clear();
                Console.WriteLine("Чего желаете?\n1.Вывести информацию о студенте\n2.Добавить оценку\n3.Изменить почту");

                string command = Console.ReadLine();
                if (command == "1")
                {
                    data.Info();
                }
                else if (command == "2")
                {
                    Console.Clear();
                    Console.WriteLine("Какую оценку добавить?");
                    data.MarksAdd(int.Parse(Console.ReadLine()));
                }
                else if (command == "3")
                {
                    Console.Clear();
                    Console.WriteLine("Введите новую почту:");
                    data.Mail = Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Неправильная команда!");
                }
            }
        }
    }
}
