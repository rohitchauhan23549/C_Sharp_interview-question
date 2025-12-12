using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class palindromeString
    {
        internal void palindrameString()
        {
            Console.Write("Enter String : ");
            string str = Console.ReadLine();
            string rev = "";
            for(int i=str.Length-1; i>=0; i--)
            {
                rev = rev + str[i];
            }
            if (rev.Equals(str, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Palindrome String ");
            }
            else
            {
                Console.WriteLine("Not Palindrome string  ");
            }
        }
    }
}
