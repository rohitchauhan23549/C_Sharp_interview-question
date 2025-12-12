using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class Prime
    {
        internal void prime()
        {
            Console.Write("Enter the Number : ");
            int n = int.Parse(Console.ReadLine());
            int count = 0;
            for(int i=1; i<=n; i++)
            {
                if (n % i == 0)
                {
                    count++;

                }
            }
            if (count == 2)
            {
                Console.WriteLine("This Number is Prime " );
            }
            else
            {
                Console.WriteLine("This Number is not prime ");
            }
        }
      
    }
}
