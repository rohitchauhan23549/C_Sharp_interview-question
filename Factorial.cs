using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class Factorial
    {
        internal void factorial()
        {
            Console.Write("Enter the Number : ");
            int n = int.Parse(Console.ReadLine());
            int fact = 1;
            for(int i=1; i<=n; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine("This is factorial Number : " + fact);
        }
    }
}
