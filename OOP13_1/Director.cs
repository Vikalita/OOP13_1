using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OOP13_1
{
    internal class Director : Employee
    {
        public string Department { get; set; }
        public Director(string name, string position, decimal salary, DateTime hireDate, string department)
            : base(name, position, salary, hireDate)
        {
            Department = department;
        }
        public void ApproveBudget()
        {
            Console.WriteLine($"{Name} утверждает бюджет.");
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Отдел: {Department}");
        }
    }
}
