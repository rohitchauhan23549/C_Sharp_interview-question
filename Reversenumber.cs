using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class Reversenumber
    {
        internal void reverse()
        {
            // Reverse a Number using loop (Most common in interview)
            Console.Write("Enter the Number : ");
            int n = int.Parse(Console.ReadLine());
            int rev=0;
            while (n > 0)
            {
                int digit = n % 10;
                rev = (rev * 10) + digit;
                n = n / 10;
            }
            Console.WriteLine("reverse the number : " + rev);
        }
    }
}
