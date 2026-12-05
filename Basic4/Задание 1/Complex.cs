using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal class Complex
    {
        public double A { get; set; }
        public double B { get; set; }
        public Complex(double a, string b)
        {
            this.A = a;
            this.B = double.Parse(b.Remove(b.Length-1));
        }
        public static Complex operator +(Complex cn1, Complex cn2)
        {
            return new Complex(cn1.A + cn2.A, cn1.B + cn2.B + "i");
        }

        public static Complex operator -(Complex cn1, Complex cn2)
        {
            return new Complex(cn1.A - cn2.A, cn1.B - cn2.B + "i");
        }

        public static Complex operator *(Complex cn1, Complex cn2)
        {
            return new Complex(cn1.A*cn2.A - cn1.B*cn2.B, cn1.A*cn2.B + cn1.B*cn2.A + "i");
        }

        public static Complex operator /(Complex cn1, Complex cn2)
        {
            return new Complex((cn1.A*cn2.A + cn1.B * cn2.B)/ (Math.Pow(cn2.A, 2) + Math.Pow(cn2.B, 2)),
                              (cn1.B * cn2.A - cn1.A * cn2.B) / (Math.Pow(cn2.A, 2) + Math.Pow(cn2.B, 2)) + "i");
        }
    }
}
