using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP13_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee1 = new Employee("Владислав Антонович", "Повар", 28000, new DateTime(2020, 3, 30));
            Manager manager1 = new Manager("Екатерина Дмитриевна", "Начальник управления", 60000, new DateTime(2021, 6, 15), 15);
            Developer developer1 = new Developer("Илья Сергеевич", "Программист", 40000, new DateTime(2022, 7, 5), "Java");
            Director director1 = new Director("Ульяна Николаевна", "Директор магазина", 35000, new DateTime(2023, 11, 11), "Товародвижение");
           
            Console.WriteLine("Информация о сотрудниках");
            employee1.DisplayInfo();
            Console.WriteLine();

            manager1.DisplayInfo();
            manager1.ConductMeeting();
            Console.WriteLine();

            developer1.DisplayInfo();
            developer1.WriteCode();
            Console.WriteLine();

            director1.DisplayInfo();
            director1.ApproveBudget();
            Console.WriteLine();
        }
    }   
}
