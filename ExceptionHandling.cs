using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BasicProgramming
{
    public class ExceptionHandling
    {
        public static void Run() 
        {
            try
                {
                Console.WriteLine("Please enter number a:");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Please enter number b:");
                int b = Convert.ToInt32(Console.ReadLine());

                int result = a / b;
                Console.WriteLine($"result:{result}");
                }
            catch(DivideByZeroException)
            {
                Console.WriteLine("Can not divide by zero");
            }
            catch(FormatException)
            {
                Console.WriteLine("Please enter valid numbers");
            }
            finally
            {
                Console.Write("Program completed");
            }
        }
    }
}
