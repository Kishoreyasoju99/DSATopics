using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_Digits
{
    internal class PolindromeNumber
    {
        public static void IsPolindrome(int n)
        {
            int reverseNumber = 0;
            int dup = n;
            while (n > 0)
            {
                int lastDigit = n % 10;

                n = n / 10;

                reverseNumber = (reverseNumber * 10) + lastDigit;

            }
            if (reverseNumber == dup)
            {
                Console.WriteLine(dup + " Is a polindrome number");
            }
            else
            {
                Console.WriteLine(dup + " Is not a polindrome number");

            }
        }
    }
    
}
