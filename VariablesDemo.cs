using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicProgramming
{
    public class VariablesDemo
    {
        public static void Run()
        {
            string Employeename = "Saroj Lade";
            int age = 35;
            decimal Monthlysalary = 50000;
            decimal Yearlysalary = Monthlysalary * 12;
            Console.WriteLine($"Name:{Employeename}");
            Console.WriteLine($"Age:{age}");
            Console.WriteLine($"Yearly Salary:{Yearlysalary}");
        }
    }
}
