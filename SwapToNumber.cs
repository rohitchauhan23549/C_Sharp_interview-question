using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class SwapToNumber
    {
        internal void swap()
        {
            Console.Write("Enter the First Number a = : ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter the Second Number b = : ");
            int b = int.Parse(Console.ReadLine());
            a = a + b;
            b = a - b;
            a = a - b;
            Console.WriteLine("Two swap Number  a = " + a + ", b= " + b);
        }
      
    }
}
