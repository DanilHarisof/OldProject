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
            int plus_pos, real_part;
            string equation, imagin_part, operation, new_complex;

            while (true)
            {
                Console.WriteLine("\n=================================");
                Console.WriteLine("Введите первое комплексное число:");
                equation = Console.ReadLine();

                plus_pos = equation.IndexOf("+");
                real_part = int.Parse(equation.Substring(0, plus_pos));
                imagin_part = equation.Substring(plus_pos+1);
                Complex complex1 = new Complex(real_part, imagin_part);

                Console.WriteLine("Введите второе комплексное число:");
                equation = Console.ReadLine();

                plus_pos = equation.IndexOf("+");
                real_part = int.Parse(equation.Substring(0, plus_pos));
                imagin_part = equation.Substring(plus_pos+1);
                Complex complex2 = new Complex(real_part, imagin_part);

                Console.WriteLine("Введите операцию:");
                operation = Console.ReadLine();
                switch (operation)
                {
                    case ("+"):
                        new_complex = (complex1 + complex2).A + "+" + (complex1 + complex2).B + "i";
                        Console.WriteLine($"Ответ: {new_complex}");
                        break;
                    case ("-"):
                        if ((complex1 - complex2).B >= 0)
                        {
                            new_complex = (complex1 - complex2).A + "+" + (complex1 - complex2).B + "i";
                        }
                        else
                        {
                            new_complex = (complex1 - complex2).A + "" + (complex1 - complex2).B + "i";
                        }
                        Console.WriteLine($"Ответ: {new_complex}");
                        break;
                    case ("*"):
                        new_complex = (complex1 * complex2).A + "+" + (complex1 * complex2).B + "i";
                        Console.WriteLine($"Ответ: {new_complex}");
                        break;
                    case ("/"):
                        new_complex = (complex1 / complex2).A + "+" + (complex1 / complex2).B + "i";
                        Console.WriteLine($"Ответ: {new_complex}");
                        break;
                }
            }
        }
    }
}
