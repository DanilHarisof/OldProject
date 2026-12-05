using System;
using System.Collections.Generic;
using System.Text;

namespace Классы_и_сопутствующее
{
    internal class Producer1
    {
        //согласно принципу наследования ООП, на основе одних "универсальных" классов, которые являются по большей части каркассом, 
        //можно создавать друге, специализированные классы, не прописывая одно и то же заново. Допустим у нас есть класс:
        private int Number = 0;
        public string Text {  get; set; }

        public Producer1 (int number, string text = "color")        //конструктор, и все, что наследуется классом, должно быть public
        {
            this.Number = number;
            this.Text = text;
        }

        public void Sum(int a, int b)       //метод, который может быть использован в классе-наследнике без дополнительной логики
        {
            Console.WriteLine(a+b);
        }

        //виртуальный элементы наследуемого класса могут быть использованы в классе-наследнике напрямую, но при желании могут быть и переопределены
        //виртуальные члены класса объявляются с ключевым словом abstract:
        virtual public string Names { get; set; }       //модификатор доступа ОБЯЗАТЕЛЬНО должен быть public
        virtual public void Substract(int a, int b)
        {
            Console.WriteLine(a-b);
        }
    }

    //абстрактные классы не могут быть реализованы, а служат лишь шаблоном для создания других класов. Однако содержать не только абстрактные члены:
    abstract internal class Producer3       
    {
        public int Number { get; set; }        
        public virtual int[] Age {  get; set; }     //можно указывать и виртуальные части - будут необязательны для пееопределения

        //абстрактные члены, в отличие от виртуальных, не имеют никакой реализации (пустые) и обязательно должны быть переопределены в классе-наследнике.
        //не могут содержать модификатор доступа private, а также могут быть объявлены только в абстрактном классе:
        abstract public string[] Name { get; set; }
        //abstract public Producer3();      конструктор не может быть абстрактным
        abstract public void YourData(int age, string Name);        //пустой метод - не имеющий реализации
    }
}
