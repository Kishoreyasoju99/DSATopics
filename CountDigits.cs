using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_Digits
{
    internal class CountDigits
    {
        public static void CountDigitsOfNumber(int n)
        {
            int count = 0;
            while (n > 0)
            {
                int lastDigit = n % 10;
                count = count + 1;
                n = n / 10;

            }
            Console.WriteLine("No of Digits: " + count);
        }
    }
    
}
