using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            while (true)
            {
                Console.WriteLine("Что вы желает?\n1.Изменить\n2.Посмотреть");
                string answer = Console.ReadLine();
                if (answer == "1")
                {
                    Console.Clear();

                    Console.WriteLine("Введите марку");
                    string mark = Console.ReadLine();
                    Console.WriteLine("Введите цвет");
                    string color = Console.ReadLine();
                    Console.WriteLine("Введите стоимость");
                    int cost = int.Parse(Console.ReadLine());
                    Console.WriteLine("Введите год выпуска");
                    int year = int.Parse(Console.ReadLine());

                    car.Upgrade(mark, color, cost, year);
                }
                else if (answer == "2")
                {
                    Console.Clear();
                    Console.WriteLine("Что интересует? \n1.Стоимость (скидка 5%) \n2.Возраст \n3.Полная информация");
                    switch (Console.ReadLine())
                    {
                        case "1":
                            Console.WriteLine($"{car.Cost()} рублей\n\n");
                            break;

                        case "2":
                            Console.Write($"{car.Year()} лет\n\n");
                            break;

                        case "3":
                            car.Info();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка!");
                }
            }
        }
    }
}
