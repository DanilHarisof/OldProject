using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("гипотенеза= ");
            double gip = double.Parse(Console.ReadLine());
            Console.WriteLine("катет= ");
            double kat = double.Parse(Console.ReadLine());
            double kat2 = (Math.Sqrt(Math.Pow(gip, 2) - Math.Pow(kat, 2)));
            double P = gip + kat2 +kat;
            double S = 0.5 *kat *kat2;
            Console.WriteLine($"площадь {S}; периметр {P}");
        }
    }
}
