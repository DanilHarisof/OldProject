using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Этап_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Простые типы данных C#
            int number = 1;
            double drobnoe = 4.5;
            string text = "hi aerhehseh";
            char simbol = '2';
            bool true_or_false = false;

            //Прочие типы данных
            Int32 t = 0;
            long l = 0;
            float f = 0;

            //раткая форма записи увелечения на единицу
            int a = 23;
            a++;  //a = 24
            a--;  //a = 23

            //пост инкремент и постдекремент
            int postkrement = 5;
            int number1 = 0;
            number1 = (--postkrement);   //number1 = 4 и postkrement =4
            number1 = (postkrement--);   //postkrement = 3, но number1 остался = 4


            //тонкости взаимодействия разных типов
            int number2 = 66;
            int plus = number2 + number1;         //переменные можно задавать через другие переменные
            string text2 = number1 + " world!";   //если сложить string с почти любым другим типом данных, значение этого типа превратится в строку
            //при этом нельзя вычитать/умножать/делить текст на текст или на число
            bool pravda = 45 > 76;

            //помимо стандартных простых операций -, +, *, /, = есть ещё целочисленное деление и остаток от деления:
            int cel = 34 / 5; //6 
            int del2 = 34 % 5; //4
            //как и в обычной математике, если заключить выражение в скобки, оно будет в приоритете:
            int zov = 2 * (2 + 3);  //10

            //в с# очень много сокращений. Например, вместо записи a = a + 10 (или любой другой простой операции) можно написать коротко:
            int sokr = 50;
            sokr += 50; // сокр увеличится на 50
            sokr *= 100; //sokr умножится в 100 раз

            //если строка является числом (и не содержит других символов), её можно преобразовать в числовой формат:
            string test8 = "12345";
            int number5 = Convert.ToInt16(test8);
            double number6 = Convert.ToDouble(test8);

            //отдельно отметим Random. Это не совсем тип данных, но он ещё пригодится:
            Random random = new Random();
            int sluch = random.Next(0, 15); //от 0 включительно до 15 невключительно
        }
    }
}
