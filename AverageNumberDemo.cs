using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicProgramming
{
    public class AverageNumberDemo
    {
        public static void run()

        { 
            int avg= 0;
        int[] ints = { 5, 1, 2, 3, 8, 9 };
            foreach(int i in ints )
            {
                avg += i;
            }
            int actualavg = avg / ints.Length;
            Console.WriteLine(actualavg);
        }
    }
}
