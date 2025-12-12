using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class Palindrome
    {
        internal void palindrome()
        {
            Console.Write("Enter number : ");
            int n = int.Parse(Console.ReadLine());
            int temp = n;
            int rev = 0;
            while (n > 0)
            {
                int digit = n % 10;
                rev = rev * 10 + digit;
                n = n / 10;
            }
            if (rev == temp)
            {
                Console.WriteLine("Palindrome number ");
            }
            else
            {
                Console.WriteLine("not palindrome ");
            }
        }
    }
}
