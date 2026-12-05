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
            while (true)
            {
                Console.WriteLine("Введите радиус основания конуса:");
                int radius = int.Parse(Console.ReadLine());
                Console.WriteLine("Введите высоту конуса");
                int height = int.Parse(Console.ReadLine());

                if (radius <= 0 || height <= 0)
                {
                    Console.WriteLine("Введены неверные параметры");
                }

                Cone cone = new Cone(radius, height);
                Console.WriteLine($"Площадь основания: {cone.SO()}");
                Console.WriteLine($"Площадь боковая: {cone.SB()}");
                Console.WriteLine($"Площадь полная: {cone.SP()}\n\n\n");
            }
        }
    }
}
