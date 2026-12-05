using System;                                //основной системный класс, нак котором держится половина синтаксиса
using System.Collections.Generic;           //библиотека, используется коллекциями
using System.Linq;
using System.Text;                          //используется string builder
using System.Threading.Tasks;

namespace Разные_дополнения
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //у консоли есть весьма бесполезный метод - изменение цвета фона для текста, который напишется после данной команды:
            Console.BackgroundColor = ConsoleColor.White;
            Console.WriteLine("========================");
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.WriteLine("========================");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("========================");
            Console.BackgroundColor= ConsoleColor.Black;


            //можно по аналогии задавать и цвет символов:
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n этот текст - цветной");


            //для математических операций есть отдельный класс - Math. Он содержит большинство простых операций.
            //Недостатком является то, что для многих операций необходимо использование double а не int, иначе будет ошибка.Например:
            int a = Math.Abs(-5);       //модуль числа
            double b = Math.Sqrt(16);   //корень квадратный
            double c = Math.Round(1.678, 2);   //округдение до n-го знака после запятой. Здесь - до сотых
            double f = Math.Pow(4, 6);      //возведение в степень. Здесь - 4 в степень 6
            double r = Math.Floor(2.65);    //округление в меньшую сторону. Здесь - до 2


            //в C# есть "универсальный" тип данных var:
            var ex1 = 4;
            var ex2 = "текст";
            var ex3 = new Dictionary <int, int>();
            foreach (var key in ex3)
            {
                Console.WriteLine($"{key}");
            }
            //однако его использование ухудшает читаемость кода, уменьшает безопасность


            //если программа должны быть актуальна даже через 10 лет, необходимо использовать текущую дату
            //Для этого есть специальный класс - Date
            Console.WriteLine(DateTime.Now);                //выведет текущую дату, вместе с точной минутой и часом
            Console.WriteLine(DateTime.Today);              //выведет текущую дату, с нулывым минутой и часом
            Console.WriteLine(DateTime.Now.Year);           //выведет текущий год. Также можно выводить и прочие характеристики времени
        }
    }
}
