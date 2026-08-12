using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicProgramming
{
    public class MethodsDemo
    {
        public static void Run()
        {
            int result = Square(5);
            Console.WriteLine(result);
            int Square(int number)
            {
                return number * number;
            }
            int result2 = Add(5, 10);
            Console.WriteLine(result2);
            int Add(int a, int b)
            {
                return a + b;
            }
            int result3 = Factorial(5);
            Console.WriteLine(result3);
            int Factorial(int number)
            {
                for (int i = number - 1; i > 0; i--)
                {
                    number *= i;
                }
                return (number);
            }
            int result4 = max(5,6);
            Console.WriteLine(result4);
            int max(int a, int b)
            {
                if (a > b)
                {
                    return a;
                }
                else
                {
                    return b;
                }
            }
        } 
    
        
    }
}
