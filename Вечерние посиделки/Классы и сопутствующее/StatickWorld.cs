using System;
using System.Collections.Generic;
using System.Text;

namespace Классы_и_сопутствующее
{
    internal class StatickWorld
    {
        //для решения некоторых задач может понадобиться "глобализация" той или иной части класса
        //для этой цели служит модификатор static
        static public int Count { get; set; }  //статичное свойство (поле) становится общим для всех объектов класса
        public double number1 { get; set; }

        public StatickWorld(double number) 
        {
            Count++;                        //фактически это - счётчик того, сколько раз был вызван класс
            this.number1 = number;
        }

        //это свойство можно использовать, например, для создания ID каждого объекта
        public string ID { get; set; }
        Random random = new Random();
        public StatickWorld()
        {
            Count++;                        
            ID = (Count + random.Next(23, 56)).ToString();      //у каждого будет гарантировано уникальный номер
        }

        //для непосредственного изменения статичного поля (свойства) нужно образаться не к объекту класса, а к самому классу непосредственно

        //==================================================================================
        //статичные методы уже нам встречались. Они могут работать только со статичными полями и свойствами
        //ключевой особенностью является опять таки возможность вызывать их непосредственно через класс, а не через его объект
        static int retirementAge = 65;

        public static void CheckRetirementStatus(StatickWorld person)
        {
            if (retirementAge >= 70)
                Console.WriteLine("Уже на пенсии");
            else
                Console.WriteLine($"Сколько лет осталось до пенсии: {70 - retirementAge}");
        }

        //==================================================================================
        //статичные конструкторы сложнее:
        //1)их нельзя перегружать
        //2)они не принимают параметров
        //3)выполняется только 1 раз, вне зависимсоти от колва созданных объектов
        //4)не содержит модификаторов доступа
        //5)вызывается автоматически при создании первого объекта/обращении к статическому члену класса
        static StatickWorld()
        {
            if (DateTime.Now.Year <= 2022)
                retirementAge = 65;
            else
                retirementAge = 67;
        }
    }

    //наконец, статичные классы. Их главной особенностью является то, что внутри себя они могут содержать исключительно статичные члены
    static internal class MoreStatic
    {
        private static int a = 8;
        public static int Add(int x, int y) => x + y;
        public static int Subtract(int x, int y) => x - y;
        public static int Multiply(int x, int y) => x * y;
    }
}
