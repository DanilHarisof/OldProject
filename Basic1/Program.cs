using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_задание
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("количество рублей: ");
            double rubles = double.Parse(Console.ReadLine());
            double count = rubles/5;
            count = (Math.Floor(count));
            double remains = (rubles-count*5);
            Console.WriteLine($"можно разменять на {count} пятирублёвок; останется {remains} рубль");
        }
    }
}
