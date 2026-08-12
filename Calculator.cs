using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicProgramming
{
    public class Calculator
    {

        int add(int a, int b)
        {
            return a + b;

        }
        double add(double a, double b)
        {
            return a + b;

        }
        int add(int a, int b, int c)
        {
            return a + b + c;

        }
        public static void Run()
        {
            Console.WriteLine($"Add(5, 10) = {new Calculator().add(5, 10)}");
            Console.WriteLine($"Add(5, 10) = {new Calculator().add(2.5, 10.1)}");
            Console.WriteLine($"Add(5, 10) = {new Calculator().add(5, 10,13)}");
        }
    }
}
