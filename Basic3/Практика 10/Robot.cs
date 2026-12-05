using System;
using System.Collections.Generic;
using System.Text;

namespace Практика_10
{
    internal class Robot : IActive, IInfo
    {
        string Model { get; set; }

        int Fuel { get; set; }

        public (double result, Resource resourceUsed) DoAction(ActivityLevel level)
        {
            double work = 0;
            if (ActivityLevel.Low == level)         //нельзя ли короче?
                work = 20;
            if (ActivityLevel.Medium == level)         //нельзя ли короче?
                work = 40;
            if (ActivityLevel.High == level)         //нельзя ли короче?
                work = 80;

            return (work, );
        }

        public void ShowInfo()
        {
            Console.WriteLine("");
        }
    }
}
