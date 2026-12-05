using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal class Director:Employee
    {
        public static double CompanyProfit {  get; set; }
        private double Percent {  get; set; }

        public Director(string FullName, double percent) : base(FullName)
        {
            Percent = percent;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Наш великий руководитель {FullName} - герой труда. При нём компания расцвела и заработала {CompanyProfit} рублей. Получая ничтожные, скромные для такого человека {Percent}% " +
                $"от всех продаж, он отказался брать зарплату больше чем {CalculateSalary()} рублей.");
        }

        public override double CalculateSalary()
        {
            return BaseSalary + CompanyProfit * Percent/100;
        }
    }
}
