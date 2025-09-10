using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_Digits
{
    internal class ReverseNumber
    {
        public static void ReverseANumber(int n)
        {
            int reverseNumber = 0;

            while (n > 0)
            {
                int lastDigit = n % 10;

                n = n / 10;

                reverseNumber= (reverseNumber * 10) + lastDigit;

            }
            Console.WriteLine("Reverse of a number is " + reverseNumber);
        }
    }
    
}
