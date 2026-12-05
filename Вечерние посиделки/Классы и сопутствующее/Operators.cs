using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Классы_и_сопутствующее
{
    internal class Operators
    {
        //до этого мы уже встречались с перегрузками методов, конструторов и прочего однако в С# можно гибко переопределять даже такую фундаментальную вещь как 
        //операторы (-, +, ==, < и т.д.). Это удобно, когда есть класс, отвечающий за какую-либо модель (обычно, математическую), и для неё нужно определить
        //операции сложения вычитания и т.д. Синтаксис всегда один и тот же:
        public int X {  get; set; }
        public int Y { get; set; }

        public static Operators operator +(Operators Vector1, Operators Vector2)        //тип возращаемого значения и получаемые аргументы могут быть разными
        {
            return new Operators { X = Vector1.X + Vector2.X, Y = Vector1.Y + Vector2.Y };
        }
        //теперь, если где-то в другом классе мы захотели бы сложить 2 вектора, то программа бы поняла нашу затею. Например:
        //Operators Vector1 = new Operators { int X = 5, int Y = 8}
        //Operators Vector2 = new Operators { int X = 9, int Y = 7}
        //Operators Vector3 = Vector1 + Vector2 - координату будут (14, 15)



        //некоторые операторы необходимо переопределять в паре, иначе будет ошибка. Точнее это (== и !=) (< и >) (<= и >=):
        public static bool operator ==(Operators Vector1, Operators Vector2)        
        {
            if (Vector1.X == Vector2.X && Vector1.Y == Vector2.Y) 
                return true;
            else 
                return false;
        }

        public static bool operator !=(Operators Vector1, Operators Vector2)
        {
            if (Vector1.X != Vector2.X || Vector1.Y != Vector2.Y)
                return true;
            else
                return false;
        }
    }
}
