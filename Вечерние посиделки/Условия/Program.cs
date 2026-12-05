using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Условия
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //что есть булево значение? Это всё то, на что можно дать короткий ответ "верно" или "неверно"
            //например мы можем сравнить значения двух переменных одного типа:
            string a = "sehsth";
            string b = "argarg";
            bool no1 = a==b;
            //то же и для знаков >, <, !=, >=
            //если условий несколько, можно не дробить его, а записать в строчку, через знаки && (И), || (ИЛИ)
            bool yes1 = (a==b || 5>=4);

            //самое распространённое условие
            if (4 > 5) //принимает сколь угодно сложное значение аргумента, но обязательно с типом данных bool
            {
                Console.WriteLine(" оказалось, 4 больше пяти");
            }
            else if (4 == 5)
            {
                Console.WriteLine("4 = 5");
            }
            else  //происходит, если не произошло ничего до этого
            {
                Console.WriteLine("5 всё же больше чем 4");
            }

            //тернарное условие. Условие, с двумя возможными исходами, можно записать короче: 
            int x = 3;
            int y = x<5? x+8 : x;
            //это эквивалентно: 
            if (x < 5)
            {
                y = x + 8;
            }
            else
            {
                y = x;
            }

            //если есть много проверок, равняется ли переменная какому-либо значению, можно использовать конструкцию switch-case 
            int number = int.Parse(Console.ReadLine());
            switch (number)
            {
                case 0 :
                    Console.WriteLine("Вы ввели 0!");
                    break;

                case 50:
                    Console.WriteLine("Вы ввели 50");
                    break;

                default:
                    Console.WriteLine("Вы ввели не 0 и не 50");
                    break;
            }
        }
    }
}
