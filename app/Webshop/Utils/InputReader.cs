using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Webshop.Utils
{
    internal static class InputReader
    {

        public static int ReadInt(string prompt, int minValue, int maxValue)
        {
            while(true)
            {
                Console.Write($"\n{prompt}");
               
                if(int.TryParse( Console.ReadLine(), out int value ) && value >= minValue && value <= maxValue)
                {
                    return value;
                }

                Console.WriteLine($"\nInvalid input! You need to write number between ({minValue}-{maxValue}).\n");
            }
            
        }
    }
}
