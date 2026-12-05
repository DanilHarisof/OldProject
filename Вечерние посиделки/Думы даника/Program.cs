using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Думы_даника
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Угадай число от 1 до 5");
            //int number = int.Parse(Console.ReadLine());
            //int answer = 3;
            //if (number != answer && number < 6)
            //{
            //    Console.WriteLine("Не угадал");
            //}
            //else if (number == 3)
            //{
            //    Console.WriteLine("Угадал , красава");
            //}
            //else
            //{
            //    Console.WriteLine("Ты додик?");
            //}


            //double secret = 0, result = 0;
            //Console.WriteLine("Какая величина числа изначально?(см/м/км)");
            //string velechina = Console.ReadLine();
            //Console.WriteLine("Какое число?");
            //double number = double.Parse(Console.ReadLine());
            //Console.WriteLine("В какую велечену хотите конвертировать?(см/м/км)");

            //string finale = Console.ReadLine();
            //if (velechina == "см")
            //{
            //    secret = number * 0.01;
            //}
            //else if (velechina == "м")
            //{
            //    secret = number;
            //}
            //else if (velechina == "км")
            //{
            //    secret = number * 1000;
            //}

            //if (finale == "см")
            //{
            //    result = secret * 100;
            //}
            //else if (finale == "м")
            //{
            //    result = secret;
            //}
            //else if (finale == "км")
            //{
            //    result = secret * 0.001;
            //}
            //Console.WriteLine(result);


            //задание 2: найти и выписать n-ое количество чисел Фибоначи. Находятся они так:
            //0 + 1 = 1
            //1 + 1 = 2
            //2 + 1 = 3
            //3 + 2 = 5
            //5 + 3 = 8
            //8 + 5 = 13
            int number = 50;

            int r = 0;
            int summ = 1;
            int k = 1;
            for (int i = 0; i < number; i++)
            {
                summ = r;
                r = k;
                k = r + summ;
                Console.WriteLine($"{r} + {summ} = {k}");
            }
        }
    }
}
