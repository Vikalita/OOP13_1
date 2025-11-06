using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OOP13_1
{
    internal class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }
        public Developer(string name, string position, decimal salary, DateTime hireDate, string programmingLanguage)
            : base(name, position, salary, hireDate)
        {
            ProgrammingLanguage = programmingLanguage;
        }
        public void WriteCode()
        {
            Console.WriteLine($"{Name} пишет код на {ProgrammingLanguage}.");
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Язык программирования: {ProgrammingLanguage}");
        }
    }
}
