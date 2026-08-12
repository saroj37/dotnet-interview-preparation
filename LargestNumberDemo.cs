using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicProgramming
{
    public class LargestNumberDemo
    {
        public static void run()
        {
            int[] ints = { 5,1, 2, 3 ,8,9};
            int number= ints[0];
            for (int i = 1; i < ints.Length; i++)
            {
                if(ints[i] > number)
                {
                    number = ints[i];
                }
                
            }

            Console.WriteLine($"Largest Number:{number}");
                
                
                }
    }
}
