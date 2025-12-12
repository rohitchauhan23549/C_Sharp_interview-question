using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class ReverseString
    {
       internal void reversestring()
        {
            Console.Write("Enter String : ");
            string str = Console.ReadLine();

            string rev = "";
            for (int i = str.Length - 1; i >= 0; i--)
            {
                rev = rev + str[i]; // add character in reverse 
            }
            Console.WriteLine("Reversed String : " + rev);
        }
    }
}
