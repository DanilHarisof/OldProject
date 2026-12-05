using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal class Developer:Employee
    {
        private double HoursWorked {  get; set; }
        private double HourRate { get; set; }

        public Developer(string FullName, int hoursworked, int hourrate) : base(FullName)
        {
            HourRate = hourrate;
            HoursWorked = hoursworked;
        }

        public void ChangeHours(double hoursWorked)
        {
            HoursWorked = hoursWorked;
        }

        public override double CalculateSalary()
        {
            return BaseSalary + HoursWorked * HourRate;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Разработчик {FullName} - бездельник. Он проработал лишь жалкие {HourRate} часов, получая при этом {HourRate}/час " +
                $"за что совершенно незаслуженно наработал {CalculateSalary()} рублей.");
        }
    }
}
