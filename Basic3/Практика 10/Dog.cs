using System;
using System.Collections.Generic;
using System.Text;

namespace Практика_10
{
    internal class Dog : IActive, IInfo
    {
        string Name { get; set; }

        int Fuel { get; set; }

        public (double result, Resource resourceUsed) DoAction(ActivityLevel level)
        {
            double energy = 0;
            if (ActivityLevel.Low == level)         //нельзя ли короче?
                energy = 5;
            if (ActivityLevel.Medium == level)         //нельзя ли короче?
                energy = 15;
            if (ActivityLevel.High == level)         //нельзя ли короче?
                energy = 30;

            return (energy, );
        }

        public void ShowInfo()
        {
            Console.WriteLine("");
        }
    }
}
