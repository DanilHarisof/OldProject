using System;
using System.Collections.Generic;
using System.Text;

namespace Классы_и_сопутствующее
{
    internal class Producer2 : Producer1            //producer2 построен на основе producer1. Наследовать можно только из 1 класса
    {
        public int number1 = 0;

        public Producer2(int number1, string some_text, int number2) : base(number1, some_text)
        {
            //то есть помимо того что мы инициализировали number1 и text, которых нет в этом классе но были в producer1 добавилось ещё
            //одно доп свойство - number1. При создании объекта класса, в конструктор необходимо будет передать все 3 аргумента
            this.number1 = number2;
        }

        public void Edit()
        {
            Text = "new text";          //можно напрмую обращаться к членам исходного класса
            //Console.WriteLine(Number);        //нельзя, т.к. у Number модификатор доступа private
            Sum(5, 9);      //можно без проблем вызывать и методы
        }

        //если мы используем член, который встречался в наследуемомм классе, то ошибки не будет, но текущий элемент затмит элемент класса-наследника,
        //моет возникнуть путанница
        public void Sum(int a, int b)       
        {
            Console.WriteLine("Сумма двух элементов = " + (a + b));
        }

        //виртуальные члены позволяют избежать путаницы. Для переопределения таких элементов используется override:
        override public string Names { get; set; }       //общая структура должна остаться прежней, в т.ч. типы данных
        override public void Substract(int a, int b)
        {
            Console.WriteLine($"Разность равна {a - b}");
        }
        //разумеется, если класс наследуется многим другим классам, везде его виртуальные члены могут быть переопределены по-разному
    }

    internal class Producer4 : Producer3           //producer4 построен на основе абстрактного класса producer3. Все абстрактные члены должны быть переопределены:
    {
        override public string[] Name { get; set; }     //для перезаписи абстракщины опять используется ключевое слово override

        override public int[] Age { get; set; } = { 67, 567, 5678 };    //виртуальные части всё также можно но не нужно перезаписывать

        override public void YourData(int age, string Name)
        {
            //     Пример использования одновременно виртуального, абстрактного и обычного члена из абстрактного класса:
            Console.WriteLine($"Ваш возраст {Age[0]} Ваше имя {Name[0]} Ваше любимое число {Number}");
        }
    }
}
