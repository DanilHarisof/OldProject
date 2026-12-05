using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal class Cone
    {
        private double height;
        private double radius;

        public Cone (double height, double radius)
        {
            this.height = height;
            this.radius = radius;
        }

        public double SO ()
        {
            return Math.PI*Math.Pow(radius, 2);
        }

        public double SB ()
        {
            return Math.PI * radius * Math.Sqrt(Math.Pow(radius, 2) + Math.Pow(height, 2));
        }

        public double SP ()
        {
            return SO() + SB();
        }
    }
}
