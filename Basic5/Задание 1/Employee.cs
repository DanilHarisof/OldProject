using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal abstract class Employee
    {
        public string FullName {  get; set; }
        public double BaseSalary { get; set; } = 15000;

        public Employee(string FullName)
        {
            this.FullName = FullName;
        }

        virtual public double CalculateSalary()
        {
            return this.BaseSalary; 
        }

        public abstract void ShowInfo();
    }
}
