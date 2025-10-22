using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_EmployeeAggregationReport_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employees = new List<Employee>
            {
                new Employee{Id=1, Name="Asha", Department="HR", Salary=35000, Age=28},
                new Employee{Id=2, Name="Sony", Department="IT", Salary=110000, Age=35},
                new Employee{Id=3, Name="Jenessa", Department="Finance", Salary=40000, Age=30},
                new Employee{Id=4, Name="Aadhya", Department="IT", Salary=80000, Age=29},
                new Employee{Id=5, Name="Tara", Department="HR", Salary=50000, Age=22},
                new Employee{Id=6, Name="Mercy", Department="Finance", Salary=90000, Age=58},
                new Employee{Id=7, Name="Vihaan", Department="IT", Salary=55000, Age=26},
                new Employee{Id=8, Name="Zara", Department="Finance", Salary=60000, Age=45},
                new Employee{Id=9, Name="Vihaan", Department="HR", Salary=70000, Age=41},
                new Employee{Id=10, Name="Aarav", Department="IT", Salary=75000, Age=32},
            };

            int totalEmployees = employees.Count();
            decimal totalSalary = employees.Sum(e => e.Salary);
            decimal averageSalary = employees.Any() ? Math.Round(employees.Average(e => e.Salary)) : 0;
            int youngest = employees.Any() ? employees.Min(e => e.Age) : 0;
            int oldest = employees.Any() ? employees.Max(e => e.Age) : 0;

            Console.WriteLine("Total Employees: {0}", totalEmployees);
            Console.WriteLine("Total Salary Payout: Rs.{0}", totalSalary);
            Console.WriteLine("Average Salary: Rs.{0} ",averageSalary);
            Console.WriteLine("Youngest Employee Age: {0}", youngest);
            Console.WriteLine("Oldest Employee Age: {0}", oldest);
            Console.WriteLine();
            Console.WriteLine("Department-wise Summary:");
            Console.WriteLine(new string('-', 50));

            var deptGroups = employees
                .GroupBy(e => e.Department)
                .OrderBy(g => g.Key);

            foreach (var g in deptGroups)
            {
                var count = g.Count();
                var avg = Math.Round(g.Average(e => e.Salary));
                var min = g.Min(e => e.Salary);
                var max = g.Max(e => e.Salary);

                Console.WriteLine("{0} -> Count: {1}, Avg Salary: Rs.{2}, Min: Rs.{3}, Max: Rs.{4}",
                    g.Key,
                    count,
                    avg,
                    min,
                   max);
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
