using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicProgramming
{
    public class ForeachDemo
    {
        public static void Run()
        {
             int[] number = [1,2,3,4,5,6,7,8,9,10];
            foreach (var i in number)
            {
if(i% 2 == 0)
                {
                    Console.WriteLine($"{i} is even");
                }
                else
                {
                    Console.WriteLine($"{i} is odd");
                }
            }
        }
    }
}
