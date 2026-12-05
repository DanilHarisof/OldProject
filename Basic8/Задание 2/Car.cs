using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_2
{
    internal class Car
    {
        private string mark = "Toyota";
        private string color = "red";
        private int cost = 2500000;
        private int year = 2010;

        public void Upgrade (string mark, string color, int cost, int year)
        {
            this.mark = mark;
            this.color = color;
            this.cost = cost;
            this.year = year;
        }

        public double Cost ()
        {
            return cost*0.95;
        }

        public int Year ()
        {
            return 2026-year;
        }

        public void Info ()
        {
            Console.WriteLine($"Марка: {mark} \nЦвет: {color} \nЦена: {cost} \nГод: {year}\n\n");
        }
    }
}
