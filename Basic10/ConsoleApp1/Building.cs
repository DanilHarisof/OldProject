using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Building
    {
        double width;
        double length;
        double height ;

        


        public double GetVolume() => width* length * height;

        public Building(double width, double length, double height)
        {
            this.width = width;
            this.length = length;
            this.height = height;
        }
    }
}
