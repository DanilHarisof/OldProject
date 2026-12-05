using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal class Manager:Employee
    {
        private double SaleAmount { get; set; } = 0;
        private double Percent {  get; set; }

        public Manager(string FullName, double percent) : base(FullName)   //вопрос 1: всегда ли в base надо указывать все реквизиты родительского класса, даже если они не нужны?
        {
            Percent = percent;
        }

        public override double CalculateSalary()
        {
            return BaseSalary + SaleAmount * Percent / 100;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Менеджер {FullName} пахал как конь. При нём компания продала товаров на сумму {SaleAmount} рублей. Получая {Percent}% " +
                $"от всех продаж, под его скромный камушек набежало {CalculateSalary()} рублей.");
        }

        public void AddSale(double Sum)
        {
            SaleAmount += Sum;
            Director.CompanyProfit += Sum;
        }
    }
}
