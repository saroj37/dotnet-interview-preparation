using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicProgramming
{
    public class CountEvenNumberDemo
    {
        public static void Run()
        {
            int count = 0;
            for (int i = 0; i < 10; i++)
            {
                if (i % 2 == 0)
                {
                    count++;
                }
            }
            Console.WriteLine($"Count of even numbers between 0 and 9: {count}");
        }
    }
}
