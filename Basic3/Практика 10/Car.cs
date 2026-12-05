using System;
using System.Collections.Generic;
using System.Text;

namespace Практика_10
{
    internal class Car: IActive, IInfo
    {
        string Model {  get; set; }

        int Fuel { get; set; }
        
        public (double result, Resource resourceUsed) DoAction(ActivityLevel level)
        {
            double distance = 0;
            if (ActivityLevel.Low == level)         //нельзя ли короче?
                distance = 10;
            if (ActivityLevel.Medium == level)         //нельзя ли короче?
                distance = 30;
            if (ActivityLevel.High == level)         //нельзя ли короче?
                distance = 60;
            
            return (distance, );
        }

        public void ShowInfo()
        {
            Console.WriteLine("");
        }
    }
}
