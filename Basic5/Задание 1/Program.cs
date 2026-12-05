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
            Manager manager = new Manager("Иван Золо", 15);
            Developer developer = new Developer("Данил Григорьев", 100, 200);
            Director director = new Director("Харисов Данил Величайший", 99);

            while (true)
            {
                Console.WriteLine($"\n\tООО `ХАЧ` \n\nДобро пожаловать! Вы можете: \n1)Посмотреть зарплату сотрудника \n2)Указать новое зачисление к счёту компании \n3)Изменить часы работы разраба \n4)Вывести информацию");
                string command = Console.ReadLine();

                if (command == "1")
                {
                    Console.Clear();
                    Console.WriteLine("\nКто интересует? \n1.Стандартный рабочий \n2.Менеджер \n3.Разработчик \n4.Директор");
                    string command2 = Console.ReadLine();
                    if (command2 == "1")
                    {
                        Console.WriteLine($"\n> {manager.CalculateSalary()} р");
                    }
                    else if (command2 == "2")
                    {
                        Console.WriteLine($"\n> {manager.CalculateSalary()} р");
                    }
                    else if (command2 == "3")
                    {
                        Console.WriteLine($"\n> {developer.CalculateSalary()} р");
                    }
                    else if (command2 == "4")
                    {
                        Console.WriteLine($"\n> {director.CalculateSalary()} р");
                    }
                }
                else if (command == "2")
                {
                    Console.Clear();
                    Console.WriteLine("\nУкажите сумму:");
                    manager.AddSale(int.Parse(Console.ReadLine()));
                }
                else if (command == "3")
                {
                    Console.Clear();
                    Console.WriteLine("\nНапишите, сколько часов проработал разработчик:");
                    developer.ChangeHours(int.Parse(Console.ReadLine()));
                }
                else if (command == "4")
                {
                    Console.Clear();
                    Console.WriteLine("\nКто интересует? \n1.Менеджер \n2.Разработчик \n3.Директор");
                    string command2 = Console.ReadLine();
                    if (command2 == "1")
                    {
                        manager.ShowInfo();
                    }
                    else if (command2 == "2")
                    {
                        developer.ShowInfo();
                    }
                    else if (command2 == "3")
                    {
                        director.ShowInfo();
                    }
                }
                else
                {
                    Console.WriteLine("\nУф алла");
                }
            }
        }
    }
}
