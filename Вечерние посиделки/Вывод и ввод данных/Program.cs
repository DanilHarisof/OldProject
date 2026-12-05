using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Вывод_и_ввод_данных
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //вывод и ввод  осуществляется через класс Console
            Console.Write("hi"); //самый примитивный способ вывода. Просто выведет  слово hi и остановится. 
            Console.WriteLine("Hello"); // выведет текст и псоле себя поставит enter, т.е. любой следующий вывод начнётся с новой строчки
            Console.Clear(); //очистит всю консоль

            //для пропуска строки можно использовать костыль:
            Console.WriteLine();

            //можно выводить и текст, состоящий из нескольких блоков, используя соединитель +
            Console.WriteLine("hi" + " " + "world");

            //в агрументы метода можно вписывать не только готовый текст, но и отдельные переменные. В таком случае в консоль выведется значение этой переменной:
            int ne_text = 1000;
            Console.WriteLine(ne_text + " - это число");

            //Но такая запись неудобна для кодера. Поэтому есть более часто используемый способ:
            Console.WriteLine($"{ne_text} - это число");

            //благодаря этому прямо внутри можно производить сколь угодно сложные вычисления
            Console.WriteLine($"{ Math.Atan(Math.Log10(56))} - сами считайте");

            //Считывать значение с консоли можно также через класс console, но уже используя метод ReadLine:
            string text = Console.ReadLine();
            
            //по умолчанию любой считанный из консоли текст является string. Для конвертации в int или double можно использовать Parse
            double number = double.Parse(Console.ReadLine());

            //для оформления вида строки есть специальный набор символов. Например:
            Console.WriteLine("\n\n\nПропустило 3 строки");
            Console.WriteLine("\tПоставило знак табуляции (выравнилось почти по середине)");
        }
    }
}
