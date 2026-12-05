using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Статичные_методы
{
    internal class Program
    {
        static void Main(string[] args)   //как вы можете заметить, то где мы обычно пишем основу кода тоже является методом Main
        {
            int a, b, c;
            a = 5;
            b = 6;
            c = 7;

            Pusto(c);                               //методы можно вызывать прямо с строчку.
                                                    //Для этого нужно указать имя вызываемого метода и передать в него ОБЯЗАТЕЛЬНЫЕ аргументы

            int sum = Number(a, b) + Number(b, c);   //если метод возвращает какие-либо значения, то с ними можно оперировать как и с обычными типами данных

            Primer();                               //метод может и вовсе ничего не передавать
        }


        //в качестве аргумента можно установить значение по умолчанию.
        //Оно ставится в конце, и используется, если не было передано иное значение
        static void Pusto(int number1, double standart = 3.14)
        {
            double gamma = standart * Math.Atan2(90, number1);
            Console.WriteLine(gamma);
            //данный метод ничего не возвращает, т.к. возвращаемым типом данных указан void.
        }


        static int Number(int number1, int number2)
        {
            return number1 + number2;                   //если метод возвращает значение, то оно обязательно должно иметь ключевое слово return
        }



        //=================================================================//
        static double number4 = 0;  //глобальная переменная
        static void Primer()
        {
            Base(text2: "hi", text1: " world!");  //если указать имена передаваемых параметров, то их порядок передачи можно и не сохранять

            int a = 5;  //локальная переменная а, которую программа "узанаёт" только в этом блоке кода
            Lambda(a);
            Console.WriteLine(a);   //хотя в методе Lambda a и увеличилось на единицу, в основном блоке кода изменения не произойдут... 
            Console.WriteLine(number4);     //...а вот глобальная переменная - увеличится с 0 на 1

            Gamma(ref a);
            Console.WriteLine(a);   //однако глобальные переменные не всегда подходят. Поэтому можно просто передать ссылку на ячейку памяти самой переменной 

            Delta(a, out int i);
            int seha = 5 * i;
            Console.WriteLine(a);   //из той же серии - указать в самом методе, что он должен выдавать какую-то переменную. Тогда в примере 
                                    //хотя значение a и не поменяется, мы сможем юзать вместо него переменную i. Можно и через костыль: если вместо i опять указать 
                                    //значение а, то поменяется уже сама а.

            Alfa(in a);             //нечто похожее - модификатор in. Это аналог ref, который позволяет передать значение по ссылке, но только для чтения

            //вообще, передача по ссылке позволяет оптимизировать программу и улучшить проиводительность, а также гарантировать, что знач не будет изменено

            NextStep();
        }

        static string Base(string text1, string text2)
        {
            return ("это текст");
        }

        static void Lambda(int a)
        {
            a += 1;
            number4++;
        }

        static void Gamma(ref int b)
        {
            b += 1;
        }

        static void Delta(int x, out int y)
        {
            y = x + 1;
        }

        static void Alfa(in int z)
        {
            //z++;      -нельзя, программа ругнётся
            int wendigo = z;
            Console.WriteLine(wendigo);
        }

        //==========================================================================================//
        static void NextStep()
        {
            int numbern = 1234;

            Console.WriteLine(Micro(numbern));   //лямбда-функция

            Sum(1, 2, 3, 34, 56, 56, 86, 24, 67, 86, 256, 8767, 999); //можно передать любой набор целых чисел

            //Перегрузка методов. Порой нужно чтобы один и тот же метод работал по-разному. Для этого есть перегрузка методов: если инициализировать
            //методы с одинаковыми названиями но разными принимаемыми аргументами, C# сам определит какой из них пользователь имел в виду.
            //Задание: определите, что выведется в каждом из случаев:
            Console.WriteLine(Metod(3, "hi"));
            Console.WriteLine(Metod(3, 4));
            Console.WriteLine(Metod(1, 2, 9));

            //рекурсивный метод
            Console.WriteLine(Factorial(5));
        }

        static double Micro(int x) => x * Math.Sqrt(2); //лямбда функция выполняет только 1 операцию и очень компактна. Может упростить вычисления

        static void Sum(params int[] massiv_numbers)        //благодаря ключ. слову params может принимать любое кол-во аргументов 
        {
            int sum = 0;
            foreach (int x in massiv_numbers)
            {
                sum += x;
            }
            Console.WriteLine(sum);
        }

        static int Metod(int a, int b)
        {
            return a + b;
        }
        static string Metod(int a, string b)
        {
            return a + b; 
        }
        static double Metod(int a, int b, int c = 123)
        {
            return a*Math.Min(b, c);
        }



        //рекурсивные методы - это методы вызывающие сами себя. Это опзволяет добиться чуть большего функционала чем через обычные циклы, но куда сложнее для
        //понимания и может привести к крашу сисемы, если рекурсия слишком глубокая
        static int Factorial(int n)
        {
            if (n == 1) return 1;

            return n * Factorial(n - 2);
        }

        //Задание 1: напишите рекурсивный метод для вычисления сочетания (как в тервере)
    }
}
